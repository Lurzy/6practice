using System;
using FintechSolution.WorkerApp;

namespace FintechSolution.WorkerApp.Tests
{
    /// <summary>
    /// Модульные тесты класса WORKER.
    /// Проект не использует внешних библиотек, поэтому запускается автономно
    /// командой dotnet run --project tests/WorkerApp.Tests.
    /// </summary>
    internal static class Program
    {
        private static int _passed;
        private static int _failed;

        private static void Main()
        {
            Console.WriteLine("Запуск модульных тестов класса WORKER");
            Console.WriteLine("-------------------------------------");

            TestDefaultConstructor();
            TestConstructorWithAllParameters();
            TestConstructorWithoutSalary();
            TestSalaryRounding();
            TestSalaryValidation();
            TestHireYearValidation();
            TestFullNameValidation();
            TestExperienceYears();
            TestHasExperienceGreaterThanBoundary();
            TestHasExperienceGreaterThanTrue();
            TestCopyConstructorIsIndependent();
            TestIndexSalary();
            TestChangeMethods();
            TestToStringContainsFullName();

            Console.WriteLine("-------------------------------------");
            Console.WriteLine("Пройдено: " + _passed + " из " + (_passed + _failed));
            Console.WriteLine("Провалено: " + _failed);

            Environment.ExitCode = _failed == 0 ? 0 : 1;
        }

        private static void TestDefaultConstructor()
        {
            Worker worker = new Worker();

            Check("Конструктор по умолчанию: имя заполнено заглушкой", worker.FullName == "Не указано");
            Check("Конструктор по умолчанию: зарплата равна нулю", worker.Salary == 0m);
            Check("Конструктор по умолчанию: стаж равен нулю", worker.ExperienceYears == 0);
        }

        private static void TestConstructorWithAllParameters()
        {
            Worker worker = new Worker("Иванов И.И.", "Разработчик", 120000m, 2019);

            Check("Конструктор с параметрами: ФИО", worker.FullName == "Иванов И.И.");
            Check("Конструктор с параметрами: должность", worker.Position == "Разработчик");
            Check("Конструктор с параметрами: зарплата", worker.Salary == 120000m);
            Check("Конструктор с параметрами: год приёма", worker.HireYear == 2019);
        }

        private static void TestConstructorWithoutSalary()
        {
            Worker worker = new Worker("Петров П.П.", "Аналитик", 2021);

            Check("Конструктор без зарплаты: зарплата не назначена", worker.Salary == 0m);
            Check("Конструктор без зарплаты: год приёма сохранён", worker.HireYear == 2021);
        }

        private static void TestSalaryRounding()
        {
            Worker worker = new Worker("Сидоров С.С.", "Тестировщик", 100.456m, 2022);

            Check("Зарплата округляется до копеек", worker.Salary == 100.46m);
        }

        private static void TestSalaryValidation()
        {
            CheckThrows<ArgumentOutOfRangeException>(
                "Отрицательная зарплата отклоняется",
                delegate { new Worker("Ошибкин О.О.", "Стажёр", -1m, 2023); });
        }

        private static void TestHireYearValidation()
        {
            CheckThrows<ArgumentOutOfRangeException>(
                "Слишком ранний год поступления отклоняется",
                delegate { new Worker("Ошибкин О.О.", "Стажёр", 0m, 1800); });

            CheckThrows<ArgumentOutOfRangeException>(
                "Год поступления из будущего отклоняется",
                delegate { new Worker("Ошибкин О.О.", "Стажёр", 0m, DateTime.Now.Year + 1); });
        }

        private static void TestFullNameValidation()
        {
            CheckThrows<ArgumentException>(
                "Пустое ФИО отклоняется",
                delegate { new Worker("   ", "Стажёр", 0m, 2023); });
        }

        private static void TestExperienceYears()
        {
            int hireYear = DateTime.Now.Year - 7;
            Worker worker = new Worker("Кузнецов К.К.", "Ведущий разработчик", 200000m, hireYear);

            Check("Стаж рассчитывается как разность текущего года и года приёма",
                worker.ExperienceYears == 7);
        }

        private static void TestHasExperienceGreaterThanBoundary()
        {
            Worker worker = new Worker("Кузнецов К.К.", "Ведущий разработчик", 200000m, DateTime.Now.Year - 5);

            Check("Стаж, равный пороговому значению, не считается превышением",
                worker.HasExperienceGreaterThan(5) == false);
        }

        private static void TestHasExperienceGreaterThanTrue()
        {
            Worker worker = new Worker("Кузнецов К.К.", "Ведущий разработчик", 200000m, DateTime.Now.Year - 5);

            Check("Стаж больше порогового значения распознаётся верно",
                worker.HasExperienceGreaterThan(4) == true);
        }

        private static void TestCopyConstructorIsIndependent()
        {
            Worker original = new Worker("Орлов О.О.", "Инженер", 90000m, 2018);
            Worker copy = new Worker(original);

            copy.ChangeSalary(150000m);

            Check("Копия повторяет исходные значения", copy.HireYear == original.HireYear);
            Check("Изменение копии не меняет оригинал", original.Salary == 90000m);
        }

        private static void TestIndexSalary()
        {
            Worker worker = new Worker("Зайцев З.З.", "Менеджер", 100000m, 2020);
            worker.IndexSalary(10m);

            Check("Индексация зарплаты на 10 %", worker.Salary == 110000m);
        }

        private static void TestChangeMethods()
        {
            Worker worker = new Worker("Белов Б.Б.", "Стажёр", 30000m, 2024);

            worker.ChangePosition("Младший разработчик");
            worker.ChangeHireYear(2022);
            worker.ChangeSalary(55000m);

            Check("Метод ChangePosition изменяет должность", worker.Position == "Младший разработчик");
            Check("Метод ChangeHireYear изменяет год приёма", worker.HireYear == 2022);
            Check("Метод ChangeSalary изменяет зарплату", worker.Salary == 55000m);
        }

        private static void TestToStringContainsFullName()
        {
            Worker worker = new Worker("Громов Г.Г.", "Архитектор", 250000m, 2015);

            Check("ToString содержит ФИО и должность",
                worker.ToString().Contains("Громов Г.Г.") && worker.ToString().Contains("Архитектор"));
        }

        private static void Check(string name, bool condition)
        {
            if (condition)
            {
                _passed++;
                Console.WriteLine("[ OK ] " + name);
            }
            else
            {
                _failed++;
                Console.WriteLine("[FAIL] " + name);
            }
        }

        private static void CheckThrows<TException>(string name, Action action)
            where TException : Exception
        {
            bool thrown = false;

            try
            {
                action();
            }
            catch (Exception ex)
            {
                thrown = ex.GetType() == typeof(TException);
            }

            Check(name, thrown);
        }
    }
}
