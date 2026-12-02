using System;
using System.Globalization;

namespace FintechSolution.WorkerApp
{
    /// <summary>
    /// Вспомогательный класс для безопасного ввода данных с клавиатуры.
    /// Вынесен отдельно, чтобы не дублировать циклы проверки ввода в главном модуле.
    /// </summary>
    public static class ConsoleInput
    {
        /// <summary>Запрашивает непустую строку.</summary>
        public static string ReadNonEmptyString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string raw = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(raw))
                {
                    return raw.Trim();
                }

                Console.WriteLine("  ! Значение не может быть пустым. Повторите ввод.");
            }
        }

        /// <summary>Запрашивает целое число в заданном диапазоне.</summary>
        public static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string raw = Console.ReadLine();
                int value;
                if (int.TryParse(raw, NumberStyles.Integer, CultureInfo.CurrentCulture, out value)
                    && value >= min
                    && value <= max)
                {
                    return value;
                }

                Console.WriteLine(string.Format(
                    "  ! Ожидается целое число от {0} до {1}. Повторите ввод.", min, max));
            }
        }

        /// <summary>Запрашивает неотрицательное дробное число (зарплату).</summary>
        public static decimal ReadDecimal(string prompt, decimal min)
        {
            while (true)
            {
                Console.Write(prompt);
                string raw = Console.ReadLine();
                if (raw != null)
                {
                    string normalized = raw.Replace(',', '.').Replace(" ", string.Empty);
                    decimal value;
                    if (decimal.TryParse(
                            normalized,
                            NumberStyles.Number,
                            CultureInfo.InvariantCulture,
                            out value)
                        && value >= min)
                    {
                        return value;
                    }
                }

                Console.WriteLine(string.Format(
                    "  ! Ожидается число не меньше {0}. Повторите ввод.", min));
            }
        }
    }
}
