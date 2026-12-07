# Hotel Reservation System

A C# console application created for a previous programming lab. It records hotel reservations, validates user input, calculates charges, and prints a summary when the user exits.

## Requirements

- .NET 10 SDK

## Run

```bash
dotnet run
```

## Original features

- Validates the customer name.
- Accepts stays from 1 to 20 nights.
- Validates `yes` or `no` room-service input.
- Applies the nightly rate and a 10% room-service charge.
- Lists all reservations and identifies the highest and lowest charges.

## Week 6 changes

### Change 1: Reservation confirmation numbers

Each reservation now receives a unique number beginning at 1001. The program displays the number when the booking is confirmed and includes it in the final summary.

### Change 2: Booking statistics

The final report now displays the total number of reservations, total revenue, and average charge. These figures give the hotel a clearer overview of the session's bookings.

## What I learned

This activity showed how Git records a project over time. `git status` identifies the files changed before a commit, and separate commits make each improvement easy to review. Building and running the application after every change helps catch problems before uploading. Pushing the `main` branch publishes both the current files and the full development history to GitHub.
