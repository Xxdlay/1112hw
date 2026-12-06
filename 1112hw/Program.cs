using System;
using System.Collections.Generic;
using System.Linq;

namespace Homework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Firm[] firms =
            {
                new Firm(
                    "Tasty Food Ltd",
                    DateTime.Today.AddYears(-4),
                    "Marketing",
                    "John White",
                    150,
                    "10 Baker Street, London",
                    new List<CompanyEmployee>
                    {
                        new CompanyEmployee("Lionel Messi", "Manager", "234-555-01", "lionel@mail.com", 3200),
                        new CompanyEmployee("David Miller", "Developer", "099-111-22", "diana@mail.com", 2400)
                    }
                ),
                new Firm(
                    "White Cloud IT",
                    DateTime.Today.AddYears(-1),
                    "IT",
                    "Mark Black",
                    220,
                    "25 Oxford Road, London",
                    new List<CompanyEmployee>
                    {
                        new CompanyEmployee("Lionel Ritchie", "Manager", "231-888-99", "dimitri@mail.com", 4100),
                        new CompanyEmployee("Sara Connor", "Designer", "123-444-55", "sara@mail.com", 1900)
                    }
                ),
                new Firm(
                    "Green Food Market",
                    DateTime.Today.AddDays(-123),
                    "Food Retail",
                    "Paul Brown",
                    80,
                    "12 Main Street, Berlin",
                    new List<CompanyEmployee>
                    {
                        new CompanyEmployee("Alexey Petrov", "Manager", "239-777-66", "alex@mail.com", 2100)
                    }
                ),
                new Firm(
                    "Prime Media",
                    DateTime.Today.AddYears(-5),
                    "Marketing",
                    "Chris White",
                    350,
                    "5 High Street, London",
                    new List<CompanyEmployee>
                    {
                        new CompanyEmployee("Liam Vance", "Analyst", "555-232-11", "liam@mail.com", 2700)
                    }
                )
            };

            // Task 1 (Query syntax)
            Console.WriteLine("=== Task 1 (Query Syntax) ===");

            var allFirms = from f in firms select f;
            PrintCollection("All firms:", allFirms);

            var foodFirms = from f in firms where f.Name.Contains("Food") select f;
            PrintCollection("Name contains 'Food':", foodFirms);

            var marketingFirms = from f in firms where f.BusinessProfile == "Marketing" select f;
            PrintCollection("Marketing firms:", marketingFirms);

            var marketingOrIt = from f in firms where f.BusinessProfile == "Marketing" || f.BusinessProfile == "IT" select f;
            PrintCollection("Marketing or IT:", marketingOrIt);

            var moreThan100 = from f in firms where f.EmployeesCount > 100 select f;
            PrintCollection("Employees > 100:", moreThan100);

            var from100To300 = from f in firms where f.EmployeesCount >= 100 && f.EmployeesCount <= 300 select f;
            PrintCollection("Employees 100..300:", from100To300);

            var inLondon = from f in firms where f.Address.Contains("London") select f;
            PrintCollection("In London:", inLondon);

            var directorWhite = from f in firms where f.DirectorFullName.EndsWith("White") select f;
            PrintCollection("Director last name 'White':", directorWhite);

            var olderThan2Years = from f in firms where f.FoundedDate < DateTime.Today.AddYears(-2) select f;
            PrintCollection("Founded more than 2 years ago:", olderThan2Years);

            var founded123DaysAgo = from f in firms where (DateTime.Today - f.FoundedDate).Days == 123 select f;
            PrintCollection("Founded 123 days ago:", founded123DaysAgo);

            var blackDirectorAndWhiteName = from f in firms
                                            where f.DirectorFullName.EndsWith("Black") && f.Name.Contains("White")
                                            select f;
            PrintCollection("Director 'Black' and name contains 'White':", blackDirectorAndWhiteName);

            Console.WriteLine("==========");

            // Task 2 (Extension methods syntax)
            Console.WriteLine("=== Task 2 (Extension Methods) ===");

            PrintCollection("All firms (ext):", firms.Select(f => f));
            PrintCollection("Name contains 'Food' (ext):", firms.Where(f => f.Name.Contains("Food")));
            PrintCollection("Marketing (ext):", firms.Where(f => f.BusinessProfile == "Marketing"));
            PrintCollection("Marketing or IT (ext):", firms.Where(f => f.BusinessProfile == "Marketing" || f.BusinessProfile == "IT"));
            PrintCollection("Employees > 100 (ext):", firms.Where(f => f.EmployeesCount > 100));
            PrintCollection("Employees 100..300 (ext):", firms.Where(f => f.EmployeesCount >= 100 && f.EmployeesCount <= 300));
            PrintCollection("In London (ext):", firms.Where(f => f.Address.Contains("London")));
            PrintCollection("Director 'White' (ext):", firms.Where(f => f.DirectorFullName.EndsWith("White")));
            PrintCollection("Founded > 2 years ago (ext):", firms.Where(f => f.FoundedDate < DateTime.Today.AddYears(-2)));
            PrintCollection("Founded 123 days ago (ext):", firms.Where(f => (DateTime.Today - f.FoundedDate).Days == 123));
            PrintCollection("Director 'Black' & name 'White' (ext):",
                firms.Where(f => f.DirectorFullName.EndsWith("Black") && f.Name.Contains("White")));

            Console.WriteLine("==========");

            // Task 3
            Console.WriteLine("=== Task 3 ===");

            Firm targetFirm = firms[0];
            var firmEmployees = targetFirm.Employees;
            PrintCollection($"Employees of '{targetFirm.Name}':", firmEmployees);

            double minSalary = 2500;
            var highSalary = targetFirm.Employees.Where(e => e.Salary > minSalary);
            PrintCollection($"Employees of '{targetFirm.Name}' with salary > {minSalary}:", highSalary);

            var allManagers = firms.SelectMany(f => f.Employees).Where(e => e.Position == "Manager");
            PrintCollection("All managers across all firms:", allManagers);

            var phoneStarts23 = firms.SelectMany(f => f.Employees).Where(e => e.Phone.StartsWith("23"));
            PrintCollection("Phone starts with '23':", phoneStarts23);

            var emailStartsDi = firms.SelectMany(f => f.Employees).Where(e => e.Email.StartsWith("di"));
            PrintCollection("Email starts with 'di':", emailStartsDi);

            var nameLionel = firms.SelectMany(f => f.Employees).Where(e => e.FullName.StartsWith("Lionel"));
            PrintCollection("First name 'Lionel':", nameLionel);

            Console.WriteLine("==========");

            // Task 4
            Console.WriteLine("=== Task 4 ===");
            int[] nums = { 121, 75, 81 };

            var sortedByDigitSumAsc = nums.OrderBy(n => SumDigits(n));
            PrintCollection("Sorted by digit sum (asc):", sortedByDigitSumAsc);

            var sortedByDigitSumDesc = nums.OrderByDescending(n => SumDigits(n));
            PrintCollection("Sorted by digit sum (desc):", sortedByDigitSumDesc);
        }

        static int SumDigits(int number)
        {
            int n = Math.Abs(number);
            int sum = 0;
            while (n > 0)
            {
                sum += n % 10;
                n /= 10;
            }
            return sum;
        }

        static void PrintCollection<T>(string title, IEnumerable<T> items)
        {
            Console.WriteLine(title);
            foreach (T item in items)
            {
                Console.WriteLine("  " + item);
            }
        }
    }
}