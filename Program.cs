using ShellV;

namespace ShellV
{
    class Program
    {
        private static bool user_exits = false;

        private static Commands commands = new Commands();

        static void Main()
        {
            string user_Input; 
            string[] user_command;

            Dictionary<string, Action<string[]>> cmd = Cmd_directory();

            Console.WriteLine("--- ENTERED - ShellV ---");

            do
            {
                Console.Write("shV>> ");

                user_Input = Console.ReadLine() ?? String.Empty;

                if (user_Input.Trim() != String.Empty)
                {
                    user_command = Parser(user_Input);
                    try
                    {
                        cmd[user_command[0]](user_command);
                    }
                    catch (KeyNotFoundException)
                    {
                        Console.WriteLine("Command not found: " + user_command[0]);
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

        private static Dictionary<string, Action<string[]>> Cmd_directory()
        {
            Dictionary<string, Action<string[]>> cmd_directory = new Dictionary<string, Action<string[]>>
            {
                {"exit", Cmd_exit},
                {"list", commands.Cmd_list},
                {"cd", commands.Cmd_cd},
                {"read", commands.Cmd_read}
            };
            return cmd_directory;
        }

        private static void Cmd_exit(String[] args)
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