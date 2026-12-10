using System.Xml.Linq;

string filepath = "/home/antons/Repos/AdventOfCode/Tag1/Day6/input.txt";

string[] inputs = File.ReadAllLines(filepath);

List<MatrixWithLights> finalMatrix = Task1();
Task2(finalMatrix);


List<MatrixWithLights> Task1()
{
    HashSet<int> allnumbers = new();
    List<Light> lights = [];
    foreach (var input in inputs)
    {
        string[] splittedInput = input.Split('-');
        int centerlight = int.Parse(splittedInput[0]);
        List<int> neighbours = splittedInput[1].Split(',').Select(int.Parse).ToList();
        lights.Add(new Light
        {
            CenterLight = centerlight,
            Neighbours = neighbours
        }
        );
        allnumbers.Add(centerlight);
        allnumbers.UnionWith(neighbours);
    }
    List<int> notConfiguredLights = allnumbers.Except(lights.Select(x => x.CenterLight)).ToList();

    foreach (var notConfiguredLight in notConfiguredLights)
    {
        lights.Add(new Light
        {
            CenterLight = notConfiguredLight
        });
    }

    foreach (var light in lights)
    {
        var neighbourlights = lights.Where(x => x.Neighbours.Contains(light.CenterLight)).Select(x => x.CenterLight).ToList()!;
        light.Neighbours.AddRange(neighbourlights);
        light.Neighbours = light.Neighbours.Distinct().ToList();
    }

    var startingLight = lights.FirstOrDefault(x => x.Neighbours.Count == 2) ?? throw new Exception("No startinglight found ");

    List<MatrixWithLights> matrix = new();

    double lenghtOfLine = Math.Sqrt(allnumbers.Count());
    List<int> usedCenterLights = new List<int>();

var tes44t = lights.Where(x => x.Neighbours.Contains(634) && x.Neighbours.Contains(891));
var test891 = lights.Where(x => x.Neighbours.Contains(891)).ToList();
var test634 = lights.Where(x => x.Neighbours.Contains(634)).ToList();
var test652 = lights.Where(x => x.Neighbours.Contains(652)).ToList();
    for (int j = 0; j < lenghtOfLine; j++)
    {
        int i = 0;
        System.Console.WriteLine("");
        if (j > 0)
        {
            var test = matrix.FirstOrDefault(x => x.X == i && x.Y == j - 1).Light.CenterLight;
            startingLight = lights
                    .FirstOrDefault(x => !usedCenterLights.Contains(x.CenterLight) && x.Neighbours.Contains(matrix.FirstOrDefault(x => x.X == i && x.Y == j - 1).Light.CenterLight));
        }

        for (; i < lenghtOfLine; i++)
        {
            System.Console.Write($"{startingLight.CenterLight}-");
            var neighbour = startingLight.Neighbours.FirstOrDefault(x => !usedCenterLights.Contains(x));
            var nextlight = new Light();
            if (j == 0)
            {
                // Get neighbour with minimum neighbours
                nextlight = lights
               .Where(x => startingLight.Neighbours.Contains(x.CenterLight) && !usedCenterLights.Contains(x.CenterLight))
               .MinBy(x => x.Neighbours.Count)
               ?? throw new Exception("nextlight still null");
            }
            if (j > 0)
            {
                var secondNeighbour = matrix.FirstOrDefault(x => x.X == i + 1 && x.Y == j - 1)?.Light.CenterLight;
                if (secondNeighbour == null)
                {
                    usedCenterLights.Add(startingLight.CenterLight);
                    matrix.Add(new MatrixWithLights
                    {
                        X = i,
                        Y = j,
                        Light = startingLight
                    });
                    // only last light is missing
                    if (usedCenterLights.Count() == allnumbers.Count - 1)
                    {
                        nextlight = lights.FirstOrDefault(x => startingLight.Neighbours.Contains(x.CenterLight) && !usedCenterLights.Contains(x.CenterLight));

                    }
                    continue;
                }

                nextlight = lights
                .FirstOrDefault(x => x.Neighbours.Contains(startingLight.CenterLight) && x.Neighbours.Contains(secondNeighbour.Value) && !usedCenterLights.Contains(x.CenterLight));
            }

            matrix.Add(new MatrixWithLights
            {
                X = i,
                Y = j,
                Light = startingLight
            });
            usedCenterLights.Add(startingLight.CenterLight);
            startingLight = nextlight;
        }

    }
    var result = matrix.FirstOrDefault(x => x.X == Math.Floor(lenghtOfLine/2) && x.Y == Math.Floor(lenghtOfLine/2));

    System.Console.WriteLine("");
    System.Console.WriteLine(result.Light.CenterLight);
    return matrix;
}

void Task2(List<MatrixWithLights> matrix)
{
    var lightId1 = matrix.Where(x => x.Light.CenterLight == 1); // x=36 y=13
    var lightId2 = matrix.Where(x => x.Light.CenterLight == 2); // x= 7 y= 31
    var lightId3 = matrix.Where(x => x.Light.CenterLight == 3); // x=31 y = 4
    var lightId2026 = matrix.Where(x => x.Light.CenterLight == 2026); // x=14 y=16
    // x+11 y+17  || 
    // 
    //Y3 -> Y1 = 9
    //Y3 => Y2 = 27

    //X3 => X1 = 5
    // X3 => X2 = -24

    //X3 => x2026 = -17
    //Y3 => Y2026 = 12

    // Result for 2026 AOC Coordinates = 56+-12  35+17 => 44,52


    System.Console.WriteLine();
}
class MatrixWithLights
{
    public int Y { get; set; }
    public int X { get; set; }
    public Light Light { get; set; }
}
class Light
{
    public List<int> Neighbours { get; set; } = [];
    public int CenterLight { get; set; } = 0;
}
