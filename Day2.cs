// See https://aka.ms/new-console-template for more information
using System.Diagnostics.Metrics;

//string filepath = "/home/antons/Repos/AdventOfCode/Tag1/Day2/input.txt";
string filepath = "/home/antons/Repos/AdventOfCode/Tag1/Day2/input2.txt";

string[] inputs = File.ReadAllLines(filepath);

string[] test = ["roygbvroygbvroygbv"];

string wayPattern = "roygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbv";
wayPattern = wayPattern + wayPattern + wayPattern + wayPattern + wayPattern + wayPattern + wayPattern + wayPattern;

int counter = 0;
char[] wayPatternSingle = wayPattern.ToArray();

// Part two
char[] chars = test[0].ToArray();
string order = "rvbgyo";
string maxProgram = new string('r', inputs[0].Count(c => c == 'r'))
              + new string('v', inputs[0].Count(c => c == 'v'))
              + new string('b', inputs[0].Count(c => c == 'b'))
              + new string('g', inputs[0].Count(c => c == 'g'))
              + new string('y', inputs[0].Count(c => c == 'y'))
              + new string('o', inputs[0].Count(c => c == 'o'));

char cursor = 'r';
    foreach (char inputchar in maxProgram.ToArray())
    {

        if (cursor.Equals('r'))
        {
            if (inputchar.Equals('o')) counter = counter + 1;
            if (inputchar.Equals('y')) counter = counter + 2;
            if (inputchar.Equals('g')) counter = counter + 3;
            if (inputchar.Equals('b')) counter = counter + 4;
            if (inputchar.Equals('v')) counter = counter + 5;
            if (inputchar.Equals('r')) counter = counter + 6;
        }
        if (cursor.Equals('o'))
        {
            if (inputchar.Equals('y')) counter = counter + 1;
            if (inputchar.Equals('g')) counter = counter + 2;
            if (inputchar.Equals('b')) counter = counter + 3;
            if (inputchar.Equals('v')) counter = counter + 4;
            if (inputchar.Equals('r')) counter = counter + 5;
            if (inputchar.Equals('o')) counter = counter + 6;
        }

        if (cursor.Equals('y'))
        {
            if (inputchar.Equals('g')) counter = counter + 1;
            if (inputchar.Equals('b')) counter = counter + 2;
            if (inputchar.Equals('v')) counter = counter + 3;
            if (inputchar.Equals('r')) counter = counter + 4;
            if (inputchar.Equals('o')) counter = counter + 5;
            if (inputchar.Equals('y')) counter = counter + 6;
        }

        if (cursor.Equals('g'))
        {
            if (inputchar.Equals('b')) counter = counter + 1;
            if (inputchar.Equals('v')) counter = counter + 2;
            if (inputchar.Equals('r')) counter = counter + 3;
            if (inputchar.Equals('o')) counter = counter + 4;
            if (inputchar.Equals('y')) counter = counter + 5;
            if (inputchar.Equals('g')) counter = counter + 6;
        }

        if (cursor.Equals('b'))
        {
            if (inputchar.Equals('v')) counter = counter + 1;
            if (inputchar.Equals('r')) counter = counter + 2;
            if (inputchar.Equals('o')) counter = counter + 3;
            if (inputchar.Equals('y')) counter = counter + 4;
            if (inputchar.Equals('g')) counter = counter + 5;
            if (inputchar.Equals('b')) counter = counter + 6;
        }
        if (cursor.Equals('v'))
        {
            if (inputchar.Equals('r')) counter = counter + 1;
            if (inputchar.Equals('o')) counter = counter + 2;
            if (inputchar.Equals('y')) counter = counter + 3;
            if (inputchar.Equals('g')) counter = counter + 4;
            if (inputchar.Equals('b')) counter = counter + 5;
            if (inputchar.Equals('v')) counter = counter + 6;
        }

        cursor = inputchar;
    
}



System.Console.WriteLine(counter);


