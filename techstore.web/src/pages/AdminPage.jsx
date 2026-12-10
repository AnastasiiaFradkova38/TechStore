import { useEffect, useState } from 'react';
import { productsApi } from '../api/productsApi';

const EMPTY_FORM = {
  name: '',
  category: '',
  brand: '',
  price: '',
  stock: '',
  imageUrl: '',
};

export default function AdminPage() {
  const [products, setProducts] = useState([]);
  const [editingId, setEditingId] = useState(null);
  const [form, setForm] = useState(EMPTY_FORM);
  const [attributes, setAttributes] = useState([{ key: '', value: '' }]);

  const loadProducts = async () => {
    const res = await productsApi.getProducts({ page: 1, pageSize: 50 });
    setProducts(res.items);
  };

  useEffect(() => {
    loadProducts();
  }, []);

  const resetForm = () => {
    setEditingId(null);
    setForm(EMPTY_FORM);
    setAttributes([{ key: '', value: '' }]);
  };

  const handleEdit = (product) => {
    setEditingId(product.id);
    setForm({
      name: product.name,
      category: product.category,
      brand: product.brand,
      price: String(product.price),
      stock: String(product.stock),
      imageUrl: product.imageUrl || '',
    });

    const entries = Object.entries(product.attributes || {}).map(([key, value]) => ({
      key,
      value: String(value),
    }));
    setAttributes(entries.length > 0 ? entries : [{ key: '', value: '' }]);
  };

  const handleAttrChange = (index, field, value) => {
    setAttributes((prev) =>
      prev.map((row, i) => (i === index ? { ...row, [field]: value } : row))
    );
  };

  const addAttrRow = () => setAttributes((prev) => [...prev, { key: '', value: '' }]);

  const removeAttrRow = (index) =>
    setAttributes((prev) => prev.filter((_, i) => i !== index));

  const parseValue = (val) => {
    const trimmed = val.trim();
    if (trimmed === 'true') return true;
    if (trimmed === 'false') return false;
    if (trimmed !== '' && !Number.isNaN(Number(trimmed))) return Number(trimmed);
    return trimmed;
  };

  const handleSubmit = async (e) => {
    e.preventDefault();

    const attrsObj = {};
    attributes.forEach(({ key, value }) => {
      if (key.trim()) {
        attrsObj[key.trim()] = parseValue(value);
      }
    });

    const dto = {
      name: form.name,
      category: form.category,
      brand: form.brand,
      price: Number(form.price),
      stock: Number(form.stock),
      imageUrl: form.imageUrl || null,
      attributes: attrsObj,
    };

    if (editingId) {
      await productsApi.update(editingId, dto);
    } else {
      await productsApi.create(dto);
    }

    resetForm();
    await loadProducts();
  };

  const handleDelete = async (id) => {
    if (!confirm('Delete this product?')) return;
    await productsApi.delete(id);
    await loadProducts();
  };

  return (
    <div className="stack">
      <div className="panel stack">
        <h2>{editingId ? 'Edit Product' : 'Add New Product'}</h2>

        <form onSubmit={handleSubmit} className="stack">
          <div className="form-grid">
            <input
              placeholder="Product Name"
              value={form.name}
              onChange={(e) => setForm({ ...form, name: e.target.value })}
              required
            />
            <input
              placeholder="Category (Laptops, Smartphones...)"
              value={form.category}
              onChange={(e) => setForm({ ...form, category: e.target.value })}
              required
            />
            <input
              placeholder="Brand (Apple, Sony...)"
              value={form.brand}
              onChange={(e) => setForm({ ...form, brand: e.target.value })}
              required
            />
            <input
              type="number"
              step="0.01"
              placeholder="Price ($)"
              value={form.price}
              onChange={(e) => setForm({ ...form, price: e.target.value })}
              required
            />
            <input
              type="number"
              placeholder="Stock Quantity"
              value={form.stock}
              onChange={(e) => setForm({ ...form, stock: e.target.value })}
              required
            />
            <input
              placeholder="Image URL (optional)"
              value={form.imageUrl}
              onChange={(e) => setForm({ ...form, imageUrl: e.target.value })}
            />
          </div>

          <div>
            <h4 style={{ marginBottom: '8px' }}>Dynamic Attributes (MongoDB)</h4>
            {attributes.map((attr, idx) => (
              <div key={idx} className="attr-row">
                <input
                  placeholder="Key (e.g. RAM)"
                  value={attr.key}
                  onChange={(e) => handleAttrChange(idx, 'key', e.target.value)}
                />
                <input
                  placeholder="Value (e.g. 16 GB)"
                  value={attr.value}
                  onChange={(e) => handleAttrChange(idx, 'value', e.target.value)}
                />
                <button
                  type="button"
                  className="btn-danger"
                  onClick={() => removeAttrRow(idx)}
                >
                  ×
                </button>
              </div>
            ))}
            <button type="button" className="btn-secondary" onClick={addAttrRow}>
              + Add Attribute
            </button>
          </div>

          <div className="row">
            <button type="submit">
              {editingId ? 'Save Changes' : 'Create Product'}
            </button>
            {editingId && (
              <button type="button" className="btn-secondary" onClick={resetForm}>
                Cancel
              </button>
            )}
          </div>
        </form>
      </div>

      <div className="panel">
        <h3 style={{ marginBottom: '12px' }}>All Products ({products.length})</h3>
        <table>
          <thead>
            <tr>
              <th>Name</th>
              <th>Category</th>
              <th>Brand</th>
              <th>Price</th>
              <th>Stock</th>
              <th>Actions</th>
            </tr>
          </thead>
          <tbody>
            {products.map((p) => (
              <tr key={p.id}>
                <td>{p.name}</td>
                <td>{p.category}</td>
                <td>{p.brand}</td>
                <td>${p.price.toFixed(2)}</td>
                <td>{p.stock}</td>
                <td className="row">
                  <button className="btn-secondary" onClick={() => handleEdit(p)}>
                    Edit
                  </button>
                  <button className="btn-danger" onClick={() => handleDelete(p.id)}>
                    Delete
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
}