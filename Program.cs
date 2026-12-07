
using System;
using System.Collections.Generic;

class Customer
{
    public int ReservationNumber;
    public string Name = "";
    public int Nights;
    public string RoomService = "";
    public double Cost;
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Welcome to Sydney Hotel");

        List<Customer> customers = new List<Customer>();
        int nextReservationNumber = 1001;

        while (true)
        {
            Customer customer = new Customer();
            customer.ReservationNumber = nextReservationNumber++;

            // Validate customer name
            Console.WriteLine("Enter Customer Name:");
            customer.Name = (Console.ReadLine() ?? "").Trim();

            while (string.IsNullOrWhiteSpace(customer.Name))
            {
                Console.WriteLine("Invalid name. Enter customer name again:");
                customer.Name = (Console.ReadLine() ?? "").Trim();
            }

            // Validate number of nights
            Console.WriteLine("Enter Number of nights:");

            while (!int.TryParse(Console.ReadLine(), out customer.Nights)
                || customer.Nights < 1 || customer.Nights > 20)
            {
                Console.WriteLine("Invalid number of nights. Enter between 1 and 20:");
            }

            // Validate room service
            Console.WriteLine("Enter yes/no for room service:");
            customer.RoomService = (Console.ReadLine() ?? "").Trim().ToLower();

            while (customer.RoomService != "yes" &&
                   customer.RoomService != "no")
            {
                Console.WriteLine("Invalid input. Please enter yes or no:");
                customer.RoomService = (Console.ReadLine() ?? "").Trim().ToLower();
            }

            customer.Cost = CalculateCost(customer.Nights, customer.RoomService);

            customers.Add(customer);

            Console.WriteLine("Reservation #" + customer.ReservationNumber +
                " confirmed for " + customer.Name + ".");

            Console.WriteLine("Total price for " + customer.Name +
                " is $" + customer.Cost.ToString("F2"));

            Console.WriteLine("--------------------------------");
            Console.WriteLine("Press q to exit or any other key to continue:");

            string choice = (Console.ReadLine() ?? "").Trim().ToLower();

            if (choice == "q")
            {
                break;
            }
        }

        Console.WriteLine("\n--- Summary of Reservations ---");

        foreach (Customer c in customers)
        {
            Console.WriteLine("Reservation #: " + c.ReservationNumber);
            Console.WriteLine("Name: " + c.Name);
            Console.WriteLine("Nights: " + c.Nights);
            Console.WriteLine("Room Service: " + c.RoomService);
            Console.WriteLine("Charge: $" + c.Cost.ToString("F2"));
            Console.WriteLine("------------------------");
        }

        Customer highest = customers[0];
        Customer lowest = customers[0];
        double totalRevenue = 0;

        foreach (Customer c in customers)
        {
            totalRevenue += c.Cost;

            if (c.Cost > highest.Cost)
                highest = c;

            if (c.Cost < lowest.Cost)
                lowest = c;
        }

        Console.WriteLine("Customer spending the most is " +
            highest.Name + " $" + highest.Cost.ToString("F2"));

        Console.WriteLine("Customer spending the least is " +
            lowest.Name + " $" + lowest.Cost.ToString("F2"));

        double averageCharge = totalRevenue / customers.Count;

        Console.WriteLine("\n--- Booking Statistics ---");
        Console.WriteLine("Total reservations: " + customers.Count);
        Console.WriteLine("Total revenue: $" + totalRevenue.ToString("F2"));
        Console.WriteLine("Average charge: $" + averageCharge.ToString("F2"));
    }

    static double CalculateCost(int nights, string roomService)
    {
        double cost;

        if (nights <= 3)
        {
            cost = nights * 100;
        }
        else if (nights <= 10)
        {
            cost = nights * 80.5;
        }
        else
        {
            cost = nights * 75.3;
        }

        if (roomService == "yes")
        {
            cost = cost + (cost * 0.10);
        }

        return cost;
    }
}
