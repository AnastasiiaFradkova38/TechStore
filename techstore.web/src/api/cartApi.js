import { axiosClient } from './axiosClient';

const CART_ID_KEY = 'techstore_cart_id';

export function getCartId() {
  let cartId = localStorage.getItem(CART_ID_KEY);
  if (!cartId) {
    cartId = crypto.randomUUID();
    localStorage.setItem(CART_ID_KEY, cartId);
  }
  return cartId;
}

export const cartApi = {
  async getCart() {
    const { data } = await axiosClient.get(`/cart/${getCartId()}`);
    return data;
  },

  async addItem(productId, quantity = 1) {
    const { data } = await axiosClient.post(`/cart/${getCartId()}/items`, {
      productId,
      quantity,
    });
    return data;
  },

  async removeItem(productId) {
    const { data } = await axiosClient.delete(
      `/cart/${getCartId()}/items/${productId}`
    );
    return data;
  },

  async clearCart() {
    await axiosClient.delete(`/cart/${getCartId()}`);
  },
};