using Lab4;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAb4
{
    public enum MapCellData
    {
        None = 0,
        Bomb = 1,
        Prize = 2,
        Used = 3
    }

    static class GameSettings
    {
        public static int MAP_SIZE_X { get; private set; } = 10;
        public static int MAP_SIZE_Y { get; private set; } = 10;

        public static char[] letters = { 'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J' };
    }

    public class Map
    {
        public int bombCount { get; private set; }
        public int prizeCount { get; private set; }

        public Map()
        {
            bombCount = 0;
            prizeCount = 0;
        }

        public Map(int bombCount, int prizeCount)
        {
            this.bombCount = bombCount;
            this.prizeCount = prizeCount;
        }

        static int MAP_SIZE_X = GameSettings.MAP_SIZE_X;
        static int MAP_SIZE_Y = GameSettings.MAP_SIZE_Y;

        string[] mapCellImages = { "#", "X", "P", "O" }; // ничего бомба приз выкопано

        int[,] map = new int[MAP_SIZE_X, MAP_SIZE_Y];

        int[,] dataMap = new int[MAP_SIZE_X, MAP_SIZE_Y];

        public void GenerateMap()
        {
            PlaceItems(1, bombCount); // размещаю бомбы
            PlaceItems(2, prizeCount); // размещаю призы
        }

        void PlaceItems(int itemType, int count)
        {
            int placed = 0;

            while (placed < count)
            {
                int x = Random.Shared.Next(0, 10);
                int y = Random.Shared.Next(0, 10);

                if (dataMap[x, y] == 0)
                {
                    dataMap[x, y] = itemType;
                    placed++;
                }
            }
        }

        public MapCellData GetCellData(int x, int y)
        {
            return (MapCellData) dataMap[x, y];
        }

        public int CheckCellMap(int x, int y)
        {
            int get = dataMap[x, y];

            map[x, y] = get == 0 ? 3 : get;

            dataMap[x, y] = 3;

            return get;
        }

        public void RenderMap()
        {
            Console.Write("  ");

            for(int i = 0; i < MAP_SIZE_X; i++)
            {
                Console.Write($"{i+1} ");
            }

            Console.WriteLine();

            for (int x = 0; x < MAP_SIZE_X; x++)
            {
                Console.Write($"{GameSettings.letters[x]} ");
                for (int y = 0; y < MAP_SIZE_Y; y++)
                {
                    Console.Write($"{mapCellImages[map[x, y]]} ");
                }

                Console.WriteLine();
            }
        }

        public void RenderMapAll()
        {
            for (int x = 0; x < MAP_SIZE_X; x++)
            {
                for (int y = 0; y < MAP_SIZE_Y; y++)
                {
                    Console.Write($"{mapCellImages[dataMap[x, y]]} ");
                }

                Console.WriteLine();
            }
        }
    }

    static class GameTen
    {
        const int MAX_BOMB_COUNT = 10;
        const int MAX_PRIZE_COUNT = 20;

        public static void StartGame()
        {
            Game();
        }

        static void EndGame()
        {
            Console.WriteLine("Вы проиграли(");
            Console.WriteLine();

            Console.WriteLine("Нажмите что-нибудь чтобы выйти из игры...");

            Console.ReadKey();
        }

        static void WinGame()
        {
            Console.WriteLine("Вы выиграли!");
            Console.WriteLine();

            Console.WriteLine("Нажмите что-нибудь чтобы выйти из игры...");

            Console.ReadKey();
        }

        static void Game()
        {
            Console.Clear();

            Console.WriteLine("Перед началом игры");
            Console.WriteLine();

            int bombCount = DopConsole.ReadInt($"Введите количество бомб, максимум {MAX_BOMB_COUNT}", 0, MAX_BOMB_COUNT);
            int prizeCount = DopConsole.ReadInt($"Введите количество призов, максимум {MAX_PRIZE_COUNT}", 0, MAX_PRIZE_COUNT);

            int startBombCount = bombCount;
            int startPrizeCount = prizeCount;

            Console.Clear();

            Map map = new Map(bombCount, prizeCount);

            map.GenerateMap();

            while (true)
            {
                Console.Clear();

                Console.WriteLine($"Найдено сокровищ {startPrizeCount - prizeCount} из {startPrizeCount}");
                Console.WriteLine($"Бомб на карте {bombCount}");
                Console.WriteLine();

                map.RenderMap();

                int[] cellId = ParsedCellId(map);

                MapCellData cellData = (MapCellData)map.CheckCellMap(cellId[0], cellId[1]);

                switch (cellData)
                {
                    case MapCellData.Bomb:
                        Console.Clear();
                        map.RenderMapAll();
                        EndGame();
                        return;

                    case MapCellData.Prize:
                        prizeCount -= 1;
                        if (prizeCount <= 0)
                        {
                            WinGame();
                            return;
                        }
                        break;

                    case MapCellData.None:
                        break;

                    case MapCellData.Used:
                        break;
                }
            }

        }

        static int[] ParsedCellId(Map map)
        {
            while (true)
            {
                string data = DopConsole.ReadString("Введите id ячейки (A5)");

                if (data == "")
                {
                    continue;
                }

                int x = ParseXFromData(data);
                int y = ParseYFromData(data) - 1;

                if (x >= 0 && x < GameSettings.MAP_SIZE_X && y >= 0 && y < GameSettings.MAP_SIZE_Y)
                {
                    if (map.GetCellData(x, y) == MapCellData.Used)
                    {
                        Console.WriteLine("Ячейка уже выкопана.");
                    }
                    else
                    {
                        return [x, y];
                    }
                }
                else Console.WriteLine("Введите: буквы ABCDEFGHIJ цифры от 1 до 10. Пример A5");
            }
        }

        static int ParseXFromData(string data)
        {
            int number = Array.IndexOf(GameSettings.letters, data[0]);

            if (number == -1)
            {
                return -1;
            }

            return number;
        }

        static int ParseYFromData(string data)
        {
            string newData = data.Substring(1);

            int cellIdY = -1;
            bool parsed = int.TryParse(newData, out cellIdY);

            if (parsed == false)
            {
                return -1;
            }

            return cellIdY;
        }

    }

}
