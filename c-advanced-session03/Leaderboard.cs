public static class Leaderboard
{
    public static void Run()
    {
        Console.WriteLine("=== Exercise 2: Leaderboard ===");

        var players = new SortedList<int, string>
        {
            [500] = "Ahmed",
            [200] = "Sara",
            [800] = "Ali",
            [350] = "Mona"
        };

        Console.WriteLine("Players sorted by score:");
        foreach (var (score, player) in players)
        {
            Console.WriteLine($"{score}: {player}");
        }

        Console.WriteLine($"First score: {players.Keys[0]}");
        Console.WriteLine($"First player: {players.Values[0]}");
        Console.WriteLine($"Score 500 exists: {players.ContainsKey(500)}");

        if (players.TryGetValue(999, out string? missingPlayer))
        {
            Console.WriteLine($"Player with score 999: {missingPlayer}");
        }
        else
        {
            Console.WriteLine("No player found with score 999.");
        }

        players.Remove(200);
        Console.WriteLine("After removing score 200:");
        foreach (var (score, player) in players)
        {
            Console.WriteLine($"{score}: {player}");
        }

        Console.WriteLine();
    }
}
