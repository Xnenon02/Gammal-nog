namespace Gammal_nog
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("How old are you?");

            string input = Console.ReadLine();

            int numbers = int.Parse(input);

            if (numbers < 25)
            {
                Console.WriteLine("You are to young.");
            }
            else
            {
                bool isGreaterThan25 = numbers == 25 || numbers > 25;
                {
                    Console.WriteLine("You are old enough.");
                }
            }
        }
    }
}