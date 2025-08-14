using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading;
using static qAssignment02.ListGenerator;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace qAssignment02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region LINQ - Element Operators 
            #region 1. Get first Product out of Stock 
            //var result = ProductsList.FirstOrDefault(p => p.UnitsInStock == 0);
            //Console.WriteLine(result?.ProductName??"Not Found");
            #endregion

            #region 2. Return the first product whose Price > 1000, unless there is no match, in which case null is returned.
            //var result = ProductsList.FirstOrDefault(p => p.UnitPrice > 1000);
            //Console.WriteLine(result?.ProductName??null);
            #endregion

            #region 3. Retrieve the second number greater than 5  
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = Arr.Where(n => n > 5).ElementAt(1);
            //Console.WriteLine(result);
            #endregion

            #endregion

            #region LINQ - Aggregate Operators 
            #region 1. Uses Count to get the number of odd numbers in the array 
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //int result = Arr.Count(p => p % 2 == 1);
            //Console.WriteLine(result);
            #endregion

            #region 2. Return a list of customers and how many orders each has. 
            //var result = CustomersList.GroupBy(g => g.CustomerName).Select(c => new
            //{
            //    name = c.Key,
            //    NumberOfOrders = c.Count()
            //});
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);   
            //}
            #endregion

            #region 3. Return a list of categories and how many products each has 
            //var result = ProductsList.GroupBy(p => p.Category).Select(p => new
            //{
            //    Category = p.Key,
            //    numOfProducts = p.Count()
            //});
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 4. Get the total of the numbers in an array. 
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //int result = Arr.Sum();
            //Console.WriteLine(result);
            #endregion

            #region 5. Get the total number of characters of all words in dictionary_english.txt (Read dictionary_english.txt into Array of String First). 
            //string[] words = File.ReadAllLines("dictionary_english.txt");
            //var result = words.Sum(p => p.Length);
            //Console.WriteLine(result);
            #endregion

            #region 6. Get the length of the shortest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First). 
            //string[] words = File.ReadAllLines("dictionary_english.txt");
            //var result=words.Min(p=>p.Length);
            //Console.WriteLine(result);
            #endregion

            #region 7. Get the length of the longest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First). 
            //string[] words = File.ReadAllLines("dictionary_english.txt");
            //var result = words.Max(p => p.Length);
            //Console.WriteLine(result);
            #endregion

            #region 8. Get the average length of the words in dictionary_english.txt (Read dictionary_english.txt into Array of String First). 
            //string[] words = File.ReadAllLines("dictionary_english.txt");
            //var result = words.Average(p => p.Length);
            //Console.WriteLine(result);
            #endregion
            #endregion

            #region LINQ - Ordering Operators
            #region 1. Sort a list of products by name 
            //fluent syntax
            //var result = ProductsList.OrderBy(p => p.ProductName);

            //query syntax
            //var result = from p in ProductsList
            //             orderby p.ProductName
            //             select p;
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 2. Uses a custom comparer to do a case-insensitive sort of the words in an array. 
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //Array.Sort(Arr, StringComparer.OrdinalIgnoreCase);
            //foreach (var item in Arr)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 3. Sort a list of products by units in stock from highest to lowest.
            //fluent syntax
            //var result = ProductsList.OrderByDescending(p => p.UnitsInStock);

            //query syntax
            //var result = from p in ProductsList
            //             orderby p.UnitsInStock descending
            //             select p;
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 4. Sort a list of digits, first by length of their name, and then alphabetically by the name itself. 
            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
            //var result = Arr.OrderBy(p => p.Length);
            //var result2=Arr.OrderBy(p => p);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            //Console.WriteLine("-----------------------");
            //foreach (var item in result2)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 5. Sort first by-word length and then by a case-insensitive sort of the words in an array. 
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var result = Arr.OrderBy(a => a).ThenBy(x=>x, StringComparer.OrdinalIgnoreCase);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 6. Sort a list of products, first by category, and then by unit price, from highest to lowest. 
            //var result = ProductsList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 7. Sort first by-word length and then by a case-insensitive descending sort of the words in an array. 
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var result = Arr.OrderByDescending(a => a.Length).ThenByDescending(s => s, StringComparer.OrdinalIgnoreCase);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 8. Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in the original array.
            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
            //var result = Arr.Where(element=> element.Length > 0 && element[1] == 'i').Reverse().ToList();
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #endregion

            #region LINQ – Transformation Operators
            #region 1. Return a sequence of just the names of a list of products. 
            //var result = ProductsList.Select(p => p.ProductName);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 2. Produce a sequence of the uppercase and lowercase versions of each word in the original array(Anonymous Types).
            //string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry"};
            //var result1 = words.Select(p => p.ToUpper());
            //var result2 = words.Select(p => p.ToLower());
            //Console.WriteLine("---- Upper case ----");
            //foreach (var item in result1)
            //{
            //    Console.WriteLine(item);
            //}
            //Console.WriteLine("---- Lower case ----");
            //foreach (var item in result2)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 3. Produce a sequence containing some properties of Products, including UnitPrice which is renamed to Price in the resulting type.
            //var result = ProductsList.Select(p => new
            //{
            //    Name = p.ProductName,
            //    Price = p.UnitPrice
            //});
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);

            //}
            #endregion

            #region 4. Determine if the value of int in an array matches their position in the array. 
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = Arr.Select((value, index) => value == index ? true : false);
            //for (int i = 0; i < Arr.Length; i++)
            //{
            //    Console.WriteLine($"{Arr[i]}: {result.ElementAt(i)}");
            //}
            #endregion

            #region 5. Returns all pairs of numbers from both arrays such that the number from numbersA is less than the number from numbersB.
            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };
            //var compare = numbersA.SelectMany(a => numbersB, (a, b) => new { a, b }).Where(x => x.a < x.b);
            //foreach (var item in compare)
            //{
            //    Console.WriteLine($"{item.a} is less than {item.b}");
            //}
            #endregion

            #region 6. Select all orders where the order total is less than 500.00.
            //var result = from c in CustomersList
            //             from o in c.Orders
            //             where o.Total < 500
            //             select new
            //             {
            //                 Name=c.CustomerName,
            //                 Order=o.OrderID,
            //                 Total=o.Total
            //             };
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 7. Select all orders where the order was made in 1998 or later. 
            //var result = from C in CustomersList
            //             from o in C.Orders
            //             where o.OrderDate >= new DateTime(1998, 1, 1)
            //             select new
            //             {
            //                 Name = C.CustomerName,
            //                 OrderID=o.OrderID,
            //                 Date=o.OrderDate
            //             };
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #endregion



        }
    }
}
