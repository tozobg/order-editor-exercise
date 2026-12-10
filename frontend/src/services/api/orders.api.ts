import apiClient from "./api-client";
import type {
  Order,
  UpdateOrderRequest,
} from "../../features/order-editor/types/order.types";

const ORDERS_ENDPOINT = "/orders";

export const getOrder = async (id: string): Promise<Order> => {
  const response = await apiClient.get<Order>(`${ORDERS_ENDPOINT}/${id}`);

  return response.data;
};

export const updateOrder = async (
  id: string,
  request: UpdateOrderRequest,
): Promise<Order> => {
  const response = await apiClient.put<Order>(
    `${ORDERS_ENDPOINT}/${id}`,
    request,
  );

  return response.data;
};
