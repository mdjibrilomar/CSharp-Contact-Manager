using System;
using System.Collections.Generic;

class Program
{
    // Dictionary to store contacts -> key = name, value = phone number
    static Dictionary<string, string> contacts = new Dictionary<string, string>();

    static void Main()
    {
        bool running = true;

        while (running)
        {
            // Display menu
            Console.WriteLine("\n===== CONTACT MANAGER =====");
            Console.WriteLine("1) Add a contact");
            Console.WriteLine("2) Remove a contact");
            Console.WriteLine("3) Show all contacts");
            Console.WriteLine("4) Search a contact by name");
            Console.WriteLine("5) Exit");
            Console.Write("Your choice: ");

            string choice = Console.ReadLine()?.Trim();

            switch (choice)
            {
                case "1":
                    // Add contact
                    Console.Write("Enter contact name: ");
                    string name = Console.ReadLine();

                    Console.Write("Enter phone number: ");
                    string phone = Console.ReadLine();

                    if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(phone))
                    {
                        // Add or update a contact
                        contacts[name] = phone;
                        Console.WriteLine("✅ Contact added successfully.");
                    }
                    else
                    {
                        Console.WriteLine("⚠️ Name or phone number cannot be empty.");
                    }
                    break;

                case "2":
                    // Remove contact
                    Console.Write("Enter the name to remove: ");
                    string toRemove = Console.ReadLine();

                    if (contacts.Remove(toRemove))
                        Console.WriteLine("✅ Contact removed.");
                    else
                        Console.WriteLine("❌ Contact not found.");
                    break;

                case "3":
                    // Show all contacts
                    if (contacts.Count == 0)
                    {
                        Console.WriteLine("📭 No contacts yet.");
                    }
                    else
                    {
                        Console.WriteLine("\n📋 Contact list:");
                        foreach (var contact in contacts)
                        {
                            Console.WriteLine($"• {contact.Key} → {contact.Value}");
                        }
                    }
                    break;

                case "4":
                    // Search for a contact
                    Console.Write("Enter name to search: ");
                    string search = Console.ReadLine();

                    if (contacts.TryGetValue(search, out string phoneFound))
                        Console.WriteLine($"✅ Found: {search} → {phoneFound}");
                    else
                        Console.WriteLine("❌ Contact not found.");
                    break;

                case "5":
                    // Exit the program
                    running = false;
                    Console.WriteLine("👋 Goodbye!");
                    break;

                default:
                    // Invalid menu choice
                    Console.WriteLine("⚠️ Invalid choice. Please enter a number between 1 and 5.");
                    break;
            }
        }
    }
}
