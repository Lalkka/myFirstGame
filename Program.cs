using System;
using System.Threading;
using System.Threading.Tasks;

namespace урок_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool game = true;
            while (game)
            {
                Console.OutputEncoding = System.Text.Encoding.UTF8;
                Console.WriteLine("Минное поле");
                Console.WriteLine("Нажмите что бы продолжить");
                Console.ReadKey();
                Console.Clear();

                //база данных
                Console.CursorVisible = false;
                Random gen = new Random();
                int hp = 100, pointHave = 0, pointMax = 28;
                char point = '★', wall = '▒', hpp = '♡', bomb = '✹', scan = '⌖';
                bool session = true;
                string[] itemName = { "Аптечка", "Сканнер" };
                int[] itemHave = new int[2];
                while (session)
                {
                    int map = gen.Next(10, 30);
                    int mapX = map, mapY = map,
                        posX = mapX / 2, posY = mapY / 2;
                    char[,] mapSize = new char[mapX, mapY];

                    for (int x = 0; x < mapX; x++)
                    {
                        for (int y = 0; y < mapY; y++)
                        {
                            // тут генерация обьектов
                            if (x == 0 || y == 0 || x == mapX - 1 || y == mapY - 1)
                            {
                                mapSize[x, y] = wall;
                            }
                            else if (gen.Next(0, 1001) < 1)
                            {
                                mapSize[x, y] = scan;
                            }
                            else if (gen.Next(0, 50) > 40)
                            {
                                mapSize[x, y] = bomb;
                            }
                            else if (gen.Next(0, 100) > 97)
                            {
                                mapSize[x, y] = hpp;
                            }
                            else if (gen.Next(0, 12) > 9)
                            {
                                mapSize[x, y] = wall;
                            }
                            else if (gen.Next(0, 20) > 18)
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
                            //тут отрисовка обькутов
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
                            if (mapSize[x, y] == scan)
                            {
                                Console.ForegroundColor = ConsoleColor.Magenta;
                                Console.Write(mapSize[x, y]);
                                Console.ResetColor();
                            }
                            else Console.Write(mapSize[x, y]);
                        }
                    }
                    pointMax += 2;
                    //тут темка которая показывает на секунду где бомбы при обновлении подземелья
                    for (int x = 0; x < mapX; x++)
                    {
                        for (int y = 0; y < mapY; y++)
                        {
                            if (mapSize[x, y] == bomb)
                            {
                                Console.SetCursorPosition(x, y);
                                Console.ForegroundColor = ConsoleColor.DarkGray;
                                Console.Write(bomb);
                                Console.ResetColor();
                            }
                        }
                    }
                    Thread.Sleep(1000);
                    for (int x = 0; x < mapX; x++)
                    {
                        for (int y = 0; y < mapY; y++)
                        {
                            if (mapSize[x, y] == bomb)
                            {
                                Console.SetCursorPosition(x, y);
                                Console.ForegroundColor = ConsoleColor.DarkGray;
                                Console.Write(" ");
                                Console.ResetColor();
                            }
                        }
                    }
                    while (true)
                    {
                        //основной блок информации
                        if (hp <= 0) { session = false; break; }
                        if (pointMax == pointHave) { session = false; break; }
                        Console.SetCursorPosition(mapY + 2, mapX - 2);
                        Console.WriteLine("W,A,S,D управление, Q Выход, E Дальше");
                        Console.SetCursorPosition(mapY + 2, mapX - 3);
                        Console.WriteLine("C Аптечка, F Сканнер");
                        Console.SetCursorPosition(mapY + 2, 0);
                        Console.Write($"♥ - [{hp}]  ◈ - [{pointHave}/{pointMax}]");
                        for (int i = 0; i < itemHave.Length; i++)
                        {
                            Console.SetCursorPosition(mapY + 2, 2 + i);
                            Console.Write($"{i + 1}:{itemName[i]} - {itemHave[i]}     ");
                        }
                        //управление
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

                        else if (key.Key == ConsoleKey.Q) { session = false; break; }
                        else if (key.Key == ConsoleKey.E) break;
                        else if (key.Key == ConsoleKey.C)
                        {
                            if (itemHave[0] > 0)
                            {
                                itemHave[0] -= 1;
                                Console.SetCursorPosition(mapY + 2, 5);
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.Write("Вы излечились!             ");
                                Console.ResetColor();
                                hp += gen.Next(5, 15);
                                if (hp > 100) hp = 100;
                                Thread.Sleep(500);
                            }
                        }
                        else if (key.Key == ConsoleKey.F)
                        {
                            if (itemHave[1] > 0)
                            {
                                itemHave[1] -= 1;
                                for (int x = 0; x < mapX; x++)
                                {
                                    for (int y = 0; y < mapY; y++)
                                    {
                                        if (mapSize[x, y] == bomb)
                                        {
                                            Console.SetCursorPosition(x, y);
                                            Console.ForegroundColor = ConsoleColor.DarkRed;
                                            Console.Write(bomb);
                                            Console.ResetColor();
                                        }
                                    }
                                }
                                Task.Run(() => Console.Beep(120, 500));//ты хотел сделать что бы сканнер работал пару секунд но передумал
                            }
                        }

                        //триггеры
                        if (mapSize[nextX, nextY] == point)
                        {
                            Task.Run(() => Console.Beep(1000, 200));
                            Console.SetCursorPosition(posX--, posY);
                            Console.WriteLine(" ");

                            posX = nextX; posY = nextY;

                            Console.SetCursorPosition(mapY + 2, 5);
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.Write("+1 поинт!            ");
                            pointHave++;
                            Console.ResetColor();
                            mapSize[nextX, nextY] = ' ';
                        }
                        else if (mapSize[nextX, nextY] == bomb)
                        {
                            Task.Run(() => Console.Beep(300, 400));
                            Console.SetCursorPosition(posX--, posY);
                            Console.WriteLine(" ");

                            posX = nextX; posY = nextY;

                            Console.SetCursorPosition(mapY + 2, 5);
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.Write("Вы наступили на мину!    ");
                            hp -= 5;
                            Console.ResetColor();
                            mapSize[nextX, nextY] = ' ';
                        }
                        else if (mapSize[nextX, nextY] == hpp)
                        {
                            Task.Run(() => Console.Beep(500, 100));
                            Console.SetCursorPosition(posX--, posY);
                            Console.WriteLine(" ");

                            posX = nextX; posY = nextY;

                            Console.SetCursorPosition(mapY + 2, 5);
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.Write("Вы нашли аптечку!             ");
                            itemHave[0]++;
                            Console.ResetColor();
                            mapSize[nextX, nextY] = ' ';
                        }
                        else if (mapSize[nextX, nextY] == scan)
                        {
                            Task.Run(() => Console.Beep(1000, 200));
                            Console.SetCursorPosition(posX--, posY);
                            Console.WriteLine(" ");

                            posX = nextX; posY = nextY;

                            Console.SetCursorPosition(mapY + 2, 5);
                            Console.ForegroundColor = ConsoleColor.Magenta;
                            Console.Write("Вы нашли сканнер!            ");
                            itemHave[1]++;
                            Console.ResetColor();
                            mapSize[nextX, nextY] = ' ';
                        }
                        else if (mapSize[nextX, nextY] != wall)
                        {
                            Console.SetCursorPosition(posX--, posY);
                            Console.WriteLine(" ");

                            posX = nextX; posY = nextY;

                            Console.SetCursorPosition(mapY + 2, 5);
                            Console.Write("                     ");
                        }
                        else
                        {
                            Console.SetCursorPosition(mapY + 2, 5);
                            Console.Write("Вы упёрлись в стену            ");
                            //hfdify? z e;fcyj ecnfk? z [jxe cgfnm 
                        }
                    }
                    Console.Clear();
                }
                if (hp > 0)
                {
                    Console.Clear();
                    Console.SetCursorPosition(0, 0);
                    Console.WriteLine($"\tВы победили\n  Игра Окончена ◈ - {pointHave}/{pointMax}");
                    Console.ReadKey();
                }
                else
                {
                    Console.Clear();
                    Console.SetCursorPosition(0, 0);
                    Console.WriteLine($"\tВы погибли\n  Игра Окончена ◈ - {pointHave}/{pointMax}");
                    Console.Write("\tE - Заново\n\tQ - Выход");
                    var key = Console.ReadKey();
                }
            }
        }
    }
}