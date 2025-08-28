import React, { useState } from 'react';
import {
  Box,
  Grid,
  Card,
  CardContent,
  Typography,
  FormControl,
  Select,
  MenuItem,
  InputLabel,
  CircularProgress,
  Alert,
  Paper,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
} from '@mui/material';
import {
  TrendingUp,
  TrendingDown,
  People,
  Inventory,
  Gavel,
  AttachMoney,
} from '@mui/icons-material';
import {
  useGetUserRegistrationStatsQuery,
  useGetProductStatsQuery,
  useGetAuctionStatsQuery,
} from '../../services/adminApi';

const AdminStats: React.FC = () => {
  const [timePeriod, setTimePeriod] = useState(30);

  const {
    data: userStats,
    isLoading: isLoadingUsers,
    error: userError,
  } = useGetUserRegistrationStatsQuery(timePeriod);

  const {
    data: productStats,
    isLoading: isLoadingProducts,
    error: productError,
  } = useGetProductStatsQuery(timePeriod);

  const {
    data: auctionStats,
    isLoading: isLoadingAuctions,
    error: auctionError,
  } = useGetAuctionStatsQuery(timePeriod);

  const handleTimePeriodChange = (event: any) => {
    setTimePeriod(event.target.value);
  };

  const formatDate = (dateString: string) => {
    return new Date(dateString).toLocaleDateString();
  };

  const calculateTrend = (data: Array<{ date: string; [key: string]: any }>, field: string) => {
    if (!data || data.length < 2) return { trend: 0, isPositive: true };
    
    const recent = data.slice(-7); // Last 7 days
    const previous = data.slice(-14, -7); // Previous 7 days
    
    const recentAvg = recent.reduce((sum, item) => sum + (item[field] || 0), 0) / recent.length;
    const previousAvg = previous.reduce((sum, item) => sum + (item[field] || 0), 0) / previous.length;
    
    if (previousAvg === 0) return { trend: 0, isPositive: true };
    
    const percentChange = ((recentAvg - previousAvg) / previousAvg) * 100;
    return { trend: Math.abs(percentChange), isPositive: percentChange >= 0 };
  };

  const StatCard: React.FC<{
    title: string;
    value: number;
    trend: { trend: number; isPositive: boolean };
    icon: React.ReactNode;
    color: string;
  }> = ({ title, value, trend, icon, color }) => (
    <Card>
      <CardContent>
        <Box display="flex" alignItems="center" justifyContent="space-between">
          <Box>
            <Typography color="textSecondary" gutterBottom variant="h6">
              {title}
            </Typography>
            <Typography variant="h4" component="div">
              {value}
            </Typography>
            <Box display="flex" alignItems="center" mt={1}>
              {trend.isPositive ? (
                <TrendingUp color="success" fontSize="small" />
              ) : (
                <TrendingDown color="error" fontSize="small" />
              )}
              <Typography 
                variant="body2" 
                color={trend.isPositive ? "success.main" : "error.main"}
                sx={{ ml: 0.5 }}
              >
                {trend.trend.toFixed(1)}%
              </Typography>
            </Box>
          </Box>
          <Box
            sx={{
              backgroundColor: color,
              borderRadius: '50%',
              width: 60,
              height: 60,
              display: 'flex',
              alignItems: 'center',
              justifyContent: 'center',
              color: 'white',
            }}
          >
            {icon}
          </Box>
        </Box>
      </CardContent>
    </Card>
  );

  if (isLoadingUsers || isLoadingProducts || isLoadingAuctions) {
    return (
      <Box display="flex" justifyContent="center" alignItems="center" minHeight="200px">
        <CircularProgress />
      </Box>
    );
  }

  if (userError || productError || auctionError) {
    return (
      <Alert severity="error">
        Failed to load statistics. Please try again later.
      </Alert>
    );
  }

  const userTrend = calculateTrend(userStats || [], 'registrationCount');
  const productTrend = calculateTrend(productStats || [], 'productsAdded');
  const auctionTrend = calculateTrend(auctionStats || [], 'auctionsCreated');
  const revenueTrend = calculateTrend(auctionStats || [], 'totalBidAmount');

  const totalUsers = userStats?.reduce((sum, stat) => sum + stat.registrationCount, 0) || 0;
  const totalProducts = productStats?.reduce((sum, stat) => sum + stat.productsAdded, 0) || 0;
  const totalAuctions = auctionStats?.reduce((sum, stat) => sum + stat.auctionsCreated, 0) || 0;
  const totalRevenue = auctionStats?.reduce((sum, stat) => sum + stat.totalBidAmount, 0) || 0;

  return (
    <Box>
      <Box display="flex" justifyContent="space-between" alignItems="center" mb={3}>
        <Typography variant="h5" component="h2">
          Statistics & Analytics
        </Typography>
        <FormControl variant="outlined" sx={{ minWidth: 120 }}>
          <InputLabel>Time Period</InputLabel>
          <Select
            value={timePeriod}
            onChange={handleTimePeriodChange}
            label="Time Period"
          >
            <MenuItem value={7}>Last 7 days</MenuItem>
            <MenuItem value={30}>Last 30 days</MenuItem>
            <MenuItem value={90}>Last 90 days</MenuItem>
          </Select>
        </FormControl>
      </Box>

      {/* Trend Cards */}
      <Grid container spacing={3} sx={{ mb: 4 }}>
        <Grid item xs={12} sm={6} md={3}>
          <StatCard
            title="New Users"
            value={totalUsers}
            trend={userTrend}
            icon={<People />}
            color="#1976d2"
          />
        </Grid>
        <Grid item xs={12} sm={6} md={3}>
          <StatCard
            title="New Products"
            value={totalProducts}
            trend={productTrend}
            icon={<Inventory />}
            color="#388e3c"
          />
        </Grid>
        <Grid item xs={12} sm={6} md={3}>
          <StatCard
            title="New Auctions"
            value={totalAuctions}
            trend={auctionTrend}
            icon={<Gavel />}
            color="#f57c00"
          />
        </Grid>
        <Grid item xs={12} sm={6} md={3}>
          <StatCard
            title="Total Bids"
            value={Math.round(totalRevenue)}
            trend={revenueTrend}
            icon={<AttachMoney />}
            color="#7b1fa2"
          />
        </Grid>
      </Grid>

      {/* Detailed Tables */}
      <Grid container spacing={3}>
        <Grid item xs={12} md={4}>
          <Paper sx={{ p: 2 }}>
            <Typography variant="h6" gutterBottom>
              User Registration Trends
            </Typography>
            <TableContainer>
              <Table size="small">
                <TableHead>
                  <TableRow>
                    <TableCell>Date</TableCell>
                    <TableCell>Total</TableCell>
                    <TableCell>Sellers</TableCell>
                    <TableCell>Buyers</TableCell>
                  </TableRow>
                </TableHead>
                <TableBody>
                  {userStats?.slice(-10).map((stat) => (
                    <TableRow key={stat.date}>
                      <TableCell>{formatDate(stat.date)}</TableCell>
                      <TableCell>{stat.registrationCount}</TableCell>
                      <TableCell>{stat.sellerCount}</TableCell>
                      <TableCell>{stat.buyerCount}</TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              </Table>
            </TableContainer>
          </Paper>
        </Grid>

        <Grid item xs={12} md={4}>
          <Paper sx={{ p: 2 }}>
            <Typography variant="h6" gutterBottom>
              Product Activity
            </Typography>
            <TableContainer>
              <Table size="small">
                <TableHead>
                  <TableRow>
                    <TableCell>Date</TableCell>
                    <TableCell>Added</TableCell>
                    <TableCell>Approved</TableCell>
                    <TableCell>Rejected</TableCell>
                  </TableRow>
                </TableHead>
                <TableBody>
                  {productStats?.slice(-10).map((stat) => (
                    <TableRow key={stat.date}>
                      <TableCell>{formatDate(stat.date)}</TableCell>
                      <TableCell>{stat.productsAdded}</TableCell>
                      <TableCell>{stat.productsApproved}</TableCell>
                      <TableCell>{stat.productsRejected}</TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              </Table>
            </TableContainer>
          </Paper>
        </Grid>

        <Grid item xs={12} md={4}>
          <Paper sx={{ p: 2 }}>
            <Typography variant="h6" gutterBottom>
              Auction Activity
            </Typography>
            <TableContainer>
              <Table size="small">
                <TableHead>
                  <TableRow>
                    <TableCell>Date</TableCell>
                    <TableCell>Created</TableCell>
                    <TableCell>Started</TableCell>
                    <TableCell>Completed</TableCell>
                  </TableRow>
                </TableHead>
                <TableBody>
                  {auctionStats?.slice(-10).map((stat) => (
                    <TableRow key={stat.date}>
                      <TableCell>{formatDate(stat.date)}</TableCell>
                      <TableCell>{stat.auctionsCreated}</TableCell>
                      <TableCell>{stat.auctionsStarted}</TableCell>
                      <TableCell>{stat.auctionsCompleted}</TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              </Table>
            </TableContainer>
          </Paper>
        </Grid>
      </Grid>
    </Box>
  );
};

export default AdminStats;