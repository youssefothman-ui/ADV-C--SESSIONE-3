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

            SortedDictionary<int, string> players =
           new SortedDictionary<int, string>();

            // 1. Add players
            players.Add(500, "Ahmed");
            players.Add(200, "Sara");
            players.Add(800, "Ali");
            players.Add(350, "Mona");

            // 2. Print all entries
            Console.WriteLine("Leaderboard:");

            foreach (var player in players)
            {
                Console.WriteLine(player.Key + " = " + player.Value);
            }

            // 3. First key and value
            Console.WriteLine("First Key: " + players.First().Key);
            Console.WriteLine("First Value: " + players.First().Value);

            // 4. Check if score 500 exists
            Console.WriteLine("Score 500 exists: " +
                players.ContainsKey(500));

            // 5. Safely get player with score 999
            if (players.TryGetValue(999, out string name))
                Console.WriteLine("Player: " + name);
            else
                Console.WriteLine("Player not found");

            // 6. Remove score 200
            players.Remove(200);

            Console.WriteLine("Updated Leaderboard:");

            foreach (var player in players)
            {
                Console.WriteLine(player.Key + " = " + player.Value);
            #endregion

                #region EXR 3

                // 1. Create phone book
                Dictionary<string, string> contacts =
                    new Dictionary<string, string>()
                {
            { "Ahmed", "01011111111" },
            { "Sara", "01022222222" },
            { "Ali", "01033333333" },
            { "Mona", "01044444444" }
                };

                // 2. Add or update using []
                contacts["Omar"] = "01055555555";

                // 3. Add duplicate using Add()
                try
                {
                    contacts.Add("Ahmed", "01099999999");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }

                // 4. TryAdd duplicate
                bool result = contacts.TryAdd("Ahmed", "01088888888");

                Console.WriteLine("TryAdd succeeded: " + result);

                // 5. Search for contact that doesn't exist
                Console.WriteLine("Contains John: " +
                    contacts.ContainsKey("John"));

                // 6. Get contact with fallback
                string phone = contacts.GetValueOrDefault(
                    "John", "Not Found");

                Console.WriteLine("John's Phone: " + phone);

                // 7. Print all keys
                Console.WriteLine("Names: " +
                    string.Join(", ", contacts.Keys));

                // Print all values
                Console.WriteLine("Numbers: " +
                    string.Join(", ", contacts.Values));
                #endregion


                #region EXR 4


                // 1. Create case-insensitive HashSet
                HashSet<string> emails =
                    new HashSet<string>(
                        StringComparer.OrdinalIgnoreCase);

                // 2. Add emails
                emails.Add("ahmed@test.com");
                emails.Add("AHMED@test.com");
                emails.Add("sara@test.com");
                emails.Add("Sara@Test.Com");

                // 3. Print Count
                Console.WriteLine("Email Count: " + emails.Count);

                // 4. Create two sets
                HashSet<int> setA = new HashSet<int>
        { 1, 2, 3, 4, 5 };

                HashSet<int> setB = new HashSet<int>
        { 4, 5, 6, 7, 8 };

                // UnionWith
                HashSet<int> union = new HashSet<int>(setA);
                union.UnionWith(setB);

                Console.WriteLine("Union: " +
                    string.Join(", ", union));

                // IntersectWith
                HashSet<int> intersection = new HashSet<int>(setA);
                intersection.IntersectWith(setB);

                Console.WriteLine("Intersection: " +
                    string.Join(", ", intersection));

                // ExceptWith
                HashSet<int> difference = new HashSet<int>(setA);
                difference.ExceptWith(setB);

                Console.WriteLine("Difference: " +
                    string.Join(", ", difference));

                // 6. IsSubsetOf
                HashSet<int> smallSet = new HashSet<int>
        { 1, 2 };

                Console.WriteLine("Is Subset: " +
                    smallSet.IsSubsetOf(setA));
                #endregion


                #region EXR 5

                // Create Queue
                Queue<string> printer = new Queue<string>();

                // Add 5 documents
                printer.Enqueue("Report.pdf");
                printer.Enqueue("Invoice.pdf");
                printer.Enqueue("Letter.docx");
                printer.Enqueue("Resume.pdf");
                printer.Enqueue("Photo.jpg");

                // 1. Print queue and count
                Console.WriteLine("Printer Queue:");

                foreach (string document in printer)
                {
                    Console.WriteLine(document);
                }

                Console.WriteLine("Count: " + printer.Count);

                // 2. Peek
                Console.WriteLine("Next Document: " + printer.Peek());

                // 3. Process queue
                while (printer.Count > 0)
                {
                    string document = printer.Dequeue();

                    Console.WriteLine("Printing: " + document);
                }

                // 4. TryDequeue on empty queue
                if (printer.TryDequeue(out string nextDocument))
                {
                    Console.WriteLine("Printing: " + nextDocument);
                }
                else
                {
                    Console.WriteLine("Queue is empty!");
                #endregion

                    #region EXR 6
                    // Create Stack
                    Stack<string> history = new Stack<string>();

                    // 1. Push URLs
                    history.Push("google.com");
                    history.Push("github.com");
                    history.Push("stackoverflow.com");
                    history.Push("youtube.com");
                    history.Push("claude.ai");

                    // 2. Peek current page
                    Console.WriteLine("Current Page: " + history.Peek());

                    // 3. Press back 3 times
                    for (int i = 0; i < 3; i++)
                    {
                        string page = history.Pop();

                        Console.WriteLine("Leaving: " + page);
                    }

                    // 4. Current page after going back
                    Console.WriteLine("Current Page: " + history.Peek());

                    // 5. TryPop on empty stack
                    // Empty the remaining stack first
                    while (history.Count > 0)
                    {
                        history.Pop();
                    }

                    if (history.TryPop(out string lastPage))
                    {
                        Console.WriteLine("Page: " + lastPage);
                    }
                    else
                    {
                        Console.WriteLine("Stack is empty!");
                    #endregion

                    }
                }
            }
        }
    }
}
