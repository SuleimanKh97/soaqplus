#!/bin/bash

# Livestock Marketplace Deployment Script
# Usage: ./deploy.sh [environment] [action]
# Example: ./deploy.sh production up

set -e

ENVIRONMENT=${1:-development}
ACTION=${2:-up}

echo "🚀 Starting deployment for $ENVIRONMENT environment..."

# Set environment-specific configurations
case $ENVIRONMENT in
    "development")
        COMPOSE_FILE="docker-compose.yml"
        ENV_FILE=".env.development"
        ;;
    "staging")
        COMPOSE_FILE="docker-compose.staging.yml"
        ENV_FILE=".env.staging"
        ;;
    "production")
        COMPOSE_FILE="docker-compose.prod.yml"
        ENV_FILE=".env.production"
        ;;
    *)
        echo "❌ Invalid environment: $ENVIRONMENT"
        echo "Valid environments: development, staging, production"
        exit 1
        ;;
esac

# Check if environment file exists
if [ ! -f "$ENV_FILE" ]; then
    echo "❌ Environment file $ENV_FILE not found!"
    echo "Please create the environment file with required variables."
    exit 1
fi

# Load environment variables
export $(cat $ENV_FILE | grep -v '^#' | xargs)

# Validate required environment variables
check_required_vars() {
    local required_vars=(
        "SA_PASSWORD"
        "JWT_SECRET"
        "JWT_ISSUER"
        "JWT_AUDIENCE"
    )
    
    for var in "${required_vars[@]}"; do
        if [ -z "${!var}" ]; then
            echo "❌ Required environment variable $var is not set in $ENV_FILE"
            exit 1
        fi
    done
}

# Pre-deployment health checks
pre_deployment_checks() {
    echo "🔍 Running pre-deployment checks..."
    
    # Check Docker is running
    if ! docker info > /dev/null 2>&1; then
        echo "❌ Docker is not running!"
        exit 1
    fi
    
    # Check available disk space (minimum 2GB)
    available_space=$(df / | tail -1 | awk '{print $4}')
    if [ $available_space -lt 2097152 ]; then
        echo "⚠️  Warning: Less than 2GB available disk space!"
    fi
    
    echo "✅ Pre-deployment checks passed"
}

# Database migrations
run_migrations() {
    echo "🗄️  Running database migrations..."
    
    # Wait for SQL Server to be ready
    echo "Waiting for SQL Server to start..."
    timeout 60 bash -c 'until docker exec livestock-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P "$SA_PASSWORD" -Q "SELECT 1" > /dev/null 2>&1; do sleep 1; done'
    
    # Run EF migrations
    docker exec livestock-api dotnet ef database update || {
        echo "❌ Database migration failed!"
        exit 1
    }
    
    echo "✅ Database migrations completed"
}

# Health checks
health_checks() {
    echo "🏥 Running health checks..."
    
    # Check API health
    timeout 30 bash -c 'until curl -f http://localhost:5000/health > /dev/null 2>&1; do sleep 2; done' || {
        echo "❌ API health check failed!"
        exit 1
    }
    
    # Check frontend accessibility
    timeout 30 bash -c 'until curl -f http://localhost:3000 > /dev/null 2>&1; do sleep 2; done' || {
        echo "❌ Frontend health check failed!"
        exit 1
    }
    
    echo "✅ Health checks passed"
}

# Backup database (production only)
backup_database() {
    if [ "$ENVIRONMENT" = "production" ]; then
        echo "💾 Creating database backup..."
        timestamp=$(date +%Y%m%d_%H%M%S)
        backup_file="backup_${timestamp}.bak"
        
        docker exec livestock-sqlserver /opt/mssql-tools/bin/sqlcmd \
            -S localhost -U sa -P "$SA_PASSWORD" \
            -Q "BACKUP DATABASE LivestockMarketplace TO DISK = '/var/opt/mssql/backup/$backup_file'"
        
        echo "✅ Database backup created: $backup_file"
    fi
}

# Deployment functions
deploy_up() {
    echo "🚀 Deploying $ENVIRONMENT environment..."
    
    check_required_vars
    pre_deployment_checks
    
    if [ "$ENVIRONMENT" = "production" ]; then
        backup_database
    fi
    
    # Build and start services
    docker-compose -f $COMPOSE_FILE --env-file $ENV_FILE up -d --build
    
    # Wait for services to start
    echo "⏳ Waiting for services to start..."
    sleep 30
    
    run_migrations
    health_checks
    
    echo "🎉 Deployment completed successfully!"
    echo "📊 Service status:"
    docker-compose -f $COMPOSE_FILE ps
}

deploy_down() {
    echo "🛑 Stopping $ENVIRONMENT environment..."
    docker-compose -f $COMPOSE_FILE down
    echo "✅ Environment stopped"
}

deploy_restart() {
    echo "🔄 Restarting $ENVIRONMENT environment..."
    docker-compose -f $COMPOSE_FILE restart
    sleep 15
    health_checks
    echo "✅ Environment restarted"
}

deploy_logs() {
    echo "📋 Showing logs for $ENVIRONMENT environment..."
    docker-compose -f $COMPOSE_FILE logs -f
}

deploy_status() {
    echo "📊 Status for $ENVIRONMENT environment:"
    docker-compose -f $COMPOSE_FILE ps
    echo ""
    echo "🏥 Health status:"
    curl -s http://localhost:5000/health && echo " - API: Healthy" || echo " - API: Unhealthy"
    curl -s http://localhost:3000 > /dev/null && echo " - Frontend: Healthy" || echo " - Frontend: Unhealthy"
}

# Execute action
case $ACTION in
    "up")
        deploy_up
        ;;
    "down")
        deploy_down
        ;;
    "restart")
        deploy_restart
        ;;
    "logs")
        deploy_logs
        ;;
    "status")
        deploy_status
        ;;
    *)
        echo "❌ Invalid action: $ACTION"
        echo "Valid actions: up, down, restart, logs, status"
        exit 1
        ;;
esac