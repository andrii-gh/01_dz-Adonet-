using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Text;

namespace _01_dz_Adonet_
{
    internal class Program
    {
        static string connectionString;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Title = "Sales Management System";

            // get connection string from config file
            connectionString = ConfigurationManager.ConnectionStrings["SalesDB"].ConnectionString;

            bool exit = false;
            while (!exit)
            {
                ShowMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ShowAllBuyers();
                        break;
                    case "2":
                        ShowAllSellers();
                        break;
                    case "3":
                        ShowSalesBySeller();
                        break;
                    case "4":
                        ShowSalesByAmount();
                        break;
                    case "5":
                        ShowMinMaxSalesByBuyer();
                        break;
                    case "6":
                        ShowFirstSaleBySeller();
                        break;
                    case "0":
                        exit = true;
                        Console.WriteLine("\nThank you for using the program! Goodbye!");
                        break;
                    default:
                        Console.WriteLine("\nInvalid choice! Try again.");
                        break;
                }

                if (!exit)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("SALES MANAGEMENT SYSTEM");
            Console.WriteLine("1. Show all buyers");
            Console.WriteLine("2. Show all sellers");
            Console.WriteLine("3. Show sales by specific seller");
            Console.WriteLine("4. Show sales above a certain amount");
            Console.WriteLine("5. Show min and max purchase of a buyer");
            Console.WriteLine("6. Show first sale of a seller");
            Console.WriteLine("0. Exit");
            Console.Write("Choose an option: ");
        }

        static void ShowAllBuyers()
        {
            Console.Clear();
            Console.WriteLine("ALL BUYERS\n");

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    Console.WriteLine("Database connection established!\n");

                    string query = "select Id, FirstName, LastName from Buyers order by LastName, FirstName";
                    SqlCommand command = new SqlCommand(query, con);

                    SqlDataReader reader = command.ExecuteReader();

                    Console.WriteLine($"{"ID",-5} {"First Name",-15} {"Last Name",-15}");
                    Console.WriteLine(new string('-', 40));

                    while (reader.Read())
                    {
                        Console.WriteLine($"{reader["Id"],-5} {reader["FirstName"],-15} {reader["LastName"],-15}");
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        static void ShowAllSellers()
        {
            Console.Clear();
            Console.WriteLine("ALL SELLERS\n");

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    Console.WriteLine("Database connection established!\n");

                    string query = "select Id, FirstName, LastName from Sellers order by LastName, FirstName";
                    SqlCommand command = new SqlCommand(query, con);

                    SqlDataReader reader = command.ExecuteReader();

                    Console.WriteLine($"{"ID",-5} {"First Name",-15} {"Last Name",-15}");
                    Console.WriteLine(new string('-', 40));

                    while (reader.Read())
                    {
                        Console.WriteLine($"{reader["Id"],-5} {reader["FirstName"],-15} {reader["LastName"],-15}");
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        static void ShowSalesBySeller()
        {
            Console.Clear();
            Console.WriteLine("SALES BY SPECIFIC SELLER\n");

            Console.Write("Enter seller first name: ");
            string firstName = Console.ReadLine();

            Console.Write("Enter seller last name: ");
            string lastName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            {
                Console.WriteLine("First name and last name cannot be empty!");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    Console.WriteLine("\nDatabase connection established!\n");

                    string query = @"select s.Id, s.Amount, s.SaleDate,
                                            b.FirstName + ' ' + b.LastName as BuyerName,
                                            sel.FirstName + ' ' + sel.LastName as SellerName
                                     from Sales s
                                     inner join Buyers b on s.BuyerId = b.Id
                                     inner join Sellers sel on s.SellerId = sel.Id
                                     where sel.FirstName = @firstName and sel.LastName = @lastName
                                     order by s.SaleDate desc";

                    SqlCommand command = new SqlCommand(query, con);
                    command.Parameters.AddWithValue("@firstName", firstName);
                    command.Parameters.AddWithValue("@lastName", lastName);

                    SqlDataReader reader = command.ExecuteReader();

                    if (!reader.HasRows)
                    {
                        Console.WriteLine($"Seller {firstName} {lastName} has no sales.");
                        reader.Close();
                        return;
                    }

                    Console.WriteLine($"{"ID",-5} {"Buyer",-25} {"Amount",-15} {"Sale Date",-20}");
                    Console.WriteLine(new string('-', 70));

                    decimal totalAmount = 0;
                    int count = 0;

                    while (reader.Read())
                    {
                        Console.WriteLine($"{reader["Id"],-5} {reader["BuyerName"],-25} {Convert.ToDecimal(reader["Amount"]),15:C2} {Convert.ToDateTime(reader["SaleDate"]),20:dd.MM.yyyy HH:mm}");
                        totalAmount += Convert.ToDecimal(reader["Amount"]);
                        count++;
                    }

                    reader.Close();

                    Console.WriteLine(new string('-', 70));
                    Console.WriteLine($"Total sales: {count}");
                    Console.WriteLine($"Total amount: {totalAmount:C2}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        static void ShowSalesByAmount()
        {
            Console.Clear();
            Console.WriteLine("SALES ABOVE SPECIFIED AMOUNT\n");

            Console.Write("Enter minimum amount: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal minAmount) || minAmount < 0)
            {
                Console.WriteLine("Invalid amount!");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    Console.WriteLine("\nDatabase connection established!\n");

                    string query = @"select s.Id, s.Amount, s.SaleDate,
                                            b.FirstName + ' ' + b.LastName as BuyerName,
                                            sel.FirstName + ' ' + sel.LastName as SellerName
                                     from Sales s
                                     inner join Buyers b on s.BuyerId = b.Id
                                     inner join Sellers sel on s.SellerId = sel.Id
                                     where s.Amount > @minAmount
                                     order by s.Amount desc";

                    SqlCommand command = new SqlCommand(query, con);
                    command.Parameters.AddWithValue("@minAmount", minAmount);

                    SqlDataReader reader = command.ExecuteReader();

                    if (!reader.HasRows)
                    {
                        Console.WriteLine($"No sales above {minAmount:C2}");
                        reader.Close();
                        return;
                    }

                    Console.WriteLine($"{"ID",-5} {"Buyer",-25} {"Seller",-25} {"Amount",-15} {"Date",-20}");
                    Console.WriteLine(new string('-', 95));

                    while (reader.Read())
                    {
                        Console.WriteLine($"{reader["Id"],-5} {reader["BuyerName"],-25} {reader["SellerName"],-25} {Convert.ToDecimal(reader["Amount"]),15:C2} {Convert.ToDateTime(reader["SaleDate"]),20:dd.MM.yyyy HH:mm}");
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        static void ShowMinMaxSalesByBuyer()
        {
            Console.Clear();
            Console.WriteLine("MIN AND MAX PURCHASE OF BUYER\n");

            Console.Write("Enter buyer first name: ");
            string firstName = Console.ReadLine();

            Console.Write("Enter buyer last name: ");
            string lastName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            {
                Console.WriteLine("First name and last name cannot be empty!");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    Console.WriteLine("\nDatabase connection established!\n");

                    string query = @"select s.Id, s.Amount, s.SaleDate,
                                            sel.FirstName + ' ' + sel.LastName as SellerName
                                     from Sales s
                                     inner join Buyers b on s.BuyerId = b.Id
                                     inner join Sellers sel on s.SellerId = sel.Id
                                     where b.FirstName = @firstName and b.LastName = @lastName";

                    SqlCommand command = new SqlCommand(query, con);
                    command.Parameters.AddWithValue("@firstName", firstName);
                    command.Parameters.AddWithValue("@lastName", lastName);

                    SqlDataReader reader = command.ExecuteReader();

                    if (!reader.HasRows)
                    {
                        Console.WriteLine($"Buyer {firstName} {lastName} has no purchases.");
                        reader.Close();
                        return;
                    }

                    List<SaleInfo> sales = new List<SaleInfo>();

                    while (reader.Read())
                    {
                        sales.Add(new SaleInfo
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Amount = Convert.ToDecimal(reader["Amount"]),
                            SaleDate = Convert.ToDateTime(reader["SaleDate"]),
                            SellerName = reader["SellerName"].ToString()
                        });
                    }

                    reader.Close();

                    SaleInfo maxSale = null;
                    SaleInfo minSale = null;

                    foreach (var sale in sales)
                    {
                        if (maxSale == null || sale.Amount > maxSale.Amount)
                            maxSale = sale;
                        if (minSale == null || sale.Amount < minSale.Amount)
                            minSale = sale;
                    }

                    Console.WriteLine($"\nBuyer: {firstName} {lastName}");
                    Console.WriteLine(new string('-', 70));

                    Console.WriteLine("\n--- MOST EXPENSIVE PURCHASE ---");
                    Console.WriteLine($"ID: {maxSale.Id}");
                    Console.WriteLine($"Amount: {maxSale.Amount:C2}");
                    Console.WriteLine($"Date: {maxSale.SaleDate:dd.MM.yyyy HH:mm}");
                    Console.WriteLine($"Seller: {maxSale.SellerName}");

                    Console.WriteLine("\n--- CHEAPEST PURCHASE ---");
                    Console.WriteLine($"ID: {minSale.Id}");
                    Console.WriteLine($"Amount: {minSale.Amount:C2}");
                    Console.WriteLine($"Date: {minSale.SaleDate:dd.MM.yyyy HH:mm}");
                    Console.WriteLine($"Seller: {minSale.SellerName}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        static void ShowFirstSaleBySeller()
        {
            Console.Clear();
            Console.WriteLine("FIRST SALE OF SELLER\n");

            Console.Write("Enter seller first name: ");
            string firstName = Console.ReadLine();

            Console.Write("Enter seller last name: ");
            string lastName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            {
                Console.WriteLine("First name and last name cannot be empty!");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    Console.WriteLine("\nDatabase connection established!\n");

                    string query = @"select top 1 s.Id, s.Amount, s.SaleDate,
                                            b.FirstName + ' ' + b.LastName as BuyerName
                                     from Sales s
                                     inner join Buyers b on s.BuyerId = b.Id
                                     inner join Sellers sel on s.SellerId = sel.Id
                                     where sel.FirstName = @firstName and sel.LastName = @lastName
                                     order by s.SaleDate asc";

                    SqlCommand command = new SqlCommand(query, con);
                    command.Parameters.AddWithValue("@firstName", firstName);
                    command.Parameters.AddWithValue("@lastName", lastName);

                    SqlDataReader reader = command.ExecuteReader();

                    if (!reader.HasRows)
                    {
                        Console.WriteLine($"Seller {firstName} {lastName} has no sales.");
                        reader.Close();
                        return;
                    }

                    Console.WriteLine($"\nSeller: {firstName} {lastName}");
                    Console.WriteLine(new string('-', 70));

                    while (reader.Read())
                    {
                        Console.WriteLine($"ID: {reader["Id"]}");
                        Console.WriteLine($"Amount: {Convert.ToDecimal(reader["Amount"]):C2}");
                        Console.WriteLine($"Date: {Convert.ToDateTime(reader["SaleDate"]):dd.MM.yyyy HH:mm}");
                        Console.WriteLine($"Buyer: {reader["BuyerName"]}");
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }

    class SaleInfo
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public DateTime SaleDate { get; set; }
        public string SellerName { get; set; }
    }
}