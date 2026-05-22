using System;

// Интерфейс для всех фигур
interface IShape
{
    double Area();
    void PrintInfo();
}

// Собственное исключение для некорректных параметров фигуры
class InvalidFigureException : ArgumentException
{
    public InvalidFigureException(string message) : base(message) { }
}

// Абстрактный класс "Фигура" 
abstract class Figure : IShape
{
    public string Name { get; protected set; }

    public Figure(string name)
    {
        Name = name;
        Console.WriteLine($"Создана фигура: {Name}");
    }

    ~Figure()
    {
        Console.WriteLine($"Уничтожена фигура: {Name}");
    }

    public abstract double Area();

    public virtual void PrintInfo()
    {
        Console.WriteLine($"Фигура: {Name}, площадь: {Area():F4}");
    }
}

// Абстрактный класс "Четырёхугольник" – наследует Figure
abstract class Quadrilateral : Figure
{
    public Quadrilateral(string name) : base(name) { }

    ~Quadrilateral()
    {
        Console.WriteLine($"Уничтожен четырёхугольник: {Name}");
    }
}

// Абстрактный класс "Треугольник" – наследует Figure
abstract class Triangle : Figure
{
    public Triangle(string name) : base(name) { }

    ~Triangle()
    {
        Console.WriteLine($"Уничтожен треугольник: {Name}");
    }
}

// Класс "Квадрат" – наследник Quadrilateral
class Square : Quadrilateral
{
    private double side;

    public double Side
    {
        get => side;
        private set => side = value;
    }

    // Валидатор, вызываемый ДО базового конструктора
    private static string Validate(double side)
    {
        if (side <= 0)
            throw new InvalidFigureException("Сторона квадрата должна быть положительной.");
        return "Квадрат";
    }

    public Square(double side) : base(Validate(side))
    {
        Side = side;
    }

    ~Square()
    {
        Console.WriteLine($"Уничтожен квадрат: {Name}");
    }

    public override double Area() => side * side;

    public override void PrintInfo()
    {
        Console.WriteLine($"Квадрат: сторона = {Side:F2}, площадь = {Area():F4}");
    }
}

// Класс "Равнобедренный треугольник" – наследник Triangle
class IsoscelesTriangle : Triangle
{
    private double baseSide;
    private double leg;

    public double BaseSide
    {
        get => baseSide;
        private set => baseSide = value;
    }

    public double Leg
    {
        get => leg;
        private set => leg = value;
    }

    // Валидатор, вызываемый ДО базового конструктора
    private static string Validate(double baseSide, double leg)
    {
        if (baseSide <= 0)
            throw new InvalidFigureException("Основание должно быть положительным.");
        if (leg <= 0)
            throw new InvalidFigureException("Боковая сторона должна быть положительной.");
        if (2 * leg <= baseSide)
            throw new InvalidFigureException("Невозможный треугольник: сумма двух боковых сторон не больше основания.");
        return "Равнобедренный треугольник";
    }

    public IsoscelesTriangle(double baseSide, double leg) : base(Validate(baseSide, leg))
    {
        BaseSide = baseSide;
        Leg = leg;
    }

    ~IsoscelesTriangle()
    {
        Console.WriteLine($"Уничтожен равнобедренный треугольник: {Name}");
    }

    public override double Area()
    {
        double height = Math.Sqrt(leg * leg - (baseSide / 2) * (baseSide / 2));
        return 0.5 * baseSide * height;
    }

    public override void PrintInfo()
    {
        Console.WriteLine($"Равнобедренный треугольник: основание = {BaseSide:F2}, боковая = {Leg:F2}, площадь = {Area():F4}");
    }
}

// Класс "Прямоугольный треугольник" – наследник Triangle
class RightTriangle : Triangle
{
    private double legA;
    private double legB;

    public double LegA
    {
        get => legA;
        private set => legA = value;
    }

    public double LegB
    {
        get => legB;
        private set => legB = value;
    }

    // Валидатор, вызываемый ДО базового конструктора
    private static string Validate(double legA, double legB)
    {
        if (legA <= 0)
            throw new InvalidFigureException("Катет A должен быть положительным.");
        if (legB <= 0)
            throw new InvalidFigureException("Катет B должен быть положительным.");
        return "Прямоугольный треугольник";
    }

    public RightTriangle(double legA, double legB) : base(Validate(legA, legB))
    {
        LegA = legA;
        LegB = legB;
    }

    ~RightTriangle()
    {
        Console.WriteLine($"Уничтожен прямоугольный треугольник: {Name}");
    }

    public override double Area() => 0.5 * legA * legB;

    public override void PrintInfo()
    {
        Console.WriteLine($"Прямоугольный треугольник: катеты = {LegA:F2}, {LegB:F2}, площадь = {Area():F4}");
    }
}

// Класс "Равносторонний треугольник" – наследник Triangle
class EquilateralTriangle : Triangle
{
    private double side;

    public double Side
    {
        get => side;
        private set => side = value;
    }

    // Валидатор, вызываемый ДО базового конструктора
    private static string Validate(double side)
    {
        if (side <= 0)
            throw new InvalidFigureException("Сторона должна быть положительной.");
        return "Равносторонний треугольник";
    }

    public EquilateralTriangle(double side) : base(Validate(side))
    {
        Side = side;
    }

    ~EquilateralTriangle()
    {
        Console.WriteLine($"Уничтожен равносторонний треугольник: {Name}");
    }

    public override double Area() => (Math.Sqrt(3) / 4) * side * side;

    public override void PrintInfo()
    {
        Console.WriteLine($"Равносторонний треугольник: сторона = {Side:F2}, площадь = {Area():F4}");
    }
}

// Главный класс 
class Program
{
    // Метод для безопасного чтения одного числа double
    static double ReadDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (double.TryParse(Console.ReadLine(), out double result))
                return result;
            Console.WriteLine("Ошибка: введите корректное число.");
        }
    }

    // Метод для ввода параметров и создания фигуры с автоматическим повтором при ошибке
    static T CreateFigure<T>(Func<T> factory)
    {
        while (true)
        {
            try
            {
                return factory();
            }
            catch (InvalidFigureException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }

    static void Main()
    {
        Console.WriteLine("Геометрические фигуры\n");
        Figure[] figures = new Figure[4];

        try
        {
            figures[0] = CreateFigure(() => {
                double side = ReadDouble("Введите сторону квадрата: ");
                return new Square(side);
            });

            figures[1] = CreateFigure(() => {
                double baseSide = ReadDouble("Введите основание равнобедренного треугольника: ");
                double leg = ReadDouble("Введите боковую сторону равнобедренного треугольника: ");
                return new IsoscelesTriangle(baseSide, leg);
            });

            figures[2] = CreateFigure(() => {
                double legA = ReadDouble("Введите первый катет прямоугольного треугольника: ");
                double legB = ReadDouble("Введите второй катет прямоугольного треугольника: ");
                return new RightTriangle(legA, legB);
            });

            figures[3] = CreateFigure(() => {
                double side = ReadDouble("Введите сторону равностороннего треугольника: ");
                return new EquilateralTriangle(side);
            });

            Console.WriteLine("\nПолиморфный вывод");
            foreach (Figure fig in figures)
                fig.PrintInfo();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Непредвиденная ошибка: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("\nПрограмма завершена (finally).");
            GC.Collect();
            GC.WaitForPendingFinalizers();
            Console.ReadKey();
        }
    }
}