namespace ShellV
{
    class Commands
    {
        public void Cmd_ls(String[] args)
        {
            Console.WriteLine("USER-COMMAND: ls");
        }

        public void Cmd_cd(String[] args)
        {
            args = args.Where(a => a != string.Empty).ToArray();

            if (args.Length > 1)
            {
                string target = String.Join(" ", args, 1, args.Length - 1);
                string newPath = Path.GetFullPath(target);

                if (Directory.Exists(newPath))
                    Directory.SetCurrentDirectory(newPath);
                else
                    Console.WriteLine("Directory not found: " + target);
            }
            Console.WriteLine(Directory.GetCurrentDirectory());
        }
    }
}
