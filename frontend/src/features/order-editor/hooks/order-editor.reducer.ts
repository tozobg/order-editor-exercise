import type { OrderItem } from "../types/order.types";
import type { Product } from "../types/product.types";

export interface OrderEditorState {
  items: OrderItem[];
}

export type OrderEditorAction =
  | { type: "initialize"; items: OrderItem[] }
  | { type: "add-product"; product: Product }
  | { type: "update-quantity"; productId: string; quantity: number }
  | { type: "remove-product"; productId: string }
  | { type: "mark-saved"; items: OrderItem[] };

export const initialOrderEditorState: OrderEditorState = {
  items: [],
};

export function orderEditorReducer(
  state: OrderEditorState,
  action: OrderEditorAction,
): OrderEditorState {
  switch (action.type) {
    case "initialize":
      return {
        items: action.items,
      };

    case "add-product": {
      const existingItem = state.items.find(
        (item) => item.productId === action.product.id,
      );

      if (existingItem) {
        return {
          items: state.items.map((item) =>
            item.productId === action.product.id
              ? {
                  ...item,
                  quantity: item.quantity + 1,
                  lineTotalInCents: (item.quantity + 1) * item.unitPriceInCents,
                }
              : item,
          ),
        };
      }

      const newItem: OrderItem = {
        productId: action.product.id,
        productName: action.product.name,
        quantity: 1,
        unitPriceInCents: action.product.priceInCents,
        lineTotalInCents: action.product.priceInCents,
      };

      return {
        items: [...state.items, newItem],
      };
    }

    case "update-quantity":
      if (action.quantity < 1 || !Number.isInteger(action.quantity)) {
        return state;
      }

      return {
        items: state.items.map((item) =>
          item.productId === action.productId
            ? {
                ...item,
                quantity: action.quantity,
                lineTotalInCents: action.quantity * item.unitPriceInCents,
              }
            : item,
        ),
      };

    case "remove-product":
      return {
        items: state.items.filter(
          (item) => item.productId !== action.productId,
        ),
      };

    case "mark-saved":
      return {
        items: action.items,
      };

    default:
      return state;
  }
}
