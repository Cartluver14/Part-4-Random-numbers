


namespace RandomNumbers
{
    class Program
    {
        static void Main(string[] args)
        {
            Random rand = new Random();


            Console.WriteLine("minimum value;)");
            int min = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter maximum value;");
            int max = Convert.ToInt32(Console.ReadLine());

            if (min > max)
            {
                Console.WriteLine("Error: Min is bigger then max");
                return;
            }

            Console.Write("5 Random numbers: ");
            for (int i = 0; i < 5; i++)
            {
                int number = rand.Next(min, max + 1); 
                Console.Write(number + " ");
            }                      
            int dice1 = rand.Next(1, 7);
            int dice2 = rand.Next(1, 7);
            int total = dice1 + dice2;
            Console.WriteLine("Dice 1: " + dice1);
            Console.WriteLine("Dice 2: " + dice2);
            Console.WriteLine("Sum: " + total);           
            Console.Write("3 Random decimal numbers");
            for (int i = 0; i < 3; i++)
            {
                double num = min + (rand.NextDouble() * (max - min));
                Console.Write(Math.Round(num, 2) + " ");
            }                      
            Console.WriteLine("Enter decimal places to round");
            int places = Convert.ToInt32(Console.ReadLine());

            Console.Write("3 Random decimals with user decimal places: ");
            for (int i = 0; i < 3; i++)
            {
                double number = min + (rand.NextDouble() * (max - min));
                Console.Write(Math.Round(number, places) + " ");
            }

            Console.WriteLine();

        }
    }
}
    



      
    
