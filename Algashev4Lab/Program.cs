using System;
using System.Diagnostics;
using LAb4;

namespace Lab4
{
    class Programm
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Menu();
            }
        }   

        static void Menu()
        {
            Console.Clear();

            Console.WriteLine("     Меню");

            Console.WriteLine("");

            Console.WriteLine("1. Угадай ответ");
            Console.WriteLine("2. Об авторе");
            Console.WriteLine("3. Сортировка массивов");
            Console.WriteLine("4. Игра 10");
            Console.WriteLine("5. Выход");

            int step = DopConsole.ReadInt("Выберите действие: ", 1, 5);

            switch (step)
            {
                case 1:
                    RunGame();
                    break;

                case 2:
                    AboutAuthor();
                    break;

                case 3:
                    Sort();
                    break;

                case 4:
                    GameTen.StartGame();
                    break;

                case 5:
                    bool exitCode = ExitFromProgramm();

                    if (exitCode)
                    {
                        Environment.Exit(0);
                    }

                    break;
            }
        }

        static void Sort()
        {
            Console.Clear();

            int arrayLenght = GetArraLenght();

            int[] notSortedArray = GenerateArray(arrayLenght);

            Console.WriteLine();

            Console.WriteLine("Неотсортированный массив");

            PrintArray(notSortedArray);

            Console.WriteLine();
            Console.WriteLine();

            Console.WriteLine("Сортировка Шелла");

            Stopwatch stopwatch = Stopwatch.StartNew();

            int[] shelpSortedArray = ShelpSort(DuplicateArray(notSortedArray));

            stopwatch.Stop();
            TimeSpan shelpSortTime = stopwatch.Elapsed;

            PrintArray(shelpSortedArray);

            Console.WriteLine();

            Console.WriteLine("Сортировка выбором");

            stopwatch = Stopwatch.StartNew();

            int[] chooseSortedArray = ChooseSort(DuplicateArray(notSortedArray));

            stopwatch.Stop();
            TimeSpan chooseSortTime = stopwatch.Elapsed;

            PrintArray(chooseSortedArray);

            Console.WriteLine();
            Console.WriteLine();

            if (shelpSortTime < chooseSortTime)
            {
                Console.WriteLine($"Сортировка Шелпа быстрее чем Сортировка выбором на {chooseSortTime - shelpSortTime}");
            }
            else
            {
                Console.WriteLine($"Сортировка выбором быстрее чем Сортировка Шелпа на {shelpSortTime - chooseSortTime}");
            }

            Console.WriteLine();

            Console.Write("Нажмите что-нибудь для выхода в меню");
            Console.ReadKey();
        }

        static double Calculate(int a, int b)
        {
            double beforeSqrtOfFunc = b + Math.Sin(a);

            double sqrtOfFunc = Math.Sqrt(beforeSqrtOfFunc);

            double cosOfFunc = Math.Pow(Math.Cos(a), 3);

            double divisionOfFunc = sqrtOfFunc / cosOfFunc;

            if (divisionOfFunc < 0)
            {
                Console.WriteLine("Одз логарифма не совпадает");
                return double.MinValue;
            }

            double funcResult = Math.Log(divisionOfFunc, b);

            return Math.Round(funcResult, 2);
        }

        static void RunGameCheckAnswer(double answerProgramm)
        {
            int i = 3;

            while (i > 0)
            {
                i--;

                double answerUser = DopConsole.ReadDoubleNonBreak("Введите ваш ответ");

                if (answerProgramm == answerUser)
                {
                    Console.WriteLine("Вы угадали!! УРАА!!");
                    i = 0;
                }
                else
                {
                    if (i > 0) Console.WriteLine("Вы не угадали!! Попробуйте снова \n Осталось попыток: {0}", i);
                    else Console.WriteLine("Вы не угадали!! Вы проиграли \n Ответ был: {0}", answerProgramm);
                    Console.WriteLine("");
                }
            }
        }

        static int[] ShelpSort(int[] array)
        {
            int n = array.Length;

            // начальный шаг n/2
            for (int gap = n / 2; gap > 0; gap /= 2) // Берем шаг половину длине массива. Уменьшаем этот шаг каждый раз на половину.
            {
                // Проходимя по массиву где начальный элемент это шаг ( половина длина массива )
                for (int i = gap; i < n; i++)
                {
                    int temp = array[i]; // тек элем
                    int j;
                    for (j = i; j >= gap && array[j - gap] > temp; j -= gap) // сравниваем что j >= шагу и элемент j-gap > текущий элемент.
                    {
                        array[j] = array[j - gap];
                    }
                    array[j] = temp; //вставляем тек элемент.
                }
            }

            return array;
        }

        static int[] ChooseSort(int[] array)
        {
            int n = array.Length;

            for (int i = 0; i < n - 1; i++)
            {
                // мин элемент
                int minIndex = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (array[j] < array[minIndex])
                    {
                        minIndex = j;
                    }
                }

                // Обмен минимального элемента с первым элементом неотсортированной части
                if (minIndex != i)
                {
                    (array[i], array[minIndex]) = (array[minIndex], array[i]);
                }
            }

            return array;
        }

        static void PrintArray(int[] array)
        {
            if (array.Length > 10)
            {
                Console.WriteLine("Массив не может быть выведен на экран, так как длина массива больше 10");
                return;
            }

            Console.Write("Вывод массива: ");
            Console.Write("[");
            for (int i = 0; i < array.Length; i++)
            {
                Console.Write($" {array[i]} ");
            }
            Console.Write("]");
        }

        static int[] DuplicateArray(int[] array)
        {
            int[] duplicatedArray = new int[array.Length];
            Array.Copy(array, duplicatedArray, array.Length);

            return duplicatedArray;
        }

        static int[] GenerateArray(int arrayLenght)
        {
            const int ARRAY_MAX_VALUE = 1000;

            int[] array = new int[arrayLenght];

            Random rnd = new Random();

            for (int i = 0; i < arrayLenght; i++)
            {
                array[i] = rnd.Next(ARRAY_MAX_VALUE);
            }

            return array;
        }

        static int GetArraLenght()
        {
            int arrayLenght = DopConsole.ReadInt("Введите размер массива", 1, int.MaxValue);
            return arrayLenght;
        }

        static void RunGame()
        {
            Console.Clear();

            int a = DopConsole.ReadIntNonBreak("Введите значения числа а", int.MinValue, int.MaxValue, []);

            Console.WriteLine("Одз: b > 0 и b != 1");
            int b = DopConsole.ReadIntNonBreak("Введите значения числа b", 1, int.MaxValue, [1]);

            double answerProgramm = Calculate(a, b);

            if (answerProgramm == double.MinValue)
            {
                Console.WriteLine("Программа не посчитала ответ(");

                Console.WriteLine();

                Console.Write("Нажмите что-нибудь для выхода в меню");
                Console.ReadKey();

                return;
            }

            Console.WriteLine("Программа посчитала ответ.");
            Console.WriteLine("Попробуйте угадать ответ.");

            Console.WriteLine();

            RunGameCheckAnswer(answerProgramm);

            Console.WriteLine();

            Console.Write("Нажмите что-нибудь для выхода в меню");
            Console.ReadKey();
        }

        static void AboutAuthor()
        {
            Console.Clear();

            Console.WriteLine("Информация об авторе");
            Console.WriteLine("Фио: Кинах Вадим Сергеевич");
            Console.WriteLine("Группа: 6103-090301D");

            Console.WriteLine();

            Console.Write("Нажмите что-нибудь для выхода ");
            Console.ReadKey();
        }

        static bool ExitFromProgramm()
        {
            Console.Clear();

            Console.WriteLine("Вы действительно хотите выйти?");

            Console.WriteLine("д. Да");
            Console.WriteLine("н. Нет");

            string exitCode = "";

            while (exitCode != "н")
            {
                exitCode = DopConsole.ReadString("Выберите действие: ");

                if (exitCode == "д")
                {
                    return true;
                }
                else
                {
                    Console.WriteLine("Ошибка");
                }
            }

            return false;
        }
    }
}

