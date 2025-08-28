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
  Select,
  MenuItem,
  FormControl,
  InputLabel,
  Grid,
  Card,
  CardContent,
} from '@mui/material';
import {
  Visibility,
  Assignment,
  Update,
} from '@mui/icons-material';
import {
  useGetAllSupportTicketsQuery,
  useGetSupportTicketByIdQuery,
  useAssignSupportTicketMutation,
  useUpdateSupportTicketStatusMutation,
  SupportTicket,
} from '../../services/adminApi';

const SupportManagement: React.FC = () => {
  const [page, setPage] = useState(0);
  const [rowsPerPage, setRowsPerPage] = useState(10);
  const [statusFilter, setStatusFilter] = useState('');
  const [priorityFilter, setPriorityFilter] = useState('');
  const [selectedTicketId, setSelectedTicketId] = useState<number | null>(null);
  const [viewDialogOpen, setViewDialogOpen] = useState(false);
  const [assignDialogOpen, setAssignDialogOpen] = useState(false);
  const [statusDialogOpen, setStatusDialogOpen] = useState(false);
  const [newAssigneeId, setNewAssigneeId] = useState<number>(1); // Default to current admin
  const [newStatus, setNewStatus] = useState('');

  const {
    data: ticketsData,
    isLoading,
    error,
    refetch,
  } = useGetAllSupportTicketsQuery({
    page: page + 1,
    pageSize: rowsPerPage,
    status: statusFilter || undefined,
    priority: priorityFilter || undefined,
  });

  const {
    data: selectedTicket,
    isLoading: isLoadingTicket,
  } = useGetSupportTicketByIdQuery(selectedTicketId!, {
    skip: !selectedTicketId,
  });

  const [assignSupportTicket] = useAssignSupportTicketMutation();
  const [updateSupportTicketStatus] = useUpdateSupportTicketStatusMutation();

  const handleChangePage = (event: unknown, newPage: number) => {
    setPage(newPage);
  };

  const handleChangeRowsPerPage = (event: React.ChangeEvent<HTMLInputElement>) => {
    setRowsPerPage(parseInt(event.target.value, 10));
    setPage(0);
  };

  const handleStatusFilter = (event: any) => {
    setStatusFilter(event.target.value);
    setPage(0);
  };

  const handlePriorityFilter = (event: any) => {
    setPriorityFilter(event.target.value);
    setPage(0);
  };

  const handleViewTicket = (ticketId: number) => {
    setSelectedTicketId(ticketId);
    setViewDialogOpen(true);
  };

  const handleAssignTicket = (ticketId: number) => {
    setSelectedTicketId(ticketId);
    setAssignDialogOpen(true);
  };

  const handleUpdateStatus = (ticketId: number) => {
    setSelectedTicketId(ticketId);
    setStatusDialogOpen(true);
  };

  const handleConfirmAssignment = async () => {
    if (!selectedTicketId) return;

    try {
      await assignSupportTicket({
        ticketId: selectedTicketId,
        adminId: newAssigneeId,
      }).unwrap();
      setAssignDialogOpen(false);
      refetch();
    } catch (error) {
      console.error('Error assigning ticket:', error);
    }
  };

  const handleConfirmStatusUpdate = async () => {
    if (!selectedTicketId || !newStatus) return;

    try {
      await updateSupportTicketStatus({
        ticketId: selectedTicketId,
        status: newStatus,
      }).unwrap();
      setStatusDialogOpen(false);
      refetch();
    } catch (error) {
      console.error('Error updating ticket status:', error);
    }
  };

  const getStatusColor = (status: string) => {
    switch (status.toLowerCase()) {
      case 'open':
        return 'error';
      case 'inprogress':
        return 'warning';
      case 'resolved':
        return 'success';
      case 'closed':
        return 'default';
      default:
        return 'default';
    }
  };

  const getPriorityColor = (priority: string) => {
    switch (priority.toLowerCase()) {
      case 'high':
        return 'error';
      case 'medium':
        return 'warning';
      case 'low':
        return 'success';
      default:
        return 'default';
    }
  };

  const formatDateTime = (dateString: string) => {
    return new Date(dateString).toLocaleString();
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
      <Alert severity="error">
        Failed to load support tickets. Please try again later.
      </Alert>
    );
  }

  return (
    <Box>
      <Typography variant="h5" component="h2" gutterBottom>
        Support Ticket Management
      </Typography>

      {/* Filters */}
      <Box display="flex" gap={2} mb={3} flexWrap="wrap">
        <FormControl variant="outlined" sx={{ minWidth: 120 }}>
          <InputLabel>Status</InputLabel>
          <Select
            value={statusFilter}
            onChange={handleStatusFilter}
            label="Status"
          >
            <MenuItem value="">All</MenuItem>
            <MenuItem value="Open">Open</MenuItem>
            <MenuItem value="InProgress">In Progress</MenuItem>
            <MenuItem value="Resolved">Resolved</MenuItem>
            <MenuItem value="Closed">Closed</MenuItem>
          </Select>
        </FormControl>
        <FormControl variant="outlined" sx={{ minWidth: 120 }}>
          <InputLabel>Priority</InputLabel>
          <Select
            value={priorityFilter}
            onChange={handlePriorityFilter}
            label="Priority"
          >
            <MenuItem value="">All</MenuItem>
            <MenuItem value="High">High</MenuItem>
            <MenuItem value="Medium">Medium</MenuItem>
            <MenuItem value="Low">Low</MenuItem>
          </Select>
        </FormControl>
      </Box>

      {/* Support Tickets Table */}
      <TableContainer component={Paper}>
        <Table>
          <TableHead>
            <TableRow>
              <TableCell>ID</TableCell>
              <TableCell>Title</TableCell>
              <TableCell>User</TableCell>
              <TableCell>Status</TableCell>
              <TableCell>Priority</TableCell>
              <TableCell>Assigned To</TableCell>
              <TableCell>Created</TableCell>
              <TableCell>Actions</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {ticketsData?.items.map((ticket) => (
              <TableRow key={ticket.id}>
                <TableCell>{ticket.id}</TableCell>
                <TableCell>{ticket.title}</TableCell>
                <TableCell>{ticket.user.username}</TableCell>
                <TableCell>
                  <Chip
                    label={ticket.status}
                    color={getStatusColor(ticket.status)}
                    size="small"
                  />
                </TableCell>
                <TableCell>
                  <Chip
                    label={ticket.priority}
                    color={getPriorityColor(ticket.priority)}
                    size="small"
                  />
                </TableCell>
                <TableCell>
                  {ticket.assignedAdmin ? ticket.assignedAdmin.username : 'Unassigned'}
                </TableCell>
                <TableCell>
                  {formatDateTime(ticket.createdAt)}
                </TableCell>
                <TableCell>
                  <IconButton
                    onClick={() => handleViewTicket(ticket.id)}
                    color="primary"
                    size="small"
                  >
                    <Visibility />
                  </IconButton>
                  <IconButton
                    onClick={() => handleAssignTicket(ticket.id)}
                    color="secondary"
                    size="small"
                  >
                    <Assignment />
                  </IconButton>
                  <IconButton
                    onClick={() => handleUpdateStatus(ticket.id)}
                    color="success"
                    size="small"
                  >
                    <Update />
                  </IconButton>
                </TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
      </TableContainer>

      {/* Pagination */}
      {ticketsData && (
        <TablePagination
          rowsPerPageOptions={[5, 10, 25]}
          component="div"
          count={ticketsData.totalCount}
          rowsPerPage={rowsPerPage}
          page={page}
          onPageChange={handleChangePage}
          onRowsPerPageChange={handleChangeRowsPerPage}
        />
      )}

      {/* View Ticket Dialog */}
      <Dialog open={viewDialogOpen} onClose={() => setViewDialogOpen(false)} maxWidth="md" fullWidth>
        <DialogTitle>Support Ticket Details</DialogTitle>
        <DialogContent>
          {isLoadingTicket ? (
            <Box display="flex" justifyContent="center" p={3}>
              <CircularProgress />
            </Box>
          ) : selectedTicket ? (
            <Box sx={{ pt: 2 }}>
              <Grid container spacing={2}>
                <Grid item xs={12} md={6}>
                  <Card>
                    <CardContent>
                      <Typography variant="h6" gutterBottom>
                        {selectedTicket.title}
                      </Typography>
                      <Typography variant="body2" color="textSecondary" gutterBottom>
                        User: {selectedTicket.user.username} ({selectedTicket.user.email})
                      </Typography>
                      <Typography variant="body2" gutterBottom>
                        Status: <Chip label={selectedTicket.status} color={getStatusColor(selectedTicket.status)} size="small" />
                      </Typography>
                      <Typography variant="body2" gutterBottom>
                        Priority: <Chip label={selectedTicket.priority} color={getPriorityColor(selectedTicket.priority)} size="small" />
                      </Typography>
                      <Typography variant="body2" gutterBottom>
                        Assigned To: {selectedTicket.assignedAdmin ? selectedTicket.assignedAdmin.username : 'Unassigned'}
                      </Typography>
                      <Typography variant="body2" gutterBottom>
                        Created: {formatDateTime(selectedTicket.createdAt)}
                      </Typography>
                      {selectedTicket.updatedAt && (
                        <Typography variant="body2" gutterBottom>
                          Updated: {formatDateTime(selectedTicket.updatedAt)}
                        </Typography>
                      )}
                      {selectedTicket.resolvedAt && (
                        <Typography variant="body2" gutterBottom>
                          Resolved: {formatDateTime(selectedTicket.resolvedAt)}
                        </Typography>
                      )}
                    </CardContent>
                  </Card>
                </Grid>
                <Grid item xs={12} md={6}>
                  <Typography variant="h6" gutterBottom>
                    Description
                  </Typography>
                  <Typography variant="body1">
                    {selectedTicket.description}
                  </Typography>
                </Grid>
              </Grid>
            </Box>
          ) : null}
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setViewDialogOpen(false)}>Close</Button>
        </DialogActions>
      </Dialog>

      {/* Assign Ticket Dialog */}
      <Dialog open={assignDialogOpen} onClose={() => setAssignDialogOpen(false)} maxWidth="sm" fullWidth>
        <DialogTitle>Assign Support Ticket</DialogTitle>
        <DialogContent>
          <Box sx={{ pt: 2 }}>
            <FormControl fullWidth>
              <InputLabel>Assign To Admin</InputLabel>
              <Select
                value={newAssigneeId}
                onChange={(e) => setNewAssigneeId(Number(e.target.value))}
                label="Assign To Admin"
              >
                <MenuItem value={1}>Current Admin (You)</MenuItem>
                {/* In a real implementation, you'd fetch available admins */}
              </Select>
            </FormControl>
          </Box>
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setAssignDialogOpen(false)}>Cancel</Button>
          <Button onClick={handleConfirmAssignment} variant="contained">
            Assign
          </Button>
        </DialogActions>
      </Dialog>

      {/* Update Status Dialog */}
      <Dialog open={statusDialogOpen} onClose={() => setStatusDialogOpen(false)} maxWidth="sm" fullWidth>
        <DialogTitle>Update Ticket Status</DialogTitle>
        <DialogContent>
          <Box sx={{ pt: 2 }}>
            <FormControl fullWidth>
              <InputLabel>New Status</InputLabel>
              <Select
                value={newStatus}
                onChange={(e) => setNewStatus(e.target.value)}
                label="New Status"
              >
                <MenuItem value="Open">Open</MenuItem>
                <MenuItem value="InProgress">In Progress</MenuItem>
                <MenuItem value="Resolved">Resolved</MenuItem>
                <MenuItem value="Closed">Closed</MenuItem>
              </Select>
            </FormControl>
          </Box>
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setStatusDialogOpen(false)}>Cancel</Button>
          <Button onClick={handleConfirmStatusUpdate} variant="contained">
            Update Status
          </Button>
        </DialogActions>
      </Dialog>
    </Box>
  );
};

export default SupportManagement;