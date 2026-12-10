import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { cartApi } from '../api/cartApi';

export default function CartPage({ onCartChange }) {
  const [cart, setCart] = useState(null);

  const loadCart = async () => {
    const data = await cartApi.getCart();
    setCart(data);
  };

  useEffect(() => {
    loadCart();
  }, []);

  const handleRemove = async (productId) => {
    const updated = await cartApi.removeItem(productId);
    setCart(updated);
    onCartChange();
  };

  const handleClear = async () => {
    await cartApi.clearCart();
    setCart({ ...cart, items: [], totalPrice: 0 });
    onCartChange();
  };

  if (!cart) return <p>Loading cart...</p>;

  return (
    <div className="panel stack">
      <div className="row" style={{ justifyContent: 'space-between' }}>
        <h2>Shopping Cart</h2>
        {cart.items.length > 0 && (
          <button className="btn-danger" onClick={handleClear}>
            Clear Cart
          </button>
        )}
      </div>

      {cart.items.length === 0 ? (
        <p className="muted">
          Your cart is empty. <Link to="/" style={{ color: '#2563eb' }}>Browse Catalog</Link>
        </p>
      ) : (
        <>
          <table>
            <thead>
              <tr>
                <th>Product</th>
                <th>Price</th>
                <th>Quantity</th>
                <th>Subtotal</th>
                <th></th>
              </tr>
            </thead>
            <tbody>
              {cart.items.map((item) => (
                <tr key={item.productId}>
                  <td>
                    <Link to={`/products/${item.productId}`}>{item.productName}</Link>
                  </td>
                  <td>${item.price.toFixed(2)}</td>
                  <td>{item.quantity}</td>
                  <td>${(item.price * item.quantity).toFixed(2)}</td>
                  <td>
                    <button
                      className="btn-danger"
                      onClick={() => handleRemove(item.productId)}
                    >
                      Remove
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>

          <div className="row" style={{ justifyContent: 'flex-end' }}>
            <div className="price">Total: ${cart.totalPrice.toFixed(2)}</div>
          </div>
        </>
      )}
    </div>
  );
}