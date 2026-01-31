// See https://aka.ms/new-console-template for more information
using Pacman;
using System.ComponentModel.Design;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using static System.Runtime.InteropServices.JavaScript.JSType;

static void MapConfirmation(int level, ref string? filePath, ref int ghostSpeed)
{
    while (true)
    {
        Console.Clear();

        Console.WriteLine($"{level} Level review");
        Console.WriteLine();
        foreach (string str in File.ReadAllLines($"Map{level}.txt"))
        {
            Console.WriteLine(str);
        }

        Console.WriteLine();
        Console.WriteLine("Description");
        switch (level)
        {
            case 1:
                Console.WriteLine("Base level with no ghosts. Just collect the all the points");
                break;
            case 2:
                Console.WriteLine("Typical level with 2 ghosts. Collect the all points and don't meet the ghosts");
                break;
            case 3:
                Console.WriteLine("The same as level 2, but with 3 ghosts that has increased speed");
                break;
            case 4:
                Console.WriteLine("Big level, that has 4 ghosts with great speed. On your fear and risk");
                break;
            default:
                break;

        }
        Console.WriteLine();


        Console.WriteLine("1 - Choose level");
        Console.WriteLine("0 - Exit");
        Console.WriteLine();
        Console.Write("Your action: ");
        if (!int.TryParse(Console.ReadLine(), out int act))
        {
            Console.WriteLine();
            Console.WriteLine(">>> You entered not a number. Try again <<<");
            Console.WriteLine();
            Console.Write("Press any key to continue...");
            Console.ReadLine();
            continue;
        }
        if (act == 1)
        {
            Console.Clear();
            filePath = $"Map{level}.txt";
            switch (level)
            {
                case 1: 
                    ghostSpeed = 5000; break;
                case 2:
                    ghostSpeed = 450; break;
                case 3:
                    ghostSpeed = 300; break;
                case 4:
                    ghostSpeed = 15; break;
            }
            break;
        }
        else if (act == 0)
        {
            Console.Clear();
            break;
        }
        else
        {
            Console.WriteLine();
            Console.WriteLine(">>> You entered uncorrect number. Try again <<<");
            Console.WriteLine();
            Console.Write("Press any key to continue...");
            Console.ReadLine();
            continue;
        }
    }
}

static void Start(ref string? filePath)
{
    int ghostSpeed = 0;
    while (true)
    {
        Console.WriteLine("\tWelcome to Pacman ^_^");
        Console.WriteLine();
        Console.WriteLine("To play, select your level below");
        Console.WriteLine();
        Console.WriteLine("Available levels:");
        Console.WriteLine("1 - 1 Level");
        Console.WriteLine("2 - 2 Level");
        Console.WriteLine("3 - 3 Level");
        Console.WriteLine("4 - 4 Level");
        Console.WriteLine();
        Console.WriteLine("0 - Exit");
        Console.WriteLine();
        Console.Write("Enter the corresponding number to view the level properties and select it or exit: ");

        if (!int.TryParse(Console.ReadLine(), out int action))
        {
            Console.WriteLine();
            Console.WriteLine(">> You chоse uncorrect action. Try again <<");
            Console.WriteLine();
            Console.Write("Press any key to continue...");
            Console.ReadLine();
            Console.Clear();
            continue;
        }

        switch (action)
        {
            case 1:
                MapConfirmation(1, ref filePath, ref ghostSpeed);
                break;
            case 2:
                MapConfirmation(2, ref filePath, ref ghostSpeed);
                break;
            case 3:
                MapConfirmation(3, ref filePath, ref ghostSpeed);
                break;
            case 4:
                MapConfirmation(4, ref filePath, ref ghostSpeed);
                break;
            case 0:
                Console.Clear();
                Console.WriteLine("Nu i idi nahu :| (paskhalco)");
                Console.WriteLine();
                Console.Write("Press any key to exit...");
                Console.ReadKey(true);
                Environment.Exit(0);
                break;
            default:
                Console.WriteLine();
                Console.WriteLine(">>> You entered uncorrect number. Try again <<<");
                Console.WriteLine();
                Console.Write("Press any key to continue...");
                Console.ReadLine();
                Console.Clear();
                continue;
        }
        if (filePath == null) continue;
        Pacman.Pacman.StartGame(filePath, ghostSpeed);
        Console.CursorVisible = true;
        PlayAgain(ref filePath);
    }

}

static void PlayAgain(ref string? filePath)
{
    while (true)
    {
        Console.Clear();
        Console.WriteLine("Wanna play again?");
        Console.WriteLine();
        Console.WriteLine("1 - Ouuu Yes");
        Console.WriteLine("0 - no");
        Console.WriteLine();
        Console.Write("Your choice: ");

        if (!int.TryParse(Console.ReadLine(), out int choice))
        {
            Console.WriteLine();
            Console.WriteLine(">> You chоse uncorrect action. Try again <<");
            Console.WriteLine();
            Console.Write("Press any key to continue...");
            Console.ReadLine();
            Console.Clear();
            continue;
        }

        if (choice == 1) 
        {
            Console.Clear();
            Start(ref filePath);
        }

        if (choice == 0)
        {
            Console.Clear();
            Console.WriteLine("Meni poh. Paka");
            Console.WriteLine();
            Console.Write("Press any key to continue...");
            Console.ReadLine();
            Environment.Exit(0);
            break;
        }
    }
}
int requiredHeight = 100;
Console.SetBufferSize(Console.BufferWidth, Math.Max(Console.WindowHeight, requiredHeight));

string? filePath = null;

Start(ref filePath);

