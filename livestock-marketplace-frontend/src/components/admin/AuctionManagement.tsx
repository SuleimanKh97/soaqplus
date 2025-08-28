import React, { useState } from 'react';
import {
  Box,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  Paper,
  TablePagination,
  Button,
  Chip,
  IconButton,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  CircularProgress,
  Alert,
  Typography,
  TextField,
  Grid,
  Card,
  CardContent,
  FormControlLabel,
  RadioGroup,
  Radio,
  FormControl,
  FormLabel,
  Tabs,
  Tab,
} from '@mui/material';
import {
  Visibility,
  CheckCircle,
  Cancel,
  Gavel,
} from '@mui/icons-material';
import {
  useGetPendingAuctionsQuery,
  useGetAllAuctionsQuery,
  useGetAuctionByIdQuery,
  useApproveAuctionMutation,
  Auction,
} from '../../services/adminApi';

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
      id={`auction-tabpanel-${index}`}
      aria-labelledby={`auction-tab-${index}`}
      {...other}
    >
      {value === index && <Box>{children}</Box>}
    </div>
  );
}

const AuctionManagement: React.FC = () => {
  const [tabValue, setTabValue] = useState(0);
  const [page, setPage] = useState(0);
  const [rowsPerPage, setRowsPerPage] = useState(10);
  const [selectedAuctionId, setSelectedAuctionId] = useState<number | null>(null);
  const [viewDialogOpen, setViewDialogOpen] = useState(false);
  const [approveDialogOpen, setApproveDialogOpen] = useState(false);
  const [approvalDecision, setApprovalDecision] = useState<'approve' | 'reject'>('approve');
  const [adminNotes, setAdminNotes] = useState('');

  const {
    data: pendingAuctionsData,
    isLoading: isLoadingPending,
    error: pendingError,
    refetch: refetchPending,
  } = useGetPendingAuctionsQuery({
    page: page + 1,
    pageSize: rowsPerPage,
  });

  const {
    data: allAuctionsData,
    isLoading: isLoadingAll,
    error: allError,
    refetch: refetchAll,
  } = useGetAllAuctionsQuery({
    page: page + 1,
    pageSize: rowsPerPage,
  });

  const {
    data: selectedAuction,
    isLoading: isLoadingAuction,
  } = useGetAuctionByIdQuery(selectedAuctionId!, {
    skip: !selectedAuctionId,
  });

  const [approveAuction] = useApproveAuctionMutation();

  const handleTabChange = (event: React.SyntheticEvent, newValue: number) => {
    setTabValue(newValue);
    setPage(0);
  };

  const handleChangePage = (event: unknown, newPage: number) => {
    setPage(newPage);
  };

  const handleChangeRowsPerPage = (event: React.ChangeEvent<HTMLInputElement>) => {
    setRowsPerPage(parseInt(event.target.value, 10));
    setPage(0);
  };

  const handleViewAuction = (auctionId: number) => {
    setSelectedAuctionId(auctionId);
    setViewDialogOpen(true);
  };

  const handleApproveAuction = (auctionId: number) => {
    setSelectedAuctionId(auctionId);
    setApproveDialogOpen(true);
    setAdminNotes('');
    setApprovalDecision('approve');
  };

  const handleConfirmApproval = async () => {
    if (!selectedAuctionId) return;

    try {
      await approveAuction({
        auctionId: selectedAuctionId,
        approval: {
          isApproved: approvalDecision === 'approve',
          adminNotes: adminNotes,
        },
      }).unwrap();
      setApproveDialogOpen(false);
      refetchPending();
      refetchAll();
    } catch (error) {
      console.error('Error approving auction:', error);
    }
  };

  const getStatusColor = (status: string) => {
    switch (status.toLowerCase()) {
      case 'active':
        return 'success';
      case 'pending':
        return 'warning';
      case 'completed':
        return 'primary';
      case 'cancelled':
        return 'error';
      default:
        return 'default';
    }
  };

  const formatDateTime = (dateString: string) => {
    return new Date(dateString).toLocaleString();
  };

  const renderAuctionTable = (auctions: Auction[], isLoading: boolean, error: any) => {
    if (isLoading) {
      return (
        <Box display="flex" justifyContent="center" alignItems="center" minHeight="200px">
          <CircularProgress />
        </Box>
      );
    }

    if (error) {
      return (
        <Alert severity="error">
          Failed to load auctions. Please try again later.
        </Alert>
      );
    }

    return (
      <TableContainer component={Paper}>
        <Table>
          <TableHead>
            <TableRow>
              <TableCell>ID</TableCell>
              <TableCell>Title</TableCell>
              <TableCell>Seller</TableCell>
              <TableCell>Starting Price</TableCell>
              <TableCell>Current Bid</TableCell>
              <TableCell>Status</TableCell>
              <TableCell>Start Time</TableCell>
              <TableCell>End Time</TableCell>
              <TableCell>Actions</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {auctions.map((auction) => (
              <TableRow key={auction.id}>
                <TableCell>{auction.id}</TableCell>
                <TableCell>{auction.title}</TableCell>
                <TableCell>{auction.seller.username}</TableCell>
                <TableCell>${auction.startingPrice.toLocaleString()}</TableCell>
                <TableCell>
                  {auction.currentHighestBid 
                    ? `$${auction.currentHighestBid.toLocaleString()}`
                    : 'No bids'
                  }
                </TableCell>
                <TableCell>
                  <Chip
                    label={auction.status}
                    color={getStatusColor(auction.status)}
                    size="small"
                  />
                </TableCell>
                <TableCell>{formatDateTime(auction.startTime)}</TableCell>
                <TableCell>{formatDateTime(auction.endTime)}</TableCell>
                <TableCell>
                  <IconButton
                    onClick={() => handleViewAuction(auction.id)}
                    color="primary"
                    size="small"
                  >
                    <Visibility />
                  </IconButton>
                  {!auction.isApproved && auction.status === 'Pending' && (
                    <IconButton
                      onClick={() => handleApproveAuction(auction.id)}
                      color="success"
                      size="small"
                    >
                      <CheckCircle />
                    </IconButton>
                  )}
                </TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
      </TableContainer>
    );
  };

  return (
    <Box>
      <Typography variant="h5" component="h2" gutterBottom>
        Auction Management
      </Typography>

      <Box sx={{ borderBottom: 1, borderColor: 'divider', mb: 2 }}>
        <Tabs value={tabValue} onChange={handleTabChange}>
          <Tab label="Pending Approval" />
          <Tab label="All Auctions" />
        </Tabs>
      </Box>

      <TabPanel value={tabValue} index={0}>
        {renderAuctionTable(
          pendingAuctionsData?.items || [],
          isLoadingPending,
          pendingError
        )}
        {pendingAuctionsData && (
          <TablePagination
            rowsPerPageOptions={[5, 10, 25]}
            component="div"
            count={pendingAuctionsData.totalCount}
            rowsPerPage={rowsPerPage}
            page={page}
            onPageChange={handleChangePage}
            onRowsPerPageChange={handleChangeRowsPerPage}
          />
        )}
      </TabPanel>

      <TabPanel value={tabValue} index={1}>
        {renderAuctionTable(
          allAuctionsData?.items || [],
          isLoadingAll,
          allError
        )}
        {allAuctionsData && (
          <TablePagination
            rowsPerPageOptions={[5, 10, 25]}
            component="div"
            count={allAuctionsData.totalCount}
            rowsPerPage={rowsPerPage}
            page={page}
            onPageChange={handleChangePage}
            onRowsPerPageChange={handleChangeRowsPerPage}
          />
        )}
      </TabPanel>

      {/* View Auction Dialog */}
      <Dialog open={viewDialogOpen} onClose={() => setViewDialogOpen(false)} maxWidth="md" fullWidth>
        <DialogTitle>Auction Details</DialogTitle>
        <DialogContent>
          {isLoadingAuction ? (
            <Box display="flex" justifyContent="center" p={3}>
              <CircularProgress />
            </Box>
          ) : selectedAuction ? (
            <Box sx={{ pt: 2 }}>
              <Grid container spacing={2}>
                <Grid item xs={12} md={6}>
                  <Typography variant="h6" gutterBottom>
                    {selectedAuction.title}
                  </Typography>
                  <Typography variant="body2" color="textSecondary" gutterBottom>
                    Seller: {selectedAuction.seller.username}
                  </Typography>
                  <Typography variant="body2" color="textSecondary" gutterBottom>
                    Product: {selectedAuction.product.title}
                  </Typography>
                  <Typography variant="h6" color="primary" gutterBottom>
                    Starting Price: ${selectedAuction.startingPrice.toLocaleString()}
                  </Typography>
                  {selectedAuction.reservePrice && (
                    <Typography variant="body2" gutterBottom>
                      Reserve Price: ${selectedAuction.reservePrice.toLocaleString()}
                    </Typography>
                  )}
                  {selectedAuction.currentHighestBid && (
                    <Typography variant="h6" color="success.main" gutterBottom>
                      Current Highest Bid: ${selectedAuction.currentHighestBid.toLocaleString()}
                    </Typography>
                  )}
                </Grid>
                <Grid item xs={12} md={6}>
                  <Card>
                    <CardContent>
                      <Typography variant="h6" gutterBottom>
                        Auction Information
                      </Typography>
                      <Typography variant="body2" gutterBottom>
                        Status: <Chip label={selectedAuction.status} color={getStatusColor(selectedAuction.status)} size="small" />
                      </Typography>
                      <Typography variant="body2" gutterBottom>
                        Approved: <Chip label={selectedAuction.isApproved ? 'Yes' : 'No'} color={selectedAuction.isApproved ? 'success' : 'warning'} size="small" />
                      </Typography>
                      <Typography variant="body2" gutterBottom>
                        Total Bids: {selectedAuction.bidCount}
                      </Typography>
                      <Typography variant="body2" gutterBottom>
                        Start Time: {formatDateTime(selectedAuction.startTime)}
                      </Typography>
                      <Typography variant="body2" gutterBottom>
                        End Time: {formatDateTime(selectedAuction.endTime)}
                      </Typography>
                      <Typography variant="body2" gutterBottom>
                        Created: {formatDateTime(selectedAuction.createdAt)}
                      </Typography>
                    </CardContent>
                  </Card>
                </Grid>
                {selectedAuction.description && (
                  <Grid item xs={12}>
                    <Typography variant="h6" gutterBottom>
                      Description
                    </Typography>
                    <Typography variant="body1">
                      {selectedAuction.description}
                    </Typography>
                  </Grid>
                )}
                {selectedAuction.adminNotes && (
                  <Grid item xs={12}>
                    <Typography variant="h6" gutterBottom>
                      Admin Notes
                    </Typography>
                    <Typography variant="body1">
                      {selectedAuction.adminNotes}
                    </Typography>
                  </Grid>
                )}
              </Grid>
            </Box>
          ) : null}
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setViewDialogOpen(false)}>Close</Button>
        </DialogActions>
      </Dialog>

      {/* Approve Auction Dialog */}
      <Dialog open={approveDialogOpen} onClose={() => setApproveDialogOpen(false)} maxWidth="sm" fullWidth>
        <DialogTitle>Approve Auction</DialogTitle>
        <DialogContent>
          <Box sx={{ pt: 2 }}>
            <FormControl component="fieldset">
              <FormLabel component="legend">Decision</FormLabel>
              <RadioGroup
                value={approvalDecision}
                onChange={(e) => setApprovalDecision(e.target.value as 'approve' | 'reject')}
              >
                <FormControlLabel value="approve" control={<Radio />} label="Approve Auction" />
                <FormControlLabel value="reject" control={<Radio />} label="Reject Auction" />
              </RadioGroup>
            </FormControl>
            <TextField
              fullWidth
              multiline
              rows={4}
              label="Admin Notes"
              value={adminNotes}
              onChange={(e) => setAdminNotes(e.target.value)}
              margin="normal"
              helperText={approvalDecision === 'reject' ? 'Please provide a reason for rejection' : 'Optional notes for the seller'}
            />
          </Box>
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setApproveDialogOpen(false)}>Cancel</Button>
          <Button 
            onClick={handleConfirmApproval} 
            variant="contained"
            color={approvalDecision === 'approve' ? 'success' : 'error'}
          >
            {approvalDecision === 'approve' ? 'Approve' : 'Reject'}
          </Button>
        </DialogActions>
      </Dialog>
    </Box>
  );
};

export default AuctionManagement;