namespace AoCDayTemplate;

internal class Program
{
    private const string Usage = "Usage: dotnet run -- [sample|input] [1|2|both]   (default: sample both)";

    static int Main(string[] args)
    {
        string source = "sample";
        int[] parts = [1, 2];

        foreach (string arg in args)
        {
            switch (arg.ToLowerInvariant())
            {
                case "sample":
                case "input":
                    source = arg.ToLowerInvariant();
                    break;
                case "1":
                    parts = [1];
                    break;
                case "2":
                    parts = [2];
                    break;
                case "both":
                    parts = [1, 2];
                    break;
                default:
                    Console.Error.WriteLine($"Unknown argument: {arg}");
                    Console.Error.WriteLine(Usage);
                    return 1;
            }
        }

        Console.WriteLine($"Advent of Code 2026 - Day __DAY__ ({source})");

        foreach (int part in parts)
        {
            List<string> paths = GetInputPaths(source, part);
            if (paths.Count == 0)
            {
                Console.Error.WriteLine($"No {source} file found in {AppContext.BaseDirectory}");
                return 1;
            }

            foreach (string path in paths)
            {
                string[] lines = File.ReadAllLines(path);
                if (lines.Length == 0)
                {
                    Console.Error.WriteLine($"Warning: {Path.GetFileName(path)} is empty.");
                }

                string answer = part == 1 ? Solution.Part1(lines) : Solution.Part2(lines);
                string label = paths.Count > 1 ? $" [{Path.GetFileName(path)}]" : "";
                Console.WriteLine($"Part {part}{label} Solution: {answer}");
            }
        }

        return 0;
    }

    // Samples: sample.txt, sample2.txt, sample3.txt ... (any sample*.txt) are all run, in name order.
    // Part-specific samples: if samplePart1*.txt (or samplePart2*.txt) files exist, that part uses
    // them instead of the general samples.
    private static List<string> GetInputPaths(string source, int part)
    {
        string dir = AppContext.BaseDirectory;

        if (source != "sample")
        {
            string path = Path.Combine(dir, $"{source}.txt");
            return File.Exists(path) ? [path] : [];
        }

        List<string> partOnly = Directory.GetFiles(dir, $"samplePart{part}*.txt")
            .OrderBy(f => f, StringComparer.OrdinalIgnoreCase).ToList();
        if (partOnly.Count > 0)
        {
            return partOnly;
        }

        return Directory.GetFiles(dir, "sample*.txt")
            .Where(f => !Path.GetFileName(f).StartsWith("samplePart", StringComparison.OrdinalIgnoreCase))
            .OrderBy(f => f, StringComparer.OrdinalIgnoreCase).ToList();
    }
}
