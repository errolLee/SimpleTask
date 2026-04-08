namespace SimpleTask
{
    internal class Program
    {
        static void Main(string[] args)

            
        {
            string name = "Errol";
            Console.WriteLine($"Hello, {name}");

            Console.Write("English: ");
            bool isEnglishValid = double.TryParse(Console.ReadLine(), out double englishGrade);
            Console.Write("Math: ");
            bool isMathValid = double.TryParse(Console.ReadLine(), out double mathGrade);
            Console.Write("Science: ");
            bool isScienceValid = double.TryParse(Console.ReadLine(), out double scienceGrade);
            Console.Write("Filipino: ");
            bool isFilipinoValid = double.TryParse(Console.ReadLine(), out double filipinoGrade);

            double averageGrade = (englishGrade + mathGrade + scienceGrade + filipinoGrade) / 4;

            Console.WriteLine($"Average Grade: {averageGrade}");
            Console.WriteLine($"Thank you {name}");
        }
    }
}
