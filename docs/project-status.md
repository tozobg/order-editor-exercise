# Project Status

## Current Phase

Backend implementation — API completed, preparing frontend.

## Completed

- [x] Created GitHub repository and cloned it locally.
- [x] Added initial `.gitignore` and README.
- [x] Created and merged `feature/repository-setup`.
- [x] Documented initial architecture and technical decisions.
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

## Next Steps

- [ ] Commit and push the completed backend milestone.
- [ ] Create the frontend feature branch.
- [ ] Implement the React + TypeScript frontend.
- [ ] Add automated backend tests.
- [ ] Add automated frontend tests.
- [ ] Complete manual verification.
- [ ] Finalize README and assessment documentation.

## Known Issues / Limitations

- Automated tests have not been implemented yet.
- Frontend implementation has not started.
- SQLite is currently the implemented storage provider.
