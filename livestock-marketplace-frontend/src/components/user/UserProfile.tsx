import React, { useState } from 'react';
import {
  Box,
  Button,
  Card,
  CardContent,
  Container,
  TextField,
  Typography,
  Avatar,
  Grid,
  Divider,
  Alert,
} from '@mui/material';
import { Person, Edit, Save, Cancel } from '@mui/icons-material';
import { useAppSelector } from '../../store/hooks';

const UserProfile: React.FC = () => {
  const { user } = useAppSelector((state) => state.auth);
  const [isEditing, setIsEditing] = useState(false);
  const [formData, setFormData] = useState({
    firstName: user?.firstName || '',
    lastName: user?.lastName || '',
    email: user?.email || '',
    phoneNumber: user?.phoneNumber || '',
    address: user?.address || '',
  });
  const [success, setSuccess] = useState('');
  const [error, setError] = useState('');

  const handleEdit = () => {
    setIsEditing(true);
    setSuccess('');
    setError('');
  };

  const handleCancel = () => {
    setIsEditing(false);
    setFormData({
      firstName: user?.firstName || '',
      lastName: user?.lastName || '',
      email: user?.email || '',
      phoneNumber: user?.phoneNumber || '',
      address: user?.address || '',
    });
  };

  const handleSave = async () => {
    try {
      // TODO: Implement API call to update user profile
      console.log('Updating profile with:', formData);
      setSuccess('Profile updated successfully!');
      setIsEditing(false);
    } catch (err) {
      setError('Failed to update profile. Please try again.');
    }
  };

  const handleChange = (field: string) => (e: React.ChangeEvent<HTMLInputElement>) => {
    setFormData({ ...formData, [field]: e.target.value });
  };

  if (!user) {
    return (
      <Container maxWidth=\"md\">
        <Box sx={{ mt: 4, textAlign: 'center' }}>
          <Typography variant=\"h6\">Please log in to view your profile.</Typography>
        </Box>
      </Container>
    );
  }

  return (
    <Container maxWidth=\"md\">
      <Box sx={{ mt: 4 }}>
        <Card>
          <CardContent sx={{ p: 4 }}>
            <Box sx={{ display: 'flex', alignItems: 'center', mb: 3 }}>
              <Avatar sx={{ width: 80, height: 80, mr: 3, bgcolor: 'primary.main' }}>
                <Person sx={{ fontSize: 40 }} />
              </Avatar>
              <Box>
                <Typography variant=\"h4\">
                  {user.firstName} {user.lastName}
                </Typography>
                <Typography variant=\"body1\" color=\"text.secondary\">
                  {user.role} • {user.isEmailVerified ? 'Verified' : 'Unverified'}
                </Typography>
                <Typography variant=\"body2\" color=\"text.secondary\">
                  Member since {new Date(user.createdAt).toLocaleDateString()}
                </Typography>
              </Box>
              <Box sx={{ ml: 'auto' }}>
                {!isEditing ? (
                  <Button
                    variant=\"outlined\"
                    startIcon={<Edit />}
                    onClick={handleEdit}
                  >
                    Edit Profile
                  </Button>
                ) : (
                  <Box>
                    <Button
                      variant=\"contained\"
                      startIcon={<Save />}
                      onClick={handleSave}
                      sx={{ mr: 1 }}
                    >
                      Save
                    </Button>
                    <Button
                      variant=\"outlined\"
                      startIcon={<Cancel />}
                      onClick={handleCancel}
                    >
                      Cancel
                    </Button>
                  </Box>
                )}
              </Box>
            </Box>

            <Divider sx={{ mb: 3 }} />

            {success && (
              <Alert severity=\"success\" sx={{ mb: 2 }}>
                {success}
              </Alert>
            )}

            {error && (
              <Alert severity=\"error\" sx={{ mb: 2 }}>
                {error}
              </Alert>
            )}

            <Typography variant=\"h6\" gutterBottom>
              Personal Information
            </Typography>

            <Grid container spacing={3}>
              <Grid item xs={12} sm={6}>
                <TextField
                  fullWidth
                  label=\"First Name\"
                  value={formData.firstName}
                  onChange={handleChange('firstName')}
                  disabled={!isEditing}
                  variant={isEditing ? 'outlined' : 'filled'}
                />
              </Grid>
              <Grid item xs={12} sm={6}>
                <TextField
                  fullWidth
                  label=\"Last Name\"
                  value={formData.lastName}
                  onChange={handleChange('lastName')}
                  disabled={!isEditing}
                  variant={isEditing ? 'outlined' : 'filled'}
                />
              </Grid>
              <Grid item xs={12} sm={6}>
                <TextField
                  fullWidth
                  label=\"Email Address\"
                  value={formData.email}
                  onChange={handleChange('email')}
                  disabled={!isEditing}
                  variant={isEditing ? 'outlined' : 'filled'}
                />
              </Grid>
              <Grid item xs={12} sm={6}>
                <TextField
                  fullWidth
                  label=\"Phone Number\"
                  value={formData.phoneNumber}
                  onChange={handleChange('phoneNumber')}
                  disabled={!isEditing}
                  variant={isEditing ? 'outlined' : 'filled'}
                />
              </Grid>
              <Grid item xs={12}>
                <TextField
                  fullWidth
                  label=\"Address\"
                  value={formData.address}
                  onChange={handleChange('address')}
                  disabled={!isEditing}
                  variant={isEditing ? 'outlined' : 'filled'}
                  multiline
                  rows={3}
                />
              </Grid>
            </Grid>
          </CardContent>
        </Card>
      </Box>
    </Container>
  );
};

export default UserProfile;