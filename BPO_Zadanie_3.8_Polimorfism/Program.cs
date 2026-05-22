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

    // Деструктор базового класса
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
        set
        {
            if (value <= 0)
                throw new InvalidFigureException("Сторона квадрата должна быть положительной.");
            side = value;
        }
    }

    public Square(double side) : base("Квадрат")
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
        set
        {
            if (value <= 0)
                throw new InvalidFigureException("Основание должно быть положительным.");
            baseSide = value;
        }
    }

    public double Leg
    {
        get => leg;
        set
        {
            if (value <= 0)
                throw new InvalidFigureException("Боковая сторона должна быть положительной.");
            leg = value;
        }
    }

    public IsoscelesTriangle(double baseSide, double leg) : base("Равнобедренный треугольник")
    {
        BaseSide = baseSide;
        Leg = leg;
        if (2 * leg <= baseSide)
            throw new InvalidFigureException("Невозможный треугольник: сумма двух боковых сторон не больше основания.");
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
        set
        {
            if (value <= 0)
                throw new InvalidFigureException("Катет должен быть положительным.");
            legA = value;
        }
    }

    public double LegB
    {
        get => legB;
        set
        {
            if (value <= 0)
                throw new InvalidFigureException("Катет должен быть положительным.");
            legB = value;
        }
    }

    public RightTriangle(double legA, double legB) : base("Прямоугольный треугольник")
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
        set
        {
            if (value <= 0)
                throw new InvalidFigureException("Сторона должна быть положительной.");
            side = value;
        }
    }

    public EquilateralTriangle(double side) : base("Равносторонний треугольник")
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
    static void Main()
    {
        Console.WriteLine("Геометрические фигуры \n");
        Figure[] figures = new Figure[4];

        try
        {
            // 1. Квадрат
            while (true)
            {
                try
                {
                    Console.Write("Введите сторону квадрата: ");
                    double sqSide = Convert.ToDouble(Console.ReadLine());
                    figures[0] = new Square(sqSide);
                    break;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ошибка: введите число.");
                }
                catch (InvalidFigureException ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }

            // 2. Равнобедренный треугольник
            while (true)
            {
                try
                {
                    Console.Write("Введите основание равнобедренного треугольника: ");
                    double isoBase = Convert.ToDouble(Console.ReadLine());
                    Console.Write("Введите боковую сторону равнобедренного треугольника: ");
                    double isoLeg = Convert.ToDouble(Console.ReadLine());
                    figures[1] = new IsoscelesTriangle(isoBase, isoLeg);
                    break;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ошибка: введите числа.");
                }
                catch (InvalidFigureException ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }

            // 3. Прямоугольный треугольник
            while (true)
            {
                try
                {
                    Console.Write("Введите первый катет прямоугольного треугольника: ");
                    double rtLegA = Convert.ToDouble(Console.ReadLine());
                    Console.Write("Введите второй катет прямоугольного треугольника: ");
                    double rtLegB = Convert.ToDouble(Console.ReadLine());
                    figures[2] = new RightTriangle(rtLegA, rtLegB);
                    break;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ошибка: введите числа.");
                }
                catch (InvalidFigureException ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }

            // 4. Равносторонний треугольник
            while (true)
            {
                try
                {
                    Console.Write("Введите сторону равностороннего треугольника: ");
                    double eqSide = Convert.ToDouble(Console.ReadLine());
                    figures[3] = new EquilateralTriangle(eqSide);
                    break;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ошибка: введите число.");
                }
                catch (InvalidFigureException ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }

            // Полиморфный вывод всех фигур
            Console.WriteLine("\nПолиморфный вывод ");
            foreach (Figure fig in figures)
            {
                fig.PrintInfo();
            }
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