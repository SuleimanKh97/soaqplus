import React, { useState, useEffect, useCallback } from 'react';
import {
  Box,
  Container,
  Typography,
  TextField,
  InputAdornment,
  Button,
  Tabs,
  Tab,
  Paper,
  Accordion,
  AccordionSummary,
  AccordionDetails,
  FormControl,
  InputLabel,
  Select,
  MenuItem,
  Slider,
  FormControlLabel,
  Checkbox,
  Chip,
  Grid,
  Card,
  CardMedia,
  CardContent,
  CardActions,
  Pagination,
  CircularProgress,
  Alert,
  Autocomplete,
  Divider,
} from '@mui/material';
import {
  Search as SearchIcon,
  FilterList as FilterIcon,
  ExpandMore as ExpandMoreIcon,
  Clear as ClearIcon,
  TrendingUp,
  Schedule,
} from '@mui/icons-material';
import { useDebounce } from 'use-debounce';
import {
  useSearchProductsQuery,
  useSearchAuctionsQuery,
  useGetAvailableFiltersQuery,
  useGetSearchSuggestionsQuery,
  useGetTrendingProductsQuery,
  useGetRecentProductsQuery,
  ProductSearchCriteria,
  AuctionSearchCriteria,
  Product,
  Auction,
  ProductSearchFilters,
  useLazyGetSearchSuggestionsQuery,
} from '../../services/searchApi';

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
      id={`search-tabpanel-${index}`}
      aria-labelledby={`search-tab-${index}`}
      {...other}
    >
      {value === index && <Box sx={{ py: 3 }}>{children}</Box>}
    </div>
  );
}

const SearchPage: React.FC = () => {
  const [tabValue, setTabValue] = useState(0);
  const [searchQuery, setSearchQuery] = useState('');
  const [debouncedSearchQuery] = useDebounce(searchQuery, 300);
  const [showFilters, setShowFilters] = useState(false);

  // Product search state
  const [productCriteria, setProductCriteria] = useState<ProductSearchCriteria>({
    page: 1,
    pageSize: 12,
    sortBy: 'CreatedAt',
    sortOrder: 'desc',
  });

  // Auction search state
  const [auctionCriteria, setAuctionCriteria] = useState<AuctionSearchCriteria>({
    page: 1,
    pageSize: 12,
    sortBy: 'StartTime',
    sortOrder: 'asc',
  });

  // Search suggestions
  const [suggestionInput, setSuggestionInput] = useState('');
  const [triggerSuggestions] = useLazyGetSearchSuggestionsQuery();
  const [suggestions, setSuggestions] = useState<string[]>([]);

  // API calls
  const { data: availableFilters } = useGetAvailableFiltersQuery();
  const { data: trendingProducts } = useGetTrendingProductsQuery(6);
  const { data: recentProducts } = useGetRecentProductsQuery(6);

  const {
    data: productResults,
    isLoading: isLoadingProducts,
    error: productError,
  } = useSearchProductsQuery(productCriteria, {
    skip: !debouncedSearchQuery && !productCriteria.categoryId,
  });

  const {
    data: auctionResults,
    isLoading: isLoadingAuctions,
    error: auctionError,
  } = useSearchAuctionsQuery(auctionCriteria, {
    skip: !debouncedSearchQuery && !auctionCriteria.categoryId,
  });

  useEffect(() => {
    if (debouncedSearchQuery) {
      setProductCriteria(prev => ({ ...prev, query: debouncedSearchQuery, page: 1 }));
      setAuctionCriteria(prev => ({ ...prev, query: debouncedSearchQuery, page: 1 }));
    }
  }, [debouncedSearchQuery]);

  const handleTabChange = (event: React.SyntheticEvent, newValue: number) => {
    setTabValue(newValue);
  };

  const handleSearchInputChange = useCallback(async (value: string) => {
    setSuggestionInput(value);
    if (value.length > 1) {
      try {
        const result = await triggerSuggestions({ query: value, limit: 5 });
        if (result.data) {
          setSuggestions(result.data);
        }
      } catch (error) {
        console.error('Error fetching suggestions:', error);
      }
    } else {
      setSuggestions([]);
    }
  }, [triggerSuggestions]);

  const handleProductFilterChange = (updates: Partial<ProductSearchCriteria>) => {
    setProductCriteria(prev => ({ ...prev, ...updates, page: 1 }));
  };

  const handleAuctionFilterChange = (updates: Partial<AuctionSearchCriteria>) => {
    setAuctionCriteria(prev => ({ ...prev, ...updates, page: 1 }));
  };

  const clearFilters = () => {
    if (tabValue === 0) {
      setProductCriteria({
        query: searchQuery,
        page: 1,
        pageSize: 12,
        sortBy: 'CreatedAt',
        sortOrder: 'desc',
      });
    } else {
      setAuctionCriteria({
        query: searchQuery,
        page: 1,
        pageSize: 12,
        sortBy: 'StartTime',
        sortOrder: 'asc',
      });
    }
  };

  const formatPrice = (price: number) => {
    return new Intl.NumberFormat('en-US', {
      style: 'currency',
      currency: 'USD',
    }).format(price);
  };

  const formatDate = (dateString: string) => {
    return new Date(dateString).toLocaleDateString();
  };

  return (
    <Container maxWidth="xl">
      <Box sx={{ py: 3 }}>
        {/* Search Header */}
        <Typography variant="h4" component="h1" gutterBottom>
          Search Livestock & Auctions
        </Typography>

        {/* Search Input */}
        <Box sx={{ mb: 3 }}>
          <Autocomplete
            freeSolo
            options={suggestions}
            inputValue={suggestionInput}
            onInputChange={(event, newInputValue) => {
              handleSearchInputChange(newInputValue);
              setSearchQuery(newInputValue);
            }}
            renderInput={(params) => (
              <TextField
                {...params}
                fullWidth
                placeholder="Search for livestock, breeds, or auctions..."
                InputProps={{
                  ...params.InputProps,
                  startAdornment: (
                    <InputAdornment position="start">
                      <SearchIcon />
                    </InputAdornment>
                  ),
                  endAdornment: (
                    <InputAdornment position="end">
                      <Button
                        variant="outlined"
                        startIcon={<FilterIcon />}
                        onClick={() => setShowFilters(!showFilters)}
                        sx={{ ml: 1 }}
                      >
                        Filters
                      </Button>
                    </InputAdornment>
                  ),
                }}
              />
            )}
          />
        </Box>

        {/* Search Tabs */}
        <Box sx={{ borderBottom: 1, borderColor: 'divider', mb: 2 }}>
          <Tabs value={tabValue} onChange={handleTabChange}>
            <Tab label={`Products ${productResults ? `(${productResults.totalCount})` : ''}`} />
            <Tab label={`Auctions ${auctionResults ? `(${auctionResults.totalCount})` : ''}`} />
          </Tabs>
        </Box>

        <Box display="flex" gap={3}>
          {/* Filters Sidebar */}
          {showFilters && (
            <Box sx={{ width: 300, flexShrink: 0 }}>
              <Paper sx={{ p: 2, mb: 2 }}>
                <Box display="flex" justifyContent="space-between" alignItems="center" mb={2}>
                  <Typography variant="h6">Filters</Typography>
                  <Button
                    size="small"
                    startIcon={<ClearIcon />}
                    onClick={clearFilters}
                  >
                    Clear All
                  </Button>
                </Box>

                {tabValue === 0 && availableFilters && (
                  // Product Filters
                  <>
                    {/* Category Filter */}
                    <Accordion>
                      <AccordionSummary expandIcon={<ExpandMoreIcon />}>
                        <Typography>Category</Typography>
                      </AccordionSummary>
                      <AccordionDetails>
                        <FormControl fullWidth>
                          <Select
                            value={productCriteria.categoryId || ''}
                            onChange={(e) => handleProductFilterChange({
                              categoryId: e.target.value ? Number(e.target.value) : undefined
                            })}
                          >
                            <MenuItem value="">All Categories</MenuItem>
                            {availableFilters.categories.map((category) => (
                              <MenuItem key={category.id} value={category.id}>
                                {category.name} ({category.productCount})
                              </MenuItem>
                            ))}
                          </Select>
                        </FormControl>
                      </AccordionDetails>
                    </Accordion>

                    {/* Price Range Filter */}
                    <Accordion>
                      <AccordionSummary expandIcon={<ExpandMoreIcon />}>
                        <Typography>Price Range</Typography>
                      </AccordionSummary>
                      <AccordionDetails>
                        <Box sx={{ px: 2 }}>
                          <Slider
                            value={[
                              productCriteria.minPrice || availableFilters.priceRange.minPrice,
                              productCriteria.maxPrice || availableFilters.priceRange.maxPrice
                            ]}
                            onChange={(_, newValue) => {
                              const [min, max] = newValue as number[];
                              handleProductFilterChange({ minPrice: min, maxPrice: max });
                            }}
                            valueLabelDisplay="auto"
                            min={availableFilters.priceRange.minPrice}
                            max={availableFilters.priceRange.maxPrice}
                            valueLabelFormat={(value) => `$${value}`}
                          />
                          <Box display="flex" justifyContent="space-between">
                            <Typography variant="body2">
                              ${availableFilters.priceRange.minPrice}
                            </Typography>
                            <Typography variant="body2">
                              ${availableFilters.priceRange.maxPrice}
                            </Typography>
                          </Box>
                        </Box>
                      </AccordionDetails>
                    </Accordion>

                    {/* Age Range Filter */}
                    <Accordion>
                      <AccordionSummary expandIcon={<ExpandMoreIcon />}>
                        <Typography>Age (months)</Typography>
                      </AccordionSummary>
                      <AccordionDetails>
                        <Box sx={{ px: 2 }}>
                          <Slider
                            value={[
                              productCriteria.minAge || availableFilters.ageRange.minAge,
                              productCriteria.maxAge || availableFilters.ageRange.maxAge
                            ]}
                            onChange={(_, newValue) => {
                              const [min, max] = newValue as number[];
                              handleProductFilterChange({ minAge: min, maxAge: max });
                            }}
                            valueLabelDisplay="auto"
                            min={availableFilters.ageRange.minAge}
                            max={availableFilters.ageRange.maxAge}
                          />
                        </Box>
                      </AccordionDetails>
                    </Accordion>

                    {/* Breed Filter */}
                    {availableFilters.breeds.length > 0 && (
                      <Accordion>
                        <AccordionSummary expandIcon={<ExpandMoreIcon />}>
                          <Typography>Breed</Typography>
                        </AccordionSummary>
                        <AccordionDetails>
                          <FormControl fullWidth>
                            <Select
                              value={productCriteria.breed || ''}
                              onChange={(e) => handleProductFilterChange({ breed: e.target.value })}
                            >
                              <MenuItem value="">All Breeds</MenuItem>
                              {availableFilters.breeds.map((breed) => (
                                <MenuItem key={breed} value={breed}>
                                  {breed}
                                </MenuItem>
                              ))}
                            </Select>
                          </FormControl>
                        </AccordionDetails>
                      </Accordion>
                    )}

                    {/* Media Filters */}
                    <Accordion>
                      <AccordionSummary expandIcon={<ExpandMoreIcon />}>
                        <Typography>Media</Typography>
                      </AccordionSummary>
                      <AccordionDetails>
                        <FormControlLabel
                          control={
                            <Checkbox
                              checked={productCriteria.hasImages || false}
                              onChange={(e) => handleProductFilterChange({ hasImages: e.target.checked })}
                            />
                          }
                          label="Has Images"
                        />
                        <FormControlLabel
                          control={
                            <Checkbox
                              checked={productCriteria.hasVideos || false}
                              onChange={(e) => handleProductFilterChange({ hasVideos: e.target.checked })}
                            />
                          }
                          label="Has Videos"
                        />
                      </AccordionDetails>
                    </Accordion>
                  </>
                )}

                {tabValue === 1 && (
                  // Auction Filters
                  <>
                    <Accordion>
                      <AccordionSummary expandIcon={<ExpandMoreIcon />}>
                        <Typography>Status</Typography>
                      </AccordionSummary>
                      <AccordionDetails>
                        <FormControl fullWidth>
                          <Select
                            value={auctionCriteria.status || ''}
                            onChange={(e) => handleAuctionFilterChange({ status: e.target.value })}
                          >
                            <MenuItem value="">All Statuses</MenuItem>
                            <MenuItem value="Pending">Pending</MenuItem>
                            <MenuItem value="Active">Active</MenuItem>
                            <MenuItem value="Completed">Completed</MenuItem>
                            <MenuItem value="Cancelled">Cancelled</MenuItem>
                          </Select>
                        </FormControl>
                      </AccordionDetails>
                    </Accordion>
                  </>
                )}

                {/* Sort Options */}
                <Accordion>
                  <AccordionSummary expandIcon={<ExpandMoreIcon />}>
                    <Typography>Sort By</Typography>
                  </AccordionSummary>
                  <AccordionDetails>
                    <FormControl fullWidth sx={{ mb: 2 }}>
                      <InputLabel>Sort Field</InputLabel>
                      <Select
                        value={tabValue === 0 ? (productCriteria.sortBy || 'CreatedAt') : (auctionCriteria.sortBy || 'StartTime')}
                        onChange={(e) => {
                          if (tabValue === 0) {
                            handleProductFilterChange({ sortBy: e.target.value });
                          } else {
                            handleAuctionFilterChange({ sortBy: e.target.value });
                          }
                        }}
                        label="Sort Field"
                      >
                        {tabValue === 0 ? (
                          <>
                            <MenuItem value="CreatedAt">Date Added</MenuItem>
                            <MenuItem value="Price">Price</MenuItem>
                            <MenuItem value="Title">Title</MenuItem>
                            <MenuItem value="Age">Age</MenuItem>
                          </>
                        ) : (
                          <>
                            <MenuItem value="StartTime">Start Time</MenuItem>
                            <MenuItem value="EndTime">End Time</MenuItem>
                            <MenuItem value="StartingPrice">Starting Price</MenuItem>
                            <MenuItem value="Title">Title</MenuItem>
                          </>
                        )}
                      </Select>
                    </FormControl>
                    <FormControl fullWidth>
                      <InputLabel>Order</InputLabel>
                      <Select
                        value={tabValue === 0 ? (productCriteria.sortOrder || 'desc') : (auctionCriteria.sortOrder || 'asc')}
                        onChange={(e) => {
                          if (tabValue === 0) {
                            handleProductFilterChange({ sortOrder: e.target.value });
                          } else {
                            handleAuctionFilterChange({ sortOrder: e.target.value });
                          }
                        }}
                        label="Order"
                      >
                        <MenuItem value="asc">Ascending</MenuItem>
                        <MenuItem value="desc">Descending</MenuItem>
                      </Select>
                    </FormControl>
                  </AccordionDetails>
                </Accordion>
              </Paper>
            </Box>
          )}

          {/* Main Content */}
          <Box sx={{ flexGrow: 1 }}>
            {/* No Search Query - Show Trending and Recent */}
            {!debouncedSearchQuery && (
              <Box>
                {/* Trending Products */}
                {trendingProducts && trendingProducts.length > 0 && (
                  <Box sx={{ mb: 4 }}>
                    <Typography variant="h5" gutterBottom sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
                      <TrendingUp /> Trending Products
                    </Typography>
                    <Box
                      sx={{
                        display: 'grid',
                        gridTemplateColumns: {
                          xs: '1fr',
                          sm: 'repeat(2, 1fr)',
                          md: 'repeat(3, 1fr)',
                        },
                        gap: 2,
                      }}
                    >
                      {trendingProducts.map((product) => (
                        <Card key={product.id}>
                            {product.images && product.images.length > 0 && (
                              <CardMedia
                                component="img"
                                height="200"
                                image={product.images.find(img => img.isPrimary)?.imageUrl || product.images[0].imageUrl}
                                alt={product.title}
                              />
                            )}
                            <CardContent>
                              <Typography gutterBottom variant="h6" component="div" noWrap>
                                {product.title}
                              </Typography>
                              <Typography variant="body2" color="text.secondary">
                                {product.breed} • {product.age} months
                              </Typography>
                              <Typography variant="h6" color="primary">
                                {formatPrice(product.price)}
                              </Typography>
                            </CardContent>
                          </Card>
                        ))}
                    </Box>
                  </Box>
                )}

                {/* Recent Products */}
                {recentProducts && recentProducts.length > 0 && (
                  <Box>
                    <Typography variant="h5" gutterBottom sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
                      <Schedule /> Recently Added
                    </Typography>
                    <Box
                      sx={{
                        display: 'grid',
                        gridTemplateColumns: {
                          xs: '1fr',
                          sm: 'repeat(2, 1fr)',
                          md: 'repeat(3, 1fr)',
                        },
                        gap: 2,
                      }}
                    >
                      {recentProducts.map((product) => (
                        <Card key={product.id}>
                            {product.images && product.images.length > 0 && (
                              <CardMedia
                                component="img"
                                height="200"
                                image={product.images.find(img => img.isPrimary)?.imageUrl || product.images[0].imageUrl}
                                alt={product.title}
                              />
                            )}
                            <CardContent>
                              <Typography gutterBottom variant="h6" component="div" noWrap>
                                {product.title}
                              </Typography>
                              <Typography variant="body2" color="text.secondary">
                                {product.breed} • {product.age} months
                              </Typography>
                              <Typography variant="h6" color="primary">
                                {formatPrice(product.price)}
                              </Typography>
                              <Typography variant="body2" color="text.secondary">
                                Added {formatDate(product.createdAt)}
                              </Typography>
                            </CardContent>
                          </Card>
                        ))}
                    </Box>
                  </Box>
                )}
              </Box>
            )}

            {/* Search Results */}
            {debouncedSearchQuery && (
              <>
                <TabPanel value={tabValue} index={0}>
                  {/* Product Results */}
                  {isLoadingProducts ? (
                    <Box display="flex" justifyContent="center" p={4}>
                      <CircularProgress />
                    </Box>
                  ) : productError ? (
                    <Alert severity="error">Error loading products. Please try again.</Alert>
                  ) : productResults && productResults.items.length > 0 ? (
                    <>
                      <Typography variant="h6" gutterBottom>
                        {productResults.totalCount} products found
                      </Typography>
                      <Box
                        sx={{
                          display: 'grid',
                          gridTemplateColumns: {
                            xs: '1fr',
                            sm: 'repeat(2, 1fr)',
                            md: 'repeat(3, 1fr)',
                          },
                          gap: 2,
                        }}
                      >
                        {productResults.items.map((product) => (
                          <Card key={product.id}>
                              {product.images && product.images.length > 0 && (
                                <CardMedia
                                  component="img"
                                  height="200"
                                  image={product.images.find(img => img.isPrimary)?.imageUrl || product.images[0].imageUrl}
                                  alt={product.title}
                                />
                              )}
                              <CardContent>
                                <Typography gutterBottom variant="h6" component="div" noWrap>
                                  {product.title}
                                </Typography>
                                <Typography variant="body2" color="text.secondary" sx={{ mb: 1 }}>
                                  {product.breed} • {product.age} months old
                                </Typography>
                                <Typography variant="body2" color="text.secondary" sx={{ mb: 1 }}>
                                  {product.location}
                                </Typography>
                                <Typography variant="h6" color="primary">
                                  {formatPrice(product.price)}
                                </Typography>
                                <Chip 
                                  label={product.healthStatus} 
                                  size="small" 
                                  color="success" 
                                  sx={{ mt: 1 }}
                                />
                              </CardContent>
                              <CardActions>
                                <Button size="small">View Details</Button>
                                <Button size="small">Contact Seller</Button>
                              </CardActions>
                            </Card>
                          ))}
                      </Box>
                      
                      {productResults.totalPages > 1 && (
                        <Box display="flex" justifyContent="center" mt={3}>
                          <Pagination
                            count={productResults.totalPages}
                            page={productCriteria.page || 1}
                            onChange={(_, page) => handleProductFilterChange({ page })}
                            color="primary"
                          />
                        </Box>
                      )}
                    </>
                  ) : (
                    <Alert severity="info">No products found matching your search criteria.</Alert>
                  )}
                </TabPanel>

                <TabPanel value={tabValue} index={1}>
                  {/* Auction Results */}
                  {isLoadingAuctions ? (
                    <Box display="flex" justifyContent="center" p={4}>
                      <CircularProgress />
                    </Box>
                  ) : auctionError ? (
                    <Alert severity="error">Error loading auctions. Please try again.</Alert>
                  ) : auctionResults && auctionResults.items.length > 0 ? (
                    <>
                      <Typography variant="h6" gutterBottom>
                        {auctionResults.totalCount} auctions found
                      </Typography>
                      <Box
                        sx={{
                          display: 'grid',
                          gridTemplateColumns: {
                            xs: '1fr',
                            sm: 'repeat(2, 1fr)',
                            md: 'repeat(3, 1fr)',
                          },
                          gap: 2,
                        }}
                      >
                        {auctionResults.items.map((auction) => (
                          <Card key={auction.id}>
                              {auction.product.images && auction.product.images.length > 0 && (
                                <CardMedia
                                  component="img"
                                  height="200"
                                  image={auction.product.images.find(img => img.isPrimary)?.imageUrl || auction.product.images[0].imageUrl}
                                  alt={auction.title}
                                />
                              )}
                              <CardContent>
                                <Typography gutterBottom variant="h6" component="div" noWrap>
                                  {auction.title}
                                </Typography>
                                <Typography variant="body2" color="text.secondary" sx={{ mb: 1 }}>
                                  {auction.product.breed} • {auction.product.age} months
                                </Typography>
                                <Typography variant="body2" color="text.secondary" sx={{ mb: 1 }}>
                                  Starting: {formatPrice(auction.startingPrice)}
                                </Typography>
                                {auction.currentHighestBid && (
                                  <Typography variant="h6" color="primary">
                                    Current Bid: {formatPrice(auction.currentHighestBid)}
                                  </Typography>
                                )}
                                <Typography variant="body2" color="text.secondary" sx={{ mt: 1 }}>
                                  Ends: {formatDate(auction.endTime)}
                                </Typography>
                                <Chip 
                                  label={auction.status} 
                                  size="small" 
                                  color={auction.status === 'Active' ? 'success' : 'default'}
                                  sx={{ mt: 1 }}
                                />
                              </CardContent>
                              <CardActions>
                                <Button size="small">View Auction</Button>
                                <Button size="small" disabled={auction.status !== 'Active'}>
                                  Place Bid
                                </Button>
                              </CardActions>
                            </Card>
                          ))}
                      </Box>
                      
                      {auctionResults.totalPages > 1 && (
                        <Box display="flex" justifyContent="center" mt={3}>
                          <Pagination
                            count={auctionResults.totalPages}
                            page={auctionCriteria.page || 1}
                            onChange={(_, page) => handleAuctionFilterChange({ page })}
                            color="primary"
                          />
                        </Box>
                      )}
                    </>
                  ) : (
                    <Alert severity="info">No auctions found matching your search criteria.</Alert>
                  )}
                </TabPanel>
              </>
            )}
          </Box>
        </Box>
      </Box>
    </Container>
  );
};

export default SearchPage;