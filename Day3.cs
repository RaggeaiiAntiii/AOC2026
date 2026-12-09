using System.Security.Cryptography;

string filepath = "/home/antons/Repos/AdventOfCode/Tag1/Day3/input.txt";
// string filepath = "/home/antons/Repos/AdventOfCode/Tag1/Day3/inputTest.txt";

string[] inputs = File.ReadAllLines(filepath);
// horizontal length max 141
// System.Console.WriteLine(inputs[0].Count());
var counter = 0;
for (int l = 0; l < inputs[0].Length; l++)
{
    for (int j = 1; j < inputs[0].Length; j++)
    {
        for (int k = 0; k < inputs.Length; k++)
        {
            for (int i = 0; i < inputs[0].Length; i++)
            {
                if (i + j >= inputs[0].Length) continue;
                if (k + j >= inputs.Length) continue;
                if (k+j +l >= inputs.Length) continue;
                // if (i+j +l >= inputs.Length) continue;
                if (i-l <0 ) continue;
                var tile1ToCheck = inputs[k].ElementAt(i);
                var tile3ToCheck = inputs[k + j].ElementAt(i-l);
                var tile2ToCheck = inputs[k+l].ElementAt(i + j);
                var tile4ToCheck = inputs[k + j+l].ElementAt(i + j-l);

                if (tile1ToCheck == tile2ToCheck && tile2ToCheck == tile3ToCheck &&
                tile3ToCheck == tile4ToCheck)
                {
                    if (tile1ToCheck == '#')
                    {
                        counter++;
                    }
                }
            }
        }
    }
}

System.Console.WriteLine(counter);

