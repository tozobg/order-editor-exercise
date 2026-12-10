import type { Customer } from './customer.types';

export interface OrderItem {
  productId: string;
  productName: string;
  quantity: number;
  unitPriceInCents: number;
  lineTotalInCents: number;
}

export interface Order {
  id: string;
  orderDate: string;
  customer: Customer;
  items: OrderItem[];
  totalInCents: number;
}

export interface OrderItemInput {
  productId: string;
  quantity: number;
}

export interface UpdateOrderRequest {
  items: OrderItemInput[];
}