namespace AoC_2026_Day4;

internal static class Solution
{
    public static string Part1(string[] lines)
    {
        List<char[]> barcodes = ConvertInputToBarcodes(lines);
        int acc = CheckBarcodes(barcodes);

        return $"{acc}";
    }

    public static string Part2(string[] lines)
    {
        char[] combinedLine = string.Join("", lines)
            .Trim()
            .ToCharArray();

        List<char[]> barcodes = [combinedLine];

        int acc = CheckBarcodes(barcodes);

        return $"{acc}";
    }

    private static int CheckBarcodes(List<char[]> barcodes)
    {
        int acc = 0;
        foreach (char[] barcode in barcodes)
        {
            int tryLength = 0;
            bool found = false;
            while (tryLength < barcode.Length && !found)
            {
                tryLength++;

                List<char[]> patternsToTry = GetPatternsToTry(tryLength, barcode);

                foreach (char[] patternToTry in patternsToTry)
                {
                    int repeats = (barcode.Length / patternToTry.Length) + 1;
                    char[] testBarcode = string.Join("", Enumerable.Repeat(string.Join("", patternToTry), repeats))
                        .Substring(0, barcode.Length)
                        .ToCharArray();

                    if (BarcodesMatch(barcode, testBarcode))
                    {
                        found = true;
                        break;
                    }
                }
            }
            if (found)
            {
                acc += tryLength;
                Console.WriteLine($"Found length: {tryLength}");
            }
        }

        return acc;
    }

    private static bool BarcodesMatch(char[] barcode, char[] testBarcode)
    {
        if(barcode.Length!=testBarcode.Length)
        {
            throw new Exception("Invalid test barcode length!");
        }

        bool match = true;
        for (int i = 0; i < barcode.Length; i++)
        {
            if (barcode[i]!='?' && barcode[i] != testBarcode[i])
            {
                match = false;
                break;
            }
        }
        return match;
    }

    private static readonly Dictionary<(int Length, string Barcode), List<char[]>> PatternCache = [];

    private static List<char[]> GetPatternsToTry(int tryLength, char[] barcode)
    {
        if (tryLength < 1 || tryLength > barcode.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(tryLength));
        }

        string barcodeKey = new(barcode);
        (int Length, string Barcode) cacheKey = (tryLength, barcodeKey);
        if (PatternCache.TryGetValue(cacheKey, out List<char[]>? cachedPatterns))
        {
            return cachedPatterns;
        }

        char[] prefixOptions = barcode[0] == '?'
            ? ['r', 'o', 'y', 'b', 'g', 'v']
            : [barcode[0]];

        List<char[]> result;
        if (tryLength == 1)
        {
            result = prefixOptions
                .Select(color => new[] { color })
                .ToList();
        }
        else
        {
            List<char[]> patterns = GetPatternsToTry(tryLength - 1, barcode.Skip(1).ToArray());
            result = [];

            foreach (char prefix in prefixOptions)
            {
                foreach (char[] pattern in patterns)
                {
                    result.Add([prefix, .. pattern]);
                }
            }
        }

        PatternCache.Add(cacheKey, result);
        return result;
    }

    private static List<char[]> ConvertInputToBarcodes(string[] lines)
    {
        return lines.Where(x => !string.IsNullOrEmpty(x)).Select(x => x.ToCharArray()).ToList();
    }

    
}
