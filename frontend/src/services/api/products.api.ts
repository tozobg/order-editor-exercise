import apiClient from './api-client';
import type { Product } from '../../features/order-editor/types/product.types';

const PRODUCTS_ENDPOINT = '/products';

export const getProducts = async (): Promise<Product[]> => {
  const response = await apiClient.get<Product[]>(PRODUCTS_ENDPOINT);

  return response.data;
};