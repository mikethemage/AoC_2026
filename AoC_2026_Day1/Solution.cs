namespace AoC_2026_Day1;

internal static class Solution
{
    public static string Part1(string[] lines)
    {
        int accumulator = GetSolution(lines, GetMostCommonIds);

        return $"{accumulator}";
    }

    public static string Part2(string[] lines)
    {
        int accumulator = GetSolution(lines, GetLeastCommonIds);

        return $"{accumulator}";
    }

    private static int GetSolution(string[] lines, Func<Dictionary<int,int>, List<int>> selectionFunction)
    {
        Dictionary<int, int> containerIdCounts = ParseInput(lines);
        List<int> selectedIds = selectionFunction(containerIdCounts);
        int accumulator = GetProduct(selectedIds);

        return accumulator;
    }

    private static Dictionary<int, int> ParseInput(string[] lines)
    {
        Dictionary<int, int> containerIdCounts = new Dictionary<int, int>();

        foreach (var line in lines)
        {
            if (int.TryParse(line, out int containerId))
            {
                if (containerIdCounts.TryGetValue(containerId, out int currentCount))
                {
                    containerIdCounts[containerId] = currentCount + 1;
                }
                else
                {
                    containerIdCounts[containerId] = 1;
                }
            }
        }

        return containerIdCounts;
    }    

    private static List<int> GetMostCommonIds(Dictionary<int, int> containerIdCounts)
    {
        return containerIdCounts.OrderByDescending(x => x.Value)
                    .Take(3)
                    .Select(x => x.Key)
                    .ToList();
    }

    private static List<int> GetLeastCommonIds(Dictionary<int, int> containerIdCounts)
    {
        return containerIdCounts.OrderBy(x => x.Value)
                    .Take(3)
                    .Select(x => x.Key)
                    .ToList();
    }

    private static int GetProduct(List<int> mostCommonIds)
    {
        int accumulator = 1;
        foreach (var containerId in mostCommonIds)
        {
            accumulator *= containerId;
        }

        return accumulator;
    }
}
