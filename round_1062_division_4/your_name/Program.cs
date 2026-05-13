string[] data = GetFileContent();

for (int i = 0; i < data.Length; i++)
{
    if (ContainsSpace(data[i]))
    {
        var line = GetSortedWords(data[i]);

        Console.WriteLine(GetResponse(line.ToArray()));
    }
}

string GetResponse(string[] line)
    => line[0].Equals(line[1]) ? "YES" : "NO";

string[] GetSortedWords(string line)
{
    return line
            .Split(" ")
            .Select(
            GetSortedWord
            ).ToArray();
}

string GetSortedWord(string name)
{
    var chars = name.ToCharArray();
    Array.Sort(chars);
    return new string(chars);
}

string[] GetFileContent()
    => File.ReadAllLines("data.txt");

bool ContainsSpace(string line)
    => line.Contains(" ");