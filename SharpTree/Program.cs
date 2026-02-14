using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharpTree
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var m = ParseCommandLine(new List<string>(args));
            if (m == null)
            {
                Console.WriteLine("(exiting)");
                return;
            }

            m.PrintTree();
        }

        private static TreeViewer ParseCommandLine(List<String> args)
        {
            int maxDepth = 2;
            Nullable<bool> showHiddenFiles = null;
            Nullable<bool> descendIntoHiddenDirectories = null;
            string root = null;

            while (args.Count > 0)
            {
                var arg = args[0];
                args = args.Skip(1).ToList();

                switch (arg)
                {
                    case "--depth":
                    case "-d":
                        var depth = int.Parse(args[0]);
                        args = args.Skip(1).ToList();
                        maxDepth = depth;
                        break;

                    case "-a":
                        showHiddenFiles = true;
                        break;

                    case "-x":
                        descendIntoHiddenDirectories = true;
                        break;

                    case "-h":
                    case "--help":
                        Console.WriteLine("Usage: SharpTree [params...] [path]");
                        Console.WriteLine($"  -d, --depth <n>         Maximum depth for directory descending (current: {maxDepth}, -1 is infinity)");
                        Console.WriteLine($"  -a                      List all files, even hidden ones");
                        Console.WriteLine($"  -x                      Descend into hidden directories");
                        return null;

                    default:
                        if (args.Count == 0)
                        {
                            if (arg.Trim() != "") // fix for Sliver's execute-assembly -i
                            {
                                root = arg;
                            }
                        }
                        else
                        {
                            Console.WriteLine($"Unknown option: {arg}");
                            return null;
                        }
                        break;
                }
            }

            if (root == null)
            {
                root = Directory.GetCurrentDirectory();
            }

            var m = new TreeViewer(root);
            if (maxDepth == -1)
            {
                m.MaxDepth = null;
            } else
            {
                m.MaxDepth = maxDepth;
            }

            if (showHiddenFiles != null)
            {
                m.ShowHiddenFiles = (bool)showHiddenFiles;
            }

            if (descendIntoHiddenDirectories != null)
            {
                m.DescendIntoHiddenDirectories = (bool)descendIntoHiddenDirectories;
            }
            return m;
        }
    }

    class TreeViewer
    {
        private String Root;

        public Nullable<int> MaxDepth { get; set; }

        public bool DescendIntoHiddenDirectories { get; set; } = false;

        public bool ShowHiddenFiles { get; set; } = false;

        public TreeViewer(string root)
        {
            this.Root = root;
        }

        public void PrintTree()
        {
            Console.WriteLine(Root);
            PrintTree(Root, "", 0);
        }

        private void PrintTree(string path, string indent, int depth)
        {
            if (MaxDepth != null && depth > MaxDepth)
            {
                Console.WriteLine(indent + "|-- [..]");
                return;
            }

            string[] dirs;
            string[] files;

            try
            {
                dirs = Directory.GetDirectories(path);
                files = Directory.GetFiles(path);
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine(indent + "[ACCESS DENIED]");
                return;
            }

            var entries = new string[dirs.Length + files.Length];
            dirs.CopyTo(entries, 0);
            files.CopyTo(entries, dirs.Length);

            for (int i = 0; i < entries.Length; i++)
            {
                var entry = entries[i];
                var isLast = i == entries.Length - 1;
                var prefix = (isLast) ? "+-- " : "|-- ";
                var isDir = Directory.Exists(entry);
                var suffix = isDir ? "/" : "";
                var flags = "";
                FileSystemInfo fsi;
                var skipped = false;

                if (isDir)
                {
                    fsi = new DirectoryInfo(entry);
                    if (MaxDepth != null && (depth + 1) > MaxDepth)
                    {
                        skipped = true;
                        suffix += " ..";
                    }
                }
                else
                {
                    fsi = new FileInfo(entry);
                }

                var hidden = (fsi.Attributes & (FileAttributes.Hidden | FileAttributes.System | FileAttributes.ReparsePoint)) != 0;

                if (!isDir && hidden && !ShowHiddenFiles)
                {
                    continue;
                }
                if (isDir && hidden && !ShowHiddenFiles && !DescendIntoHiddenDirectories)
                {
                    continue;
                }

                if ((fsi.Attributes & FileAttributes.Hidden) != 0)
                {
                    flags += "H";
                }

                if ((fsi.Attributes & FileAttributes.System) != 0)
                {
                    flags += "S";
                }

                if ((fsi.Attributes & FileAttributes.ReadOnly) != 0)
                {
                    flags += "R";
                }

                if ((fsi.Attributes & FileAttributes.ReparsePoint) != 0)
                {
                    flags += "J";
                }

                if (flags != "")
                {
                    suffix += " [" + flags + "]";
                }

                Console.WriteLine(indent + prefix + Path.GetFileName(entry) + suffix);

                if (isDir && !skipped)
                {
                    if (!DescendIntoHiddenDirectories && hidden)
                    {
                        continue;
                    }
                    PrintTree(entry, indent + (isLast ? "    " : "|   "), depth + 1);
                }
            }
        }
    }
}
