import { useEffect, useState } from 'react';
import { productsApi } from '../api/productsApi';
import { cartApi } from '../api/cartApi';
import ProductCard from '../components/ProductCard';

const INITIAL_FILTER = {
  search: '',
  category: '',
  brand: '',
  minPrice: '',
  maxPrice: '',
  inStock: false,
  sortBy: 'newest',
  page: 1,
  pageSize: 6,
};

export default function CatalogPage({ onCartChange }) {
  const [filter, setFilter] = useState(INITIAL_FILTER);
  const [data, setData] = useState({ items: [], totalCount: 0, page: 1, totalPages: 1 });
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    const loadProducts = async () => {
      setLoading(true);
      try {
        const query = {
          ...filter,
          minPrice: filter.minPrice ? Number(filter.minPrice) : undefined,
          maxPrice: filter.maxPrice ? Number(filter.maxPrice) : undefined,
          inStock: filter.inStock ? true : undefined,
        };
        const result = await productsApi.getProducts(query);
        setData(result);
      } catch (err) {
        console.error('Failed to load products:', err);
      } finally {
        setLoading(false);
      }
    };

    loadProducts();
  }, [filter]);

  const updateFilter = (key, value) => {
    setFilter((prev) => ({
      ...prev,
      [key]: value,
      page: key === 'page' ? value : 1,
    }));
  };

  const handleAddToCart = async (productId) => {
    await cartApi.addItem(productId, 1);
    onCartChange();
  };

  return (
    <div className="catalog-layout">
      {/* Filters panel */}
      <aside className="panel filters-panel">
        <h3>Filters</h3>

        <input
          type="text"
          placeholder="Search by name or brand..."
          value={filter.search}
          onChange={(e) => updateFilter('search', e.target.value)}
        />

        <input
          type="text"
          placeholder="Category (e.g. Laptops)"
          value={filter.category}
          onChange={(e) => updateFilter('category', e.target.value)}
        />

        <input
          type="text"
          placeholder="Brand (e.g. Apple)"
          value={filter.brand}
          onChange={(e) => updateFilter('brand', e.target.value)}
        />

        <div className="row">
          <input
            type="number"
            placeholder="Min price"
            value={filter.minPrice}
            onChange={(e) => updateFilter('minPrice', e.target.value)}
          />
          <input
            type="number"
            placeholder="Max price"
            value={filter.maxPrice}
            onChange={(e) => updateFilter('maxPrice', e.target.value)}
          />
        </div>

        <label className="checkbox-row">
          <input
            type="checkbox"
            checked={filter.inStock}
            onChange={(e) => updateFilter('inStock', e.target.checked)}
          />
          In stock only
        </label>

        <button
          className="btn-secondary"
          onClick={() => setFilter(INITIAL_FILTER)}
        >
          Reset Filters
        </button>
      </aside>

      {/* Product list */}
      <section>
        <div className="toolbar">
          <span className="muted">Products found: {data.totalCount}</span>
          <select
            value={filter.sortBy}
            onChange={(e) => updateFilter('sortBy', e.target.value)}
          >
            <option value="newest">Newest first</option>
            <option value="price_asc">Price: Low to High</option>
            <option value="price_desc">Price: High to Low</option>
            <option value="rating_desc">Highest Rated</option>
          </select>
        </div>

        {loading ? (
          <p>Loading...</p>
        ) : data.items.length === 0 ? (
          <div className="panel">No products found matching your criteria.</div>
        ) : (
          <div className="product-grid">
            {data.items.map((product) => (
              <ProductCard
                key={product.id}
                product={product}
                onAddToCart={handleAddToCart}
              />
            ))}
          </div>
        )}

        {data.totalPages > 1 && (
          <div className="pagination">
            <button
              disabled={filter.page <= 1}
              onClick={() => updateFilter('page', filter.page - 1)}
            >
              Previous
            </button>
            <span>
              Page {data.page} of {data.totalPages}
            </span>
            <button
              disabled={filter.page >= data.totalPages}
              onClick={() => updateFilter('page', filter.page + 1)}
            >
              Next
            </button>
          </div>
        )}
      </section>
    </div>
  );
}