import React from 'react';
import {
  Box,
  Card,
  CardContent,
  Typography,
  Paper,
  Tabs,
  Tab,
  Container,
  CircularProgress,
  Alert,
} from '@mui/material';
import {
  People,
  Inventory,
  Gavel,
  Support,
  Forum,
  TrendingUp,
  AttachMoney,
} from '@mui/icons-material';
import { useGetDashboardStatsQuery } from '../../services/adminApi';
import UserManagement from './UserManagement';
import ProductManagement from './ProductManagement';
import AuctionManagement from './AuctionManagement';
import SupportManagement from './SupportManagement';
import CommunityManagement from './CommunityManagement';
import AdminStats from './AdminStats';

interface TabPanelProps {
  children?: React.ReactNode;
  index: number;
  value: number;
}

function TabPanel(props: TabPanelProps) {
  const { children, value, index, ...other } = props;

  return (
    <div
      role="tabpanel"
      hidden={value !== index}
      id={`admin-tabpanel-${index}`}
      aria-labelledby={`admin-tab-${index}`}
      {...other}
    >
      {value === index && <Box sx={{ p: 3 }}>{children}</Box>}
    </div>
  );
}

function a11yProps(index: number) {
  return {
    id: `admin-tab-${index}`,
    'aria-controls': `admin-tabpanel-${index}`,
  };
}

const StatCard: React.FC<{
  title: string;
  value: number | string;
  icon: React.ReactNode;
  color: string;
}> = ({ title, value, icon, color }) => (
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

const AdminDashboard: React.FC = () => {
  const [tabValue, setTabValue] = React.useState(0);
  const { data: stats, isLoading, error } = useGetDashboardStatsQuery();

  const handleTabChange = (event: React.SyntheticEvent, newValue: number) => {
    setTabValue(newValue);
  };

  if (isLoading) {
    return (
      <Box display="flex" justifyContent="center" alignItems="center" minHeight="200px">
        <CircularProgress />
      </Box>
    );
  }

  if (error) {
    return (
      <Container maxWidth="lg">
        <Alert severity="error">
          Failed to load admin dashboard. Please try again later.
        </Alert>
      </Container>
    );
  }

  return (
    <Container maxWidth="lg">
      <Box sx={{ flexGrow: 1, py: 3 }}>
        <Typography variant="h4" component="h1" gutterBottom>
          Admin Dashboard
        </Typography>

        {/* Statistics Cards */}
        {stats && (
          <Box
            sx={{
              display: 'grid',
              gridTemplateColumns: {
                xs: '1fr',
                sm: 'repeat(2, 1fr)',
                md: 'repeat(4, 1fr)',
              },
              gap: 3,
              mb: 4,
            }}
          >
            <StatCard
              title="Total Users"
              value={stats.totalUsers}
              icon={<People />}
              color="#1976d2"
            />
            <StatCard
              title="Active Products"
              value={stats.approvedProducts}
              icon={<Inventory />}
              color="#388e3c"
            />
            <StatCard
              title="Active Auctions"
              value={stats.activeAuctions}
              icon={<Gavel />}
              color="#f57c00"
            />
            <StatCard
              title="Monthly Revenue"
              value={`$${stats.monthlyRevenue.toLocaleString()}`}
              icon={<AttachMoney />}
              color="#7b1fa2"
            />
            <StatCard
              title="Pending Products"
              value={stats.pendingProducts}
              icon={<TrendingUp />}
              color="#d32f2f"
            />
            <StatCard
              title="Open Tickets"
              value={stats.openSupportTickets}
              icon={<Support />}
              color="#1976d2"
            />
            <StatCard
              title="Reported Posts"
              value={stats.reportedPosts}
              icon={<Forum />}
              color="#d32f2f"
            />
            <StatCard
              title="Total Revenue"
              value={`$${stats.totalRevenue.toLocaleString()}`}
              icon={<AttachMoney />}
              color="#388e3c"
            />
          </Box>
        )}

        {/* Management Tabs */}
        <Paper sx={{ width: '100%' }}>
          <Box sx={{ borderBottom: 1, borderColor: 'divider' }}>
            <Tabs
              value={tabValue}
              onChange={handleTabChange}
              aria-label="admin management tabs"
              variant="scrollable"
              scrollButtons="auto"
            >
              <Tab label="Statistics" {...a11yProps(0)} />
              <Tab label="User Management" {...a11yProps(1)} />
              <Tab label="Product Management" {...a11yProps(2)} />
              <Tab label="Auction Management" {...a11yProps(3)} />
              <Tab label="Support Management" {...a11yProps(4)} />
              <Tab label="Community Management" {...a11yProps(5)} />
            </Tabs>
          </Box>
          
          <TabPanel value={tabValue} index={0}>
            <AdminStats />
          </TabPanel>
          <TabPanel value={tabValue} index={1}>
            <UserManagement />
          </TabPanel>
          <TabPanel value={tabValue} index={2}>
            <ProductManagement />
          </TabPanel>
          <TabPanel value={tabValue} index={3}>
            <AuctionManagement />
          </TabPanel>
          <TabPanel value={tabValue} index={4}>
            <SupportManagement />
          </TabPanel>
          <TabPanel value={tabValue} index={5}>
            <CommunityManagement />
          </TabPanel>
        </Paper>
      </Box>
    </Container>
  );
};

export default AdminDashboard;