import { Link } from 'react-router-dom';

export default function Navbar({ cartCount }) {
  return (
    <nav className="navbar">
      <Link to="/" className="navbar-brand">
        TechStore
      </Link>
      <div className="navbar-links">
        <Link to="/">Catalog</Link>
        <Link to="/admin">Admin Panel</Link>
        <Link to="/cart">
          Cart
          {cartCount > 0 && <span className="badge">{cartCount}</span>}
        </Link>
      </div>
    </nav>
  );
}