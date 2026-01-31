using System;
using System.Globalization;
using System.Numerics;

namespace Practice4Exceptions
{
    internal class Program
    {
        static void Main()
        {
            // Чтобы ввод/вывод с точкой работал стабильно
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            Console.WriteLine("Практика 4 — обработка исключений (Console App)");
            Console.WriteLine("1) Сложение больших целых чисел");
            Console.WriteLine("2) Таблица F(x) (варианты 1, 6, 11)");
            Console.WriteLine("3) Таблица по ряду Тейлора (варианты 1..3)");
            Console.WriteLine("0) Выход");
            Console.WriteLine();

            while (true)
            {
                Console.Write("Выберите пункт меню: ");
                string? choice = Console.ReadLine();

                try
                {
                    if (choice == null) throw new ArgumentNullException(nameof(choice));

                    switch (choice.Trim())
                    {
                        case "1":
                            BigIntegerAddition();
                            break;
                        case "2":
                            FunctionTable();
                            break;
                        case "3":
                            TaylorTable();
                            break;
                        case "0":
                            return;
                        default:
                            Console.WriteLine("Неизвестный пункт меню.\n");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.GetType().Name}: {ex.Message}\n");
                }
                finally
                {
                    // В методичке просили finally: "Вычисления закончены"
                    Console.WriteLine("Вычисления закончены.\n");
                }
            }
        }

        // ---------------------- Задание 1: сложение больших целых ----------------------
        static void BigIntegerAddition()
        {
            Console.WriteLine("\n--- Сложение больших целых чисел ---");
            Console.Write("Введите первое целое число: ");
            string? s1 = Console.ReadLine();
            Console.Write("Введите второе целое число: ");
            string? s2 = Console.ReadLine();

            try
            {
                if (string.IsNullOrWhiteSpace(s1) || string.IsNullOrWhiteSpace(s2))
                    throw new ArgumentException("Пустой ввод недопустим.");

                // BigInteger — это стандартный способ для больших целых
                BigInteger a = BigInteger.Parse(s1.Trim(), CultureInfo.InvariantCulture);
                BigInteger b = BigInteger.Parse(s2.Trim(), CultureInfo.InvariantCulture);

                BigInteger sum = a + b;
                Console.WriteLine($"Сумма:\n{sum}\n");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка формата: введите корректное целое число (без лишних символов).\n");
            }
            catch (OverflowException)
            {
                // Для BigInteger Parse overflow обычно не нужен, но пусть будет для полноты
                Console.WriteLine("Переполнение при разборе числа.\n");
            }
        }

        // ---------------------- Задание 2: таблица F(x) ----------------------
        // По одному примеру из каждого столбика:
        // 1) F(x) = sqrt(x) * cos^6(x)
        // 6) F(x) = 2 / (sin^4(x) + 1)
        // 11) F(x) = 2*cos(sqrt(x)) + 0.5/x
        static void FunctionTable()
        {
            Console.WriteLine("\n--- Таблица F(x) на [a,b] с шагом h ---");
            Console.WriteLine("Выберите вариант функции (по 1 из каждого столбика):");
            Console.WriteLine("1) F(x) = sqrt(x) * cos^6(x)");
            Console.WriteLine("6) F(x) = 2 / (sin^4(x) + 1)");
            Console.WriteLine("11) F(x) = 2*cos(sqrt(x)) + 0.5/x");
            Console.Write("Ваш выбор (1/6/11): ");
            string? v = Console.ReadLine();

            double a = ReadDouble("a = ");
            double b = ReadDouble("b = ");
            double h = ReadDouble("h = ");

            if (h == 0) throw new ArgumentException("Шаг h не может быть 0.");

            // Разрешим шаг в обе стороны
            if ((b > a && h < 0) || (b < a && h > 0))
                throw new ArgumentException("Знак шага h должен вести от a к b.");

            Console.WriteLine();
            Console.WriteLine("+----------------------+----------------------+");
            Console.WriteLine("|          x           |        F(x)          |");
            Console.WriteLine("+----------------------+----------------------+");

            int safety = 0; // защита от бесконечных циклов
            for (double x = a; StepOk(x, a, b, h); x += h)
            {
                safety++;
                if (safety > 2_000_000) throw new InvalidOperationException("Слишком много шагов (проверьте a,b,h).");

                try
                {
                    double fx = v?.Trim() switch
                    {
                        "1" => F1(x),
                        "6" => F6(x),
                        "11" => F11(x),
                        _ => throw new ArgumentException("Нужно выбрать 1, 6 или 11.")
                    };

                    PrintRow(x, fx);
                }
                catch (DivideByZeroException)
                {
                    Console.WriteLine($"| {x,20:G12} | {"деление на 0",-20} |");
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    Console.WriteLine($"| {x,20:G12} | {("domain: " + ex.Message),-20} |");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"| {x,20:G12} | {("err: " + ex.GetType().Name),-20} |");
                }
            }

            Console.WriteLine("+----------------------+----------------------+");
            Console.WriteLine();
        }

        static bool StepOk(double x, double a, double b, double h)
        {
            // включаем конец отрезка с небольшим допуском
            const double eps = 1e-12;
            if (h > 0) return x <= b + eps;
            return x >= b - eps;
        }

        static void PrintRow(double x, double fx)
        {
            string fxStr = double.IsNaN(fx) ? "NaN" :
                           double.IsInfinity(fx) ? "Infinity" :
                           fx.ToString("G12", CultureInfo.InvariantCulture);

            Console.WriteLine($"| {x,20:G12} | {fxStr,20} |");
        }

        static double F1(double x)
        {
            // sqrt(x) требует x >= 0
            if (x < 0) throw new ArgumentOutOfRangeException(nameof(x), "x < 0 для sqrt(x)");
            double c = Math.Cos(x);
            double c6 = Math.Pow(c, 6);
            return Math.Sqrt(x) * c6;
        }

        static double F6(double x)
        {
            // sin^4(x) + 1 всегда >= 1, деление безопасно
            double s = Math.Sin(x);
            double denom = Math.Pow(s, 4) + 1.0;
            return 2.0 / denom;
        }

        static double F11(double x)
        {
            if (x < 0) throw new ArgumentOutOfRangeException(nameof(x), "x < 0 для sqrt(x)");
            if (x == 0) throw new DivideByZeroException();

            double part1 = 2.0 * Math.Cos(Math.Sqrt(x));
            double part2 = 0.5 / x;
            return part1 + part2;
        }

        // ---------------------- Задание 3: ряд Тейлора ----------------------
        // 1) ln((1+x)/(1-x)) = 2 * (x + x^3/3 + x^5/5 + ...) , |x| < 1
        // 2) arctg(x) = x - x^3/3 + x^5/5 - ...  (сходится для |x|<=1, медленно на краях)
        // 3) ln(x) = 2 * ( y + y^3/3 + y^5/5 + ... ), где y = (x-1)/(x+1), x > 0
        static void TaylorTable()
        {
            Console.WriteLine("\n--- Таблица по ряду Тейлора ---");
            Console.WriteLine("Выберите функцию:");
            Console.WriteLine("1) ln((1+x)/(1-x))");
            Console.WriteLine("2) arctg(x)");
            Console.WriteLine("3) ln(x) через y=(x-1)/(x+1)");
            Console.Write("Ваш выбор (1/2/3): ");
            string? v = Console.ReadLine();

            double xStart = ReadDouble("xнач = ");
            double xEnd = ReadDouble("xкон = ");
            double dx = ReadDouble("dx = ");
            double eps = ReadDouble("точность e = ");

            if (dx == 0) throw new ArgumentException("dx не может быть 0.");
            if (eps <= 0) throw new ArgumentException("Точность e должна быть > 0.");

            if ((xEnd > xStart && dx < 0) || (xEnd < xStart && dx > 0))
                throw new ArgumentException("Знак dx должен вести от xнач к xкон.");

            Console.WriteLine();
            Console.WriteLine("--------------------------------------------------------------------------");
            Console.WriteLine("   x                     f(x) (ряд)                 членов (k)");
            Console.WriteLine("--------------------------------------------------------------------------");

            int safety = 0;
            for (double x = xStart; StepOk(x, xStart, xEnd, dx); x += dx)
            {
                safety++;
                if (safety > 2_000_000) throw new InvalidOperationException("Слишком много шагов (проверьте xнач,xкон,dx).");

                try
                {
                    (double value, int k) result = v?.Trim() switch
                    {
                        "1" => Taylor_Ln_1px_over_1mx(x, eps),
                        "2" => Taylor_Atan(x, eps),
                        "3" => Taylor_Ln(x, eps),
                        _ => throw new ArgumentException("Нужно выбрать 1, 2 или 3.")
                    };

                    Console.WriteLine($"{x,8:G6} {result.value,28:G15} {result.k,20}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"{x,8:G6} {"ошибка: " + ex.Message,28} {"-",20}");
                }
            }

            Console.WriteLine("--------------------------------------------------------------------------");
            Console.WriteLine();
        }

        static (double value, int k) Taylor_Ln_1px_over_1mx(double x, double eps)
        {
            // ln((1+x)/(1-x)) требует |x| < 1 и x != ±1 (иначе деление на 0/лог)
            if (Math.Abs(x) >= 1.0) throw new ArgumentOutOfRangeException(nameof(x), "|x| должно быть < 1");

            // 2 * sum_{n=0..} x^(2n+1)/(2n+1)
            double sum = 0.0;
            int k = 0;

            // первый член: x/1
            double term = x;
            int denom = 1;

            while (Math.Abs(term) > eps)
            {
                sum += term / denom;
                k++;

                // готовим следующий нечётный член: x^(2n+3)
                // term хранит x^(2n+1), умножаем на x^2
                term *= x * x;
                denom += 2;

                if (k > 5_000_000) throw new InvalidOperationException("Слишком много членов ряда (возможно, eps слишком мал).");
            }

            return (2.0 * sum, k);
        }

        static (double value, int k) Taylor_Atan(double x, double eps)
        {
            // arctg(x) = x - x^3/3 + x^5/5 - ...
            // Для |x|>1 сходится, но лучше предупреждать (сильно медленно/плохо)
            if (Math.Abs(x) > 1.0)
                throw new ArgumentOutOfRangeException(nameof(x), "|x| <= 1 рекомендуется для ряда arctg(x)");

            double sum = 0.0;
            int k = 0;

            double termPow = x; // x^(2n+1)
            int denom = 1;
            int sign = 1;

            while (Math.Abs(termPow / denom) > eps)
            {
                sum += sign * (termPow / denom);
                k++;

                termPow *= x * x;
                denom += 2;
                sign = -sign;

                if (k > 5_000_000) throw new InvalidOperationException("Слишком много членов ряда (возможно, eps слишком мал).");
            }

            return (sum, k);
        }

        static (double value, int k) Taylor_Ln(double x, double eps)
        {
            // ln(x) = 2 * ( y + y^3/3 + y^5/5 + ... ), y=(x-1)/(x+1), x>0
            if (x <= 0) throw new ArgumentOutOfRangeException(nameof(x), "x должно быть > 0 для ln(x)");

            double y = (x - 1.0) / (x + 1.0);

            // сходится для |y| < 1, что выполняется для x > 0 и x != 0
            double sum = 0.0;
            int k = 0;

            double term = y; // y^(2n+1)
            int denom = 1;

            while (Math.Abs(term) > eps)
            {
                sum += term / denom;
                k++;

                term *= y * y;
                denom += 2;

                if (k > 5_000_000) throw new InvalidOperationException("Слишком много членов ряда (возможно, eps слишком мал).");
            }

            return (2.0 * sum, k);
        }

        // ---------------------- Ввод с обработкой ошибок ----------------------
        static double ReadDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? s = Console.ReadLine();

                try
                {
                    if (s == null) throw new ArgumentNullException(nameof(s));
                    s = s.Trim();
                    if (s.Length == 0) throw new ArgumentException("Пустой ввод.");

                    // Разрешим и запятую, и точку
                    s = s.Replace(',', '.');

                    // checked - пример "контроля переполнения" (для double редко важно, но демонстрация)
                    checked
                    {
                        return double.Parse(s, CultureInfo.InvariantCulture);
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Неверный формат числа. Повторите ввод.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Слишком большое/малое число. Повторите ввод.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка ввода: {ex.Message}");
                }
            }
        }
    }
}
