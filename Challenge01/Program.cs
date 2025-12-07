// See https://aka.ms/new-console-template for more information

class Challenge01
{

    static void Main(string[] args)
    {
        Console.WriteLine("Hello World!");
        bool testInput = false;
        string fileName = testInput ? "testInput.txt" : "input.txt";
        var lines = File.ReadLines(fileName);
        int password = 0;
        int value = 50;
        char direction;
        int amount;
        foreach (var line in lines)
        {
            // Console.WriteLine(line);
            direction = char.Parse(line[..1]);
            amount = int.Parse(line[1..]);

            switch (direction)
            {
                case 'L':
                    value = (value - amount) % 100;
                    // Console.WriteLine(value);
                    break;
                case 'R':
                    value = (value + amount) % 100;
                    // Console.WriteLine(value);
                    break;
            }
            if (value == 0)
            {
                password++;
                // Console.WriteLine(password);
            }
        }
        Console.WriteLine($"Password is {password}");
    }
}

