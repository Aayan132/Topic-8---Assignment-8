namespace Topic_8___Assignment_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();

            Console.WriteLine("1 Reading in Colors ");

            List<string> colors = new List<string>();

            for (int i = 0; i < 5; i++)
            {
                Console.Write("Enter a color: ");
                colors.Add(Console.ReadLine());
            }

            Console.WriteLine();
            Console.WriteLine("Colors entered:");

            for (int i = 0; i < colors.Count; i++)
            {
                Console.Write(colors[i]);

                if (i < colors.Count - 1)
                {
                    Console.Write(", ");
                }
            }

            Console.WriteLine();
            Console.WriteLine();

            int randomIndex = random.Next(0, colors.Count);
            Console.WriteLine("Random color: " + colors[randomIndex]);

            Console.WriteLine();
            Console.WriteLine("Press Enter to continue...");
            Console.ReadLine();
            Console.Clear();


            Console.WriteLine("Assignment — Random Numbers");

            List<int> numbers = new List<int>();

            Console.Write("How many numbers do you need? ");
            int amount = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter the maximum value: ");
            int maxValue = Convert.ToInt32(Console.ReadLine());

            // Fill list with random numbers
            for (int i = 0; i < amount; i++)
            {
                numbers.Add(random.Next(0, maxValue + 1));
            }

            Console.WriteLine();
            Console.WriteLine("Original list:");

            for (int i = 0; i < numbers.Count; i++)
            {
                Console.Write(numbers[i]);

                if (i < numbers.Count - 1)
                {
                    Console.Write(", ");
                }
            }

            Console.WriteLine();


            Console.WriteLine();
            Console.Write("Enter a number to count: ");
            int findNumber = Convert.ToInt32(Console.ReadLine());

            int count = 0;

            for (int i = 0; i < numbers.Count; i++)
            {
                if (numbers[i] == findNumber)
                {
                    count++;
                }
            }

            Console.WriteLine("The number appeared " + count + " time(s).");


            Console.WriteLine();
            Console.Write("Enter a number to replace with 0: ");
            int replaceNumber = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < numbers.Count; i++)
            {
                if (numbers[i] == replaceNumber)
                {
                    numbers[i] = 0;
                }
            }


            Console.WriteLine();
            Console.WriteLine("List after replacement:");

            for (int i = 0; i < numbers.Count; i++)
            {
                Console.Write(numbers[i]);

                if (i < numbers.Count - 1)
                {
                    Console.Write(", ");
                }
            }

            Console.WriteLine();


            for (int i = 0; i < numbers.Count; i++)
            {
                numbers[i] = 0;
            }


            Console.WriteLine();
            Console.WriteLine("List after resetting:");

            for (int i = 0; i < numbers.Count; i++)
            {
                Console.Write(numbers[i]);

                if (i < numbers.Count - 1)
                {
                    Console.Write(", ");
                }
            }

            Console.WriteLine();


            for (int i = 0; i < numbers.Count; i++)
            {
                numbers[i] = random.Next(0, maxValue + 1);
            }


            Console.WriteLine();
            Console.WriteLine("List with new random numbers:");

            for (int i = 0; i < numbers.Count; i++)
            {
                Console.Write(numbers[i]);

                if (i < numbers.Count - 1)
                {
                    Console.Write(", ");
                }
            }

            Console.WriteLine();
            Console.WriteLine("Hope You Had Fun!");
            Console.ReadLine();
        }
    }
}
