namespace AsynchDemo2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
        public static async Task PerformLongOperationAsync()
        {
            Console.WriteLine("Operation started...");
            await Task.Delay(3000); // Simulate a delay of 3 seconds
            Console.WriteLine("Operation completed.");
        }
    }
}
