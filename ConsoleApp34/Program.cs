using System;
using System.Collections.Generic;
using System.Linq;

namespace CustomerOrdersApp
{
    class Customer
    {
        public int Id;
        public string Name;
        public string Surname;

        public Customer(int id, string name, string surname)
        {
            Id = id;
            Name = name;
            Surname = surname;
        }
    }

    class Purchase
    {
        public int Id;
        public int CustomerId;
        public DateTime PurchaseDate;
        public decimal Price;

        public Purchase(int id, int customerId, DateTime date, decimal price)
        {
            Id = id;
            CustomerId = customerId;
            PurchaseDate = date;
            Price = price;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Customer> customers = new List<Customer>()
            {
                new Customer(1, "Михайло", "Брусенський"),
                new Customer(2, "Михайло", "Шуліка"),
                new Customer(3, "Микита", "Луценко")
            };

            List<Purchase> purchases = new List<Purchase>()
            {
                new Purchase(1, 1, new DateTime(2026, 1, 4), 180),
                new Purchase(2, 1, new DateTime(2026, 1, 11), 420),
                new Purchase(3, 2, new DateTime(2026, 1, 9), 510),
                new Purchase(4, 2, new DateTime(2026, 2, 5), 680),
                new Purchase(5, 3, new DateTime(2026, 1, 14), 1250)
            };

            foreach (Customer c in customers)
            {
                decimal total = 0;
                foreach (Purchase p in purchases)
                {
                    if (p.CustomerId == c.Id) total += p.Price;
                }
                Console.WriteLine(c.Name + " " + c.Surname + ": " + total + " грн");
            }

            Customer topCustomer = null;
            decimal maxTotal = 0;
            foreach (Customer c in customers)
            {
                decimal total = 0;
                foreach (Purchase p in purchases)
                {
                    if (p.CustomerId == c.Id) total += p.Price;
                }
                if (total > maxTotal)
                {
                    maxTotal = total;
                    topCustomer = c;
                }
            }
            Console.WriteLine("Найбільший покупець: " + topCustomer.Name + " " + topCustomer.Surname + ": " + maxTotal + " грн");

            foreach (Customer c in customers)
            {
                int count = 0;
                decimal total = 0;
                decimal maxPrice = 0;
                foreach (Purchase p in purchases)
                {
                    if (p.CustomerId == c.Id)
                    {
                        count++;
                        total += p.Price;
                        if (p.Price > maxPrice) maxPrice = p.Price;
                    }
                }
                decimal avg = count > 0 ? total / count : 0;
                Console.WriteLine(c.Name + " " + c.Surname + ": " + count + " замовлень, середній чек " + avg + " грн");
                Console.WriteLine(c.Name + " " + c.Surname + ": Найдорожче замовлення " + maxPrice + " грн");
            }

            foreach (Customer c in customers)
            {
                int count = 0;
                decimal total = 0;
                foreach (Purchase p in purchases)
                {
                    if (p.CustomerId == c.Id)
                    {
                        count++;
                        total += p.Price;
                    }
                }
                if (total > 1000 && count >= 2)
                {
                    Console.WriteLine(c.Name + " " + c.Surname + ": " + total + " грн");
                }
            }

            Dictionary<int, (int count, decimal total)> monthStats = new Dictionary<int, (int, decimal)>();
            foreach (Purchase p in purchases)
            {
                int month = p.PurchaseDate.Month;
                if (!monthStats.ContainsKey(month)) monthStats[month] = (0, 0);
                monthStats[month] = (monthStats[month].count + 1, monthStats[month].total + p.Price);
            }
            foreach (var kvp in monthStats)
            {
                Console.WriteLine("Місяць " + kvp.Key + ": " + kvp.Value.count + " замовлень, загальна сума " + kvp.Value.total + " грн");
            }

            Console.ReadKey();
        }
    }
}