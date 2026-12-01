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
            string path = GetInputPath(source, part);
            if (!File.Exists(path))
            {
                Console.Error.WriteLine($"File not found: {path}");
                return 1;
            }

            string[] lines = File.ReadAllLines(path);
            if (lines.Length == 0)
            {
                Console.Error.WriteLine($"Warning: {Path.GetFileName(path)} is empty.");
            }

            string answer = part == 1 ? Solution.Part1(lines) : Solution.Part2(lines);
            Console.WriteLine($"Part {part} Solution: {answer}");
        }

        return 0;
    }

    // Some puzzles give Part 2 its own example: add samplePart2.txt and it is used automatically.
    private static string GetInputPath(string source, int part)
    {
        string part2Sample = Path.Combine(AppContext.BaseDirectory, "samplePart2.txt");
        if (source == "sample" && part == 2 && File.Exists(part2Sample))
        {
            return part2Sample;
        }

        return Path.Combine(AppContext.BaseDirectory, $"{source}.txt");
    }
}
