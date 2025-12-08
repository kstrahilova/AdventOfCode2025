// See https://aka.ms/new-console-template for more information

class Challenge
{

    static void Main(string[] args)
    {
        Console.WriteLine("Hello World!");
        bool testInput = false;
        bool pt2 = true;
        string fileName = testInput ? "testInput.txt" : "input.txt";
        var lines = File.ReadLines(fileName);
        long result = 0;

        foreach (var line in lines)
        {
            string[] ranges = line.Split(',');
            foreach (var range in ranges)
            {
                // Console.WriteLine(range);
                long[] ids = range.Split('-').Select(x => long.Parse(x)).ToArray();

                for (long id = ids[0]; id <= ids[1]; id++)
                {
                    string idString = id.ToString();
                    if (pt2)
                    {
                        for (int sequenceLength = 1; sequenceLength <= (int)Math.Floor((double)idString.Length / 2); sequenceLength++)
                        {
                            // if we cannot have a multiple of the seqence of that length fit in the string fully,
                            // the sequence is not invalid for that subsequence length
                            if (idString.Length % sequenceLength != 0)
                            {
                                continue;
                            }

                            string sequence = idString[..sequenceLength];
                            // start with not valid
                            bool valid = false;

                            for (int nextSequenceStartingIndex = sequenceLength; nextSequenceStartingIndex < idString.Length; nextSequenceStartingIndex += sequenceLength)
                            {
                                // if they are not equal, set valid to true and break; then later check if it is false, if yes add to result
                                if (string.Compare(sequence, idString.Substring(nextSequenceStartingIndex, sequenceLength)) != 0)
                                {
                                    valid = true;
                                    break;
                                }
                            }

                            if (!valid)
                            {
                                result += id;
                                break;
                            }
                        }
                    }
                    else
                    {
                        if (idString.Length % 2 == 0 && string.Compare(idString[..(idString.Length/2)], idString[(idString.Length/2)..]) == 0)
                        {
                            result += id;
                        }
                    }
                }
                // Console.WriteLine(result);
            }
        }
        Console.WriteLine(result);
    }
}

