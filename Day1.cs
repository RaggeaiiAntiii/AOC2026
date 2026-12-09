using System.IO;
using System.Runtime.CompilerServices;
// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
string filepath = "/home/antons/Repos/AdventOfCode/Tag1/input.txt";

string[] inputs = File.ReadAllLines(filepath);

List<Systemappearance> systemappearances = new List<Systemappearance>();

foreach (string input in inputs)
{

    int inputId = Int32.Parse(input);
    if (systemappearances.Any(x=> x.Id == inputId))
    {
        systemappearances.FirstOrDefault(x=> x.Id == inputId).count++;
    }
    else
    {
        systemappearances.Add(new Systemappearance()
        {
            count = 1,
            Id = inputId
        });
    }
}
systemappearances = systemappearances.OrderBy(x=> x.count).ToList();
int max1 = systemappearances[0].Id;
int max2 = systemappearances[1].Id;
int max3 = systemappearances[2].Id;
System.Console.WriteLine(max1);
System.Console.WriteLine(max2);
System.Console.WriteLine(max3);
System.Console.WriteLine(max1 * max2 * max3);

var ids = File.ReadAllLines(filepath)
.Select(int.Parse)
.GroupBy(id => id)
.OrderByDescending(group => group.Count())
.Select(group => group.Key)
.ToArray();

long part1 = ids.Take(3)
.Aggregate((x, y) => x*y);

long part2 = ids.TakeLast(3)
.Aggregate((x,y)=> x*y);

System.Console.WriteLine(part1);
System.Console.WriteLine(part2);

public class Systemappearance()
{
    public int Id { get; set; }
    public int count { get; set; }
}



