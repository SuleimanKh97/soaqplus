import React, { useState } from 'react';
import { Box, Button, Card, CardContent, Container, TextField, Typography, Alert } from '@mui/material';
import { Link, useNavigate } from 'react-router-dom';

const Register: React.FC = () => {
  const [formData, setFormData] = useState({
    firstName: '',
    lastName: '',
    email: '',
    password: '',
    role: 0
  });
  const [error, setError] = useState('');

  const navigate = useNavigate();

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    console.log('Registration data:', formData);
  };

  return (
    <Container component=\"main\" maxWidth=\"sm\">
      <Box sx={{ marginTop: 8, display: 'flex', flexDirection: 'column', alignItems: 'center' }}>
        <Card sx={{ width: '100%', mt: 3 }}>
          <CardContent sx={{ p: 4 }}>
            <Typography component=\"h1\" variant=\"h4\" align=\"center\" gutterBottom>
              Join Livestock Marketplace
            </Typography>
            
            {error && <Alert severity=\"error\" sx={{ mb: 2 }}>{error}</Alert>}
            
            <Box component=\"form\" onSubmit={handleSubmit} sx={{ mt: 1 }}>
              <TextField
                margin=\"normal\"
                required
                fullWidth
                label=\"First Name\"
                value={formData.firstName}
                onChange={(e) => setFormData({...formData, firstName: e.target.value})}
              />
              <TextField
                margin=\"normal\"
                required
                fullWidth
                label=\"Last Name\"
                value={formData.lastName}
                onChange={(e) => setFormData({...formData, lastName: e.target.value})}
              />
              <TextField
                margin=\"normal\"
                required
                fullWidth
                label=\"Email Address\"
                type=\"email\"
                value={formData.email}
                onChange={(e) => setFormData({...formData, email: e.target.value})}
              />
              <TextField
                margin=\"normal\"
                required
                fullWidth
                label=\"Password\"
                type=\"password\"
                value={formData.password}
                onChange={(e) => setFormData({...formData, password: e.target.value})}
              />
              <Button
                type=\"submit\"
                fullWidth
                variant=\"contained\"
                sx={{ mt: 3, mb: 2 }}
              >
                Create Account
              </Button>
              <Box sx={{ textAlign: 'center' }}>
                <Link to=\"/login\">
                  <Typography variant=\"body2\" color=\"primary\">
                    Already have an account? Sign In
                  </Typography>
                </Link>
              </Box>
            </Box>
          </CardContent>
        </Card>
      </Box>
    </Container>
  );
};

export default Register;