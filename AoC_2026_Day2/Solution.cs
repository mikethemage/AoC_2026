namespace AoC_2026_Day2;

internal static class Solution
{
    public static string Part1(string[] lines)
    {
        List<int> instructionNumbers = GetInstructionNumbers(lines);

        int currentPosition = 0; //start at 'r'

        foreach (var instructionNumber in instructionNumbers)
        {
            int diff = instructionNumber - (currentPosition % 6);
            if (diff <= 0)
            {
                diff += 6;
            }

            currentPosition += diff;
        }

        return $"{currentPosition}";
    }

    public static string Part2(string[] lines)
    {
        List<int> instructionNumbers = GetInstructionNumbers(lines);

        int currentPosition = 0; //start at 'r'

        List<int> rearranged = new List<int>();

        while (instructionNumbers.Count() > 0)
        {
            instructionNumbers = instructionNumbers.OrderByDescending(x =>             
            {
                int diff = x - (currentPosition % 6);
                if (diff<=0)
                {
                    diff += 6;
                }
                return diff;
            }
            
            ).ToList();
            int firstInstruction = instructionNumbers.First();
            int batchLength = instructionNumbers.Count(x => x == firstInstruction);

            int diff = firstInstruction - (currentPosition % 6);
            if (diff <= 0)
            {
                diff += 6;
            }
            int batchMovement = diff + ((batchLength - 1) * 6);
            currentPosition += batchMovement;

            rearranged.AddRange( instructionNumbers.Where(x => x==firstInstruction));
            instructionNumbers.RemoveAll(x => x == firstInstruction);
         }        

        return $"{currentPosition}";
    }

    public static char ConvertIndexToInstruction(int index)
    {
        return index switch
        {
            0 => 'r',
            1 => 'o',
            2 => 'y',
            3 => 'g',
            4 => 'b',
            5 => 'v',
            _ => throw new Exception("Invalid index!")

        };
    }    

    private static List<int> GetInstructionNumbers(string[] lines)
    {
        char[] instructionLetters = string.Concat(lines).Trim().ToCharArray();
        List<int> instructionNumbers = instructionLetters.Select(ConvertInstructionToIndex).ToList();
        return instructionNumbers;
    }

    public static int ConvertInstructionToIndex(char instructionLetter)
    {
        return instructionLetter switch
        {
            'r' => 0,
            'o' => 1,
            'y' => 2,
            'g' => 3,
            'b' => 4,
            'v' => 5,
            _ => throw new Exception("Invalid Instruction!")
        };
    }    
}
