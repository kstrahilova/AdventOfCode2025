// See https://aka.ms/new-console-template for more information

class Challenge
{

    static void Main(string[] args)
    {
        Console.WriteLine("Hello World!");
        bool testInput = true;
        string fileName = testInput ? "testInput.txt" : "input.txt";
        var lines = File.ReadLines(fileName);
        foreach (var line in lines)
        {
            Console.WriteLine(line);
            string[] lineNoWhiteSpace = line.Split(new char[0], StringSplitOptions.RemoveEmptyEntries);
        }
    }
}
