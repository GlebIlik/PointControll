namespace PointControll
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Sisesta punktisumma");

            int input = int.Parse(Console.ReadLine());

            if (input >= 50)
            {
                Console.WriteLine("Tulemus: arvestatud");
            }
            else
            {
                Console.WriteLine("Tulemus: harjuta veel");
            }
        }
    }
}
