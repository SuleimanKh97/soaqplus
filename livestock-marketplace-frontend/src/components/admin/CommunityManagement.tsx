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
  FormControlLabel,
  Switch,
  Grid,
  Card,
  CardContent,
} from '@mui/material';
import {
  Visibility,
  Lock,
  LockOpen,
  PushPin,
  Block,
  CheckCircle,
} from '@mui/icons-material';
import {
  useGetReportedPostsQuery,
  useModeratePostMutation,
  useUpdatePostStatusMutation,
  CommunityPost,
} from '../../services/adminApi';

const CommunityManagement: React.FC = () => {
  const [page, setPage] = useState(0);
  const [rowsPerPage, setRowsPerPage] = useState(10);
  const [selectedPost, setSelectedPost] = useState<CommunityPost | null>(null);
  const [viewDialogOpen, setViewDialogOpen] = useState(false);
  const [moderateDialogOpen, setModerateDialogOpen] = useState(false);
  const [moderationNotes, setModerationNotes] = useState('');

  const {
    data: postsData,
    isLoading,
    error,
    refetch,
  } = useGetReportedPostsQuery({
    page: page + 1,
    pageSize: rowsPerPage,
  });

  const [moderatePost] = useModeratePostMutation();
  const [updatePostStatus] = useUpdatePostStatusMutation();

  const handleChangePage = (event: unknown, newPage: number) => {
    setPage(newPage);
  };

  const handleChangeRowsPerPage = (event: React.ChangeEvent<HTMLInputElement>) => {
    setRowsPerPage(parseInt(event.target.value, 10));
    setPage(0);
  };

  const handleViewPost = (post: CommunityPost) => {
    setSelectedPost(post);
    setViewDialogOpen(true);
  };

  const handleModeratePost = (post: CommunityPost) => {
    setSelectedPost(post);
    setModerateDialogOpen(true);
    setModerationNotes('');
  };

  const handleToggleLock = async (post: CommunityPost) => {
    try {
      await updatePostStatus({
        postId: post.id,
        status: { isLocked: !post.isLocked },
      }).unwrap();
      refetch();
    } catch (error) {
      console.error('Error toggling post lock:', error);
    }
  };

  const handleToggleSticky = async (post: CommunityPost) => {
    try {
      await updatePostStatus({
        postId: post.id,
        status: { isSticky: !post.isSticky },
      }).unwrap();
      refetch();
    } catch (error) {
      console.error('Error toggling post sticky:', error);
    }
  };

  const handleConfirmModeration = async (isApproved: boolean) => {
    if (!selectedPost) return;

    try {
      await moderatePost({
        postId: selectedPost.id,
        moderation: {
          isApproved,
          moderationNotes,
        },
      }).unwrap();
      setModerateDialogOpen(false);
      refetch();
    } catch (error) {
      console.error('Error moderating post:', error);
    }
  };

  const getTypeColor = (type: string) => {
    switch (type.toLowerCase()) {
      case 'question':
        return 'info';
      case 'advice':
        return 'success';
      case 'news':
        return 'warning';
      case 'tips':
        return 'secondary';
      default:
        return 'default';
    }
  };

  const formatDateTime = (dateString: string) => {
    return new Date(dateString).toLocaleString();
  };

  const getVoteRatio = (upVotes: number, downVotes: number) => {
    const total = upVotes + downVotes;
    if (total === 0) return 'No votes';
    return `${upVotes}↑ ${downVotes}↓ (${((upVotes / total) * 100).toFixed(1)}% positive)`;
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
        Failed to load reported posts. Please try again later.
      </Alert>
    );
  }

  return (
    <Box>
      <Typography variant="h5" component="h2" gutterBottom>
        Community Management - Reported Posts
      </Typography>

      <Typography variant="body2" color="textSecondary" gutterBottom sx={{ mb: 2 }}>
        Posts with high negative vote ratios that may require moderation
      </Typography>

      {/* Posts Table */}
      <TableContainer component={Paper}>
        <Table>
          <TableHead>
            <TableRow>
              <TableCell>ID</TableCell>
              <TableCell>Title</TableCell>
              <TableCell>Author</TableCell>
              <TableCell>Type</TableCell>
              <TableCell>Votes</TableCell>
              <TableCell>Comments</TableCell>
              <TableCell>Status</TableCell>
              <TableCell>Created</TableCell>
              <TableCell>Actions</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {postsData?.items.map((post) => (
              <TableRow key={post.id}>
                <TableCell>{post.id}</TableCell>
                <TableCell>
                  <Typography variant="body2" sx={{ maxWidth: 200, overflow: 'hidden', textOverflow: 'ellipsis' }}>
                    {post.title}
                  </Typography>
                </TableCell>
                <TableCell>{post.author.username}</TableCell>
                <TableCell>
                  <Chip
                    label={post.type}
                    color={getTypeColor(post.type)}
                    size="small"
                  />
                </TableCell>
                <TableCell>
                  <Typography variant="body2" color={post.downVotes > post.upVotes ? 'error' : 'success'}>
                    {getVoteRatio(post.upVotes, post.downVotes)}
                  </Typography>
                </TableCell>
                <TableCell>{post.commentCount}</TableCell>
                <TableCell>
                  <Box display="flex" gap={0.5}>
                    {post.isLocked && <Chip label="Locked" color="error" size="small" />}
                    {post.isSticky && <Chip label="Sticky" color="primary" size="small" />}
                  </Box>
                </TableCell>
                <TableCell>
                  {formatDateTime(post.createdAt)}
                </TableCell>
                <TableCell>
                  <IconButton
                    onClick={() => handleViewPost(post)}
                    color="primary"
                    size="small"
                  >
                    <Visibility />
                  </IconButton>
                  <IconButton
                    onClick={() => handleToggleLock(post)}
                    color={post.isLocked ? "error" : "default"}
                    size="small"
                  >
                    {post.isLocked ? <LockOpen /> : <Lock />}
                  </IconButton>
                  <IconButton
                    onClick={() => handleToggleSticky(post)}
                    color={post.isSticky ? "primary" : "default"}
                    size="small"
                  >
                    <PushPin />
                  </IconButton>
                  <IconButton
                    onClick={() => handleModeratePost(post)}
                    color="warning"
                    size="small"
                  >
                    <Block />
                  </IconButton>
                </TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
      </TableContainer>

      {/* Pagination */}
      {postsData && (
        <TablePagination
          rowsPerPageOptions={[5, 10, 25]}
          component="div"
          count={postsData.totalCount}
          rowsPerPage={rowsPerPage}
          page={page}
          onPageChange={handleChangePage}
          onRowsPerPageChange={handleChangeRowsPerPage}
        />
      )}

      {/* View Post Dialog */}
      <Dialog open={viewDialogOpen} onClose={() => setViewDialogOpen(false)} maxWidth="md" fullWidth>
        <DialogTitle>Post Details</DialogTitle>
        <DialogContent>
          {selectedPost && (
            <Box sx={{ pt: 2 }}>
              <Grid container spacing={2}>
                <Grid item xs={12} md={8}>
                  <Typography variant="h6" gutterBottom>
                    {selectedPost.title}
                  </Typography>
                  <Typography variant="body1" sx={{ whiteSpace: 'pre-wrap', mb: 2 }}>
                    {selectedPost.content}
                  </Typography>
                </Grid>
                <Grid item xs={12} md={4}>
                  <Card>
                    <CardContent>
                      <Typography variant="h6" gutterBottom>
                        Post Information
                      </Typography>
                      <Typography variant="body2" gutterBottom>
                        Author: {selectedPost.author.username}
                      </Typography>
                      <Typography variant="body2" gutterBottom>
                        Type: <Chip label={selectedPost.type} color={getTypeColor(selectedPost.type)} size="small" />
                      </Typography>
                      <Typography variant="body2" gutterBottom>
                        Upvotes: {selectedPost.upVotes}
                      </Typography>
                      <Typography variant="body2" gutterBottom>
                        Downvotes: {selectedPost.downVotes}
                      </Typography>
                      <Typography variant="body2" gutterBottom>
                        Comments: {selectedPost.commentCount}
                      </Typography>
                      <Typography variant="body2" gutterBottom>
                        Created: {formatDateTime(selectedPost.createdAt)}
                      </Typography>
                      <Box mt={2}>
                        <FormControlLabel
                          control={<Switch checked={selectedPost.isLocked} disabled />}
                          label="Locked"
                        />
                        <FormControlLabel
                          control={<Switch checked={selectedPost.isSticky} disabled />}
                          label="Sticky"
                        />
                      </Box>
                    </CardContent>
                  </Card>
                </Grid>
              </Grid>
            </Box>
          )}
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setViewDialogOpen(false)}>Close</Button>
        </DialogActions>
      </Dialog>

      {/* Moderate Post Dialog */}
      <Dialog open={moderateDialogOpen} onClose={() => setModerateDialogOpen(false)} maxWidth="sm" fullWidth>
        <DialogTitle>Moderate Post</DialogTitle>
        <DialogContent>
          {selectedPost && (
            <Box sx={{ pt: 2 }}>
              <Typography variant="h6" gutterBottom>
                "{selectedPost.title}"
              </Typography>
              <Typography variant="body2" color="textSecondary" gutterBottom>
                by {selectedPost.author.username}
              </Typography>
              <Typography variant="body2" gutterBottom sx={{ mb: 2 }}>
                Votes: {selectedPost.upVotes} upvotes, {selectedPost.downVotes} downvotes
              </Typography>
              <TextField
                fullWidth
                multiline
                rows={4}
                label="Moderation Notes"
                value={moderationNotes}
                onChange={(e) => setModerationNotes(e.target.value)}
                margin="normal"
                helperText="Optional notes about the moderation action"
              />
            </Box>
          )}
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setModerateDialogOpen(false)}>Cancel</Button>
          <Button 
            onClick={() => handleConfirmModeration(true)} 
            variant="contained"
            color="success"
            startIcon={<CheckCircle />}
          >
            Approve
          </Button>
          <Button 
            onClick={() => handleConfirmModeration(false)} 
            variant="contained"
            color="error"
            startIcon={<Block />}
          >
            Remove
          </Button>
        </DialogActions>
      </Dialog>
    </Box>
  );
};

export default CommunityManagement;