using System;
using System.Diagnostics;
using System.Globalization;

namespace FintechSolution.WorkerApp
{
    /// <summary>
    /// Класс WORKER описывает работника организации.
    /// Поля класса: фамилия и инициалы работника, название занимаемой должности,
    /// зарплата, год поступления на работу.
    /// </summary>
    public class Worker
    {
        /// <summary>Минимально допустимый год поступления на работу.</summary>
        public const int MinHireYear = 1900;

        private string _fullName;
        private string _position;
        private decimal _salary;
        private int _hireYear;

        /// <summary>
        /// Конструктор по умолчанию. Создаёт работника с пустыми (нулевыми) данными.
        /// </summary>
        public Worker()
        {
            _fullName = "Не указано";
            _position = "Не указано";
            _salary = 0m;
            _hireYear = DateTime.Now.Year;
        }

        /// <summary>
        /// Конструктор с параметрами. Создаёт работника со всеми заданными характеристиками.
        /// </summary>
        /// <param name="fullName">Фамилия и инициалы работника.</param>
        /// <param name="position">Название занимаемой должности.</param>
        /// <param name="salary">Зарплата, руб.</param>
        /// <param name="hireYear">Год поступления на работу.</param>
        public Worker(string fullName, string position, decimal salary, int hireYear)
        {
            FullName = fullName;
            Position = position;
            Salary = salary;
            HireYear = hireYear;
        }

        /// <summary>
        /// Конструктор с параметрами без указания зарплаты
        /// (зарплата считается ещё не назначенной и равна нулю).
        /// </summary>
        public Worker(string fullName, string position, int hireYear)
        {
            FullName = fullName;
            Position = position;
            Salary = 0m;
            HireYear = hireYear;
        }

        /// <summary>
        /// Конструктор копирования. Создаёт независимую копию существующего объекта.
        /// </summary>
        public Worker(Worker other)
        {
            if (other == null)
            {
                throw new ArgumentNullException("other");
            }

            _fullName = other._fullName;
            _position = other._position;
            _salary = other._salary;
            _hireYear = other._hireYear;
        }

        /// <summary>
        /// Деструктор. Вызывается сборщиком мусора перед освобождением памяти,
        /// занятой объектом; используется для диагностической записи.
        /// </summary>
        ~Worker()
        {
            Debug.WriteLine("Объект Worker уничтожен: " + _fullName);
        }

        /// <summary>Фамилия и инициалы работника.</summary>
        public string FullName
        {
            get { return _fullName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Фамилия и инициалы не могут быть пустыми.", "value");
                }

                _fullName = value.Trim();
            }
        }

        /// <summary>Название занимаемой должности.</summary>
        public string Position
        {
            get { return _position; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Название должности не может быть пустым.", "value");
                }

                _position = value.Trim();
            }
        }

        /// <summary>Зарплата работника, руб. Округляется до копеек при присваивании.</summary>
        public decimal Salary
        {
            get { return _salary; }
            set
            {
                if (value < 0m)
                {
                    throw new ArgumentOutOfRangeException("value", "Зарплата не может быть отрицательной.");
                }

                _salary = decimal.Round(value, 2, MidpointRounding.AwayFromZero);
            }
        }

        /// <summary>Год поступления на работу.</summary>
        public int HireYear
        {
            get { return _hireYear; }
            set
            {
                int currentYear = DateTime.Now.Year;
                if (value < MinHireYear || value > currentYear)
                {
                    throw new ArgumentOutOfRangeException(
                        "value",
                        string.Format(
                            "Год поступления должен находиться в диапазоне от {0} до {1}.",
                            MinHireYear,
                            currentYear));
                }

                _hireYear = value;
            }
        }

        /// <summary>
        /// Стаж работы в организации в полных годах.
        /// Свойство вычисляемое, поэтому не может рассинхронизироваться с полем HireYear.
        /// </summary>
        public int ExperienceYears
        {
            get { return DateTime.Now.Year - _hireYear; }
        }

        /// <summary>
        /// Метод согласно заданию: проверяет, превышает ли стаж работника
        /// заданное с клавиатуры значение.
        /// </summary>
        public bool HasExperienceGreaterThan(int years)
        {
            return ExperienceYears > years;
        }

        /// <summary>Метод изменения: смена должности.</summary>
        public void ChangePosition(string newPosition)
        {
            Position = newPosition;
        }

        /// <summary>Метод изменения: установка новой зарплаты.</summary>
        public void ChangeSalary(decimal newSalary)
        {
            Salary = newSalary;
        }

        /// <summary>Метод изменения: изменение года поступления на работу.</summary>
        public void ChangeHireYear(int newHireYear)
        {
            HireYear = newHireYear;
        }

        /// <summary>Метод изменения: индексация зарплаты на заданный процент.</summary>
        public void IndexSalary(decimal percent)
        {
            if (percent < -100m)
            {
                throw new ArgumentOutOfRangeException("percent", "Процент индексации не может быть меньше -100.");
            }

            Salary = _salary + _salary * percent / 100m;
        }

        /// <summary>
        /// Метод отображения: возвращает строку со значениями всех полей объекта.
        /// </summary>
        public string ToDisplayString()
        {
            return string.Format(
                CultureInfo.CurrentCulture,
                "{0,-28} | {1,-26} | {2,12:N2} | {3,6} | {4,4}",
                _fullName,
                _position,
                _salary,
                _hireYear,
                ExperienceYears);
        }

        /// <summary>Переопределение ToString для удобного вывода объекта.</summary>
        public override string ToString()
        {
            return ToDisplayString();
        }
    }
}
