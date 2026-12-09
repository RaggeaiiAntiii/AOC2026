using System.ComponentModel;

string filepath = "/home/antons/Repos/AdventOfCode/Tag1/Day4/input.txt";
// string filepath = "/home/antons/Repos/AdventOfCode/Tag1/Day3/inputTest.txt";

string[] inputs = File.ReadAllLines(filepath);

string part2Concat = string.Join("",inputs);
int part2Counter = 0;
int counter = 0;

for (int i = 1; i <= part2Concat.Length; i++)
    {
        if (IsValid(part2Concat, i))
        {
            part2Counter += i;
            break;
        }
    }
System.Console.WriteLine($"Part two: {part2Counter}");
foreach (var barcode in inputs)
{
    for (int i = 1; i <= barcode.Length; i++)
    {
        if (IsValid(barcode, i))
        {
            counter += i;
            break;
        }
    }
}
System.Console.WriteLine(counter);

bool IsValid(string barcode, int length)
{
    char[] instructions = new char[length];
    for (int i = 0; i < instructions.Count(); i++)
    {
        instructions[i] = 'T';
    }

    for (int i = 0; i < barcode.Length; i++)
    {
        if (barcode[i] == '?')
            continue;

        int index = i % length;

        if (instructions[index] == 'T')
            instructions[index] = barcode[i];
        else if (barcode[i] != instructions[index])
            return false;
    }

    return true;
}
