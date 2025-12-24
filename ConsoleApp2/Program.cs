using System;
using System.Drawing;

int appartments;
int entrances;
int floors;
string Text1 = "Please enter the building settings, separated by commas. Number of floors, entrances, and apartments.";
string Text2 = "Invalid input. Please try again.";
int[] schema;
int[,,] test;

static int[] BuildBuilding(string prompt, string wrongResult)
{
    Console.WriteLine(prompt);
    string answer;
    int number;
    int[] result = new int[3];
    bool isValidInput = false;
    do
    {
        answer = Console.ReadLine();
        string[] subs = answer.Split(',');
        for (int i = 0; i < subs.Length; i++)
        {
            bool success = int.TryParse(subs[i], out number);

            if (success)
            {
                result[i] = int.Parse(subs[i]);
                isValidInput = true;
            }
            else
            {
                Console.WriteLine(wrongResult);
                isValidInput = false;
                break;
            }
        }
    }
    while (!isValidInput);
    Console.WriteLine($"You made a building with {result[0]} floors, {result[1]} entrances, {result[2]} apartments");
    return result;
}

schema = BuildBuilding(Text1, Text2);

appartments = schema[2];
entrances = schema[1];
floors = schema[0];

int[,,] building = new int[entrances, floors, appartments];
int columns = building.GetUpperBound(2);
int s = floors * appartments - columns;

for (int m = 0; m < entrances; m++)
{

    for (int n = 0; n < floors; n++)
    {
        for (int k = 0; k <= appartments; k++)
        {
            if (k < appartments)
            {
                building[m, n, k] = s;
                s++;
                //Console.Write($"{building[m, n, k]} \t");
            }
            else
            {
                if (s - 1 == appartments + (floors * appartments * m))
                {
                    s = s + (floors * appartments) * 2 - 2 * appartments;
                    //Console.WriteLine("srabotal");
                }
                else
                {
                    //Console.WriteLine(2 * appartments - 1);
                    s--;
                    s = s - 2 * appartments + 1;
                }
            }
        }
        Console.WriteLine();
    }
}


for (int n = 0; n < floors; n++)   
{
    for (int m = 0; m < entrances; m++)
    {
        for (int k = 0; k < appartments; k++)
        {
            Console.Write($"{building[m, n, k]} \t");
        }
        
    }
    Console.WriteLine();
}


Console.WriteLine("Would you like to see Flag of Belarus or you want to customize the lights of apartments? (y/n response)");
string response = Console.ReadLine();


if (response == "n")
{
    string colour;
    bool check = false;

    for (int n = 0; n <= building.GetUpperBound(1); n++)
    {
        for (int m = 0; m <= building.GetUpperBound(0); m++)
        {
            for (int k = 0; k <= building.GetUpperBound(2); k++)
            {
                Console.WriteLine($"What colour light would you like to set in the apartment #{building[m, n, k]}? Red, Green, Blue, Yellow, White, Black?");
                do
                {
                    colour = Console.ReadLine();
                    if (Enum.TryParse(colour, true, out ConsoleColor color))
                    {
                        Console.ForegroundColor = color;
                        check = true;
                    }
                    else
                    {
                        Console.WriteLine("Invalid colour, back to default White");
                        color = ConsoleColor.White;
                        check = false;
                    }
                } while (!check);
                Console.WriteLine();
                Console.Write($"{building[m, n, k]} \t");
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.White;
            }

        }

    }

}
else
{     
    Console.WriteLine("Displaying the Flag of Belarus at least it is ready");
    Console.WriteLine();
    if (floors % 3 > 0)
    {
        for (int j = 0; j <= floors; j++)
        {
            if (j == (floors - floors % 3) / 3)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                for (int i = 0; i < floors / 3; i++)
                {

                    for (int k = 0; k <= appartments * entrances; k++)
                    {
                        if (k == appartments * entrances)
                        {
                            j++;
                            Console.Write("\n");
                        }
                        else
                        {
                            Console.Write("*");
                        }
                    }
                }
            }
            else if (j > floors - floors % 3)
            {
                Console.ForegroundColor = ConsoleColor.Black;
                for (int i = 0; i < floors % 3; i++)
                {

                    for (int k = 0; k <= appartments * entrances; k++)
                    {
                        if (k == appartments * entrances)
                        {
                            j++;
                            Console.Write("\n");

                        }
                        else
                        {
                            Console.Write("*");
                        }
                    }
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.White;
                for (int k = 0; k <= appartments * entrances; k++)
                {

                    if (k == appartments * entrances)
                    {
                        Console.Write("\n");
                    }
                    else
                    {
                        Console.Write("*");
                    }
                }
            }
        }

    }
    else
    {
        for (int j = 0; j <= floors; j++)
        {
            if (j == floors / 3)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                for (int i = 0; i < floors / 3; i++)
                {

                    for (int k = 0; k <= appartments * entrances; k++)
                    {
                        if (k == appartments * entrances)
                        {
                            j++;
                            Console.Write("\n");

                        }
                        else
                        {
                            Console.Write("*");
                        }
                    }
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.White;
                for (int k = 0; k <= appartments * entrances; k++)
                {

                    if (k == appartments * entrances)
                    {
                        Console.Write("\n");
                    }
                    else
                    {
                        Console.Write("*");
                    }
                }
            }
        }

    }
}






