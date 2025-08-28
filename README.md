# Livestock Marketplace

A comprehensive livestock marketplace application built with .NET 8 Web API and React, featuring real-time chat, auctions, community forums, and secure transactions.

## 🚀 Features

### Core Features
- **User Authentication & Authorization** - JWT-based authentication with role management
- **Product Management** - Livestock listing, categorization, and search
- **Real-time Chat** - SignalR-powered messaging between buyers and sellers
- **Auction System** - Live bidding with background processing
- **Community Forum** - Discussion posts, comments, and voting system
- **Support System** - Ticketing system for customer support
- **File Upload** - Image and video uploads for livestock listings
- **Search & Filtering** - Advanced search with multiple filters
- **Notifications** - Real-time notifications for important events
- **Admin Dashboard** - Administrative controls and monitoring

### Technical Features
- **PostgreSQL Database** - Cloud database hosted on Render
- **Entity Framework Core** - ORM with Code First approach
- **AutoMapper** - Object mapping
- **Background Services** - Automated auction processing
- **CORS Configuration** - Cross-origin resource sharing
- **Swagger Documentation** - Interactive API documentation
- **Docker Support** - Containerization ready

## 🛠️ Technology Stack

### Backend (.NET 8 Web API)
- **Framework**: .NET 8.0
- **Database**: PostgreSQL (Npgsql.EntityFrameworkCore.PostgreSQL 8.0.11)
- **ORM**: Entity Framework Core 8.0.11
- **Authentication**: JWT Bearer Authentication
- **Real-time**: SignalR
- **Documentation**: Swagger/OpenAPI
- **Mapping**: AutoMapper
- **Security**: BCrypt password hashing
- **Background Processing**: Hosted Services

### Frontend (React)
- **Framework**: React 18
- **Build Tool**: Vite
- **Styling**: Modern CSS/SCSS
- **HTTP Client**: Axios
- **Real-time**: SignalR Client

### Database
- **Provider**: PostgreSQL
- **Hosting**: Render Cloud Platform
- **Connection**: SSL/TLS encrypted

## 📋 Prerequisites

- .NET 8 SDK
- Node.js 18+ and npm
- PostgreSQL (or use the provided Render database)
- Git

## 🚀 Getting Started

### 1. Clone the Repository
```bash
git clone <repository-url>
cd livestock-marketplace
```

### 2. Backend Setup

Navigate to the API project:
```bash
cd LivestockMarketplace.Api
```

Restore NuGet packages:
```bash
dotnet restore
```

Update the connection string in `appsettings.json` if needed:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=your-host;Database=your-db;Username=your-user;Password=your-password;SSL Mode=Require;Trust Server Certificate=true"
  }
}
```

Run the API:
```bash
dotnet run
```

The API will be available at: `http://localhost:5064`

### 3. Frontend Setup

Navigate to the frontend project:
```bash
cd livestock-marketplace-frontend
```

Install dependencies:
```bash
npm install
```

Start the development server:
```bash
npm run dev
```

The frontend will be available at: `http://localhost:3000`

## 🏗️ Project Structure

```
livestock-marketplace/
├── LivestockMarketplace.Api/          # .NET Web API
│   ├── Controllers/                   # API Controllers
│   ├── Models/                        # Data Models
│   ├── Services/                      # Business Logic
│   ├── Data/                          # Database Context
│   ├── Hubs/                          # SignalR Hubs
│   ├── BackgroundServices/            # Background Tasks
│   ├── Mappings/                      # AutoMapper Profiles
│   └── Program.cs                     # Application Entry Point
├── LivestockMarketplace.Tests/        # Unit Tests
├── livestock-marketplace-frontend/    # React Frontend
│   ├── src/
│   │   ├── components/                # React Components
│   │   ├── pages/                     # Page Components
│   │   ├── services/                  # API Services
│   │   ├── utils/                     # Utilities
│   │   └── styles/                    # CSS/SCSS Files
│   └── public/                        # Static Assets
├── docker-compose.yml                 # Docker Compose Configuration
├── Dockerfile                         # Docker Configuration
└── README.md                          # Project Documentation
```

## 🗄️ Database Schema

### Core Entities
- **Users** - User accounts and profiles
- **Categories** - Livestock categories (Goats, Sheep, Cattle, etc.)
- **Products** - Livestock listings
- **ProductImages** - Product image attachments
- **ProductVideos** - Product video attachments
- **Auctions** - Auction listings
- **Bids** - Auction bids
- **Chats** - Chat messages
- **CommunityPosts** - Forum posts
- **CommunityComments** - Post comments
- **PostVotes** - Post voting system
- **CommentVotes** - Comment voting system
- **SupportTickets** - Support tickets
- **SupportMessages** - Support ticket messages
- **Notifications** - User notifications

## 🔧 Configuration

### Environment Variables
Create a `.env` file in the root directory:
```env
# Database
DATABASE_URL=postgresql://username:password@host:port/database

# JWT Settings
JWT_SECRET=your-secret-key-here
JWT_ISSUER=LivestockMarketplace
JWT_AUDIENCE=LivestockMarketplaceUsers
JWT_EXPIRY_DAYS=7

# Application Settings
ASPNETCORE_ENVIRONMENT=Development
ASPNETCORE_URLS=http://localhost:5064
```

### Default Admin Account
- **Email**: admin@livestockmarketplace.com
- **Username**: admin
- **Password**: (Set during first run)

## 📖 API Documentation

Once the API is running, visit:
- **Swagger UI**: `http://localhost:5064/swagger`
- **API Endpoints**: `http://localhost:5064/api/`

### Key Endpoints
- `POST /api/auth/login` - User authentication
- `POST /api/auth/register` - User registration
- `GET /api/products` - Get all products
- `POST /api/products` - Create new product
- `GET /api/auctions` - Get all auctions
- `POST /api/auctions/{id}/bid` - Place a bid
- `GET /api/chat/conversations` - Get chat conversations
- `POST /api/community/posts` - Create forum post

## 🐳 Docker Deployment

### Using Docker Compose
```bash
# Build and run all services
docker-compose up -d

# Build and run in production mode
docker-compose -f docker-compose.prod.yml up -d
```

### Individual Container
```bash
# Build the API container
docker build -t livestock-api .

# Run the container
docker run -p 5000:8080 livestock-api
```

## 🧪 Testing

Run the unit tests:
```bash
cd LivestockMarketplace.Tests
dotnet test
```

## 📊 Monitoring

The application includes:
- Health checks at `/health`
- Logging with Serilog
- Background service monitoring
- Database connection monitoring

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add some amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🆘 Support

For support and questions:
- Create an issue in the repository
- Contact the development team
- Check the documentation

## 🔮 Roadmap

- [ ] Mobile app development
- [ ] Payment gateway integration
- [ ] Advanced analytics dashboard
- [ ] Machine learning recommendations
- [ ] Multi-language support
- [ ] Advanced security features

## 📈 Performance

The application is optimized for:
- Fast API response times
- Efficient database queries
- Real-time communication
- Scalable architecture
- Cloud deployment ready

---

**Built with ❤️ by the Livestock Marketplace Team**