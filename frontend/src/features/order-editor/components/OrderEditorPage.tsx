import { useEffect, useReducer, useState } from "react";
import { getOrder, updateOrder } from "../../../services/api/orders.api";
import { getProducts } from "../../../services/api/products.api";
import type { Order } from "../types/order.types";
import type { Product } from "../types/product.types";
import {
  initialOrderEditorState,
  orderEditorReducer,
} from "../hooks/order-editor.reducer";
import "./OrderEditorPage.css";

function OrderEditorPage() {
  const [order, setOrder] = useState<Order | null>(null);
  const [products, setProducts] = useState<Product[]>([]);
  const [editorState, dispatch] = useReducer(
    orderEditorReducer,
    initialOrderEditorState,
  );
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [isSaving, setIsSaving] = useState(false);
  const [saveError, setSaveError] = useState<string | null>(null);
  const [saveSuccess, setSaveSuccess] = useState(false);
  const [simulateNextFailure, setSimulateNextFailure] = useState(false);

  useEffect(() => {
    const loadData = async () => {
      try {
        setIsLoading(true);
        setError(null);

        const [loadedOrder, loadedProducts] = await Promise.all([
          getOrder("20000000-0000-0000-0000-000000000001"),
          getProducts(),
        ]);

        setOrder(loadedOrder);
        setProducts(loadedProducts);
        dispatch({ type: "initialize", items: loadedOrder.items });
      } catch {
        setError("Failed to load order data. Please try again.");
      } finally {
        setIsLoading(false);
      }
    };

    loadData();
  }, []);

  const handleSave = async () => {
    if (!order || isSaving || editorState.items.length === 0) {
      return;
    }

    const shouldSimulateFailure = simulateNextFailure;
    setSimulateNextFailure(false);

    try {
      setIsSaving(true);
      setSaveError(null);
      setSaveSuccess(false);

      const savedOrder = await updateOrder(
        order.id,
        {
          items: editorState.items.map((item) => ({
            productId: item.productId,
            quantity: item.quantity,
          })),
        },
        shouldSimulateFailure,
      );

      setOrder(savedOrder);
      dispatch({
        type: "mark-saved",
        items: savedOrder.items,
      });

      setSaveSuccess(true);
    } catch {
      setSaveError(
        "Failed to save order. Your changes are preserved. Please try again.",
      );
    } finally {
      setIsSaving(false);
    }
  };

  const totalInCents = editorState.items.reduce(
    (total, item) => total + item.lineTotalInCents,
    0,
  );

  if (isLoading) {
    return <p className="page-message">Loading order...</p>;
  }

  if (error) {
    return (
      <p className="page-message error-message" role="alert">
        {error}
      </p>
    );
  }

  if (!order) {
    return <p className="page-message">Order not found.</p>;
  }

  return (
    <main className="order-editor">
      <header className="page-header">
        <div>
          <h1>Order Editor</h1>
          <p>Manage your order and its products.</p>
        </div>
        <span className="status-badge">Draft</span>
      </header>

      <section className="customer-card">
        <div>
          <h2>Customer</h2>
          <p className="customer-name">{order.customer.name}</p>
          <p className="muted-text">{order.customer.email}</p>
        </div>
      </section>

      <div className="editor-grid">
        <section className="panel">
          <div className="panel-header">
            <h2>Product Catalog</h2>
            <span className="muted-text">{products.length} products</span>
          </div>

          <div className="product-list">
            {products.map((product) => (
              <article className="product-card" key={product.id}>
                <div>
                  <h3>{product.name}</h3>
                  <p className="product-price">
                    {(product.priceInCents / 100).toFixed(2)} EUR
                  </p>
                </div>

                <button
                  className="add-button"
                  disabled={isSaving}
                  onClick={() => dispatch({ type: "add-product", product })}
                >
                  Add
                </button>
              </article>
            ))}
          </div>
        </section>

        <section className="panel">
          <div className="panel-header">
            <h2>Order Items</h2>
            <span className="muted-text">
              {editorState.items.length} products
            </span>
          </div>

          {editorState.items.length === 0 ? (
            <p className="empty-message">No products in this order yet.</p>
          ) : (
            <div className="order-item-list">
              {editorState.items.map((item) => (
                <article className="order-item" key={item.productId}>
                  <div className="order-item-info">
                    <h3>{item.productName}</h3>
                    <p className="muted-text">
                      {(item.unitPriceInCents / 100).toFixed(2)} EUR each
                    </p>
                    <strong>
                      {(item.lineTotalInCents / 100).toFixed(2)} EUR
                    </strong>
                  </div>

                  <div className="order-item-actions">
                    <div className="quantity-control">
                      <button
                        onClick={() =>
                          dispatch({
                            type: "update-quantity",
                            productId: item.productId,
                            quantity: item.quantity - 1,
                          })
                        }
                        disabled={isSaving || item.quantity <= 1}
                        aria-label={`Decrease ${item.productName} quantity`}
                      >
                        −
                      </button>

                      <span>{item.quantity}</span>

                      <button
                        onClick={() =>
                          dispatch({
                            type: "update-quantity",
                            productId: item.productId,
                            quantity: item.quantity + 1,
                          })
                        }
                        disabled={isSaving}
                        aria-label={`Increase ${item.productName} quantity`}
                      >
                        +
                      </button>
                    </div>

                    <button
                      className="remove-button"
                      disabled={isSaving}
                      onClick={() =>
                        dispatch({
                          type: "remove-product",
                          productId: item.productId,
                        })
                      }
                    >
                      Remove
                    </button>
                  </div>
                </article>
              ))}
            </div>
          )}

          <div className="order-total">
            <span>Total</span>
            <strong>{(totalInCents / 100).toFixed(2)} EUR</strong>
          </div>

          {import.meta.env.DEV && (
            <label className="failure-simulation">
              <input
                type="checkbox"
                checked={simulateNextFailure}
                onChange={(event) =>
                  setSimulateNextFailure(event.target.checked)
                }
              />
              Simulate next save failure
            </label>
          )}

          <button
            className="save-button"
            onClick={handleSave}
            disabled={isSaving || editorState.items.length === 0}
          >
            {isSaving ? "Saving..." : "Save Order"}
          </button>
          {saveError && (
            <p className="save-error" role="alert">
              {saveError}
            </p>
          )}

          {saveSuccess && (
            <p className="save-success" role="status">
              Order saved successfully!
            </p>
          )}
        </section>
      </div>
    </main>
  );
}

export default OrderEditorPage;
