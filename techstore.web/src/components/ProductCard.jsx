import { Link } from 'react-router-dom';

export default function ProductCard({ product, onAddToCart }) {
  return (
    <div className="card product-card">
      <Link to={`/products/${product.id}`}>
        {product.imageUrl ? (
          <img src={product.imageUrl} alt={product.name} className="product-img" />
        ) : (
          <div className="product-img" style={{ display: 'grid', placeItems: 'center', color: '#9ca3af' }}>
            No image
          </div>
        )}
      </Link>

      <div>
        <div className="muted">
          {product.category} • {product.brand}
        </div>
        <Link to={`/products/${product.id}`}>
          <h3 style={{ margin: '4px 0' }}>{product.name}</h3>
        </Link>
        <div className="muted">
          Rating: ★ {product.averageRating.toFixed(1)} ({product.reviews?.length || 0})
        </div>
      </div>

      <div className="row" style={{ justifyContent: 'space-between', marginTop: 'auto' }}>
        <div>
          <div className="price">${product.price.toFixed(2)}</div>
          <div className="muted">
            {product.stock > 0 ? `In stock: ${product.stock}` : 'Out of stock'}
          </div>
        </div>
        <button
          disabled={product.stock <= 0}
          onClick={() => onAddToCart(product.id)}
        >
          Add to Cart
        </button>
      </div>
    </div>
  );
}