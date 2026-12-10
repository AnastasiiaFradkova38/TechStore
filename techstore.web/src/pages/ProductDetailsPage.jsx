import { useEffect, useState } from 'react';
import { useParams, Link } from 'react-router-dom';
import { productsApi } from '../api/productsApi';
import { cartApi } from '../api/cartApi';

export default function ProductDetailsPage({ onCartChange }) {
  const { id } = useParams();
  const [product, setProduct] = useState(null);
  const [reviewForm, setReviewForm] = useState({ author: '', rating: 5, comment: '' });

  const loadProduct = async () => {
    try {
      const data = await productsApi.getById(id);
      setProduct(data);
    } catch (err) {
      console.error('Failed to load product:', err);
    }
  };

  useEffect(() => {
    loadProduct();
  }, [id]);

  const handleAddToCart = async () => {
    await cartApi.addItem(product.id, 1);
    onCartChange();
  };

  const handleReviewSubmit = async (e) => {
    e.preventDefault();
    if (!reviewForm.author.trim() || !reviewForm.comment.trim()) return;

    await productsApi.addReview(product.id, {
      ...reviewForm,
      rating: Number(reviewForm.rating),
    });
    setReviewForm({ author: '', rating: 5, comment: '' });
    // Re-fetch to verify Redis cache invalidation
    await loadProduct();
  };

  if (!product) return <p>Loading product...</p>;

  const attributeEntries = Object.entries(product.attributes || {});

  return (
    <div className="stack">
      <Link to="/" className="muted">← Back to Catalog</Link>

      <div className="panel" style={{ display: 'grid', gridTemplateColumns: '320px 1fr', gap: '24px' }}>
        {product.imageUrl ? (
          <img src={product.imageUrl} alt={product.name} style={{ width: '100%', borderRadius: '8px' }} />
        ) : (
          <div style={{ height: '240px', background: '#f3f4f6', display: 'grid', placeItems: 'center' }}>
            No image
          </div>
        )}

        <div className="stack">
          <div className="muted">{product.category} • {product.brand}</div>
          <h1>{product.name}</h1>
          <div className="price">${product.price.toFixed(2)}</div>
          <div>Rating: ★ {product.averageRating.toFixed(1)} • In stock: {product.stock}</div>

          <div>
            <button disabled={product.stock <= 0} onClick={handleAddToCart}>
              Add to Cart
            </button>
          </div>

          {/* Dynamic attributes from MongoDB */}
          <div>
            <h3 style={{ marginBottom: '8px' }}>Specifications</h3>
            {attributeEntries.length === 0 ? (
              <p className="muted">No specifications provided.</p>
            ) : (
              <table>
                <tbody>
                  {attributeEntries.map(([key, value]) => (
                    <tr key={key}>
                      <th style={{ width: '40%' }}>{key}</th>
                      <td>{String(value)}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            )}
          </div>
        </div>
      </div>

      {/* Reviews */}
      <div className="panel stack">
        <h3>Reviews ({product.reviews?.length || 0})</h3>

        <form onSubmit={handleReviewSubmit} className="stack" style={{ maxWidth: '500px' }}>
          <div className="row">
            <input
              type="text"
              placeholder="Your name"
              value={reviewForm.author}
              onChange={(e) => setReviewForm({ ...reviewForm, author: e.target.value })}
              required
            />
            <select
              style={{ width: '140px' }}
              value={reviewForm.rating}
              onChange={(e) => setReviewForm({ ...reviewForm, rating: e.target.value })}
            >
              {[5, 4, 3, 2, 1].map((r) => (
                <option key={r} value={r}>★ {r}</option>
              ))}
            </select>
          </div>
          <textarea
            rows={3}
            placeholder="Your comment..."
            value={reviewForm.comment}
            onChange={(e) => setReviewForm({ ...reviewForm, comment: e.target.value })}
            required
          />
          <div>
            <button type="submit">Submit Review</button>
          </div>
        </form>

        {product.reviews?.length === 0 ? (
          <p className="muted">No reviews yet.</p>
        ) : (
          product.reviews.map((rev, idx) => (
            <div key={idx} style={{ borderTop: '1px solid #e5e7eb', paddingTop: '10px' }}>
              <strong>{rev.author}</strong> — ★ {rev.rating}
              <p>{rev.comment}</p>
            </div>
          ))
        )}
      </div>
    </div>
  );
}