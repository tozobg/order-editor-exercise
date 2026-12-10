# Order Editor

A full-stack order management application built with **ASP.NET Core 10**, **Entity Framework Core**, **SQLite**, **React**, and **TypeScript**.

The application allows users to view and edit a customer's order, manage product quantities, calculate order totals, and persist changes through a REST API.

## Features

### Backend

- REST API for retrieving products, retrieving an order, and saving order changes.
- Layered architecture separating API, business logic, data access, and domain models.
- Entity Framework Core with SQLite persistence.
- Automatic database migrations on application startup.
- Server-side validation of order contents.
- Product prices and order totals calculated by the backend.
- Product price snapshots stored with order items.
- Predictable simulated save failures.
- Consistent API error responses using Problem Details.

### Frontend

- React and TypeScript application built with Vite.
- Customer and order details.
- Product catalog.
- Add products to an order.
- Adding an existing product increases its quantity instead of creating a duplicate.
- Update quantities and remove products.
- Automatic line and order total calculations.
- Loading and error states.
- Save progress and success/failure feedback.
- Failed saves preserve the user's current edits.
- Editing controls are disabled while a save is in progress.

## Technology Stack

| Area             | Technology                                     |
| ---------------- | ---------------------------------------------- |
| Backend          | .NET 10 / ASP.NET Core                         |
| ORM              | Entity Framework Core 10                       |
| Database         | SQLite                                         |
| Architecture     | Layered architecture, Repository, Unit of Work |
| Frontend         | React 19, TypeScript                           |
| Build tooling    | Vite                                           |
| HTTP client      | Axios                                          |
| Frontend state   | React useReducer                               |
| Frontend testing | Vitest, React Testing Library                  |
| Backend testing  | NUnit, SQLite in-memory                        |

## Prerequisites

- .NET 10 SDK
- Node.js 24 or compatible supported version
- npm
- Visual Studio or another .NET-compatible development environment

## Project Structure

```text
order-editor-exercise/
├── OrderEditor/
│   ├── OrderEditor.sln
│   ├── OrderEditor.Api/
│   ├── OrderEditor.Core/
│   ├── OrderEditor.Data/
│   ├── OrderEditor.Models/
│   └── OrderEditor.Tests/
├── frontend/
│   └── src/
│       ├── components/
│       ├── features/
│       │   └── order-editor/
│       ├── services/
│       └── test/
├── docs/
│   ├── decisions.md
│   └── project-status.md
├── tests/
│   └── postman/
└── README.md
```

## Running the Application

The backend and frontend run independently.

### 1. Start the backend

Open the solution:

`OrderEditor/OrderEditor.sln`

Set `OrderEditor.Api` as the startup project and run it.

The configured development URLs are:

- HTTPS: `https://localhost:7267`
- HTTP: `http://localhost:5288`

The application uses SQLite and applies pending migrations at startup.

The database connection string is configured in `OrderEditor.Api/appsettings.json`.

### 2. Configure and start the frontend

Open a terminal in the `frontend` directory.

Install dependencies:

```bash
npm install
```

Create a `.env.local` file in the frontend directory:

```env
VITE_API_BASE_URL=https://localhost:7267/api
```

Start the development server:

```bash
npm run dev
```

Open the URL printed by Vite, normally:

`http://localhost:5173`

The backend must be running for the frontend to load and save data.

## API Endpoints

| Method | Endpoint           | Description                            |
| ------ | ------------------ | -------------------------------------- |
| GET    | `/api/products`    | Retrieve available products            |
| GET    | `/api/orders/{id}` | Retrieve an order and customer details |
| PUT    | `/api/orders/{id}` | Replace the order's items              |

The save endpoint accepts product IDs and quantities only. Prices and totals are never trusted from the client.

Example request:

```json
{
  "items": [
    {
      "productId": "10000000-0000-0000-0000-000000000001",
      "quantity": 3
    }
  ]
}
```

## Simulated Save Failure

The application includes a predictable mechanism for testing failed saves.

In the frontend development environment, enable **Simulate next save failure** before saving.

The frontend sends the following header on that save attempt:

```http
X-Simulate-Failure: true
```

The backend responds with HTTP `503 Service Unavailable` before modifying the order.

The failure simulation applies only to the requested save. The next attempt can succeed normally.

This mechanism allows the failure and retry workflow to be tested without relying on unpredictable network or database failures.

## Design Decisions

Additional architectural decisions are documented in `docs/decisions.md`.

Some key decisions:

- **Layered backend architecture:** separates HTTP concerns, business logic, persistence, and domain models.
- **Repository and Unit of Work:** keeps business logic independent of the EF Core implementation.
- **SQLite:** provides persistent storage across application and browser restarts without requiring an external database server.
- **Integer cents:** avoids floating-point precision issues when calculating money.
- **Backend price calculation:** the backend uses its own product catalog prices when saving an order.
- **PUT for order updates:** the client sends the complete desired set of order items.
- **React useReducer:** centralizes order editing transitions and keeps state updates predictable.
- **Axios API client:** centralizes HTTP configuration and keeps API communication separate from UI components.
- **No Redux or React Query:** the application has a single main editing workflow, so additional state-management infrastructure was not considered necessary.

## Testing

### Backend

Run from the repository root:

```bash
dotnet test OrderEditor/OrderEditor.sln
```

Backend tests use SQLite in-memory with a real EF Core context and Unit of Work.

They cover:

- Successful order updates and catalog price calculation.
- Simulated save failures leaving the existing order unchanged.
- Duplicate product validation.
- Invalid quantity validation.
- Unknown product validation.

### Frontend

Run from the `frontend` directory:

```bash
npm run test:run
```

Frontend tests use Vitest and React Testing Library.

They cover:

- Initial loading and display of order/customer/product data.
- Adding a new product.
- Increasing the quantity of an existing product.
- Updating quantity through the order controls and recalculating totals.

Other useful commands:

```bash
npm run build
npm run lint
npm run test
```

## Manual Verification

The following workflows were manually verified:

- Retrieve products and the initial order.
- Add a new product.
- Add an existing product and verify its quantity increases.
- Increase and decrease item quantities.
- Remove products.
- Verify line totals and order total update correctly.
- Save changes and refresh the browser to verify persistence.
- Trigger a simulated save failure.
- Verify failed saves do not change the persisted order.
- Retry a failed save successfully.
- Verify invalid requests are rejected by the backend.

A Postman collection and local environment are available in `tests/postman/`.

## Limitations and Future Improvements

- The application uses a single predefined customer and order.
- SQLite is the only implemented persistence provider.
- Authentication and authorization are outside the scope of this exercise.
- The frontend is focused on a single order-editing workflow rather than a broader order management system.
- Automated tests focus on the core business and interaction scenarios rather than exhaustive coverage.

Possible next improvements:

- Add broader API integration and frontend error-state tests.
- Introduce authentication and authorization.
- Add support for multiple orders and customers.
- Add more comprehensive logging and observability.
- Add CI automation for build and test execution.

## Runtime Versions

The project was developed using:

- .NET 10 SDK
- Node.js 24
- npm 11
- React 19
- Vite 8
- Entity Framework Core 10
