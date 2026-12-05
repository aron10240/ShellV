using ShellV;

namespace ShellV
{
    class Program
    {
        private static bool user_exits = false;

        private static Commands commands = new Commands();

        static void Main(string[] args)
        {
            string user_Input;
            string[] command;

            Dictionary<string, Action> cmd = Cmd_list();

            Console.WriteLine("--- ENTERED - ShellV ---");

            do
            {
                Console.Write("shV>> ");

                user_Input = Console.ReadLine() ?? String.Empty;

                if (user_Input.Trim() != String.Empty)
                {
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
                else
                {
                    Console.WriteLine("Type in a Command");
                }
            }
            while (!user_exits);

            Console.WriteLine("--- EXITED - ShellV ---");

            Console.ReadKey();
        }

        private static Dictionary<string, Action> Cmd_list()
        {
            Dictionary<string, Action> cmd_list = new Dictionary<string, Action>
        {
            {"exit", Cmd_exit},
            {"ls", commands.Cmd_ls},
            {"cd", commands.Cmd_cd}
        };

            return cmd_list;
        }

        private static void Cmd_exit()
        {
            user_exits = true;
        }

        private static String[] Parser(String input)
        {
            String[] content = new String[2];
            content = input.Split(' ');
            return content;
        }
    }
}