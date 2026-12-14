Book Reservation – Functional and Business Rules

1. General Requirements

The application must support reservations of books that currently have no available copies.

Members do not have application accounts. A member identifies themselves when creating a reservation using:
- Membership card number.
- Phone number.

Librarians manage reservations through the application.

There is no email or SMS notification system. Librarians can contact members manually using their phone numbers.

2. Reservation Eligibility

A member can create a reservation only when:
- The requested book has no available copies.
- The membership card number identifies an existing member.
- The supplied phone number matches that member.
- The membership is valid.
- The member has no overdue, unreturned rentals.
- The member does not already have an active reservation for the same book.

A member may have active reservations for different books.

A member cannot have two active reservations for the same book.

The active reservation statuses are:
- NaCekanju
- SpremnaZaPreuzimanje

Reservations with statuses Realizovana and Istekla do not prevent a new reservation for the same book.

3. Reservation Statuses

The reservation lifecycle uses the following statuses:

- NaCekanju – the reservation is waiting for an available copy.
- SpremnaZaPreuzimanje – a copy has been assigned and is waiting to be collected.
- Realizovana – the reservation has been completed and a rental has been created.
- Istekla – the reservation expired without being collected.

4. Automatic Copy Assignment

When a copy becomes available, the system must attempt to assign it to the oldest eligible waiting reservation for the same book.

Reservations are processed in chronological order, based on their reservation date.

Before assigning a copy, the system must verify that the member:
- Still has a valid membership.
- Has no overdue, unreturned rentals.
- Does not already have a copy assigned through another ready reservation for the same book.

If a waiting reservation is no longer eligible, it must expire and the system must consider the next eligible reservation.

A ready reservation for a different book must not prevent a member from receiving another copy.

A copy must never be assigned to more than one reservation.

5. Pickup Period

When a copy is assigned, the reservation becomes SpremnaZaPreuzimanje.

The member has exactly three days (72 hours) to collect the copy.

The copy status becomes Rezervisano.

If the reservation is not collected before the deadline:
- The reservation becomes `Istekla`.
- The assigned copy is released.
- The system attempts to assign the copy to the next eligible waiting reservation.
- If there is no eligible waiting reservation, the copy becomes `Dostupno`.

The expiration condition is reached when the current time is greater than or equal to the pickup deadline.

6. Reservation Realization

A librarian can realize a reservation only when it is ready for pickup and has not expired.

Realization must:
- Create a rental for the member and assigned copy.
- Change the reservation status to `Realizovana`.
- Change the copy status to `Iznajmljeno`.
- Record the realization date.

Eligibility must be checked again at realization.

If the member's membership has expired after the copy was assigned, realization must be rejected. In this case, the reservation remains ready for pickup and the copy remains reserved until the pickup deadline.

7. Membership Expiration

Membership validity is inclusive of the ClanarinaVaziDo date.

If membership expires while a reservation is waiting, the reservation becomes Istekla when the reservation processing logic next runs.

If membership expires after a copy has been assigned, the reservation remains ready for pickup, but realization must be rejected.

8. Automatic Processing

Reservation expiration and copy assignment must not depend exclusively on a user opening a page or manually triggering an action.

The system must process expired ready reservations automatically.

If the application was stopped during the expiration period, overdue reservations must be processed after the application starts or when the reservation processing logic next runs.

The same processing logic should be reusable by background processing and relevant application operations.

9. Concurrency and Data Consistency

The system must prevent two concurrent processes from assigning the same available copy to different reservations.

Copy assignment and reservation status changes must be performed consistently.

The database must not end up with:
- One copy assigned to multiple reservations.
- Multiple copies assigned to the same member for the same book through active reservations.
- A reservation marked as ready without a valid assigned copy.
- A copy marked as available while it is still assigned to an active ready reservation.

10. Restrictions

There is no manual reservation cancellation functionality.

Members may have reservations for multiple different books simultaneously.

A reservation for one book must not block the member from receiving a copy of another book.

11. API Contract

The reservation functionality must expose the following API operations.

Create a Reservation

POST /Rezervacija/KreirajRezervaciju/{isbn}

Request body:

json
{
  "brojClanskeKarte": 12345,
  "telefon": "0612345678"
}


On success, return HTTP 201 Created and reservation information containing:

- id
- knjigaIsbn
- nazivKnjige
- status
- datumRezervacije
- brojClanskeKarte
- telefon

Retrieve All Reservations

GET /Rezervacija/PreuzmiSveRezervacije

Return HTTP 200 OK and a list of reservations, ordered chronologically from oldest to newest. Include reservations in all statuses.

Retrieve a Reservation

GET /Rezervacija/PreuzmiRezervaciju/{id}

Return HTTP 200 OK and reservation details containing:

- id
- brojClanskeKarte
- telefon
- knjigaIsbn
- nazivKnjige
- datumRezervacije
- status
- primerakInventarskiBroj
- datumSpremnosti
- rokZaPreuzimanje
- datumRealizacije
- datumIsteka

Realize a Reservation

POST /Rezervacija/RealizujRezervaciju/{id}

No request body is required.

On success, return HTTP 200 OK and information containing:

- id
- status
- brojClanskeKarte
- knjigaIsbn
- primerakInventarskiBroj
- datumRealizacije
- iznajmljivanjeId

Error Handling

Use the following HTTP status conventions:

- 400 Bad Request for business-rule violations and invalid input.
- 404 Not Found when the requested book or reservation does not exist.
- 201 Created when a reservation is successfully created.
- 200 OK for successful retrieval and realization operations.

Error responses should use a consistent JSON structure:

json
{
  "poruka": "Opis greške"
}


The exact wording of error messages is not important, but the response structure and appropriate HTTP status codes should be consistent.