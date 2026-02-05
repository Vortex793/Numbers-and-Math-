namespace Numbers_and_Math
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //By:Curtis Apfelbeck
            Console.Write("My age minus the current year is ");
            Console.Write(2026 - 17);
            Console.WriteLine();
            int[] list = { 14, 15, 16 };
            double avg = list.Average();
            Console.WriteLine($"The avg of the list is {avg}");
        }
    }
}
