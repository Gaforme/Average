public class GradeStatistics
{
    public static void Main(string[] args)
    {
        double[] grades = new double[5];

        Console.WriteLine("Введите 5 оценок:");

        for (int i = 0; i < grades.Length; i++)
        {
            Console.Write($"Оценка #{i + 1}: ");
            grades[i] = Convert.ToDouble(Console.ReadLine());
        }

        double sum = 0;
        double maxGrade = grades[0];
        double minGrade = grades[0];

        foreach (double grade in grades)
        {
            sum += grade;
            if (grade > maxGrade)
            {
                maxGrade = grade;
            }
            if (grade < minGrade)
            {
                minGrade = grade;
            }
        }

        double averageGrade = sum / grades.Length;

        Console.WriteLine("\n--- Статистика оценок ---");
        Console.WriteLine($"Средний балл: {averageGrade}");
        Console.WriteLine($"Максимальная оценка: {maxGrade}");
        Console.WriteLine($"Минимальная оценка: {minGrade}");
    }
}