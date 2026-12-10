namespace ShellV
{
    class Commands
    {
        public void Cmd_list(String[] args)
        {
            string path = Directory.GetCurrentDirectory();

            foreach (string folder in Directory.GetDirectories(path))
            {
                Console.WriteLine("folder>> " + Path.GetFileName(folder) + "\\");
            }

            foreach (string file in Directory.GetFiles(path))
            {
                Console.WriteLine("file>> " + Path.GetFileName(file));
            }
        }
        public void Cmd_read(String[] args)
        {
            string target = String.Join(" ", args, 1, args.Length - 1);
            string file = Path.GetFullPath(target);

            if (!File.Exists(file))
            {
                Console.WriteLine("File not found: " + target);
                return;
            }

            try
            {
                foreach (string line in File.ReadLines(file))
                {
                    Console.WriteLine(line);
                }
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Access denied: " + target);
            }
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