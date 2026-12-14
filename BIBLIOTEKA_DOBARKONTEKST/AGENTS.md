Project Instructions – BibliotekaProject

1. Project Overview

This project is a library management application consisting of:
- Backend: ASP.NET Core Web API, .NET 8, Entity Framework Core and SQL Server.
- Frontend: React application using Vite.
- Backend and frontend communicate through HTTP API requests.

The application supports library members, librarians, books, book copies and rentals.

2. Working on Tasks

Before implementing a task:

1. Explore the existing project structure and identify the relevant backend and frontend components.
2. Read the relevant source files before making changes.
3. Follow the existing architecture, coding conventions and implementation patterns.
4. Reuse existing functionality where appropriate.
5. Avoid unnecessary changes to unrelated functionality.

Do not assume that the project uses architectural layers or patterns that are not present in the existing code.

3. Context References

Before implementing the book reservation functionality, read all three documents:

- docs/context/architecture.md – existing application architecture and structure.
- docs/context/domain-rules.md – functional and business requirements for book reservations.
- docs/context/implementation-guidance.md – relevant source files and existing implementation patterns.

Treat these documents as project-specific guidance. Verify their descriptions against the actual source code before making changes.

4. Implementation Requirements

Implement the requested functionality consistently across the backend, database and frontend.

Pay particular attention to:
- Business rule validation.
- Data integrity and consistency.
- Correct handling of concurrent operations.
- Compatibility with existing functionality.
- Appropriate error handling and API responses.

Do not introduce unrelated features or change existing behavior unless required by the task.

5. Verification

After implementation:

- Build the backend and frontend.
- Run relevant existing automated tests.
- Check that the new functionality integrates with existing application behavior.
- Report which checks were executed and their results.
- Clearly identify any incomplete functionality or unresolved problems.

Do not claim that a test or verification succeeded unless it was actually executed.