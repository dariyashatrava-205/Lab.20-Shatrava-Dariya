using System;

namespace Lab20
{
    struct FuzzyNumber
    {
        public double A;
        public double B;

        public FuzzyNumber(double a, double b)
        {
            A = a;
            B = b;
        }
    }

    class Program
    {
        static FuzzyNumber Divide(FuzzyNumber x, FuzzyNumber y)
        {
            try
            {
                if (y.A == 0 || y.B == 0)
                {
                    throw new DivideByZeroException("Ділення на нуль неможливе");
                }

                FuzzyNumber result = new FuzzyNumber
                (
                    x.A / y.A,
                    x.B / y.B
                );

                return result;
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
                return new FuzzyNumber(0, 0);
            }
            finally
            {
                Console.WriteLine("Блок finally виконано");
            }
        }

        static void Main(string[] args)
        {
            FuzzyNumber A = new FuzzyNumber(10, 20);
            FuzzyNumber B = new FuzzyNumber(2, 4);

            FuzzyNumber C = Divide(A, B);

            Console.WriteLine($"Результат: ({C.A}; {C.B})");
        }
    }
}