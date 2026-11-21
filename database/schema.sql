-- SQLite schema for AirlineReservation.db

CREATE TABLE FlightRecords (
  FlightID INTEGER PRIMARY KEY AUTOINCREMENT,
  DepartureCity TEXT NOT NULL,
  DestinationCity TEXT NOT NULL,
  DepartureDate TEXT NOT NULL,
  ArrivalDate TEXT NOT NULL,
  DepartureTime TEXT NOT NULL,
  ArrivalTime TEXT NOT NULL,
  PriceFirstClass REAL NOT NULL,
  SeatsAvailableFirstClass INTEGER NOT NULL,
  SeatsSoldFirstClass INTEGER NOT NULL,
  PriceCoach REAL NOT NULL,
  SeatsAvailableCoach INTEGER NOT NULL,
  SeatsSoldCoach INTEGER NOT NULL
);

CREATE TABLE CustomerInformation (
  CustomerID INTEGER PRIMARY KEY AUTOINCREMENT,
  Name TEXT NOT NULL,
  Telephone TEXT NOT NULL,
  Address TEXT NOT NULL
);

CREATE TABLE FlightPurchases (
  PurchaseID INTEGER PRIMARY KEY AUTOINCREMENT,
  CustomerID INTEGER,
  FlightID INTEGER,
  Class TEXT NOT NULL,
  Price REAL NOT NULL,
  Tax REAL NOT NULL,
  TotalCost REAL NOT NULL,
  FOREIGN KEY(CustomerID) REFERENCES CustomerInformation(CustomerID),
  FOREIGN KEY(FlightID) REFERENCES FlightRecords(FlightID)
);
