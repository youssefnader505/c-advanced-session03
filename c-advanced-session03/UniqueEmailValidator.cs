public static class UniqueEmailValidator
{
    public static void Run()
    {
        Console.WriteLine("=== Exercise 4: Unique Email Validator ===");

        var emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "ahmed@test.com",
            "AHMED@test.com",
            "sara@test.com",
            "Sara@Test.Com"
        };

        Console.WriteLine($"Unique email count: {emails.Count}");
        Console.WriteLine("The count is 2 because the case-insensitive comparer treats differently cased versions as the same email.");

        var setA = new HashSet<int> { 1, 2, 3, 4, 5 };
        var setB = new HashSet<int> { 4, 5, 6, 7, 8 };

        var union = new HashSet<int>(setA);
        union.UnionWith(setB);
        Console.WriteLine($"Union: {string.Join(", ", union.Order())}");

        var intersection = new HashSet<int>(setA);
        intersection.IntersectWith(setB);
        Console.WriteLine($"Intersection: {string.Join(", ", intersection.Order())}");

        var difference = new HashSet<int>(setA);
        difference.ExceptWith(setB);
        Console.WriteLine($"Set A except Set B: {string.Join(", ", difference.Order())}");

        Console.WriteLine($"{{1, 2}} is a subset of Set A: {new HashSet<int> { 1, 2 }.IsSubsetOf(setA)}");
        Console.WriteLine();
    }
}
