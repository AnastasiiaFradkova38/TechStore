import { useEffect, useState } from 'react';
import { BrowserRouter, Routes, Route } from 'react-router-dom';
import { cartApi } from './api/cartApi';
import Navbar from './components/Navbar';
import CatalogPage from './pages/CatalogPage';
import ProductDetailsPage from './pages/ProductDetailsPage';
import CartPage from './pages/CartPage';
import AdminPage from './pages/AdminPage';

export default function App() {
  const [cartCount, setCartCount] = useState(0);

  const refreshCartCount = async () => {
    try {
      const cart = await cartApi.getCart();
      const total = cart.items.reduce((sum, item) => sum + item.quantity, 0);
      setCartCount(total);
    } catch (err) {
      console.error('Failed to fetch cart count:', err);
    }
  };

  useEffect(() => {
    refreshCartCount();
  }, []);

  return (
    <BrowserRouter>
      <Navbar cartCount={cartCount} />
      <main className="container">
        <Routes>
          <Route path="/" element={<CatalogPage onCartChange={refreshCartCount} />} />
          <Route
            path="/products/:id"
            element={<ProductDetailsPage onCartChange={refreshCartCount} />}
          />
          <Route path="/cart" element={<CartPage onCartChange={refreshCartCount} />} />
          <Route path="/admin" element={<AdminPage />} />
        </Routes>
      </main>
    </BrowserRouter>
  );
}