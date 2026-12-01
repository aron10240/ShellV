class Program
{
    static void Main(string[] args)
    {
        String user_Input;
        String[] command;


        Console.WriteLine("--- ENTERED - ShellV ---");
        do
        {
            Console.Write("shV>> ");
            user_Input = Console.ReadLine();

            command = Parser(user_Input);
            Console.WriteLine(command[0]);
        }
        while (user_Input != "exit");
        Console.WriteLine("--- EXITED - ShellV ---");

        Console.ReadKey();
    }

    private static String[] Parser(String input)
    {
        String[] content = new String[2];
        content = input.Split(' ');
        return content;
    }
}