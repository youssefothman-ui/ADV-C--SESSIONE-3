namespace ADV_C__SESSIONE_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region EXR 1
            List<int> grades = new List<int>
        {
            85, 92, 78, 95, 88, 70, 100, 65
        };

            // 1. Print collection
            Console.WriteLine("Grades: " + string.Join(", ", grades));

            // 2. Count, first and last
            Console.WriteLine("Count: " + grades.Count);
            Console.WriteLine("First: " + grades.First());
            Console.WriteLine("Last: " + grades.Last());

            // 3. Sort ascending
            grades.Sort();
            Console.WriteLine("Sorted: " + string.Join(", ", grades));

            // 4. First grade above 90
            Console.WriteLine("First above 90: " +
                grades.FirstOrDefault(g => g > 90));

            // 5. All grades below 75
            var failing = grades.Where(g => g < 75).ToList();
            Console.WriteLine("Failing grades: " +
                string.Join(", ", failing));

            // 6. Remove failing grades
            grades.RemoveAll(g => g < 75);
            Console.WriteLine("After removing failing: " +
                string.Join(", ", grades));

            // 7. Check if any grade equals 100
            Console.WriteLine("Has 100? " + grades.Contains(100));

            // 8. Convert grades to strings
            List<string> messages = grades
                .Select(g => "Grade: " + g)
                .ToList();

            Console.WriteLine(string.Join(", ", messages));
            #endregion

            #region EXR 2


            #endregion
        }
    }
}
