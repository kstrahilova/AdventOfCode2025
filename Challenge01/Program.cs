// See https://aka.ms/new-console-template for more information

class Challenge01
{

    // Result Pt1: 1123
    // Result Pt2: 6695 
    static void Main(string[] args)
    {
        bool testInput = false;
        bool pt2 = true;
        string fileName = testInput ? "testInput.txt" : "input.txt";
        var lines = File.ReadLines(fileName);

        int password = 0;
        int value = 50;
        int oldValue;
        char direction;
        int amount;
        // Console.WriteLine($"We start at {value}");

        foreach (var line in lines)
        {
            // Console.WriteLine(line);
            direction = char.Parse(line[..1]);
            amount = int.Parse(line[1..]);
            oldValue = value;

            if (pt2 && amount >= 100)
            {
                password += (int)Math.Floor((double)amount / 100);
                // Console.WriteLine($"Amount is more than 100, password becomes {password}");
            }

            switch (direction)
            {
                case 'L':
                    value -= amount % 100;
                    break;
                case 'R':
                    value += amount % 100;
                    break;
            }

            if (pt2 && Math.Abs(value) > 100)
                password++;

            value %= 100;

            if (pt2 && (oldValue < 0 && value > 0 || oldValue > 0 && value < 0))
            {
                password++;
                // Console.WriteLine($"After passing 0, password becomes {password}");
            }
            
            // Console.WriteLine($"From {oldValue}, we reach {value}");

            if (value == 0)
            {
                password++;
                // Console.WriteLine($"After landing on 0, password becomes {password}");
            }
        }
        Console.WriteLine($"Password is {password}");
    }
}

