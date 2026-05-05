namespace ConsoleApp1;

class Program
{
    interface ICalculator
    {
        double Accumulator { get; }
        void Add(double number);
        void Subtract(double number);
        void Multiply(double number);
        void Divide(double number);
    }

    sealed class Calculator : ICalculator
    {
        public double Accumulator { get; private set; }

        public void Add(double number)
        {
            Accumulator += number;
        }

        public void Subtract(double number)
        {
            Accumulator -= number;
        }

        public void Multiply(double number)
        {
            Accumulator *= number;
        }

        public void Divide(double number)
        {
            Accumulator /= number;
        }

        public void PrintResult()
        {
            Console.WriteLine($"Your result is {Accumulator}");
        }

        public void PrintNotDefaultResult()
        {
            Console.WriteLine($"Cannot divide by zero");
        }
    }

    static double GetUserNumber()
    {
        Console.Write("Insert your number: ");
        string userNumberInput = Console.ReadLine();

        double number;

        if (double.TryParse(userNumberInput, out double result))
        {
            number = result;
        }
        else
        {
            Console.Error.WriteLine("Please enter a number");
            return GetUserNumber();
        }

        return number;
    }

    static void Main(string[] args)
    {
        Calculator calculator = new Calculator();

        double initialUserValue = GetUserNumber();
        calculator.Add(initialUserValue);

        while (true)
        {
            Console.Write("Choose operation: ");
            string userOperation = Console.ReadLine();

            switch (userOperation)
            {
                case "+":
                {
                    double newInsertedNumber = GetUserNumber();
                    calculator.Add(newInsertedNumber);
                    break;
                }
                case "-":
                {
                    double newInsertedNumber = GetUserNumber();
                    calculator.Subtract(newInsertedNumber);
                    break;
                }
                case "*":
                {
                    double newInsertedNumber = GetUserNumber();
                    calculator.Multiply(newInsertedNumber);
                    break;
                }
                case "/":
                {
                    double newInsertedNumber = GetUserNumber();
                    if (newInsertedNumber == 0)
                    {
                        throw new DivideByZeroException();
                    }

                    calculator.Divide(newInsertedNumber);
                    break;
                }
                case "=":
                {
                    calculator.PrintResult();
                    return;
                }
                default:
                {
                    Console.WriteLine("Invalid operation");
                    break;
                }
            }
        }
    }
}