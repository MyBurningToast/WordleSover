#nullable disable

using var stream = typeof(Program).Assembly.GetManifestResourceStream("words.txt")
    ?? throw new Exception("embedded words.txt missing");
using var reader = new StreamReader(stream);
string[] words = reader.ReadToEnd().Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

while (true)
{
    string green = "-----";
    string yellow = "";
    string gray = "";

    while (true)
    {
        string g = Ask("Green letters: ");
        if (g == null) break;
        string y = Ask("Yellow letters: ");
        if (y == null) break;
        string x = Ask("Gray letters: ");
        if (x == null) break;

        green = MergeGreen(green, g.PadRight(5, '-'));
        yellow = MergeYellow(yellow, y);
        gray += x;

        var matches = words.Where(w => IsMatch(w, green, yellow, gray)).ToList();

        Console.WriteLine($"\nMatching words ({matches.Count}):");
        Console.WriteLine(string.Join(", ", matches));
        Console.WriteLine("\nEnter the result of your next guess (or type new for a new word)\n");
    }

    Console.Clear();
}

string Ask(string prompt)
{
    Console.Write(prompt);
    string input = Console.ReadLine().Trim().ToLower();
    return input == "new" ? null : input;
}

string MergeGreen(string old, string add)
{
    char[] result = old.ToCharArray();
    for (int i = 0; i < 5; i++)
    {
        if (add[i] != '-') result[i] = add[i];
    }
    return new string(result);
}

string MergeYellow(string old, string add)
{
    string result = "";
    foreach (char c in (old + add).Distinct())
    {
        int count = Math.Max(old.Count(k => k == c), add.Count(k => k == c));
        result += new string(c, count);
    }
    return result;
}

bool IsMatch(string word, string green, string yellow, string gray)
{
    for (int i = 0; i < 5; i++)
    {
        if (green[i] != '-' && word[i] != green[i]) return false;
    }

    foreach (char y in yellow.Distinct())
    {
        int need = Math.Max(green.Count(c => c == y), yellow.Count(c => c == y));
        if (word.Count(c => c == y) < need) return false;
    }

    foreach (char g in gray.Distinct())
    {
        if (!char.IsLetter(g)) continue;
        int allowed = Math.Max(green.Count(c => c == g), yellow.Count(c => c == g));
        if (word.Count(c => c == g) > allowed) return false;
    }

    return true;
}