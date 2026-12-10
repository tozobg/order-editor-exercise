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

**Decision:** Implement SQLite as the primary persistence provider, with the data access abstractions designed to support alternative providers.

A custom in-memory provider was considered but deferred as an optional enhancement if time permits.

**Rationale:**

- SQLite demonstrates real relational persistence and EF Core usage.
- The application-facing contracts separate business logic from persistence implementation.
- SQLite satisfies the persistence requirements of the assessment.
- Avoid unnecessary implementation complexity while prioritizing core functionality and automated tests.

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

## 7. Frontend Architecture

**Decision:** Use a feature-oriented folder structure.

**Rationale:**

- Keep order-editor-specific functionality grouped together.
- Separate shared components from feature-specific components.
- Keep API communication separate from UI components.
- Make future features easier to introduce without restructuring the application.

## 8. HTTP Client

**Decision:** Use Axios with a centralized API client.

**Rationale:**

- Centralize the backend base URL and HTTP configuration.
- Keep HTTP communication inside API service modules.
- Avoid coupling React components directly to HTTP implementation details.

## 9. Additional Frontend Libraries

**Decision:** Do not introduce Redux Toolkit, RxJS, or TanStack Query for the initial implementation.

**Rationale:**

- The application has one primary feature and relatively isolated state.
- `useReducer` is sufficient for the order editor's state transitions.
- The current API requirements do not justify additional asynchronous-stream or server-state management infrastructure.

These choices can be reconsidered if the application's complexity grows.
</
