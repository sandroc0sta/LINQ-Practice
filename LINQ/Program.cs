using System;
using System.Collections.Generic;
using System.Linq;

namespace Practice.LINQ
{
    class Program
    {
        public static void Main(string[] args)
        {
            // ----------------------------
            // Task 1: Filter even numbers
            // ----------------------------
            var numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

            // LINQ Where() filters numbers divisible by 2
            var evenNumbers = numbers.Where(n => n % 2 == 0).ToList();

            // Print filtered numbers
            foreach (int n in evenNumbers)
            {
                Console.Write(n + " ");
            }
            Console.WriteLine(); // new line for readability

            // ----------------------------
            // Task 2: Students with Grade > 70, ordered by Name
            // ----------------------------
            var students = new List<(string Name, int Grade)>
            {
                ("Ana", 85),
                ("Bruno", 60),
                ("Clara", 95),
                ("David", 70)
            };

            // Filter students with Grade > 70 and order alphabetically
            var sortedStudents = students
                .Where(s => s.Grade > 70)
                .OrderBy(s => s.Name)
                .ToList();

            foreach (var s in sortedStudents)
            {
                Console.WriteLine($"{s.Name} ({s.Grade})");
            }

            // ----------------------------
            // Task 3: Project only Names
            // ----------------------------
            var onlyNames = students
                .Select(s => s.Name) // Select only the Name property
                .ToList();

            foreach (var name in onlyNames)
            {
                Console.WriteLine(name);
            }

            // ----------------------------
            // Task 4: First number greater than 25, or -1
            // ----------------------------
            var nums = new List<int> { 10, 20, 30 };

            // FirstOrDefault returns first number > 25, default is 0 if none
            var first25 = nums.FirstOrDefault(n => n > 25);

            // Print -1 if no match, otherwise the number
            Console.WriteLine(first25 > 0 ? first25 : -1);

            // ----------------------------
            // Task 5: Group names by first letter
            // ----------------------------
            var names = new List<string> { "Alice", "Bob", "Charlie", "Anna", "Brian" };

            // GroupBy first letter (uppercase)
            var groupedByFirstLetter = names.GroupBy(n => n.Substring(0, 1).ToUpper());

            foreach (var group in groupedByFirstLetter)
            {
                // group.Key is the first letter, group contains all names in that group
                Console.WriteLine($"{group.Key}: {string.Join(", ", group)}");
            }

            // ----------------------------
            // Task 6: Join students with grades
            // ----------------------------
            var students2 = new List<(int Id, string Name)>
            {
                (1, "Alice"),
                (2, "Bob"),
                (3, "Charlie")
            };

            var grades = new List<(int StudentId, int Score)>
            {
                (1, 90),
                (2, 75),
                (3, 88)
            };

            // Join by student Id and StudentId
            var studentGrades = students2.Join(
                grades,
                s => s.Id,
                g => g.StudentId,
                (s, g) => new { s.Name, g.Score } // project Name + Score
            );

            foreach (var sg in studentGrades)
            {
                Console.WriteLine($"{sg.Name} - {sg.Score}");
            }

            // ----------------------------
            // Task 7: Count occurrences of words
            // ----------------------------
            var words = new List<string>
            {
                "apple", "banana", "apple", "orange", "banana", "apple"
            };

            // Group by word and count occurrences
            var wordCounts = words
                .GroupBy(w => w) // group identical words
                .Select(g => new { Word = g.Key, Count = g.Count() }); // project word + count

            foreach (var wc in wordCounts)
            {
                Console.WriteLine($"{wc.Word} - {wc.Count}");
            }

            // ----------------------------
            // Task 8: Complex query - filter + order + select
            // ----------------------------
            var employees = new List<(string Name, string Department, int Salary)>
            {
                ("Alice", "IT", 4000),
                ("Bob", "HR", 3500),
                ("Charlie", "IT", 2500),
                ("David", "IT", 5000),
                ("Eve", "Finance", 6000)
            };

            // Filter IT employees with salary > 3000, order descending by salary, select Name + Salary
            var sortedEmployees = employees
                .Where(e => e.Department == "IT" && e.Salary > 3000)
                .OrderByDescending(e => e.Salary)
                .Select(e => new { Name = e.Name, Salary = e.Salary });

            foreach (var e in sortedEmployees)
            {
                Console.WriteLine($"{e.Name} - {e.Salary}");
            }
        }
    }
}
