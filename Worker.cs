
namespace WorkersLib
{
    public class WORKER
    {
        // Поля
        private string fullName;      // фамилия и инициалы
        private string position;      // название должности
        private decimal salary;       // зарплата
        private int yearHired;        // год поступления на работу

        // Геттеры и сеттеры
        public string FullName
        {
            get => fullName;
            set => fullName = value ?? "";
        }

        public string Position
        {
            get => position;
            set => position = value ?? "";
        }

        public decimal Salary
        {
            get => salary;
            set => salary = (value < 0) ? 0 : value;
        }

        public int YearHired
        {
            get => yearHired;
            set
            {
                int currentYear = DateTime.Now.Year;
                if (value <= 0 || value > currentYear) yearHired = currentYear;
                else yearHired = value;
            }
        }

        // Конструктор по умолчанию
        public WORKER()
        {
            fullName = "Неизвестен";
            position = "Не указана";
            salary = 0m;
            yearHired = DateTime.Now.Year;
        }

        // Конструктор с параметрами (все поля)
        public WORKER(string fullName, string position, decimal salary, int yearHired)
        {
            FullName = fullName;
            Position = position;
            Salary = salary;
            YearHired = yearHired;
        }

        // Конструктор с частичными параметрами
        public WORKER(string fullName, string position)
            : this(fullName, position, 0m, DateTime.Now.Year)
        {
        }

        public WORKER(string fullName, decimal salary)
            : this(fullName, "Не указана", salary, DateTime.Now.Year)
        {
        }

        // Деструктор
        ~WORKER()
        {
            // Оставлено для соответствия ТЗ.
        }

        // Метод расчёта стажа (в годах)
        public int GetYearsOfService()
        {
            return DateTime.Now.Year - yearHired;
        }

        // Склонение слова "год"
        private string YearWord()
        {
            int n = GetYearsOfService() % 100;
            if (n >= 11 && n <= 19)
                return "лет";

            int last = n % 10;
            return last switch
            {
                1 => "год",
                2 or 3 or 4 => "года",
                _ => "лет"
            };
        }

        // Метод вывода информации о работнике (строка)
        public string DisplayNameYears()
        {
            return $"{FullName}  (стаж: {GetYearsOfService()} {YearWord()})";
        }

        public override string ToString()
        {
            return $"{fullName}, должность: {position}, зарплата: {salary:C}, год поступления: {yearHired}, стаж: {GetYearsOfService()} {YearWord()}";
        }

        // Метод изменения полей (по одному или всем)
        public void Update(string? newFullName = null, string? newPosition = null, decimal? newSalary = null, int? newYearHired = null)
        {
            if (newFullName != null) FullName = newFullName;
            if (newPosition != null) Position = newPosition;
            if (newSalary.HasValue) Salary = newSalary.Value;
            if (newYearHired.HasValue) YearHired = newYearHired.Value;
        }

        // Метод проверки превышения стажа относительно заданного порога
        public bool HasMoreThanYears(int yearsThreshold)
        {
            return GetYearsOfService() > yearsThreshold;
        }

    }
}
