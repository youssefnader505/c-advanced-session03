public static class BrowserHistorySimulator
{
    public static void Run()
    {
        Console.WriteLine("=== Exercise 6: Browser History (Undo) ===");

        var history = new Stack<string>();
        history.Push("google.com");
        history.Push("github.com");
        history.Push("stackoverflow.com");
        history.Push("youtube.com");
        history.Push("claude.ai");

        Console.WriteLine($"Current page (Peek): {history.Peek()}");

        for (var backCount = 0; backCount < 3; backCount++)
        {
            Console.WriteLine($"Back - leaving: {history.Pop()}");
        }

        Console.WriteLine($"Current page after going back: {history.Peek()}");

        while (history.TryPop(out string? page))
        {
            Console.WriteLine($"Back - leaving: {page}");
        }

        Console.WriteLine($"TryPop on empty stack: {history.TryPop(out string? previousPage)}");
        Console.WriteLine($"Popped page: {previousPage ?? "(none)"}");
        Console.WriteLine();
    }
}
