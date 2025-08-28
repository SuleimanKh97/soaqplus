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
  CardMedia,
  CardContent,
  FormControlLabel,
  RadioGroup,
  Radio,
  FormControl,
  FormLabel,
} from '@mui/material';
import {
  Visibility,
  CheckCircle,
  Cancel,
  Delete,
} from '@mui/icons-material';
import {
  useGetPendingProductsQuery,
  useGetProductByIdQuery,
  useModerateProductMutation,
  useDeleteProductMutation,
  Product,
} from '../../services/adminApi';

const ProductManagement: React.FC = () => {
  const [page, setPage] = useState(0);
  const [rowsPerPage, setRowsPerPage] = useState(10);
  const [selectedProductId, setSelectedProductId] = useState<number | null>(null);
  const [viewDialogOpen, setViewDialogOpen] = useState(false);
  const [moderateDialogOpen, setModerateDialogOpen] = useState(false);
  const [deleteDialogOpen, setDeleteDialogOpen] = useState(false);
  const [moderationDecision, setModerationDecision] = useState<'approve' | 'reject'>('approve');
  const [moderationNotes, setModerationNotes] = useState('');

  const {
    data: productsData,
    isLoading,
    error,
    refetch,
  } = useGetPendingProductsQuery({
    page: page + 1,
    pageSize: rowsPerPage,
  });

  const {
    data: selectedProduct,
    isLoading: isLoadingProduct,
  } = useGetProductByIdQuery(selectedProductId!, {
    skip: !selectedProductId,
  });

  const [moderateProduct] = useModerateProductMutation();
  const [deleteProduct] = useDeleteProductMutation();

  const handleChangePage = (event: unknown, newPage: number) => {
    setPage(newPage);
  };

  const handleChangeRowsPerPage = (event: React.ChangeEvent<HTMLInputElement>) => {
    setRowsPerPage(parseInt(event.target.value, 10));
    setPage(0);
  };

  const handleViewProduct = (productId: number) => {
    setSelectedProductId(productId);
    setViewDialogOpen(true);
  };

  const handleModerateProduct = (productId: number) => {
    setSelectedProductId(productId);
    setModerateDialogOpen(true);
    setModerationNotes('');
    setModerationDecision('approve');
  };

  const handleDeleteProduct = (productId: number) => {
    setSelectedProductId(productId);
    setDeleteDialogOpen(true);
  };

  const handleConfirmModeration = async () => {
    if (!selectedProductId) return;

    try {
      await moderateProduct({
        productId: selectedProductId,
        moderation: {
          isApproved: moderationDecision === 'approve',
          adminNotes: moderationDecision === 'approve' ? moderationNotes : undefined,
          rejectionReason: moderationDecision === 'reject' ? moderationNotes : undefined,
        },
      }).unwrap();
      setModerateDialogOpen(false);
      refetch();
    } catch (error) {
      console.error('Error moderating product:', error);
    }
  };

  const handleConfirmDelete = async () => {
    if (!selectedProductId) return;

    try {
      await deleteProduct(selectedProductId).unwrap();
      setDeleteDialogOpen(false);
      refetch();
    } catch (error) {
      console.error('Error deleting product:', error);
    }
  };

  const getStatusColor = (status: string) => {
    switch (status.toLowerCase()) {
      case 'approved':
        return 'success';
      case 'pending':
        return 'warning';
      case 'rejected':
        return 'error';
      default:
        return 'default';
    }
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
        Failed to load products. Please try again later.
      </Alert>
    );
  }

  return (
    <Box>
      <Typography variant="h5" component="h2" gutterBottom>
        Product Management - Pending Approval
      </Typography>

      {/* Products Table */}
      <TableContainer component={Paper}>
        <Table>
          <TableHead>
            <TableRow>
              <TableCell>ID</TableCell>
              <TableCell>Title</TableCell>
              <TableCell>Seller</TableCell>
              <TableCell>Category</TableCell>
              <TableCell>Price</TableCell>
              <TableCell>Status</TableCell>
              <TableCell>Created</TableCell>
              <TableCell>Actions</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {productsData?.items.map((product) => (
              <TableRow key={product.id}>
                <TableCell>{product.id}</TableCell>
                <TableCell>{product.title}</TableCell>
                <TableCell>{product.seller.username}</TableCell>
                <TableCell>{product.category.name}</TableCell>
                <TableCell>${product.price.toLocaleString()}</TableCell>
                <TableCell>
                  <Chip
                    label={product.status}
                    color={getStatusColor(product.status)}
                    size="small"
                  />
                </TableCell>
                <TableCell>
                  {new Date(product.createdAt).toLocaleDateString()}
                </TableCell>
                <TableCell>
                  <IconButton
                    onClick={() => handleViewProduct(product.id)}
                    color="primary"
                    size="small"
                  >
                    <Visibility />
                  </IconButton>
                  <IconButton
                    onClick={() => handleModerateProduct(product.id)}
                    color="success"
                    size="small"
                  >
                    <CheckCircle />
                  </IconButton>
                  <IconButton
                    onClick={() => handleDeleteProduct(product.id)}
                    color="error"
                    size="small"
                  >
                    <Delete />
                  </IconButton>
                </TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
      </TableContainer>

      {/* Pagination */}
      {productsData && (
        <TablePagination
          rowsPerPageOptions={[5, 10, 25]}
          component="div"
          count={productsData.totalCount}
          rowsPerPage={rowsPerPage}
          page={page}
          onPageChange={handleChangePage}
          onRowsPerPageChange={handleChangeRowsPerPage}
        />
      )}

      {/* View Product Dialog */}
      <Dialog open={viewDialogOpen} onClose={() => setViewDialogOpen(false)} maxWidth="md" fullWidth>
        <DialogTitle>Product Details</DialogTitle>
        <DialogContent>
          {isLoadingProduct ? (
            <Box display="flex" justifyContent="center" p={3}>
              <CircularProgress />
            </Box>
          ) : selectedProduct ? (
            <Box sx={{ pt: 2 }}>
              <Grid container spacing={2}>
                <Grid item xs={12} md={6}>
                  {selectedProduct.images.length > 0 && (
                    <Card>
                      <CardMedia
                        component="img"
                        height="300"
                        image={selectedProduct.images.find(img => img.isPrimary)?.imageUrl || selectedProduct.images[0].imageUrl}
                        alt={selectedProduct.title}
                      />
                    </Card>
                  )}
                </Grid>
                <Grid item xs={12} md={6}>
                  <Typography variant="h6" gutterBottom>
                    {selectedProduct.title}
                  </Typography>
                  <Typography variant="body2" color="textSecondary" gutterBottom>
                    Seller: {selectedProduct.seller.username}
                  </Typography>
                  <Typography variant="body2" color="textSecondary" gutterBottom>
                    Category: {selectedProduct.category.name}
                  </Typography>
                  <Typography variant="h5" color="primary" gutterBottom>
                    ${selectedProduct.price.toLocaleString()}
                  </Typography>
                  <Typography variant="body2" gutterBottom>
                    Status: <Chip label={selectedProduct.status} color={getStatusColor(selectedProduct.status)} size="small" />
                  </Typography>
                  {selectedProduct.adminNotes && (
                    <Typography variant="body2" sx={{ mt: 2 }}>
                      <strong>Admin Notes:</strong> {selectedProduct.adminNotes}
                    </Typography>
                  )}
                </Grid>
                <Grid item xs={12}>
                  <Typography variant="h6" gutterBottom>
                    Description
                  </Typography>
                  <Typography variant="body1">
                    {selectedProduct.description}
                  </Typography>
                </Grid>
                {selectedProduct.images.length > 1 && (
                  <Grid item xs={12}>
                    <Typography variant="h6" gutterBottom>
                      Additional Images
                    </Typography>
                    <Grid container spacing={1}>
                      {selectedProduct.images.slice(1).map((image, index) => (
                        <Grid item xs={6} sm={4} md={3} key={image.id}>
                          <Card>
                            <CardMedia
                              component="img"
                              height="150"
                              image={image.imageUrl}
                              alt={image.altText || `Image ${index + 1}`}
                            />
                          </Card>
                        </Grid>
                      ))}
                    </Grid>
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

      {/* Moderate Product Dialog */}
      <Dialog open={moderateDialogOpen} onClose={() => setModerateDialogOpen(false)} maxWidth="sm" fullWidth>
        <DialogTitle>Moderate Product</DialogTitle>
        <DialogContent>
          <Box sx={{ pt: 2 }}>
            <FormControl component="fieldset">
              <FormLabel component="legend">Decision</FormLabel>
              <RadioGroup
                value={moderationDecision}
                onChange={(e) => setModerationDecision(e.target.value as 'approve' | 'reject')}
              >
                <FormControlLabel value="approve" control={<Radio />} label="Approve Product" />
                <FormControlLabel value="reject" control={<Radio />} label="Reject Product" />
              </RadioGroup>
            </FormControl>
            <TextField
              fullWidth
              multiline
              rows={4}
              label={moderationDecision === 'approve' ? 'Admin Notes (Optional)' : 'Rejection Reason'}
              value={moderationNotes}
              onChange={(e) => setModerationNotes(e.target.value)}
              margin="normal"
              required={moderationDecision === 'reject'}
            />
          </Box>
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setModerateDialogOpen(false)}>Cancel</Button>
          <Button 
            onClick={handleConfirmModeration} 
            variant="contained"
            color={moderationDecision === 'approve' ? 'success' : 'error'}
          >
            {moderationDecision === 'approve' ? 'Approve' : 'Reject'}
          </Button>
        </DialogActions>
      </Dialog>

      {/* Delete Confirmation Dialog */}
      <Dialog open={deleteDialogOpen} onClose={() => setDeleteDialogOpen(false)}>
        <DialogTitle>Confirm Delete</DialogTitle>
        <DialogContent>
          <Typography>
            Are you sure you want to delete this product? This action cannot be undone.
          </Typography>
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setDeleteDialogOpen(false)}>Cancel</Button>
          <Button onClick={handleConfirmDelete} color="error" variant="contained">
            Delete
          </Button>
        </DialogActions>
      </Dialog>
    </Box>
  );
};

export default ProductManagement;