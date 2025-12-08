// See https://aka.ms/new-console-template for more information

class Challenge
{

    static void Main(string[] args)
    {
        Console.WriteLine("Hello World!");
        bool testInput = false;
        string fileName = testInput ? "testInput.txt" : "input.txt";
        var lines = File.ReadLines(fileName);
        long result = 0;

        foreach (var line in lines)
        {
            string[] ranges = line.Split(',');
            foreach (var range in ranges)
            {
                // Console.WriteLine(range);
                long[] indices = range.Split('-').Select(x => long.Parse(x)).ToArray();
                for (long i = indices[0]; i <= indices[1]; i++)
                {
                    // int indexLength = Math.Floor(Math.Log10(i) + 1);
                    string index = i.ToString();
                    if (index.Length % 2 == 0 && string.Compare(index[..(index.Length/2)], index[(index.Length/2)..]) == 0)
                    {
                        result += i;
                    }
                }
                // Console.WriteLine(result);
            }
        }
        Console.WriteLine(result);
    }
}

