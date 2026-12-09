using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Metrics;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

string filepath = "/home/antons/Repos/AdventOfCode/Tag1/Day5/input.txt";
// string filepath = "/home/antons/Repos/AdventOfCode/Tag1/Day3/inputTest.txt";

// string[] inputs = File.ReadAllLines(filepath);


//[1->9] [*5] [/3] [2] [0->8] [*7] [bksp] [oct] [9]

var cmd1 = "[2]";
var cmd2 = "[9]";
var cmd3 = "[1->9]";
var cmd4 = "[*5]";
var cmd5 = "[/3]";
var cmd6 = "[0 -> 8]";
var cmd7 = "[*7]";
var cmd8 = "[bksp]";
var cmd9 = "[oct]";
var cmd0 = "";



HashSet<int> calculatedResults = [];
HashSet<int> newcalculatedResults = [0,2,8,9];

for (int i = 0; i < 10000; i++)
{
    List<int> newResults = [];
    foreach (var newValue in newcalculatedResults.ToList())
    {
        newResults.AddRange(CalculateAll(newValue));
    }
        newcalculatedResults.UnionWith(newResults);
        newcalculatedResults = newcalculatedResults.Except(calculatedResults).ToHashSet();
        calculatedResults.UnionWith(newcalculatedResults);
}
System.Console.WriteLine(calculatedResults.Sum());

List<double> counter = new List<double>();
for (int i = 0; i <= 999; i++)
{
    int inputCounter = 0;
    foreach (char input in i.ToString().ToArray())
    {
        int inputcounterFallback = inputCounter;
        switch (input)
        {
            case '1':
                if (inputCounter == 0)
                {
                    inputCounter = 2;
                }
                else
                {
                    inputCounter = int.Parse(inputCounter.ToString() + "2");
                }
                break;
            case '2':
                if (inputCounter == 0)
                {
                    inputCounter = 9;
                }
                else
                {
                    inputCounter = int.Parse(inputCounter.ToString() + "9");
                }
                break;
            case '3':
                inputCounter = int.Parse(inputCounter.ToString().Replace('1', '9'));
                break;
            case '4':
                inputCounter = inputCounter * 5;
                break;
            case '5':
                inputCounter = inputCounter / 3;
                break;
            case '6':
                inputCounter = int.Parse(inputCounter.ToString().Replace('0', '8'));
                break;
            case '7':
                inputCounter = inputCounter * 7;
                break;
            case '8':
                if (inputCounter < 10)
                {
                    inputCounter = 0;
                }
                else
                {
                    inputCounter = int.Parse(inputCounter.ToString().Substring(0, inputCounter.ToString().Length - 1));
                }
                break;
            case '9':
                inputCounter = GetOctalNumber(inputCounter);
                break;
            case '0':
                break;

            default:
                break;
        }
        if (inputCounter > 9999)
        {
            inputCounter = inputcounterFallback;
        }
    }
    counter.Add(inputCounter);
}
double result = counter
.Distinct()
.Sum();

System.Console.WriteLine(result);

List<int> CalculateAll(int number)
{
    List<int> resultList = [];
    // [2]
    if (number == 0)
    {
        resultList.Add(2);
    }
    else
    {
        resultList.Add(int.Parse(number.ToString() + "2"));
    }
    // [9]
    if (number == 0)
    {
        resultList.Add(9);
    }
    else
    {
        resultList.Add(int.Parse(number.ToString() + "9"));
    }
    //[1->9]
    resultList.Add(int.Parse(number.ToString().Replace('1', '9')));
    //[*5]
    resultList.Add(number * 5);
    // [/3]
    resultList.Add(number / 3);
    //[0->8]
    resultList.Add(int.Parse(number.ToString().Replace('0', '8')));
    //[*7]
    resultList.Add(number * 7);
    //[0]
    if (number < 10)
    {
        resultList.Add(0);
    }
    else
    {
        resultList.Add(int.Parse(number.ToString().Substring(0, number.ToString().Length - 1)));
    }
    //[oct]
    resultList.Add(GetOctalNumber(number));
    resultList = resultList.Where(x => x <= 9999).ToList();
    return resultList;
}

int GetOctalNumber(int number)
{
    int octal = 0;
    int decimalPlace = 1;
    while (number > 0)
    {
        int rest = number % 8;
        octal += rest * decimalPlace;
        decimalPlace *= 10;
        number /= 8;
    }
    return octal;
}
