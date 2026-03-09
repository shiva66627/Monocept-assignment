namespace Assignment10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double[] fees = new double[5];

            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"Enter fees for student {i + 1} (5000 - 10000):");

                while (true)
                {
                    double input = Convert.ToDouble(Console.ReadLine());

                    if (input < 5000 || input > 10000)
                    {
                        Console.WriteLine("Error: Fees must be between 5000 and 10000. Enter again:");
                    }
                    else
                    {
                        fees[i] = input;
                        break;
                    }
                }
            }
            double[] discountedFees = ApplyDiscount(fees);

            Console.WriteLine("\nFees after applying discount:");
            for (int i = 0; i < discountedFees.Length; i++)
            {
                Console.WriteLine($"Student {i + 1} Fees: {discountedFees[i]}");
            }
        }

        static double[] ApplyDiscount(double[] fees)
        {
            for (int i = 0; i < fees.Length; i++)
            {
                if (fees[i] > 7000)
                {
                    double discount = fees[i] * 0.05;
                    fees[i] = fees[i] - discount;
                }
            }

            return fees;
        }

    }
    }
