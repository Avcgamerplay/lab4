using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4
{
    public static class DopConsole
    {
        public static string ReadString(string line)
        {
            Console.Write(line + ": ");
            string s = Console.ReadLine();
            return s;
        }

        public static double ReadDoubleNonBreak(string line)
        {
            double data = 0;

            bool succesFunction = false;

            while (!succesFunction)
            {
                Console.Write(line + ": ");

                string s = Console.ReadLine();

                s = s.Replace('.', ',');

                bool succes = double.TryParse(s, out data);

                if (!succes)
                {
                    Console.WriteLine("Ошибка ");
                }
                else
                {
                    string[] splited = s.Split(",");

                    if(splited.Length == 2)
                    {
                        int lenghtDrobi = splited[1].Length;

                        if(lenghtDrobi > 2)
                        {
                            Console.WriteLine("Ошибка ");
                        }
                        else
                        {
                            succesFunction = true;
                        }
                    }
                    else
                    {
                        succesFunction = true;
                    }
                }
            }

            return data;
        }

        public static int ReadInt(string line)
        {
            Console.Write(line + ": ");
            int data = 0;
            int.TryParse(Console.ReadLine(), out data);
            return data;
        }

        public static int ReadInt(string line, int minData, int maxData)
        {
            int data = 0;

            while (true)
            {
                Console.Write(line + ": ");
                bool succes = int.TryParse(Console.ReadLine(), out data);
                if (succes && data >= minData && data <= maxData)
                {
                    break;
                }
                else
                {
                    Console.Write("Ошибка ");
                }
            }

            return data;
        }

        public static int ReadInt(string line, int minData, int maxData, int[] exeptionNumbers)
        {
            int data = 0;

            while (true)
            {
                Console.Write(line + ": ");
                bool succes = int.TryParse(Console.ReadLine(), out data);
                if (succes && data >= minData && data <= maxData && !exeptionNumbers.Contains(data))
                {
                    break;
                }
                else
                {
                    Console.Write("Ошибка ");
                }
            }

            return data;
        }

        public static int ReadIntNonBreak(string line, int minData, int maxData, int[] exeptionNumbers)
        {
            int data = 0;

            bool succesFunction = false;

            while (!succesFunction)
            {
                Console.Write(line + ": ");

                bool succes = int.TryParse(Console.ReadLine(), out data);

                if (succes && data >= minData && data <= maxData && !exeptionNumbers.Contains(data))
                {
                    succesFunction = true;
                }
                else
                {
                    Console.Write("Ошибка ");
                }
            }

            return data;
        }

        public static int ReadInt(string line, bool reAsk)
        {
            if (reAsk)
            {
                int data = 0;

                while (true)
                {
                    Console.Write(line + ": ");
                    bool succes = int.TryParse(Console.ReadLine(), out data);
                    if (succes)
                    {
                        break;
                    }
                    else
                    {
                        Console.Write("Ошибка ");
                    }
                }

                return data;
            }
            else
            {
                Console.Write(line + ": ");
                int data = 0;
                int.TryParse(Console.ReadLine(), out data);
                return data;
            }
        }

        // запрос положительных цифер
        static private int ReadIntWithOutString(int minData, int maxData)
        {
            // \b - отводит курсор в консоли назад

            StringBuilder input = new StringBuilder();

            while (true)
            {
                ConsoleKeyInfo keyInfo = Console.ReadKey(true);

                if (char.IsDigit(keyInfo.KeyChar))
                {
                    input.Append(keyInfo.KeyChar);
                    Console.Write(keyInfo.KeyChar);
                }
                else if (keyInfo.Key == ConsoleKey.Backspace && input.Length > 0)
                {
                    input.Remove(input.Length - 1, 1);
                    Console.Write("\b \b");
                }
                else if (keyInfo.Key == ConsoleKey.Enter)
                {
                    int data = int.Parse(input.ToString());

                    if (data >= minData && data <= maxData)
                    {
                        break;
                    }
                }
            }

            Console.WriteLine();

            return int.Parse(input.ToString());
        }
    }
}

