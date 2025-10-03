public class Employee
{
    public string name {get;}
    public double salary {get;}

    public Employee(string n, double s) // стандартний конструктор
    {
        name = n;
        salary = s;
    }

    public string GetEmployee()
    {
        string salaryStr = salary.ToString();
        return $"Ім'я: {name}, зарплата: {salary}";
    }

    public virtual double CalculateBonus()
    {
        return 0;
    }
}

public interface IReportable
{
    string GenerateReport();
}

public class Manager : Employee, IReportable
{
    public Manager(string n, double s) : base(n, s) {}

    public override double CalculateBonus()
    {
        return salary*0.2;
    }

    public string GenerateReport()
    {
        return $"Звіт менеджера: {name}, зарплата: {salary}, бонус: {CalculateBonus()}";
    }
}

public class Developer : Employee
{
    public Developer(string n, double s) : base(n, s) {}

    public override double CalculateBonus()
    {
        return salary*0.1;
    }
}

class Task
{
    static void Main()
    {
        Manager m1 = new Manager("Hol", 2569);
        Developer d1 = new Developer("Horse", 6767);

        Console.WriteLine(m1.GetEmployee());
        Console.WriteLine(d1.GetEmployee());

        Console.WriteLine($"Бонус менеджера: {m1.CalculateBonus()}");
        Console.WriteLine($"Бонус розробника: {d1.CalculateBonus()}");

        Console.WriteLine(m1.GenerateReport());
    }
}