using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pacman
{
    public static class Pacman
    {
        public static readonly object lockObject = new object();
        private static bool play = true;
        public static void StartGame(string filePath, int _ghostSpeed)
        {
            int count = 0;
            int maxCount = 0;
            string[] stringMap = File.ReadAllLines(filePath);
            maxCount = stringMap.Sum(s => s.Count(ch => ch == '.'));
            int iP = -1;
            int jP = -1;

            List<Ghost> ghosts = [];

            char[,] map = new char[stringMap.Length, stringMap[0].Length];

            InitialiseGameProp(stringMap, map, ghosts, ref iP, ref jP);

            PrintMap(map, count);

            CancellationTokenSource? cts = new CancellationTokenSource();

            if (ghosts.Count > 0)
            {
                int ghostSpeed = _ghostSpeed;
                var rand = new Random();

                _ = Task.Run(async () =>
                {
                    while (!cts.Token.IsCancellationRequested)
                    {
                        await Task.Delay(ghostSpeed, cts.Token);

                        if (!MoveGhosts(map, ghosts, rand))
                        {
                            cts.Cancel();
                        }

                        if (cts.IsCancellationRequested)
                        {
                            lock (lockObject)
                            {
                                int listLength = map.GetLength(0);
                                Console.SetCursorPosition(0, listLength + 5);
                                Console.WriteLine("Game Over! The ghosts caught you!");
                                Console.WriteLine("Press Escape to exit...");
                            }
                        }
                    }
                }, cts.Token);
            }

            while (!cts.Token.IsCancellationRequested)
            {
                var direction = Console.ReadKey(true).Key;
                if (direction == ConsoleKey.Escape)
                {
                    cts?.Cancel();
                    return; // exit from game
                }
                if (cts.IsCancellationRequested) break;

                switch (direction)
                {
                    case ConsoleKey.RightArrow:
                        Move(0, 1, ref iP, ref jP, map, ref count);
                        break;
                    case ConsoleKey.LeftArrow:
                        Move(0, -1, ref iP, ref jP, map, ref count);
                        break;
                    case ConsoleKey.UpArrow:
                        Move(-1, 0, ref iP, ref jP, map, ref count);
                        break;
                    case ConsoleKey.DownArrow:
                        Move(1, 0, ref iP, ref jP, map, ref count);
                        break;
                    default:
                        continue;
                }

                if (IsCaught(ghosts, iP, jP))
                {
                    cts.Cancel();
                    break;
                }

                if (count >= maxCount)
                {
                    cts.Cancel();
                    Console.SetCursorPosition(0, map.GetLength(0) + 5);
                    Console.WriteLine("Congratulations! You have eaten all the points!");
                    Console.WriteLine("Press Escape to exit...");
                    while (true)
                    {
                        if (Console.ReadKey(true).Key == ConsoleKey.Escape)
                        {
                            return; // exit from game
                        }
                    }
                }
            }
            if (cts.IsCancellationRequested)
            {
                lock (lockObject)
                {
                    int listLength = map.GetLength(0);
                    Console.SetCursorPosition(0, listLength + 5);
                    Console.WriteLine("Game Over! The ghosts caught you!");
                    Console.WriteLine("Press Escape to exit...");
                    while (true)
                    {
                        if (Console.ReadKey(true).Key == ConsoleKey.Escape)
                        {
                            return; // exit from game
                        }
                    }
                }
            }
        }
        public static void PrintMap(char[,] map, int count)
        {
            Console.Clear();
            Console.WriteLine("Welcome to Pacman");
            Console.WriteLine();

            for (int i = 0; i < map.GetLength(0); i++)
            {
                for (int j = 0; j < map.GetLength(1); j++)
                {
                    Console.Write(map[i, j]);
                }
                Console.WriteLine();
            }
            Console.WriteLine();
            Console.WriteLine($"Points eaten: {count}");
        }
        private static void Move(int di, int dj, ref int i, ref int j, char[,] map, ref int count)
        {
            int newI = i + di;
            int newJ = j + dj;

            if (map[newI, newJ] != '#')
            {
                if (map[newI, newJ] == '.')
                {
                    count++;
                }
                map[i, j] = ' ';
                i = newI;
                j = newJ;
                if (map[newI, newJ] != 'G') map[newI, newJ] = '@';

                lock (lockObject)
                {
                    Console.SetCursorPosition(j, 2 + i);
                    if (map[newI, newJ] == '@') Console.Write('@');
                    Console.SetCursorPosition(j - dj, 2 + i - di);
                    Console.Write(' ');
                    Console.SetCursorPosition(0, map.GetLength(0) + 3);
                    Console.WriteLine($"Points eaten: {count} ");
                }
            }
        }

        private static void InitialiseGameProp(string[] stringMap, char[,] map, List<Ghost> ghosts, ref int iP, ref int jP)
        {
            Console.CursorVisible = false;

            for (int i = 0; i < stringMap.Length; i++)
            {
                for (int j = 0; j < stringMap[i].Length; j++)
                {
                    map[i, j] = stringMap[i][j];

                    if (map[i, j] == '@')
                    {
                        iP = i;
                        jP = j;
                    }
                    if (map[i, j] == 'G')
                    {
                        ghosts.Add((new Ghost(i, j)));
                    }
                }
            }
        }

        private static bool MoveGhosts(char[,] map, List<Ghost> ghosts, Random rand)
        {
            for (int i = 0; i < ghosts.Count; i++)
            {
                int ghostI = ghosts[i].i;
                int ghostJ = ghosts[i].j;
                while (true)
                {
                    int gI = ghostI;
                    int gJ = ghostJ;
                    switch (rand.Next(4))
                    {
                        case 0: gJ--; break; // left
                        case 1: gJ++; break; // right
                        case 2: gI--; break; // up
                        case 3: gI++; break; // down
                    }

                    if (GetDirCount(map, ghosts[i]) == 0) break;

                    if (map[gI, gJ] == '#' || map[gI, gJ] == 'G')
                    {
                        continue;
                    }

                    if (gI == ghosts[i].previousI && gJ == ghosts[i].previousJ && GetDirCount(map, ghosts[i]) > 1)
                    {
                        continue;
                    }

                    map[ghostI, ghostJ] = ghosts[i].CurrentChar;

                    ghosts[i].previousI = ghostI;
                    ghosts[i].previousJ = ghostJ;
                    char pastChar = ghosts[i].CurrentChar;
                    ghosts[i].CurrentChar = map[gI, gJ];

                    ghosts[i].i = gI;
                    ghosts[i].j = gJ;
                    map[gI, gJ] = 'G';

                    lock (lockObject)
                    {
                        Console.SetCursorPosition(ghostJ, 2 + ghostI);
                        Console.Write(pastChar);
                        Console.SetCursorPosition(gJ, 2 + gI);
                        Console.Write('G');
                    }

                    if (ghosts[i].CurrentChar == '@')
                    {
                        return false;
                    }
                    break;
                }
            }
            return true;
        }
        public static int GetDirCount(char[,] map, Ghost ghost)
        {
            int directionsCount = 4;
            int i = ghost.i;
            int j = ghost.j;
            if (map[i - 1, j] == '#' || map[i - 1, j] == 'G') directionsCount--; // up
            if (map[i + 1, j] == '#' || map[i + 1, j] == 'G') directionsCount--; // down
            if (map[i, j - 1] == '#' || map[i, j - 1] == 'G') directionsCount--; // left
            if (map[i, j + 1] == '#' || map[i, j + 1] == 'G') directionsCount--; // right
            return directionsCount;
        }
        static bool IsCaught(List<Ghost> ghosts, int iP, int jP)
        {
            return ghosts.Any(g => g.i == iP && g.j == jP);
        }
    }
}

