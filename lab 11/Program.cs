Console.Write("Введите ФИО программиста: ");
string fio = Console.ReadLine()!;
Console.Write("Введите число программ: ");
int cp = int.Parse(Console.ReadLine()!);
Console.Write("Введите число языков программирования: ");
int cy = int.Parse(Console.ReadLine()!);
Programmer programmer = new Programmer(fio, cp, cy);
Console.WriteLine(programmer);

Console.Write("Введите ФИО программиста: ");
fio = Console.ReadLine()!;
Console.Write("Введите число программ: ");
cp = int.Parse(Console.ReadLine()!);
Console.Write("Введите число языков программирования: ");
cy = int.Parse(Console.ReadLine()!);
Console.Write("Введите число программ, которые работают правильно: ");
int cpr = int.Parse(Console.ReadLine()!);
SuperProgrammer superProgrammer = new SuperProgrammer(fio, cp, cy, cpr);
Console.WriteLine(superProgrammer);

class Programmer
{
    public string? FIO { get; set; }
    private int numberOfPrograms;
    public int NumberOfPrograms
    {
        get { return numberOfPrograms; }
        set
        {
            if (value >= 0) numberOfPrograms = value;
        }
    }
    private int numberOfLanguages;
    public int NumberOfLanguages
    {
        get { return numberOfLanguages; }
        set
        {
            if (value >= 0) numberOfLanguages = value;
        }
    }

    public Programmer(string fio, int _numberOfPrograms, int _numberOfLanguages)
    {
        FIO = fio;
        NumberOfPrograms = _numberOfPrograms;
        NumberOfLanguages = _numberOfLanguages;
    }

    protected virtual double Effect()
    {
        return (double)(NumberOfPrograms * NumberOfLanguages);
    }

    public override string? ToString()
    {
        return $"Фамилия: {FIO}, количество программ: {NumberOfPrograms}," +
            $" количество языков: {NumberOfLanguages}, качество {Effect():F2}";
    }
}

class SuperProgrammer : Programmer
{
    private int numberOfCorrectPrograms;
    public int NumberOfCorrectPrograms
    {
        get { return numberOfCorrectPrograms; }
        set
        {
            if (value >= 0) numberOfCorrectPrograms = value;
        }
    }

    public SuperProgrammer(string fio, int _numberOfPrograms,
        int _numberOfLanguages, int _numberOfCorrectPrograms) :
        base(fio, _numberOfPrograms, _numberOfLanguages)
    {
        NumberOfCorrectPrograms = _numberOfCorrectPrograms;
    }

    protected override double Effect()
    {
        return base.Effect() * NumberOfCorrectPrograms / NumberOfPrograms;
    }

    public override string? ToString()
    {
        return $"Фамилия: {FIO}, количество программ: {NumberOfPrograms}," +
            $" количество языков: {NumberOfLanguages}," +
            $" правильных программ: {NumberOfCorrectPrograms}," +
            $" качество {Effect():F2}";
    }
}