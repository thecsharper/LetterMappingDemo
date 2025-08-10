public class Solution
{
    public IList<string> LetterCombinations(string digits)
    {
        // Handle empty input
        if (string.IsNullOrEmpty(digits))
            return [];

        // Define the phone keypad mapping
        var digitToLetters = new Dictionary<char, string[]>
        {
            { '2', new[] { "a", "b", "c" } },
            { '3', new[] { "d", "e", "f" } },
            { '4', new[] { "g", "h", "i" } },
            { '5', new[] { "j", "k", "l" } },
            { '6', new[] { "m", "n", "o" } },
            { '7', new[] { "p", "q", "r", "s" } },
            { '8', new[] { "t", "u", "v" } },
            { '9', new[] { "w", "x", "y", "z" } }
        };

        var result = new List<string>();
        Backtrack(digits, 0, new System.Text.StringBuilder(), result, digitToLetters);
        return result;
    }

    private static void Backtrack(string digits, int index, System.Text.StringBuilder current,
                          List<string> result, Dictionary<char, string[]> digitToLetters)
    {
        // Base case: if we've processed all digits, add the combination to the result
        if (index == digits.Length)
        {
            result.Add(current.ToString());
            return;
        }

        // Get the letters for the current digit
        char digit = digits[index];
        if (!digitToLetters.ContainsKey(digit))
            return; // Skip invalid digits (e.g., 0, 1)

        foreach (var letter in digitToLetters[digit])
        {
            // Add current letter to the combination
            current.Append(letter);
            // Recurse for the next digit
            Backtrack(digits, index + 1, current, result, digitToLetters);
            // Backtrack by removing the last letter
            current.Length--;
        }
    }

    // Example usage
    public static void Main()
    {
        var solution = new Solution();
        string digits = "23";
        var combinations = solution.LetterCombinations(digits);
        
        Console.WriteLine($"Input: {digits}");
        // Output: [ad, ae, af, bd, be, bf, cd, ce, cf]
        Console.WriteLine($"Output: [{string.Join(", ", combinations)}]");
    }
}