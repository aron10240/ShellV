class Program
{
    static void Main(string[] args)
    {
        String user_Input;
        String[] command;

        Dictionary<string, Action> cmd = Cmd_list();

        Console.WriteLine("--- ENTERED - ShellV ---");
        do
        {
            Console.Write("shV>> ");
            user_Input = Console.ReadLine();

            command = Parser(user_Input);
            try
            {
                cmd[command[0]]();
            }
            catch (KeyNotFoundException)
            {
                Console.WriteLine("Command not found: " + command[0]);
            }

        }
        while (user_Input != "exit");
        Console.WriteLine("--- EXITED - ShellV ---");

        Console.ReadKey();
    }

    private static Dictionary<string, Action> Cmd_list()
    {
        Dictionary<string, Action> cmd_list = new Dictionary<string, Action>
        {
            {"ls", Cmd_ls},
            {"cd", Cmd_cd}
        };

        return cmd_list;
    }

    private static void Cmd_ls()
    {
        Console.WriteLine("USER-COMMAND: ls");
    }
    private static void Cmd_cd()
    {
        Console.WriteLine("USER-COMMAND: cd");
    }

    private static String[] Parser(String input)
    {
        String[] content = new String[2];
        content = input.Split(' ');
        return content;
    }
}