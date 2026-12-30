
using System;

namespace Main_Driver {
    internal class Driver {
        static int Main(string[] args) {
            return CRC_32_CLI.CRC32.Run(args, Console.Out, Console.Error);
        }
    }
}
