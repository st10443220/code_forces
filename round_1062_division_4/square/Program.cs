namespace Name
{
    class Program
    {
        static void Main(string[] args)
        {
            int? totalLines = int.Parse(Console.ReadLine());

            if (totalLines == null)
                return;

            List<string> content = [];

            for (int i = 0; i < totalLines; i++)
            {
                string? line = Console.ReadLine();
                content.Add(line);
            }

            foreach (var line in content)
            {
                if (line.Contains(" "))
                    Console.WriteLine(GetOutput(line));
            }
        }

        static string GetOutput(string line)
        {
            int[] numbers = line.Split(" ").Select(int.Parse).ToArray();
            int length = numbers[0];
            foreach (var number in numbers)
            {
                if (number != length)
                    return "NO";
            }

            return "YES";
        }
    }
}