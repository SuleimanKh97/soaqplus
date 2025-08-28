import React, { useState } from 'react';
import {
  Box,
  Button,
  Card,
  CardContent,
  Container,
  TextField,
  Typography,
  FormControl,
  InputLabel,
  Select,
  MenuItem,
  Grid,
  Alert,
  InputAdornment,
  Stepper,
  Step,
  StepLabel,
} from '@mui/material';
import {
  AttachMoney,
  Pets,
  Description,
  LocationOn,
  Save,
  ArrowBack,
  ArrowForward,
} from '@mui/icons-material';
import { useNavigate } from 'react-router-dom';
import { useCreateProductMutation, useGetCategoriesQuery } from '../../store/slices/apiSlice';
import { useAppSelector } from '../../store/hooks';

const steps = ['Basic Information', 'Details', 'Review'];

const AddProduct: React.FC = () => {
  const navigate = useNavigate();
  const { user } = useAppSelector((state) => state.auth);
  const [activeStep, setActiveStep] = useState(0);
  const [formData, setFormData] = useState({
    title: '',
    description: '',
    categoryId: '',
    price: '',
    breed: '',
    age: '',
    gender: '',
    weight: '',
    healthStatus: '',
    vaccinationRecord: '',
    location: '',
  });
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');

  const { data: categories = [] } = useGetCategoriesQuery();
  const [createProduct, { isLoading }] = useCreateProductMutation();

  // Check if user is a seller
  if (user?.role !== 'Seller' && user?.role !== 'Admin') {
    return (
      <Container maxWidth=\"md\">
        <Box sx={{ mt: 4, textAlign: 'center' }}>
          <Alert severity=\"warning\">
            Only sellers can add products. Please contact support to upgrade your account.
          </Alert>
        </Box>
      </Container>
    );
  }

  const handleChange = (field: string) => (e: React.ChangeEvent<HTMLInputElement>) => {
    setFormData({ ...formData, [field]: e.target.value });
  };

  const handleNext = () => {
    if (activeStep === 0) {
      // Validate basic information
      if (!formData.title || !formData.description || !formData.categoryId || !formData.price) {
        setError('Please fill in all required fields');
        return;
      }
    }
    setError('');
    setActiveStep((prev) => prev + 1);
  };

  const handleBack = () => {
    setActiveStep((prev) => prev - 1);
  };

  const handleSubmit = async () => {
    try {
      const productData = {
        ...formData,
        categoryId: parseInt(formData.categoryId),
        price: parseFloat(formData.price),
        age: formData.age ? parseInt(formData.age) : undefined,
        weight: formData.weight ? parseFloat(formData.weight) : undefined,
      };

      await createProduct(productData).unwrap();
      setSuccess('Product created successfully! It will be reviewed by our team.');
      setTimeout(() => {
        navigate('/my-products');
      }, 2000);
    } catch (err: any) {
      setError(err.data?.message || 'Failed to create product. Please try again.');
    }
  };

  const renderStepContent = (step: number) => {
    switch (step) {
      case 0:
        return (
          <Grid container spacing={3}>
            <Grid item xs={12}>
              <TextField
                fullWidth
                required
                label=\"Product Title\"
                value={formData.title}
                onChange={handleChange('title')}
                placeholder=\"e.g., Healthy Male Boer Goat\"
              />
            </Grid>
            <Grid item xs={12}>
              <TextField
                fullWidth
                required
                label=\"Description\"
                multiline
                rows={4}
                value={formData.description}
                onChange={handleChange('description')}
                placeholder=\"Describe your livestock in detail...\"
                InputProps={{
                  startAdornment: (
                    <InputAdornment position=\"start\">
                      <Description />
                    </InputAdornment>
                  ),
                }}
              />
            </Grid>
            <Grid item xs={12} sm={6}>
              <FormControl fullWidth required>
                <InputLabel>Category</InputLabel>
                <Select
                  value={formData.categoryId}
                  label=\"Category\"
                  onChange={(e) => setFormData({ ...formData, categoryId: e.target.value as string })}
                >
                  {categories.map((category) => (
                    <MenuItem key={category.id} value={category.id.toString()}>
                      {category.name}
                    </MenuItem>
                  ))}
                </Select>
              </FormControl>
            </Grid>
            <Grid item xs={12} sm={6}>
              <TextField
                fullWidth
                required
                label=\"Price\"
                type=\"number\"
                value={formData.price}
                onChange={handleChange('price')}
                InputProps={{
                  startAdornment: (
                    <InputAdornment position=\"start\">
                      <AttachMoney />
                    </InputAdornment>
                  ),
                }}
              />
            </Grid>
          </Grid>
        );
      case 1:
        return (
          <Grid container spacing={3}>
            <Grid item xs={12} sm={6}>
              <TextField
                fullWidth
                label=\"Breed\"
                value={formData.breed}
                onChange={handleChange('breed')}
                placeholder=\"e.g., Boer, Nubian, Angus\"
                InputProps={{
                  startAdornment: (
                    <InputAdornment position=\"start\">
                      <Pets />
                    </InputAdornment>
                  ),
                }}
              />
            </Grid>
            <Grid item xs={12} sm={6}>
              <FormControl fullWidth>
                <InputLabel>Gender</InputLabel>
                <Select
                  value={formData.gender}
                  label=\"Gender\"
                  onChange={(e) => setFormData({ ...formData, gender: e.target.value })}
                >
                  <MenuItem value=\"Male\">Male</MenuItem>
                  <MenuItem value=\"Female\">Female</MenuItem>
                </Select>
              </FormControl>
            </Grid>
            <Grid item xs={12} sm={6}>
              <TextField
                fullWidth
                label=\"Age (months)\"
                type=\"number\"
                value={formData.age}
                onChange={handleChange('age')}
              />
            </Grid>
            <Grid item xs={12} sm={6}>
              <TextField
                fullWidth
                label=\"Weight (kg)\"
                type=\"number\"
                value={formData.weight}
                onChange={handleChange('weight')}
              />
            </Grid>
            <Grid item xs={12}>
              <TextField
                fullWidth
                label=\"Health Status\"
                multiline
                rows={2}
                value={formData.healthStatus}
                onChange={handleChange('healthStatus')}
                placeholder=\"Describe the animal's health condition...\"
              />
            </Grid>
            <Grid item xs={12}>
              <TextField
                fullWidth
                label=\"Vaccination Record\"
                multiline
                rows={2}
                value={formData.vaccinationRecord}
                onChange={handleChange('vaccinationRecord')}
                placeholder=\"List vaccinations and dates...\"
              />
            </Grid>
            <Grid item xs={12}>
              <TextField
                fullWidth
                label=\"Location\"
                value={formData.location}
                onChange={handleChange('location')}
                placeholder=\"City, State\"
                InputProps={{
                  startAdornment: (
                    <InputAdornment position=\"start\">
                      <LocationOn />
                    </InputAdornment>
                  ),
                }}
              />
            </Grid>
          </Grid>
        );
      case 2:
        return (
          <Box>
            <Typography variant=\"h6\" gutterBottom>
              Review Your Listing
            </Typography>
            <Grid container spacing={2}>
              <Grid item xs={12}>
                <Typography variant=\"subtitle1\"><strong>Title:</strong> {formData.title}</Typography>
              </Grid>
              <Grid item xs={12}>
                <Typography variant=\"subtitle1\"><strong>Description:</strong> {formData.description}</Typography>
              </Grid>
              <Grid item xs={6}>
                <Typography variant=\"subtitle1\"><strong>Category:</strong> {
                  categories.find(c => c.id.toString() === formData.categoryId)?.name
                }</Typography>
              </Grid>
              <Grid item xs={6}>
                <Typography variant=\"subtitle1\"><strong>Price:</strong> ${formData.price}</Typography>
              </Grid>
              {formData.breed && (
                <Grid item xs={6}>
                  <Typography variant=\"subtitle1\"><strong>Breed:</strong> {formData.breed}</Typography>
                </Grid>
              )}
              {formData.gender && (
                <Grid item xs={6}>
                  <Typography variant=\"subtitle1\"><strong>Gender:</strong> {formData.gender}</Typography>
                </Grid>
              )}
              {formData.age && (
                <Grid item xs={6}>
                  <Typography variant=\"subtitle1\"><strong>Age:</strong> {formData.age} months</Typography>
                </Grid>
              )}
              {formData.weight && (
                <Grid item xs={6}>
                  <Typography variant=\"subtitle1\"><strong>Weight:</strong> {formData.weight} kg</Typography>
                </Grid>
              )}
              {formData.location && (
                <Grid item xs={12}>
                  <Typography variant=\"subtitle1\"><strong>Location:</strong> {formData.location}</Typography>
                </Grid>
              )}
            </Grid>
          </Box>
        );
      default:
        return 'Unknown step';
    }
  };

  return (
    <Container maxWidth=\"md\">
      <Box sx={{ mt: 4 }}>
        <Typography variant=\"h4\" component=\"h1\" gutterBottom>
          Add New Livestock
        </Typography>
        <Typography variant=\"subtitle1\" color=\"text.secondary\" gutterBottom>
          Create a listing for your livestock
        </Typography>

        <Card sx={{ mt: 3 }}>
          <CardContent sx={{ p: 4 }}>
            <Stepper activeStep={activeStep} sx={{ mb: 4 }}>
              {steps.map((label) => (
                <Step key={label}>
                  <StepLabel>{label}</StepLabel>
                </Step>
              ))}
            </Stepper>

            {error && (
              <Alert severity=\"error\" sx={{ mb: 2 }}>
                {error}
              </Alert>
            )}

            {success && (
              <Alert severity=\"success\" sx={{ mb: 2 }}>
                {success}
              </Alert>
            )}

            {renderStepContent(activeStep)}

            <Box sx={{ display: 'flex', justifyContent: 'space-between', mt: 4 }}>
              <Button
                disabled={activeStep === 0}
                onClick={handleBack}
                startIcon={<ArrowBack />}
              >
                Back
              </Button>
              <Box sx={{ flex: '1 1 auto' }} />
              {activeStep === steps.length - 1 ? (
                <Button
                  variant=\"contained\"
                  onClick={handleSubmit}
                  disabled={isLoading}
                  startIcon={<Save />}
                >
                  {isLoading ? 'Creating...' : 'Create Listing'}
                </Button>
              ) : (
                <Button
                  variant=\"contained\"
                  onClick={handleNext}
                  endIcon={<ArrowForward />}
                >
                  Next
                </Button>
              )}
            </Box>
          </CardContent>
        </Card>
      </Box>
    </Container>
  );
};

export default AddProduct;