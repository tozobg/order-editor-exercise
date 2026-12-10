# Project Status

## Current Phase

Implementation completed — ready for final submission.

## Completed

- [x] Created GitHub repository and cloned it locally.
- [x] Added `.gitignore` and project README.
- [x] Created and merged `feature/repository-setup`.
- [x] Documented architecture and technical decisions.
- [x] Created the .NET solution and projects.
- [x] Implemented domain entities and relationships.
- [x] Configured EF Core with SQLite.
- [x] Added sample data using EF Core seed data.
- [x] Added automatic database migrations at application startup.
- [x] Implemented Repository and Unit of Work patterns.
- [x] Implemented DTOs, service interfaces and order business logic.
- [x] Implemented order and product API endpoints.
- [x] Added server-side validation and centralized exception handling.
- [x] Added predictable simulated save failures.
- [x] Verified API endpoints and persistence manually using Postman.
- [x] Verified invalid requests and simulated failures do not modify the saved order.
- [x] Exported Postman collection and local environment.
- [x] Implemented the React + TypeScript frontend.
- [x] Added order loading, customer and product display, item management and total calculations.
- [x] Implemented order saving with loading, success and failure feedback.
- [x] Prevented editing during an active save.
- [x] Verified failed saves preserve the existing order and allow retry.
- [x] Added automated backend tests covering validation, catalog pricing, successful updates and failed-save persistence.
- [x] Added frontend interaction tests covering loading, adding products and quantity updates.
- [x] Completed final build, lint and test verification.
- [x] Finalized README and assessment documentation.

## Known Issues / Limitations

- SQLite is the implemented storage provider; alternative storage providers were not implemented.
- Backend and frontend automated tests focus on the core business logic and primary user interactions rather than exhaustive coverage.
- Authentication and authorization are outside the scope of this exercise.
- The development-only simulated failure control is not available in production builds.
