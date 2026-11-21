# Airline Reservation System

A Windows Forms desktop app for booking flights, backed by a SQLite database. You search for a flight, pick first class or coach, enter the customer's details, and get a receipt with taxes. The database updates the seat counts after each purchase.

Final project for **PRG455 Event Driven Programming** at Seneca Polytechnic, Winter 2024. Individual project.

## How it works

1. **Search form:** filter flights by departure city, destination and date.
2. **Purchase form:** choose the class and quantity, and enter the customer's name, phone and address.
3. **Receipt form:** shows the customer, flight, price, tax and total.

Each purchase is written to the database. It adds the customer, records the purchase and moves seats from available to sold for that flight. Input problems are caught and shown to the user, so the app doesn't crash: a missing city, the same departure and destination, no flights on a date, an invalid ticket quantity, or a database error.

## Database

Three related tables in `AirlineReservation.db`:

| Table | Holds |
|---|---|
| `FlightRecords` | Route, dates and times, first-class and coach prices, seats available and sold |
| `CustomerInformation` | Name, telephone, address |
| `FlightPurchases` | Links a customer to a flight, with class, price, tax and total |

The shipped database has 2,807 flights between Canadian cities and no customer or purchase records. The schema and the flight data script are in [`database/`](database).

## Run it

1. Open `AirlineReservation.sln` in Visual Studio 2022. You need the .NET Framework 4.7.2 targeting pack.
2. Build. NuGet restores System.Data.SQLite and Entity Framework.
3. Run. The database is copied next to the `.exe` on build.

## Tech

C# · .NET Framework 4.7.2 · Windows Forms · SQLite (System.Data.SQLite) · parameterized SQL
