public static class PhoneBook
{
    public static void Run()
    {
        Console.WriteLine("=== Exercise 3: Phone Book ===");

        var contacts = new Dictionary<string, string>
        {
            ["Ahmed"] = "555-0101",
            ["Sara"] = "555-0102",
            ["Ali"] = "555-0103",
            ["Mona"] = "555-0104"
        };

        contacts["Lina"] = "555-0105";
        Console.WriteLine($"Added Lina: {contacts["Lina"]}");

        try
        {
            contacts.Add("Ahmed", "555-0198");
        }
        catch (ArgumentException exception)
        {
            Console.WriteLine($"Add duplicate: {exception.Message}");
        }

        Console.WriteLine($"TryAdd duplicate Sara: {contacts.TryAdd("Sara", "555-0197")}");
        Console.WriteLine($"Contact 'Noah' exists: {contacts.ContainsKey("Noah")}");
        Console.WriteLine($"Noah's number: {contacts.GetValueOrDefault("Noah", "Not Found")}");
        Console.WriteLine($"Names: {string.Join(", ", contacts.Keys)}");
        Console.WriteLine($"Phone numbers: {string.Join(", ", contacts.Values)}");
        Console.WriteLine();
    }
}
