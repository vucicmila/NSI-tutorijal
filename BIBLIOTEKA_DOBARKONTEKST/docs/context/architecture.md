Existing Application Architecture

1. Technology Stack

 Backend

- ASP.NET Core Web API
- .NET 8
- Entity Framework Core
- SQL Server

 Frontend

- React
- Vite
- Axios for HTTP communication
- React Router for navigation

2. Project Structure

The repository contains the following main application projects:

- BibliotekaAPP/BibliotekaWebApp – backend application.
- BibliotekaAPP/biblioteka-client – frontend application.
- BibliotekaAPP/BibliotekaWebApp/BibliotekaWebAppTests – backend automated tests.
- BibliotekaAPP/BiobliotekaPlaywright – frontend end-to-end tests.

The backend contains separate folders for:

- Controllers
- Models
- DTO
- Migrations
- Utils

The frontend contains separate folders for:

- components
- pages
- api
- helper

3. Backend Architecture

The backend uses ASP.NET Core controllers to expose HTTP endpoints.

Entity Framework Core is used for database access through the BibliotekaConext class, defined in BibliotekaAPP/BibliotekaWebApp/Models/BibliotekaConext.cs.

Existing controllers access the database context directly. There is no established service/repository layer in the original application.

The main domain entities include:

- Knjiga
- Primerak
- Clan
- Bibliotekar
- Iznajmljivanje
- Autor
- Zanr

Book copies are associated with books. Rentals connect a member with a book copy.

The existing copy statuses are:

- Dostupno
- Iznajmljeno
- Restauracija

4. Frontend Architecture

The frontend is organized into reusable React components and pages.

The book display flow includes:

- BookList
- BookCard
- BookInfo

BookCard displays a book and opens `BookInfo`.

BookInfo retrieves the number of available copies through the backend endpoint:

GET /Knjiga/BrojDostupnihPrimeraka/{isbn}

The frontend uses a shared Axios API client.

The existing API base URL in the development environment is:

http://localhost:5016

The frontend development server runs at:

http://localhost:5173

5. Existing Behavior

The application supports browsing and searching books, displaying book details, managing members and librarians, and managing rentals.

Members do not have application login accounts. Librarians use the existing authentication functionality.

The existing rental functionality should be inspected before implementing reservation-related changes, especially the creation and return of rentals and the handling of book-copy statuses.

6. Architectural Constraints

The implementation should be consistent with the existing project.

Do not assume that a service layer, repository layer, notification system or member authentication system already exists.

Inspect the actual source code before deciding how new functionality should be integrated.
