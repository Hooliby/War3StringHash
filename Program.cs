using System;
using System.IO;

namespace StringHash
{
    internal static class Program
    {
        private static int Main(string[] args)
        {
            if (args.Length == 1 && (args[0] == "-h" || args[0] == "--help"))
            {
                PrintUsage(Console.Out);
                return 0;
            }

            if (args.Length == 0)
            {
                PrintUsage(Console.Error);
                return 1;
            }

            foreach (string arg in args)
            {
                Console.WriteLine(War3StringHash.StringHash(arg));
            }

            return 0;
        }

        private static void PrintUsage(TextWriter writer)
        {
            writer.WriteLine("用法: StringHash <text> [text ...]");
            writer.WriteLine("       StringHash --help");
            writer.WriteLine("示例: StringHash cx");
        }
    }
}
