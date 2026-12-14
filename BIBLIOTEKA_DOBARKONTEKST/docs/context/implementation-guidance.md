Implementation Guidance and Source References

The following files and components are starting points for understanding the existing implementation. Inspect their actual contents before making changes.

1. Backend – Domain Models

Inspect the existing models related to books, copies, members and rentals:

- BibliotekaAPP/BibliotekaWebApp/Models/Knjiga.cs
- BibliotekaAPP/BibliotekaWebApp/Models/Primerak.cs
- BibliotekaAPP/BibliotekaWebApp/Models/Clan.cs
- BibliotekaAPP/BibliotekaWebApp/Models/Iznajmljivanje.cs

Inspect the Entity Framework database context:
BibliotekaAPP/BibliotekaWebApp/Models/BibliotekaConext.cs

Pay attention to its DbSet properties, entity relationships, delete behaviors and other database configuration.

2. Backend – Controllers

Inspect:

- BibliotekaAPP/BibliotekaWebApp/Controllers/KnjigaController.cs
- BibliotekaAPP/BibliotekaWebApp/Controllers/IznajmljivanjeController.cs
- BibliotekaAPP/BibliotekaWebApp/Controllers/PrimerakController.cs

Pay attention to:

- How books and copies are queried.
- How available-copy counts are calculated.
- How rentals are created.
- How returned copies become available.
- How copy statuses are updated.
- How the database context is used.
- How API validation and error responses are handled.

Inspect other controllers if they contain relevant existing functionality.

3. Backend – DTOs and Database Configuration

Relevant DTOs include:

BibliotekaAPP/BibliotekaWebApp/DTO/KnjigaDTO.cs

BibliotekaAPP/BibliotekaWebApp/DTO/IznajmljivanjeDTO.cs

BibliotekaAPP/BibliotekaWebApp/DTO/DodavanjeIznajmljivanjaDTO.cs

BibliotekaAPP/BibliotekaWebApp/DTO/PrimerakDTO.cs

BibliotekaAPP/BibliotekaWebApp/DTO/ClanDTO.cs

Inspect the Entity Framework context, existing migrations and application startup configuration before introducing database changes.

Follow the existing database conventions.

4. Frontend – Book Components

Inspect:

- BibliotekaAPP/biblioteka-client/src/components/BookCard/BookCard.jsx
- BibliotekaAPP/biblioteka-client/src/components/BookInfo/BookInfo.jsx
- BibliotekaAPP/biblioteka-client/src/components/BookList/BookList.jsx

These components are involved in displaying books and opening book details.

BookInfo currently retrieves and displays the number of available copies.

5. Frontend – Pages and API

Inspect:

BibliotekaAPP/biblioteka-client/src/pages

BibliotekaAPP/biblioteka-client/src/pages/IznajmljivanjaPage/IznajmljivanjaPage.jsx

BibliotekaAPP/biblioteka-client/src/components/NavBar/NavBar.jsx

BibliotekaAPP/biblioteka-client/src/api

Determine how existing pages are registered in the router and how API requests are made.

6. Existing Tests

Inspect the existing backend and frontend automated tests before changing functionality.

Relevant projects:

- BibliotekaAPP/BibliotekaWebApp/BibliotekaWebAppTests
- BibliotekaAPP/BiobliotekaPlaywright

Use existing test conventions where appropriate.

7. Important Guidance

These references identify relevant areas of the application, not a required implementation design.

Do not assume that all required functionality belongs in the referenced files. Explore related code and determine the appropriate integration points.

Do not modify unrelated application functionality.
