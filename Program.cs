class Program
{
    static void Main(string[] args)
    {
        String user_Input;

        Console.WriteLine("--- ENTERED - ShellV ---");
        do
        {
            Console.Write("shV>> ");
            user_Input = Console.ReadLine();
        }
        while (user_Input != "exit");

        Console.WriteLine("--- EXITED - ShellV ---");

        Console.ReadKey();
    }
}