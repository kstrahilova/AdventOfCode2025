// See https://aka.ms/new-console-template for more information

class Challenge
{

    static void Main(string[] args)
    {
        bool testInput = false;
        string fileName = testInput ? "testInput.txt" : "input.txt";
        var lines = File.ReadLines(fileName);
        long resultPt1 = 0;
        long resultPt2 = 0;
        long joltage = 0;

        foreach (var bank in lines)
        {
            // Console.WriteLine(bank);

            // Pt.1
            // // Naive:
            // joltage = Pt1NaiveApproach(bank);
            // Recursive:
            joltage = GetJoltage(2, bank);
            // Console.WriteLine($"Joltage is {joltage}");
            resultPt1 += joltage;

            // // Pt.2
            // joltage = GetJoltage(12, bank);
            // // Console.WriteLine($"Joltage is {joltage}");
            // resultPt2 += joltage;
        }

        Console.WriteLine($"Result Pt.1 is {resultPt1}");
        Console.WriteLine($"Result Pt.2 is {resultPt2}");
    }

    static long GetJoltage(int batteriesNeeded, string bank)
    {
        // Console.WriteLine($"Now considering {bank}");
        if (batteriesNeeded == 0)
        {
            return (long) 0;
        }

        if (bank.Length == batteriesNeeded)
        {
            return long.Parse(bank);
        }

        int firstDigit = int.Parse(bank[..1]);
        // Console.WriteLine($"firstDigit * (long) Math.Pow(10, batteriesNeeded - 1)  = {firstDigit * (long) Math.Pow(10, batteriesNeeded - 1)}");
        if (firstDigit == 9)
        {
            return firstDigit * (long) Math.Pow(10, batteriesNeeded - 1) + GetJoltage(batteriesNeeded - 1, bank[1..]);
        }

        return Math.Max(firstDigit * (long) Math.Pow(10, batteriesNeeded - 1) + GetJoltage(batteriesNeeded - 1, bank[1..]), GetJoltage(batteriesNeeded, bank[1..]));
    }

    static long Pt1NaiveApproach(string bank)
    {
        
        int max = 0;
        char[] batteries = bank.ToCharArray();

        for (int i = 0; i < batteries.Length; i++)
        {
            for (int j = i + 1; j < batteries.Length; j++)
            {
                char[] bankJoltageChars = [batteries[i], batteries[j]];
                int bankJoltage = int.Parse(new string(bankJoltageChars));

                if (bankJoltage > max)
                {
                    max = bankJoltage;
                }
            }
        }
        Console.WriteLine($"Max is {max}");
        return max;
    }
}
