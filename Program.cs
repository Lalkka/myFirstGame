using System;

namespace урок_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Минное поле");
            Console.WriteLine("Нажмите что бы продолжить");
            Console.ReadKey();
            Console.Clear();

            Console.CursorVisible = false;
            Random gen = new Random();
            int hp = 100, pointHave = 0, pointMax = 28;
            char point = '$', wall = '#', hpp = '♡', bomb = '*';
            bool game = true;
            while (game)
            {
                int map = gen.Next(10, 30);
                int mapX = map, mapY = map,
                    posX = mapX / 2, posY = mapY / 2;
                char[,] mapSize = new char[mapX, mapY];

                for (int x = 0; x < mapX; x++)
                {
                    for (int y = 0; y < mapY; y++)
                    {
                        if (x == 0 || y == 0 || x == mapX - 1 || y == mapY - 1)
                        {
                            mapSize[x, y] = wall;
                        }
                        else if (gen.Next(1, 50) > 40)
                        {
                            mapSize[x, y] = bomb;
                        }
                        else if (gen.Next(1, 100) > 97)
                        {
                            mapSize[x, y] = hpp;
                        }
                        else if (gen.Next(1, 12) > 9)
                        {
                            mapSize[x, y] = wall;
                        }
                        else if (gen.Next(1, 20) > 18)
                        {
                            mapSize[x, y] = point;
                        }
                        else
                        {
                            mapSize[x, y] = ' ';
                        }
                    }
                }
                for (int y = 0; y < mapY; y++)
                {
                    for (int x = 0; x < mapX; x++)
                    {
                        Console.SetCursorPosition(x, y);
                        if (mapSize[x, y] == point)
                        {
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.Write(mapSize[x, y]);
                            Console.ResetColor();
                        }
                        if (mapSize[x, y] == hpp)
                        {
                            Console.ForegroundColor = ConsoleColor.DarkGreen;
                            Console.Write(mapSize[x, y]);
                            Console.ResetColor();
                        }
                        if (mapSize[x, y] == bomb)
                        {
                            Console.Write(' ');
                        }
                        else Console.Write(mapSize[x, y]);
                    }
                }// да нууууууууу нафиг
                pointMax += 2;
                while (true)
                {
                    if (hp <= 0) { game = false; break; }
                    if (pointMax == pointHave) { game = false; break; }
                    Console.SetCursorPosition(mapY + 2, mapX - 2);
                    Console.WriteLine("W,A,S,D управление, Q Выход, E Дальше");
                    Console.SetCursorPosition(mapY + 2, 0);
                    Console.Write($"♥ - [{hp}]  ◈ - [{pointHave}/{pointMax}]");

                    Console.SetCursorPosition(posX, posY);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("0");
                    Console.ResetColor();

                    var key = Console.ReadKey(true);
                    int nextX = posX, nextY = posY;
                    if (key.Key == ConsoleKey.W) nextY--;
                    else if (key.Key == ConsoleKey.A) nextX--;
                    else if (key.Key == ConsoleKey.S) nextY++;
                    else if (key.Key == ConsoleKey.D) nextX++;
                    else if (key.Key == ConsoleKey.Q) { game = false; break; }
                    else if (key.Key == ConsoleKey.E) break;

                    if (mapSize[nextX, nextY] == point)
                    {
                        Console.SetCursorPosition(posX--, posY);
                        Console.WriteLine(" ");

                        posX = nextX; posY = nextY;

                        Console.SetCursorPosition(mapY + 2, 2);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write("+1 поинт!            ");
                        pointHave++;
                        Console.ResetColor();
                        mapSize[nextX, nextY] = ' ';
                    }
                    else if (mapSize[nextX, nextY] == bomb)
                    {
                        Console.SetCursorPosition(posX--, posY);
                        Console.WriteLine(" ");

                        posX = nextX; posY = nextY;

                        Console.SetCursorPosition(mapY + 2, 2);
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write("Вы наступили на мину!    ");
                        hp -= 5;
                        Console.ResetColor();
                        mapSize[nextX, nextY] = ' ';

                    }
                    else if (mapSize[nextX, nextY] == hpp)
                    {
                        Console.SetCursorPosition(posX--, posY);
                        Console.WriteLine(" ");

                        posX = nextX; posY = nextY;

                        Console.SetCursorPosition(mapY + 2, 2);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write("Вы излечились!          ");
                        hp += 15;
                        if (hp > 100) hp = 100;
                        Console.ResetColor();
                        mapSize[nextX, nextY] = ' ';

                    }
                    else if (mapSize[nextX, nextY] != wall)
                    {
                        Console.SetCursorPosition(posX--, posY);
                        Console.WriteLine(" ");

                        posX = nextX; posY = nextY;

                        Console.SetCursorPosition(mapY + 2, 2);
                        Console.Write("                     ");
                    }
                    else
                    {
                        Console.SetCursorPosition(mapY + 2, 2);
                        Console.Write("Вы упёрлись в стену          ");
                        //hfdify? z e;fcyj ecnfk? z [jxe cgfnm 

                    }
                }
                Console.Clear();
            }
            if (hp > 0)
            {
                Console.Clear();
                Console.SetCursorPosition(0, 0);
                Console.Write($"\tИгра Окончена\n\t ◈ - {pointHave}/{pointMax}");
                Console.ReadKey();
            }
            else
            {
                Console.Clear();
                Console.SetCursorPosition(0, 0);
                Console.Write($"\tВы погибли, игра Окончена\n\t ◈ - {pointHave}/{pointMax}");
                Console.ReadKey();
            }
        }
    }
}
//Я ЗАКОНЧИЛ, МНЕ ПОНАДОБИЛОСЬ ВСЕГО ТО 8 ЧАСОВ