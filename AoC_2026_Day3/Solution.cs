namespace AoC_2026_Day3;

internal static class Solution
{
    public static string Part1(string[] lines)
    {
        List<List<char>> map = ExtractMap(lines);
        List<(int row, int col)> treeCoords = ConvertMapToTreeCoords(map);
        int squareCount = CountSquares(treeCoords);

        return $"{squareCount}";
    }

    public static string Part2(string[] lines)
    {
        return "Not implemented";
    }

    private static List<List<char>> ExtractMap(string[] lines)
    {
        List<List<char>> map = lines.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.ToCharArray().ToList()).ToList();

        if (map.Count < 2)
        {
            throw new Exception("Map must have at least 2 rows!");
        }

        int firstRowWidth = map.First().Count;
        if (firstRowWidth < 2)
        {
            throw new Exception("Map must have at least 2 columns!");
        }

        if (map.Any(x => x.Count != firstRowWidth))
        {
            throw new Exception("All map rows must be the same size!");
        }

        return map;
    }

    private static List<(int row, int col)> ConvertMapToTreeCoords(List<List<char>> map)
    {
        List<(int row, int col)> treeCoords = new List<(int row, int col)>();
        for (int j = 0; j < map.Count; j++)
        {
            for (int i = 0; i < map[j].Count; i++)
            {
                if (map[j][i] == '#')
                {
                    treeCoords.Add((j, i));
                }
            }
        }

        return treeCoords;
    }

    private static int CountSquares(List<(int row, int col)> treeCoords)
    {
        int squareCount = 0;
        foreach ((int row, int col) sourceTree in treeCoords)
        {
            List<(int row, int col)> treesInRow = treeCoords.Where(x => x.row == sourceTree.row && x.col > sourceTree.col).ToList();
            foreach ((int row, int col) treeInRow in treesInRow)
            {
                int squareSideLength = treeInRow.col - sourceTree.col;
                if (squareSideLength <= 0)
                {
                    throw new Exception("Invalid input data, overlapping trees!");
                }

                if (treeCoords.Any(x => x.row == sourceTree.row + squareSideLength && x.col == sourceTree.col))
                {
                    // Third corner found!
                    if (treeCoords.Any(x => x.row == sourceTree.row + squareSideLength && x.col == treeInRow.col))
                    {
                        // Fourth corner found!
                        squareCount++;
                    }
                }
            }
        }

        return squareCount;
    }    
}
