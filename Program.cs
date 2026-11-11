using System;

namespace урок_8
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Минное поле");
            Console.WriteLine("Нажмите что бы продолжить");
            Console.ReadKey();
            Console.Clear();

            Console.CursorVisible = false;
            Random gen = new Random();
            int map = gen.Next(10, 30);
            char [] mapSize = new char[map];
            int mapX = map, mapY = map,
                posX = mapX / 2, posY = mapY / 2,
                V = 0;
            char point = '$', wall = '#';
            Console.Write("#");
            for (int i = 0; i < mapX; i++)
            {
                Console.SetCursorPosition(i, 0);
                Console.Write(wall);
            }
            for (int i = 0; i < mapY; i++)
            {
                Console.SetCursorPosition(0, i);
                Console.Write(wall);
            }
            for (int i = 0; i < mapX; i++)
            {
                Console.SetCursorPosition(mapX, i);
                Console.Write(wall);
            }
            for (int i = 0; i < mapY; i++)
            {
                Console.SetCursorPosition(i, mapY);
                Console.Write(wall);
            }
            Console.Write(wall);
            for (int wx = 0; wx < mapX; wx++)
            {
                for (int wy = 0; wy < mapY; wy++)
                {
                    Console.SetCursorPosition(wx, wy);
                    if (gen.Next(1, 12) > 9)
                    {
                        Console.WriteLine(wall);
                    }
                }
            }


            while (true)
            {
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

                if (nextX != wall && nextY != wall)
                {
                    Console.SetCursorPosition(posX--, posY);
                    Console.WriteLine(" ");

                    posX = nextX; posY = nextY;
                    
                    Console.SetCursorPosition(mapY + 2, 1);
                    Console.Write("             ");
                }
                else
                {
                    Console.SetCursorPosition(mapY + 2, 1);
                    Console.Write("Вы упёрлись в стену");
                    //НУ ДА Я УПЁРСЯ В ССТЕНУ, делай ебучее поле через char [,] а потом уже дальше думай

                }
            }
        }
    }
}