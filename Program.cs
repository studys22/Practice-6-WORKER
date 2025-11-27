using WorkersLib;

class Program
{
    static StreamReader inFile;
    static StreamWriter outFile;
    static void Main()
    {
        List<WORKER> workers = new List<WORKER>();

        Console.Write("Использовать ввод/вывод из/в файлы (да/нет): ");
        string usingFilesString = Console.ReadLine() ?? "";
        bool usingFiles = usingFilesString == "да";

        if (usingFiles)
        {
            inFile = new StreamReader("input.txt");
            Console.SetIn(inFile);

            outFile = new StreamWriter("output.txt");
            outFile.AutoFlush = true;
            Console.SetOut(outFile);
        }

        if (!usingFiles) Console.Write("Сколько работников ввести? ");
        if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0)
        {
            Console.WriteLine("Неверное количество. Завершение.");
            return;
        }

        for (int i = 0; i < n; i++)
        {
            if (!usingFiles) Console.WriteLine($"\nВвод данных для работника #{i + 1}:");

            if (!usingFiles) Console.Write("Фамилия и инициалы: ");
            string fullName = Console.ReadLine() ?? "";

            if (!usingFiles) Console.Write("Должность: ");
            string position = Console.ReadLine() ?? "";

            if (!usingFiles) Console.Write("Зарплата (числом): ");
            decimal salary = 0m;
            string sSalary = Console.ReadLine();
            if (!decimal.TryParse(sSalary, out salary)) salary = 0m;

            if (!usingFiles) Console.Write("Год поступления на работу: ");
            int year = DateTime.Now.Year;
            string sYear = Console.ReadLine();
            if (!int.TryParse(sYear, out year)) year = DateTime.Now.Year;

            // Создаём объект и добавляем в список
            WORKER w = new WORKER(fullName, position, salary, year);
            workers.Add(w);
        }

        if (!usingFiles) Console.Write("\nВведите значение стажа (в годах) для фильтра: ");
        if (!int.TryParse(Console.ReadLine(), out int threshold) || threshold < 0) threshold = 0;

        // Поиск сотрудников с большим стажем
        List<WORKER> filtered = workers.FindAll(w => w.HasMoreThanYears(threshold));

        Console.WriteLine();
        if (filtered.Count == 0)
        {
            Console.WriteLine("Сотрудников со стажем, превышающим указанное значение, нет.");
        }
        else
        {
            Console.WriteLine("Фамилии сотрудников со стажем больше указанного значения:");
            foreach (var w in filtered)
            {
                Console.WriteLine(w.DisplayNameYears());
            }
        }

        if (usingFiles)
        {
            inFile.Close();
            outFile.Close();
        }
    }
}