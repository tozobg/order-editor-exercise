# Architecture & Technical Decisions

This document records the key architectural and technical decisions made during the development of the Order Editor.

## 1. Solution Architecture

**Decision:** Use a layered architecture with separate projects for API, Core, Data, Models, and Tests.

**Rationale:**
- Keep business logic independent of HTTP and persistence concerns.
- Separate domain entities, application logic, and infrastructure implementations.
- Make the application easier to test and extend.
- Keep dependencies explicit and avoid unnecessary coupling.

## 2. Persistence Providers

**Decision:** Support both SQLite and in-memory persistence, selectable through configuration.

**Rationale:**
- SQLite demonstrates real relational persistence and EF Core usage.
- In-memory storage provides a lightweight alternative for development and testing.
- Both providers should implement the same application-facing contracts.
- The choice of provider should not affect business logic or API contracts.

## 3. Data Access

**Decision:** Use Repository and Unit of Work patterns.

**Rationale:**
- Encapsulate persistence operations behind interfaces.
- Keep the Core layer independent of EF Core implementation details.
- Provide a clear boundary for committing changes.

## 4. Order Pricing

**Decision:** Store unit prices as integer cents and snapshot the price on each order item.

**Rationale:**
- Avoid floating-point precision issues in monetary calculations.
- Preserve the price associated with a successfully saved order.
- Use current catalog prices when an order is successfully saved.

The backend is responsible for retrieving product prices and calculating all totals. Client-supplied prices and totals are never trusted.

## 5. Order Update API

**Decision:** Use a single `PUT /api/orders/{id}` endpoint to replace the complete set of order items.

**Rationale:**
- The frontend edits an order as a complete draft.
- The API receives the desired final state rather than a sequence of individual mutations.
- Validation and persistence can be performed as one logical operation.

## 6. Frontend State Management

**Decision:** Use React's built-in state management with `useReducer`.

**Rationale:**
- The editor has several related state transitions.
- A reducer keeps state updates predictable and centralized.
- An additional state management library would add unnecessary complexity for this application.

The frontend will maintain the original saved order separately from the edited draft, allowing it to detect unsaved changes and preserve edits when saving fails.
