public static class PrintQueueSimulator
{
    public static void Run()
    {
        Console.WriteLine("=== Exercise 5: Print Queue Simulator ===");

        var documents = new Queue<string>();
        documents.Enqueue("Report.pdf");
        documents.Enqueue("Invoice.pdf");
        documents.Enqueue("Letter.docx");
        documents.Enqueue("Resume.pdf");
        documents.Enqueue("Photo.jpg");

        Console.WriteLine($"Queue: {string.Join(", ", documents)}");
        Console.WriteLine($"Count: {documents.Count}");
        Console.WriteLine($"Next document (Peek): {documents.Peek()}");

        while (documents.TryDequeue(out string? document))
        {
            Console.WriteLine($"Printing: {document}");
        }

        Console.WriteLine($"TryDequeue on empty queue: {documents.TryDequeue(out string? nextDocument)}");
        Console.WriteLine($"Dequeued document: {nextDocument ?? "(none)"}");
        Console.WriteLine();
    }
}
