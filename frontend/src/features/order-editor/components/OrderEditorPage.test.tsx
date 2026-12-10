import { screen, render, within } from "@testing-library/react";
import { describe, it, expect, vi } from "vitest";
import OrderEditorPage from "./OrderEditorPage";
import { getOrder } from "../../../services/api/orders.api";
import { getProducts } from "../../../services/api/products.api";
import userEvent from "@testing-library/user-event";

vi.mock("../../../services/api/orders.api", () => ({
  getOrder: vi.fn(),
  updateOrder: vi.fn(),
}));

vi.mock("../../../services/api/products.api", () => ({
  getProducts: vi.fn(),
}));

describe("OrderEditorPage", () => {
  it("loads and displays the order, customer and products", async () => {
    vi.mocked(getOrder).mockResolvedValue({
      id: "order-1",
      orderDate: "2026-12-10T12:00:00Z",
      customer: {
        id: "customer-1",
        name: "Alex Morgan",
        email: "alex.morgan@example.com",
      },
      items: [
        {
          productId: "product-1",
          productName: "Wireless Mouse",
          quantity: 2,
          unitPriceInCents: 2499,
          lineTotalInCents: 4998,
        },
      ],
      totalInCents: 4998,
    });

    vi.mocked(getProducts).mockResolvedValue([
      {
        id: "product-1",
        name: "Wireless Mouse",
        priceInCents: 2499,
      },
      {
        id: "product-2",
        name: "Mechanical Keyboard",
        priceInCents: 7999,
      },
    ]);

    render(<OrderEditorPage />);

    expect(await screen.findByText("Alex Morgan")).toBeInTheDocument();
    expect(screen.getByText("alex.morgan@example.com")).toBeInTheDocument();
    expect(screen.getAllByText("Wireless Mouse")).toHaveLength(2);
    expect(screen.getByText("Mechanical Keyboard")).toBeInTheDocument();
    expect(screen.getAllByText("49.98 EUR")).toHaveLength(2);
  });

  it("adds a product to the order and updates the total", async () => {
    vi.mocked(getOrder).mockResolvedValue({
      id: "order-1",
      orderDate: "2026-12-10T12:00:00Z",
      customer: {
        id: "customer-1",
        name: "Alex Morgan",
        email: "alex.morgan@example.com",
      },
      items: [],
      totalInCents: 0,
    });

    vi.mocked(getProducts).mockResolvedValue([
      {
        id: "product-1",
        name: "Wireless Mouse",
        priceInCents: 2499,
      },
      {
        id: "product-2",
        name: "Mechanical Keyboard",
        priceInCents: 7999,
      },
    ]);

    const user = userEvent.setup();

    render(<OrderEditorPage />);

    const keyboardHeading = await screen.findByText("Mechanical Keyboard");
    const keyboardCard = keyboardHeading.closest("article");

    expect(keyboardCard).not.toBeNull();

    const addButton = within(keyboardCard!).getByRole("button", {
      name: "Add",
    });

    await user.click(addButton);

    expect(await screen.findAllByText("Mechanical Keyboard")).toHaveLength(2);
    expect(screen.getAllByText("79.99 EUR")).toHaveLength(3);
  });

  it("increases quantity when adding a product that is already in the order", async () => {
    const user = userEvent.setup();

    vi.mocked(getOrder).mockResolvedValue({
      id: "order-1",
      orderDate: "2026-12-10T12:00:00Z",
      customer: {
        id: "customer-1",
        name: "Alex Morgan",
        email: "alex.morgan@example.com",
      },
      items: [
        {
          productId: "product-1",
          productName: "Wireless Mouse",
          quantity: 1,
          unitPriceInCents: 2499,
          lineTotalInCents: 2499,
        },
      ],
      totalInCents: 2499,
    });

    vi.mocked(getProducts).mockResolvedValue([
      {
        id: "product-1",
        name: "Wireless Mouse",
        priceInCents: 2499,
      },
    ]);

    render(<OrderEditorPage />);

    const mouseHeadings = await screen.findAllByText("Wireless Mouse");
    const mouseCard = mouseHeadings[0].closest("article");

    expect(mouseCard).not.toBeNull();

    await user.click(within(mouseCard!).getByRole("button", { name: "Add" }));

    expect(screen.getAllByText("Wireless Mouse")).toHaveLength(2);
    expect(screen.getByText("2")).toBeInTheDocument();
    expect(screen.getAllByText("49.98 EUR")).toHaveLength(2);
  });
});
