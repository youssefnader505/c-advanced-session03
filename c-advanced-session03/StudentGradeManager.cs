public static class StudentGradeManager
{
    public static void Run()
    {
        Console.WriteLine("=== Exercise 1: Student Grade Manager ===");

        var grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };
        Console.WriteLine($"Grades: {string.Join(", ", grades)}");
        Console.WriteLine($"Count: {grades.Count}");
        Console.WriteLine($"First grade: {grades[0]}");
        Console.WriteLine($"Last grade: {grades[^1]}");

        grades.Sort();
        Console.WriteLine($"Sorted ascending: {string.Join(", ", grades)}");
        Console.WriteLine($"First grade above 90: {grades.First(grade => grade > 90)}");

        var failingGrades = grades.Where(grade => grade < 75).ToList();
        Console.WriteLine($"Failing grades: {string.Join(", ", failingGrades)}");

        grades.RemoveAll(grade => grade < 75);
        Console.WriteLine($"After removing failing grades: {string.Join(", ", grades)}");
        Console.WriteLine($"Contains a grade of 100: {grades.Any(grade => grade == 100)}");

        List<string> gradeLabels = grades.Select(grade => $"Grade: {grade}").ToList();
        Console.WriteLine($"Grade labels: {string.Join(", ", gradeLabels)}");
        Console.WriteLine();
    }
}
