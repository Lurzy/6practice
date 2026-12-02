using System;
using System.Collections.Generic;
using System.Text;

namespace FintechSolution.WorkerApp
{
    /// <summary>
    /// Главный модуль программы.
    /// Реализует сценарий задания: ввод данных о работниках с клавиатуры,
    /// вывод списка работников и выборку работников, стаж которых превышает
    /// значение, введённое с клавиатуры.
    /// </summary>
    internal static class Program
    {
        private static void Main()
        {
            try
            {
                Console.OutputEncoding = Encoding.UTF8;
            }
            catch (Exception)
            {
                // Смена кодировки консоли недоступна при перенаправленном выводе.
            }

            Console.WriteLine("=========================================================");
            Console.WriteLine("  Учёт работников организации (класс WORKER)");
            Console.WriteLine("=========================================================");

            List<Worker> workers = InputWorkers();
            PrintAllWorkers(workers);

            int threshold = ConsoleInput.ReadInt(
                "Введите стаж (полных лет), выше которого нужно отобрать работников: ",
                0,
                100);

            List<Worker> found = SelectByExperience(workers, threshold);
            PrintSelection(found, threshold);

            Console.WriteLine();
            Console.WriteLine("Работа программы завершена. Нажмите Enter для выхода...");
            Console.ReadLine();
        }

        /// <summary>Вводит с клавиатуры данные о работниках и возвращает список объектов.</summary>
        private static List<Worker> InputWorkers()
        {
            int count = ConsoleInput.ReadInt("Введите количество работников: ", 1, 1000);

            List<Worker> workers = new List<Worker>(count);

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine();
                Console.WriteLine("--- Работник № " + (i + 1) + " из " + count + " ---");

                string fullName = ConsoleInput.ReadNonEmptyString("Фамилия и инициалы: ");
                string position = ConsoleInput.ReadNonEmptyString("Должность: ");
                decimal salary = ConsoleInput.ReadDecimal("Зарплата, руб.: ", 0m);
                int hireYear = ConsoleInput.ReadInt(
                    "Год поступления на работу: ",
                    Worker.MinHireYear,
                    DateTime.Now.Year);

                workers.Add(new Worker(fullName, position, salary, hireYear));
            }

            return workers;
        }

        /// <summary>Выводит на дисплей значения полей всех работников.</summary>
        private static void PrintAllWorkers(List<Worker> workers)
        {
            Console.WriteLine();
            Console.WriteLine("Список работников организации:");
            Console.WriteLine(string.Format(
                "{0,-28} | {1,-26} | {2,12} | {3,6} | {4,4}",
                "Фамилия и инициалы",
                "Должность",
                "Зарплата",
                "Год",
                "Стаж"));
            Console.WriteLine(new string('-', 96));

            foreach (Worker worker in workers)
            {
                Console.WriteLine(worker.ToDisplayString());
            }
        }

        /// <summary>
        /// Отбирает работников, чей стаж превышает заданное значение.
        /// Используется метод класса по заданию HasExperienceGreaterThan.
        /// </summary>
        private static List<Worker> SelectByExperience(List<Worker> workers, int threshold)
        {
            List<Worker> selected = new List<Worker>();

            foreach (Worker worker in workers)
            {
                if (worker.HasExperienceGreaterThan(threshold))
                {
                    selected.Add(worker);
                }
            }

            return selected;
        }

        /// <summary>
        /// Выводит на дисплей фамилии отобранных работников либо сообщение
        /// о том, что таких работников нет.
        /// </summary>
        private static void PrintSelection(List<Worker> found, int threshold)
        {
            Console.WriteLine();
            Console.WriteLine("Работники, чей стаж превышает " + threshold + " лет:");

            if (found.Count == 0)
            {
                Console.WriteLine("  Таких работников нет.");
                return;
            }

            foreach (Worker worker in found)
            {
                Console.WriteLine(string.Format(
                    "  - {0} (стаж {1} лет, должность: {2})",
                    worker.FullName,
                    worker.ExperienceYears,
                    worker.Position));
            }

            Console.WriteLine();
            Console.WriteLine("Найдено работников: " + found.Count);
        }
    }
}
