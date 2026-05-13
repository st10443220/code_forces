/* How it works
2 3 1 4
1 3 2 4
1 2 3 4

[1] [2] [3] [4] [5]
-------------------
(3) (2)  1   3   4 -> (3), (2) -> (2,3,x,x,x)
(2)  3  (1)  3   4 -> (1), (2) -> (1,x,2,x,x)
 1  (3) (2)  3   4 -> (3), (2) -> (x,2,3,x,x)
 1   2   3   3   4
*/

// Check if n < n+1 -> nothing else -> check if n % 2 != n+1 % 2 -> switch else dont

string[] data = GetFileContents("data.txt");


for (int i = 0; i < data.Length; i++)
{
    var line = data[i];

    if (ContainsSpace(line))
    {
        int[] numbers = GetNumbersArray(line);

        numbers = SwapNumbersWithDifferentParities(numbers);

        PrintIsamatdinsNumbers(numbers);
    }
}

void PrintIsamatdinsNumbers(int[] numbers)
{
    Console.WriteLine(string.Join(" ", numbers));
}

string[] GetFileContents(string fileName)
=> File.ReadAllLines(fileName);

bool ContainsSpace(string line)
=> line.Contains(" ");

int[] GetNumbersArray(string line)
=> line
    .Split(" ")
    .Select(ConvertToInteger)
    .ToArray();

int ConvertToInteger(string number)
=> int.Parse(number);

bool IsSmaller(int currentNumber, int nextNumber)
=> currentNumber < nextNumber;

bool IsDifferentParity(int currentNumber, int nextNumber)
=> currentNumber % 2 != nextNumber % 2;

int[] SwapNumbersWithDifferentParities(int[] numbers)
{
    for (int i = 0; i < numbers.Length - 1; i++)
    {
        int minIndex = i;
        for (int j = i + 1; j < numbers.Length; j++)
        {
            if (IsSmaller(numbers[j], numbers[minIndex]) && IsDifferentParity(numbers[j], numbers[minIndex]))
            {
                minIndex = j;
            }
        }
        (numbers[minIndex], numbers[i]) = (numbers[i], numbers[minIndex]);
    }
    return numbers;
}
