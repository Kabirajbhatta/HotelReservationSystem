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
