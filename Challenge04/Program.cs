// See https://aka.ms/new-console-template for more information
class Challenge
{

    static void Main(string[] args)
    {
        Console.WriteLine("Hello World!");
        // bool testInput = true;
        bool testInput = false;
        string fileName = testInput ? "testInput.txt" : "input.txt";
        var input = File.ReadLines(fileName).ToArray();
        var lines = new int[input[0].Length][];
        for (int i = 0; i < input[0].Length; i++)
        {
            lines[i] = new int[input.Length];
            for (int j = 0; j < lines.Length; j++)
            {
                lines[i][j] = input[i][j];
            }
        }
        int result = 0;
        bool pt2 = true;
        while (pt2)
        {
            int nx = 0;
            for (int i = 0; i < lines[0].Length; i++)
            {
                for (int j = 0; j < lines.Length; j++)
                {
                    if (lines[i][j].CompareTo('@') != 0)
                    {
                        continue;
                    }
                    int adjacent = 0;
                    // Console.WriteLine($"i = {i}, j = {j}");
                    for (int k = i - 1; k <= i + 1; k++)
                    {
                        for (int l = j - 1; l <= j + 1; l++)
                        {
                            if (k == i && l == j || k < 0 || k > lines[0].Length - 1 || l < 0 || l > lines.Length - 1)
                            {
                                continue;
                            }
                            // Console.WriteLine($"k = {k}, l = {l}");
                            if (lines[k][l].CompareTo('@') == 0 || lines[k][l].CompareTo('x') == 0)
                            {
                                adjacent++;
                            }
                        }
                    }
                    if (adjacent < 4)
                    {
                        Console.WriteLine($"Valid rolls are i = {i}, j = {j}");
                        lines[i][j] = 'x';
                        result++;
                    }

                }
            }
            for (int k = 0; k < lines[0].Length; k++)
            {
                for (int l = 0; l < lines.Length; l++)
                {
                    if (lines[k][l].CompareTo('x') == 0)
                    {
                        lines[k][l] = '.';
                        nx++;
                    }
                }
            }

            if (nx == 0)
            {
                pt2 = false;
            }
            else
            {

                Console.WriteLine("Rewriting");
            }
        }
        Console.WriteLine(result);
    }
}

