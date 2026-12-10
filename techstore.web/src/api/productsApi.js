import { axiosClient } from './axiosClient';

export const productsApi = {
  async getProducts(filter = {}) {
    // Прибираємо порожні поля, щоб не ламати query-параметри в ASP.NET
    const params = Object.fromEntries(
      Object.entries(filter).filter(
        ([, value]) => value !== undefined && value !== '' && value !== null
      )
    );
    const { data } = await axiosClient.get('/products', { params });
    return data;
  },

  async getById(id) {
    const { data } = await axiosClient.get(`/products/${id}`);
    return data;
  },

  async create(dto) {
    const { data } = await axiosClient.post('/products', dto);
    return data;
  },

  async update(id, dto) {
    await axiosClient.put(`/products/${id}`, dto);
  },

  async delete(id) {
    await axiosClient.delete(`/products/${id}`);
  },

  async addReview(productId, dto) {
    await axiosClient.post(`/products/${productId}/reviews`, dto);
  },
};