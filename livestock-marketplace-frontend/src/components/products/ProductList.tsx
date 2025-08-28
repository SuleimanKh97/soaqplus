import React, { useState } from 'react';
import {
  Box,
  Card,
  CardContent,
  CardMedia,
  Container,
  Grid,
  Typography,
  Button,
  TextField,
  FormControl,
  InputLabel,
  Select,
  MenuItem,
  Chip,
  IconButton,
  Pagination,
} from '@mui/material';
import {
  Search,
  FilterList,
  Favorite,
  FavoriteBorder,
  LocationOn,
  Pets,
} from '@mui/icons-material';
import { useGetProductsQuery, useGetCategoriesQuery } from '../../store/slices/apiSlice';
import { Product, Category } from '../../types';

const ProductList: React.FC = () => {
  const [search, setSearch] = useState('');
  const [categoryId, setCategoryId] = useState<number | undefined>(undefined);
  const [page, setPage] = useState(1);
  const [favorites, setFavorites] = useState<number[]>([]);

  const { data: products = [], isLoading: productsLoading } = useGetProductsQuery({
    search: search || undefined,
    categoryId,
    page,
    pageSize: 12,
  });

  const { data: categories = [] } = useGetCategoriesQuery();

  const handleSearchSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    setPage(1);
  };

  const toggleFavorite = (productId: number) => {
    setFavorites(prev => 
      prev.includes(productId) 
        ? prev.filter(id => id !== productId)
        : [...prev, productId]
    );
  };

  const formatPrice = (price: number) => {
    return new Intl.NumberFormat('en-US', {
      style: 'currency',
      currency: 'USD',
    }).format(price);
  };

  return (
    <Container maxWidth=\"lg\">
      <Box sx={{ mt: 4, mb: 4 }}>
        <Typography variant=\"h4\" component=\"h1\" gutterBottom>
          Livestock Marketplace
        </Typography>
        <Typography variant=\"subtitle1\" color=\"text.secondary\" gutterBottom>
          Find the perfect livestock for your needs
        </Typography>

        {/* Search and Filter Section */}
        <Card sx={{ p: 3, mb: 4 }}>
          <Box component=\"form\" onSubmit={handleSearchSubmit}>
            <Grid container spacing={2} alignItems=\"center\">
              <Grid item xs={12} md={6}>
                <TextField
                  fullWidth
                  placeholder=\"Search for goats, sheep, cattle...\"
                  value={search}
                  onChange={(e) => setSearch(e.target.value)}
                  InputProps={{
                    startAdornment: <Search sx={{ mr: 1, color: 'text.secondary' }} />,
                  }}
                />
              </Grid>
              <Grid item xs={12} md={4}>
                <FormControl fullWidth>
                  <InputLabel>Category</InputLabel>
                  <Select
                    value={categoryId || ''}
                    label=\"Category\"
                    onChange={(e) => setCategoryId(e.target.value ? Number(e.target.value) : undefined)}
                  >
                    <MenuItem value=\"\">All Categories</MenuItem>
                    {categories.map((category: Category) => (
                      <MenuItem key={category.id} value={category.id}>
                        {category.name}
                      </MenuItem>
                    ))}
                  </Select>
                </FormControl>
              </Grid>
              <Grid item xs={12} md={2}>
                <Button
                  type=\"submit\"
                  variant=\"contained\"
                  fullWidth
                  startIcon={<FilterList />}
                >
                  Search
                </Button>
              </Grid>
            </Grid>
          </Box>
        </Card>

        {/* Products Grid */}
        {productsLoading ? (
          <Box sx={{ textAlign: 'center', py: 4 }}>
            <Typography>Loading products...</Typography>
          </Box>
        ) : products.length === 0 ? (
          <Box sx={{ textAlign: 'center', py: 4 }}>
            <Typography variant=\"h6\" color=\"text.secondary\">
              No products found
            </Typography>
            <Typography color=\"text.secondary\">
              Try adjusting your search criteria
            </Typography>
          </Box>
        ) : (
          <>
            <Grid container spacing={3}>
              {products.map((product: Product) => (
                <Grid item xs={12} sm={6} md={4} key={product.id}>
                  <Card sx={{ height: '100%', display: 'flex', flexDirection: 'column' }}>
                    <CardMedia
                      component=\"img\"
                      height=\"200\"
                      image={
                        product.images?.find(img => img.isPrimary)?.imageUrl ||
                        product.images?.[0]?.imageUrl ||
                        '/placeholder-livestock.jpg'
                      }
                      alt={product.title}
                      sx={{ objectFit: 'cover' }}
                    />
                    <CardContent sx={{ flexGrow: 1 }}>
                      <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', mb: 1 }}>
                        <Typography variant=\"h6\" component=\"h2\" sx={{ flexGrow: 1 }}>
                          {product.title}
                        </Typography>
                        <IconButton
                          size=\"small\"
                          onClick={() => toggleFavorite(product.id)}
                          color={favorites.includes(product.id) ? 'error' : 'default'}
                        >
                          {favorites.includes(product.id) ? <Favorite /> : <FavoriteBorder />}
                        </IconButton>
                      </Box>
                      
                      <Typography variant=\"h5\" color=\"primary\" gutterBottom>
                        {formatPrice(product.price)}
                      </Typography>
                      
                      <Box sx={{ display: 'flex', gap: 1, mb: 2, flexWrap: 'wrap' }}>
                        <Chip 
                          icon={<Pets />} 
                          label={product.category.name} 
                          size=\"small\" 
                          color=\"primary\" 
                          variant=\"outlined\" 
                        />
                        {product.breed && (
                          <Chip label={product.breed} size=\"small\" variant=\"outlined\" />
                        )}
                        {product.age && (
                          <Chip label={`${product.age} months`} size=\"small\" variant=\"outlined\" />
                        )}
                      </Box>
                      
                      <Typography 
                        variant=\"body2\" 
                        color=\"text.secondary\" 
                        sx={{ 
                          mb: 2,
                          display: '-webkit-box',
                          WebkitLineClamp: 2,
                          WebkitBoxOrient: 'vertical',
                          overflow: 'hidden',
                        }}
                      >
                        {product.description}
                      </Typography>
                      
                      {product.location && (
                        <Box sx={{ display: 'flex', alignItems: 'center', mb: 2 }}>
                          <LocationOn sx={{ fontSize: 16, mr: 0.5, color: 'text.secondary' }} />
                          <Typography variant=\"body2\" color=\"text.secondary\">
                            {product.location}
                          </Typography>
                        </Box>
                      )}
                      
                      <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                        <Typography variant=\"body2\" color=\"text.secondary\">
                          By {product.seller.firstName} {product.seller.lastName}
                        </Typography>
                        <Button variant=\"contained\" size=\"small\">
                          View Details
                        </Button>
                      </Box>
                    </CardContent>
                  </Card>
                </Grid>
              ))}
            </Grid>
            
            {/* Pagination */}
            <Box sx={{ display: 'flex', justifyContent: 'center', mt: 4 }}>
              <Pagination
                count={10} // TODO: Calculate from total results
                page={page}
                onChange={(e, value) => setPage(value)}
                color=\"primary\"
              />
            </Box>
          </>
        )}
      </Box>
    </Container>
  );
};

export default ProductList;