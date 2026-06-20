using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Queue for service orders
        Queue<string> serviceQueue = new Queue<string>();
        int ticketCounter = 1; // To generate ticket numbers

        while (true)
        {
            Console.WriteLine("\n===== CBE CUSTOMER SERVICE QUEUE =====");
            Console.WriteLine("1. Add a customer (Generate Service Ticket)");
            Console.WriteLine("2. Serve next customer (Dequeue)");
            Console.WriteLine("3. List all waiting customers");
            Console.WriteLine("0. Exit");
            Console.Write("Choose an option: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    string ticketNumber = $"CBE-{ticketCounter:D3}"; // Example: CBE-001
                    serviceQueue.Enqueue(ticketNumber);
                    Console.WriteLine($"Customer added. Service Ticket: {ticketNumber}");
                    ticketCounter++;
                    break;

                case "2":
                    if (serviceQueue.Count > 0)
                    {
                        string servedTicket = serviceQueue.Dequeue();
                        Console.WriteLine($"Serving customer with ticket: {servedTicket}");
                    }
                    else
                    {
                        Console.WriteLine("No customers in the queue.");
                    }
                    break;

                case "3":
                    if (serviceQueue.Count == 0)
                    {
                        Console.WriteLine("No waiting customers.");
                    }
                    else
                    {
                        Console.WriteLine("\nWaiting customers in the queue:");
                        int position = 1;
                        foreach (var ticket in serviceQueue)
                        {
                            Console.WriteLine($"{position}. Ticket: {ticket}");
                            position++;
                        }
                    }
                    break;

                case "0":
                    Console.WriteLine("Exiting the queue system.");
                    return;

                default:
                    Console.WriteLine("Invalid choice. Try again.");
                    break;
            }
        }
    }
}
