import React, { useState } from 'react';
import {
  Box,
  Container,
  Typography,
  Paper,
  List,
  ListItem,
  ListItemText,
  ListItemIcon,
  ListItemButton,
  Chip,
  Button,
  Checkbox,
  FormControlLabel,
  Switch,
  Grid,
  Card,
  CardContent,
  Tabs,
  Tab,
  TextField,
  MenuItem,
  IconButton,
  Tooltip,
  CircularProgress,
  Alert,
  Pagination,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
} from '@mui/material';
import {
  Check,
  Delete,
  FilterList,
  Settings,
  Refresh,
  DeleteSweep,
  CheckCircle,
  Error,
  Info,
  Warning,
  Gavel,
  Message,
  Community,
  Support,
  Announcement,
} from '@mui/icons-material';
import {
  useGetNotificationsQuery,
  useGetPreferencesQuery,
  useUpdatePreferencesMutation,
  useMarkAsReadMutation,
  useMarkMultipleAsReadMutation,
  useDeleteNotificationMutation,
  useDeleteAllReadMutation,
  useDeleteOldNotificationsMutation,
  Notification,
  NotificationType,
  NotificationPreferences,
} from '../../services/notificationApi';
import { useNavigate } from 'react-router-dom';

const NotificationsPage: React.FC = () => {
  const [activeTab, setActiveTab] = useState(0);
  const [selectedNotifications, setSelectedNotifications] = useState<number[]>([]);
  const [page, setPage] = useState(1);
  const [pageSize] = useState(20);
  const [typeFilter, setTypeFilter] = useState<NotificationType | ''>('');
  const [readFilter, setReadFilter] = useState<boolean | ''>('');
  const [settingsOpen, setSettingsOpen] = useState(false);

  const navigate = useNavigate();

  const {
    data: notificationsData,
    isLoading,
    refetch,
  } = useGetNotificationsQuery({
    page,
    pageSize,
    isRead: readFilter === '' ? undefined : readFilter,
    type: typeFilter === '' ? undefined : typeFilter,
  });

  const { data: preferences } = useGetPreferencesQuery();
  const [updatePreferences] = useUpdatePreferencesMutation();
  const [markAsRead] = useMarkAsReadMutation();
  const [markMultipleAsRead] = useMarkMultipleAsReadMutation();
  const [deleteNotification] = useDeleteNotificationMutation();
  const [deleteAllRead] = useDeleteAllReadMutation();
  const [deleteOldNotifications] = useDeleteOldNotificationsMutation();

  const handleTabChange = (event: React.SyntheticEvent, newValue: number) => {
    setActiveTab(newValue);
    setSelectedNotifications([]);
  };

  const handleNotificationClick = async (notification: Notification) => {
    if (!notification.isRead) {
      await markAsRead(notification.id);
    }

    if (notification.actionUrl) {
      navigate(notification.actionUrl);
    }
  };

  const handleSelectNotification = (notificationId: number) => {
    setSelectedNotifications(prev =>
      prev.includes(notificationId)
        ? prev.filter(id => id !== notificationId)
        : [...prev, notificationId]
    );
  };

  const handleSelectAll = () => {
    if (selectedNotifications.length === (notificationsData?.items.length || 0)) {
      setSelectedNotifications([]);
    } else {
      setSelectedNotifications(notificationsData?.items.map(n => n.id) || []);
    }
  };

  const handleMarkSelectedAsRead = async () => {
    if (selectedNotifications.length > 0) {
      await markMultipleAsRead({ notificationIds: selectedNotifications });
      setSelectedNotifications([]);
    }
  };

  const handleDeleteSelected = async () => {
    for (const id of selectedNotifications) {
      await deleteNotification(id);
    }
    setSelectedNotifications([]);
  };

  const handleDeleteAllRead = async () => {
    await deleteAllRead();
    refetch();
  };

  const handleDeleteOld = async () => {
    await deleteOldNotifications(30);
    refetch();
  };

  const handlePreferenceChange = async (
    key: keyof NotificationPreferences,
    value: boolean
  ) => {
    if (preferences) {
      await updatePreferences({
        ...preferences,
        [key]: value,
      });
    }
  };

  const getNotificationIcon = (type: NotificationType) => {
    switch (type) {
      case NotificationType.ProductApproved:
        return <CheckCircle color="success" />;
      case NotificationType.ProductRejected:
        return <Error color="error" />;
      case NotificationType.AuctionStarted:
      case NotificationType.AuctionEnding:
      case NotificationType.AuctionWon:
      case NotificationType.AuctionLost:
      case NotificationType.BidPlaced:
      case NotificationType.BidOutbid:
        return <Gavel color="primary" />;
      case NotificationType.NewMessage:
        return <Message color="info" />;
      case NotificationType.SupportTicketUpdate:
        return <Support color="secondary" />;
      case NotificationType.CommunityPostReply:
      case NotificationType.CommunityPostVoted:
        return <Community color="primary" />;
      case NotificationType.SystemMaintenance:
        return <Warning color="warning" />;
      case NotificationType.WeeklyAuctionSchedule:
        return <Announcement color="info" />;
      default:
        return <Info color="action" />;
    }
  };

  const formatDate = (dateString: string) => {
    return new Date(dateString).toLocaleString();
  };

  if (isLoading) {
    return (
      <Container maxWidth="lg" sx={{ py: 4 }}>
        <Box display="flex" justifyContent="center">
          <CircularProgress />
        </Box>
      </Container>
    );
  }

  return (
    <Container maxWidth="lg" sx={{ py: 4 }}>
      <Box display="flex" justifyContent="space-between" alignItems="center" mb={3}>
        <Typography variant="h4" component="h1">
          Notifications
        </Typography>
        <Box display="flex" gap={2}>
          <Tooltip title="Refresh">
            <IconButton onClick={() => refetch()}>
              <Refresh />
            </IconButton>
          </Tooltip>
          <Button
            variant="outlined"
            startIcon={<Settings />}
            onClick={() => setSettingsOpen(true)}
          >
            Settings
          </Button>
        </Box>
      </Box>

      <Tabs value={activeTab} onChange={handleTabChange} sx={{ mb: 3 }}>
        <Tab label="All Notifications" />
        <Tab label="Settings" />
      </Tabs>

      {activeTab === 0 && (
        <Box>
          {/* Filters and Actions */}
          <Paper sx={{ p: 2, mb: 3 }}>
            <Grid container spacing={2} alignItems="center">
              <Grid item xs={12} md={3}>
                <TextField
                  fullWidth
                  select
                  label="Type Filter"
                  value={typeFilter}
                  onChange={(e) => setTypeFilter(e.target.value as NotificationType | '')}
                  size="small"
                >
                  <MenuItem value="">All Types</MenuItem>
                  {Object.entries(NotificationType)
                    .filter(([key, value]) => typeof value === 'number')
                    .map(([key, value]) => (
                      <MenuItem key={key} value={value}>
                        {key.replace(/([A-Z])/g, ' $1').trim()}
                      </MenuItem>
                    ))}
                </TextField>
              </Grid>
              <Grid item xs={12} md={3}>
                <TextField
                  fullWidth
                  select
                  label="Read Status"
                  value={readFilter}
                  onChange={(e) => setReadFilter(e.target.value as boolean | '')}
                  size="small"
                >
                  <MenuItem value="">All</MenuItem>
                  <MenuItem value={false}>Unread</MenuItem>
                  <MenuItem value={true}>Read</MenuItem>
                </TextField>
              </Grid>
              <Grid item xs={12} md={6}>
                <Box display="flex" gap={1} justifyContent="flex-end" flexWrap="wrap">
                  <Button
                    size="small"
                    onClick={handleSelectAll}
                    disabled={!notificationsData?.items.length}
                  >
                    {selectedNotifications.length === notificationsData?.items.length ? 'Deselect All' : 'Select All'}
                  </Button>
                  <Button
                    size="small"
                    startIcon={<Check />}
                    onClick={handleMarkSelectedAsRead}
                    disabled={selectedNotifications.length === 0}
                  >
                    Mark Read
                  </Button>
                  <Button
                    size="small"
                    startIcon={<Delete />}
                    onClick={handleDeleteSelected}
                    disabled={selectedNotifications.length === 0}
                    color="error"
                  >
                    Delete
                  </Button>
                  <Button
                    size="small"
                    startIcon={<DeleteSweep />}
                    onClick={handleDeleteAllRead}
                    color="warning"
                  >
                    Delete Read
                  </Button>
                </Box>
              </Grid>
            </Grid>
          </Paper>

          {/* Notifications List */}
          <Paper>
            {notificationsData?.items.length === 0 ? (
              <Box p={4} textAlign="center">
                <Typography variant="h6" color="textSecondary">
                  No notifications found
                </Typography>
                <Typography variant="body2" color="textSecondary">
                  Try adjusting your filters or check back later
                </Typography>
              </Box>
            ) : (
              <List>
                {notificationsData?.items.map((notification, index) => (
                  <React.Fragment key={notification.id}>
                    <ListItem
                      sx={{
                        bgcolor: notification.isRead ? 'transparent' : 'action.hover',
                      }}
                    >
                      <Checkbox
                        checked={selectedNotifications.includes(notification.id)}
                        onChange={() => handleSelectNotification(notification.id)}
                      />
                      <ListItemButton
                        onClick={() => handleNotificationClick(notification)}
                        sx={{ flex: 1 }}
                      >
                        <ListItemIcon>
                          {getNotificationIcon(notification.type)}
                        </ListItemIcon>
                        <ListItemText
                          primary={
                            <Box display="flex" alignItems="center" gap={1}>
                              <Typography
                                variant="subtitle1"
                                sx={{
                                  fontWeight: notification.isRead ? 'normal' : 'bold',
                                  flex: 1,
                                }}
                              >
                                {notification.title}
                              </Typography>
                              <Chip
                                label={notification.type.toString().replace(/([A-Z])/g, ' $1').trim()}
                                size="small"
                                variant="outlined"
                              />
                            </Box>
                          }
                          secondary={
                            <Box>
                              <Typography variant="body2" sx={{ mb: 1 }}>
                                {notification.message}
                              </Typography>
                              <Typography variant="caption" color="textSecondary">
                                {formatDate(notification.createdAt)}
                              </Typography>
                            </Box>
                          }
                        />
                      </ListItemButton>
                      <Box display="flex" gap={1}>
                        {!notification.isRead && (
                          <Tooltip title="Mark as read">
                            <IconButton
                              onClick={() => markAsRead(notification.id)}
                              size="small"
                            >
                              <Check />
                            </IconButton>
                          </Tooltip>
                        )}
                        <Tooltip title="Delete">
                          <IconButton
                            onClick={() => deleteNotification(notification.id)}
                            size="small"
                            color="error"
                          >
                            <Delete />
                          </IconButton>
                        </Tooltip>
                      </Box>
                    </ListItem>
                    {index < (notificationsData?.items.length || 0) - 1 && (
                      <Box sx={{ borderBottom: 1, borderColor: 'divider' }} />
                    )}
                  </React.Fragment>
                ))}
              </List>
            )}

            {/* Pagination */}
            {notificationsData && notificationsData.totalCount > pageSize && (
              <Box display="flex" justifyContent="center" p={2}>
                <Pagination
                  count={Math.ceil(notificationsData.totalCount / pageSize)}
                  page={page}
                  onChange={(e, value) => setPage(value)}
                  color="primary"
                />
              </Box>
            )}
          </Paper>
        </Box>
      )}

      {activeTab === 1 && preferences && (
        <Paper sx={{ p: 3 }}>
          <Typography variant="h6" gutterBottom>
            Notification Preferences
          </Typography>
          <Typography variant="body2" color="textSecondary" sx={{ mb: 3 }}>
            Choose which types of notifications you'd like to receive
          </Typography>

          <Grid container spacing={3}>
            <Grid item xs={12} md={6}>
              <Card>
                <CardContent>
                  <Typography variant="h6" gutterBottom>
                    General Settings
                  </Typography>
                  <Box display="flex" flexDirection="column" gap={2}>
                    <FormControlLabel
                      control={
                        <Switch
                          checked={preferences.emailNotifications}
                          onChange={(e) => handlePreferenceChange('emailNotifications', e.target.checked)}
                        />
                      }
                      label="Email Notifications"
                    />
                    <FormControlLabel
                      control={
                        <Switch
                          checked={preferences.pushNotifications}
                          onChange={(e) => handlePreferenceChange('pushNotifications', e.target.checked)}
                        />
                      }
                      label="Push Notifications"
                    />
                  </Box>
                </CardContent>
              </Card>
            </Grid>

            <Grid item xs={12} md={6}>
              <Card>
                <CardContent>
                  <Typography variant="h6" gutterBottom>
                    Notification Types
                  </Typography>
                  <Box display="flex" flexDirection="column" gap={2}>
                    <FormControlLabel
                      control={
                        <Switch
                          checked={preferences.auctionNotifications}
                          onChange={(e) => handlePreferenceChange('auctionNotifications', e.target.checked)}
                        />
                      }
                      label="Auction Notifications"
                    />
                    <FormControlLabel
                      control={
                        <Switch
                          checked={preferences.messageNotifications}
                          onChange={(e) => handlePreferenceChange('messageNotifications', e.target.checked)}
                        />
                      }
                      label="Message Notifications"
                    />
                    <FormControlLabel
                      control={
                        <Switch
                          checked={preferences.productNotifications}
                          onChange={(e) => handlePreferenceChange('productNotifications', e.target.checked)}
                        />
                      }
                      label="Product Notifications"
                    />
                    <FormControlLabel
                      control={
                        <Switch
                          checked={preferences.communityNotifications}
                          onChange={(e) => handlePreferenceChange('communityNotifications', e.target.checked)}
                        />
                      }
                      label="Community Notifications"
                    />
                    <FormControlLabel
                      control={
                        <Switch
                          checked={preferences.systemNotifications}
                          onChange={(e) => handlePreferenceChange('systemNotifications', e.target.checked)}
                        />
                      }
                      label="System Notifications"
                    />
                  </Box>
                </CardContent>
              </Card>
            </Grid>
          </Grid>

          <Box mt={3}>
            <Alert severity="info">
              <Typography variant="body2">
                Changes to notification preferences are saved automatically. You can adjust these settings at any time.
              </Typography>
            </Alert>
          </Box>
        </Paper>
      )}

      {/* Settings Dialog */}
      <Dialog open={settingsOpen} onClose={() => setSettingsOpen(false)} maxWidth="sm" fullWidth>
        <DialogTitle>Notification Management</DialogTitle>
        <DialogContent>
          <Box display="flex" flexDirection="column" gap={2} pt={1}>
            <Button
              startIcon={<DeleteSweep />}
              onClick={handleDeleteAllRead}
              color="warning"
            >
              Delete All Read Notifications
            </Button>
            <Button
              startIcon={<Delete />}
              onClick={handleDeleteOld}
              color="error"
            >
              Delete Notifications Older Than 30 Days
            </Button>
          </Box>
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setSettingsOpen(false)}>Close</Button>
        </DialogActions>
      </Dialog>
    </Container>
  );
};

export default NotificationsPage;