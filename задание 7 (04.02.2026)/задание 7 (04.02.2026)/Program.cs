using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("ВЫЧИСЛЕНИЕ СУММЫ КВАДРАТОВ НАТУРАЛЬНЫХ ЧИСЕЛ");
        Console.WriteLine("Формула проверки: 1² + 2² + 3² + ... + n² = n(n+1)(2n+1)/6");

        bool repeat = true;

        while (repeat)
        {
            try
            {
                Console.Write("Введите число n: ");
                int n = int.Parse(Console.ReadLine());

                if (n < 1)
                {
                    Console.WriteLine("Ошибка: число должно быть натуральным (n > 0)!");
                    continue;
                }

                Console.WriteLine("Вы ввели n = " + n);
                Console.WriteLine("Вычисляем: 1² + 2² + 3² + ... + " + n + "²");

                // 1. Цикл for
                Console.WriteLine("1. Используем цикл FOR:");
                long sumFor = 0;

                for (int i = 1; i <= n; i++)
                {
                    int square = i * i;
                    sumFor = sumFor + square;

                    Console.Write(i + "²");
                    if (i < n)
                    {
                        Console.Write(" + ");
                    }
                }

                Console.WriteLine(" = " + sumFor);
                Console.WriteLine("Результат через FOR: " + sumFor);

                // 2. Цикл while
                Console.WriteLine("2. Используем цикл WHILE:");
                long sumWhile = 0;
                int j = 1;

                while (j <= n)
                {
                    int square = j * j;
                    sumWhile = sumWhile + square;

                    Console.Write(j + "²");
                    if (j < n)
                    {
                        Console.Write(" + ");
                    }

                    j = j + 1;
                }

                Console.WriteLine(" = " + sumWhile);
                Console.WriteLine("Результат через WHILE: " + sumWhile);

                // 3. Цикл do-while
                Console.WriteLine("3. Используем цикл DO-WHILE:");
                long sumDoWhile = 0;
                int k = 1;

                do
                {
                    int square = k * k;
                    sumDoWhile = sumDoWhile + square;

                    Console.Write(k + "²");
                    if (k < n)
                    {
                        Console.Write(" + ");
                    }

                    k = k + 1;
                } while (k <= n);

                Console.WriteLine(" = " + sumDoWhile);
                Console.WriteLine("Результат через DO-WHILE: " + sumDoWhile);

                // Проверка по формуле
                Console.WriteLine("ПРОВЕРКА ПО ФОРМУЛЕ:");
                long formulaResult = (long)n * (n + 1) * (2 * n + 1) / 6;
                Console.WriteLine("По формуле: " + n + "×(" + n + "+1)×(2×" + n + "+1)/6");
                Console.WriteLine("= " + n + "×" + (n + 1) + "×" + (2 * n + 1) + "/6");
                Console.WriteLine("= " + (n * (n + 1) * (2 * n + 1)) + "/6");
                Console.WriteLine("= " + formulaResult);

                Console.WriteLine("Сравнение результатов:");
                Console.WriteLine("Цикл FOR:      " + sumFor);
                Console.WriteLine("Цикл WHILE:    " + sumWhile);
                Console.WriteLine("Цикл DO-WHILE: " + sumDoWhile);
                Console.WriteLine("Формула:       " + formulaResult);

                if (sumFor == formulaResult && sumWhile == formulaResult && sumDoWhile == formulaResult)
                {
                    Console.WriteLine("Все результаты совпадают! Формула верна.");
                }
                else
                {
                    Console.WriteLine("Есть расхождения в результатах.");
                }

                // Примеры для понимания
                Console.WriteLine("Пример: для n = " + n);
                for (int i = 1; i <= Math.Min(n, 5); i++)
                {
                    Console.WriteLine(i + "² = " + (i * i));
                }
                if (n > 5)
                {
                    Console.WriteLine("...");
                    Console.WriteLine(n + "² = " + (n * n));
                }

                Console.Write("Хотите вычислить еще раз? (да/нет): ");
                string answer = Console.ReadLine().ToLower();

                if (answer != "да" && answer != "д" && answer != "yes" && answer != "y")
                {
                    repeat = false;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: нужно ввести целое число!");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Ошибка: число слишком большое!");
            }
            catch (Exception)
            {
                Console.WriteLine("Произошла ошибка.");
            }
        }

        Console.WriteLine("Программа завершена.");
        Console.Write("Нажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}
