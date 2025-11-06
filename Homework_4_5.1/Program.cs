using System;
using System.Collections.Generic;
using System.Linq;
using System.Text; // Потрібен для Encoding



public abstract class Worker
{
    public string Name { get; protected set; }
    public string Position { get; protected set; }

    // Конструктор
    public Worker(string name, string position)
    {
        Name = name;
        Position = position;
    }

    // Абстрактний метод
    public abstract string FillWorkDay();
}


public class Developer : Worker
{
    public Developer(string name) : base(name, "Розробник") { }

    // Робочий день розробника
    public override string FillWorkDay()
    {
        return "Пише код -> Дзвінок -> Відпочинок -> Пише код";
    }
}

public class Manager : Worker
{
    private static readonly Random random = new Random();

    public Manager(string name) : base(name, "Менеджер") { }

    // Робочий день менеджера
    public override string FillWorkDay()
    {
        StringBuilder day = new StringBuilder();

        // Перша партія дзвінків
        int initialCalls = random.Next(1, 11);
        Console.WriteLine($"\n  -> [Менеджер] {Name}: {initialCalls} ранніх дзвінків.");
        for (int i = 0; i < initialCalls; i++)
        {
            day.Append("Дзвінок -> ");
        }

        // Перерва
        day.Append("Відпочинок -> ");

        // Друга партія дзвінків
        int finalCalls = random.Next(1, 6);
        Console.WriteLine($"  -> [Менеджер] {Name}: ще {finalCalls} пізніх дзвінків.");
        for (int i = 0; i < finalCalls; i++)
        {
            day.Append("Дзвінок -> ");
        }

        // Прибираємо зайве
        if (day.Length > 0)
        {
            day.Length -= 3;
        }
        return day.ToString();
    }
}


public class Team
{
    private string _name;
    private List<Worker> _members;

    public string Name => _name;

    // Конструктор
    public Team(string name)
    {
        _name = name;
        _members = new List<Worker>();
    }

    // Додавання співробітника
    public void AddMember(Worker worker)
    {
        _members.Add(worker);
        Console.WriteLine($"{worker.Name} доданий до команди '{_name}'.");
    }

    // Виведення загальної інформації
    public void DisplayInfo()
    {
        Console.WriteLine($"\n--- Команда '{_name}' ({_members.Count} чол.) ---");
        if (_members.Any())
        {
            foreach (var worker in _members)
            {
                Console.WriteLine($"  - {worker.Name} ({worker.Position})");
            }
        }
        else
        {
            Console.WriteLine("  * Команда порожня.");
        }
    }

    // Виведення детальної інформації
    public void DisplayDetailedInfo()
    {
        Console.WriteLine($"\n--- Деталі робочого дня '{_name}' ---");
        if (!_members.Any())
        {
            Console.WriteLine("  * Нікого симулювати.");
            return;
        }

        foreach (var worker in _members)
        {
            string workDay = worker.FillWorkDay();
            Console.WriteLine($"\n-> {worker.Name} - {worker.Position}: {workDay}");
        }
    }
}


public class Program
{
    public static void Main(string[] args)
    {
        // Кодування для кирилиці
        Console.InputEncoding = Encoding.Unicode;
        Console.OutputEncoding = Encoding.UTF8;

        // Зберігання команд
        List<Team> teams = new List<Team>();

        // Тестова команда
        Team initialTeam = new Team("Nexus");
        initialTeam.AddMember(new Developer("Іван Петренко"));
        initialTeam.AddMember(new Developer("Ольга Захаренко"));
        initialTeam.AddMember(new Manager("Сергій Войтенко"));
        teams.Add(initialTeam);
        Console.WriteLine("\n*** Cистема завантажена з 1 тестовою командою ('Nexus'). ***");

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n==============================================");
            Console.WriteLine("--- МЕНЮ ---");
            Console.WriteLine("1. Створити команду");
            Console.WriteLine("2. Додати співробітника");
            Console.WriteLine("3. Показати всі команди");
            Console.WriteLine("4. Показати деталі робочого дня");
            Console.WriteLine("5. Вихід");
            Console.WriteLine("==============================================");
            Console.Write("Ваш вибір: ");

            string choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    CreateTeam(teams);
                    break;
                case "2":
                    AddWorkerToTeam(teams);
                    break;
                case "3":
                    DisplayAllTeamsInfo(teams);
                    break;
                case "4":
                    DisplayDetailedTeamInfo(teams);
                    break;
                case "5":
                    running = false;
                    Console.WriteLine("Програма завершена.");
                    break;
                default:
                    Console.WriteLine("Неправильний вибір.");
                    break;
            }
        }
    }

    // Метод: Створити команду
    private static void CreateTeam(List<Team> teams)
    {
        Console.Write("Назва команди: ");
        string teamName = Console.ReadLine().Trim();

        if (string.IsNullOrEmpty(teamName))
        {
            Console.WriteLine("Назва не може бути порожньою.");
            return;
        }

        if (teams.Any(t => t.Name.Equals(teamName, StringComparison.OrdinalIgnoreCase)))
        {
            Console.WriteLine($"Команда '{teamName}' вже є.");
            return;
        }

        Team newTeam = new Team(teamName);
        teams.Add(newTeam);
        Console.WriteLine($"Команда '{teamName}' створена!");
    }

    // Метод: Додати співробітника
    private static void AddWorkerToTeam(List<Team> teams)
    {
        if (!teams.Any())
        {
            Console.WriteLine("Спочатку створіть команду.");
            return;
        }

        Console.Write("Введіть назву команди: ");
        string teamName = Console.ReadLine().Trim();

        Team targetTeam = teams.FirstOrDefault(t => t.Name.Equals(teamName, StringComparison.OrdinalIgnoreCase));

        if (targetTeam == null)
        {
            Console.WriteLine($"Команду '{teamName}' не знайдено.");
            return;
        }

        Console.Write("Посада (Developer чи Manager): ");
        string position = Console.ReadLine().Trim();

        Console.Write("Ім'я співробітника: ");
        string workerName = Console.ReadLine().Trim();

        if (string.IsNullOrEmpty(workerName))
        {
            Console.WriteLine("Ім'я не може бути порожнім.");
            return;
        }

        Worker newWorker = null;
        if (position.Equals("Developer", StringComparison.OrdinalIgnoreCase))
        {
            newWorker = new Developer(workerName);
        }
        else if (position.Equals("Manager", StringComparison.OrdinalIgnoreCase))
        {
            newWorker = new Manager(workerName);
        }
        else
        {
            Console.WriteLine("Невірна посада.");
            return;
        }

        targetTeam.AddMember(newWorker);
    }

    // Метод: Показати всі команди
    private static void DisplayAllTeamsInfo(List<Team> teams)
    {
        if (!teams.Any())
        {
            Console.WriteLine("Команд немає.");
            return;
        }

        Console.WriteLine("--- УСІ КОМАНДИ ---");
        foreach (var team in teams)
        {
            team.DisplayInfo();
        }
    }

    // Метод: Показати деталі
    private static void DisplayDetailedTeamInfo(List<Team> teams)
    {
        if (!teams.Any())
        {
            Console.WriteLine("Команд немає.");
            return;
        }

        Console.Write("Введіть назву команди: ");
        string teamName = Console.ReadLine().Trim();

        Team targetTeam = teams.FirstOrDefault(t => t.Name.Equals(teamName, StringComparison.OrdinalIgnoreCase));

        if (targetTeam == null)
        {
            Console.WriteLine($"Команду '{teamName}' не знайдено.");
            return;
        }

        targetTeam.DisplayDetailedInfo();
    }
}