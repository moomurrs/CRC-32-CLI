using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CRC_32_CLI {
    public class CRC32 {

        private static Dictionary<string, string> inputs = new Dictionary<string, string>();
        private static bool isText = false; // default file-mode
        private static uint nextCRC(uint b, uint crc, uint divisor, bool isReverse, uint[] lookup) {
            if (isReverse) {
                // fast crc based on shifting and lookup table
                return lookup[(crc ^ b) & 0xFF] ^ (crc >> 8);
            } else {
                uint index = ((crc >> 24) ^ b) & 0xFF;
                return (crc << 8) ^ lookup[index];
            }
        }

        static private uint CRCByte(uint input, uint divisor, bool isReverse) {

            if (isReverse) {
                for (int k = 8; k > 0; k--) {
                    if ((input & 1) == 1) {
                        input = (input >> 1) ^ divisor;
                    } else {
                        input >>= 1;
                    }
                }
            } else {
                input <<= 24;

                for (int k = 8; k > 0; k--) {
                    // check the most significant bit
                    if ((input & 0x80000000) != 0) {
                        input = (input << 1) ^ divisor;
                    } else {
                        input <<= 1;
                    }
                }
            }

            return input;
        }

        private static uint CRC32File(string fileName) {
            uint crc = 0xFFFFFFFF;
            var (divisor, isReverse) = GetDivisor();

            // Use 'using' statement to ensure the FileStream is correctly disposed
            using (FileStream fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read)) {
                int byteData;
                uint[] crcTable = new uint[256];

                // precompute crc table
                for (uint i = 0; i < 256; i++) {
                    crcTable[i] = CRC32.CRCByte(i, divisor, isReverse);
                }

                // read a byte
                // the returned value is not -1 (end of file)
                while ((byteData = fileStream.ReadByte()) != -1) {

                    byte b = (byte)byteData;

                    crc = nextCRC(b, crc, divisor, isReverse, crcTable);
                }
            }

            // final mask
            crc ^= 0xFFFFFFFF;

            return crc;
        }

        private static uint CRC32String(byte[] data) {
            int length = data.Length;
            var (divisor, isReverse) = GetDivisor();
            uint[] crcTable = new uint[256];

            // precompute crc table
            for (uint i = 0; i < 256; i++) {
                crcTable[i] = CRCByte(i, divisor, isReverse);
            }

            uint crc = 0xFFFFFFFF;

            // fast crc based on shifting and lookup table
            for (uint i = 0; i < data.Length; i++) {
                crc = nextCRC(data[i], crc, divisor, isReverse, crcTable);
            }

            // final mask
            crc ^= 0xFFFFFFFF;

            return crc;
        }

        public static void ShowHelp(TextWriter output) {
            const string usage = @"NAME
CRC-32 CLI - Compute CRC-32 checksum

Synopsis
CRC-32 <FILE_INPUT> [-][SWITCH] <STRING_INPUT>

Description
A commandline interface for generating IEEE CRC-32 on a given file or string.

Switches
--text or -t
    Compute checksum on a string input. 
    Default is file-mode if this switch is not specified.

--forward or -f
    Compute the check using a forward divisor. 
    Default is reverse divisor if this switch is not specified.

--castagnoli or -c
    Use CRC-32C (1993) divisor.
    Default is CRC-32/ISO-HDLC (1970s) if this switch is not specified.

--decimal or -d
    Output the checksum in decimal format. 
    Default is hexadecimal if this switch is not specified.


Example 1
CRC-32 -t ""ABC""
    Compute the checksum on string ""ABC"" using the default reverse divisor. 
    Show the checksum in default hexadecimal.

Example 2
CRC-32 file.mp3 -f
    Compute the checksum on file ""file.mp3"" using the forward divisor.
    Show the checksum in default hexadecimal.

Example 3
CRC-32 -t ""ABC"" -f -d
    Compute the checksum on string ""ABC"" using the forward divisor. 
    Show the checksum in decimal.";
            output.WriteLine(usage);
        }

        // process the arguments and return the exit code: 0 on success, 1 on failure.
        // the checksum (or help) goes to output, error messages go to error
        public static int Run(string[] args, TextWriter output, TextWriter error) {
            // reset to blank state
            CRC32.inputs = new Dictionary<string, string>();
            isText = false;

            if (args.Length == 0 || (args.Length == 1 && (args[0] == "--help" || args[0] == "-h" || args[0] == ""))) {
                CRC32.ShowHelp(output);
                return 0;
            }

            string? parseError = CRC32.ParseInput(args);
            if (parseError != null) {
                error.WriteLine($"Error: {parseError}");
                error.WriteLine("Run 'CRC-32 --help' for usage.");
                return 1;
            }

            uint crc;
            try {
                crc = CRC32.Calculate();
            } catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException) {
                error.WriteLine($"Error: Could not read file '{inputs["input"]}': {ex.Message}");
                return 1;
            }

            output.WriteLine(inputs["view"] == "hex" ? "0x" + crc.ToString("X8") : crc.ToString());
            return 0;
        }

        // parse cli switches and store into member dictionary,
        // return null on success or a message describing the problem
        private static string? ParseInput(string[] args) {

            // input: text or file name
            // direction: "forward" or "reverse"
            // divisor: "ieee" or "castagnoli"
            // view: "hex" or "dec"

            int i = 0;

            while (i < args.Length) {
                string sw = args[i].ToLower();

                if (sw == "--text" || sw == "-t") {
                    // string mode specified
                    if (inputs.ContainsKey("input")) {
                        // error: input already set
                        return "Only one input can be given.";
                    }
                    if (i + 1 >= args.Length) {
                        // 2nd parameter missing
                        return $"'{args[i]}' must be followed by a string.";
                    }
                    string value = args[i + 1];
                    inputs.Add("input", value);
                    isText = true; // mark input as text mode
                    i += 2;

                } else if (sw == "--forward" || sw == "-f") {
                    // forward divisor specified
                    if (inputs.ContainsKey("direction")) {
                        // error: input already set
                        return $"'{args[i]}' was given more than once.";
                    }

                    inputs.Add("direction", "forward");
                    i += 1;

                } else if (sw == "--castagnoli" || sw == "-c") {
                    // castagnoli divisor specified
                    if (inputs.ContainsKey("divisor")) {
                        // error: view already set
                        return $"'{args[i]}' was given more than once.";
                    }

                    inputs.Add("divisor", "castagnoli");
                    i += 1;

                } else if (sw == "--decimal" || sw == "-d") {
                    // view decimal specified
                    if (inputs.ContainsKey("view")) {
                        // error: view already set
                        return $"'{args[i]}' was given more than once.";
                    }

                    inputs.Add("view", "decimal");
                    i += 1;

                } else {
                    // not a switch, so assume file mode
                    // use the original (not lowercased) argument; relative paths
                    // resolve against the user's current working directory
                    string filePath = args[i];
                    bool fileExists = File.Exists(filePath);

                    if (!fileExists && filePath.StartsWith('-')) {
                        return $"Unrecognized switch '{filePath}'.";
                    }
                    if (inputs.ContainsKey("input")) {
                        // error: input already set
                        return "Only one input can be given.";
                    }
                    if (!fileExists) {
                        // couldn't find file, fail early
                        if (Directory.Exists(filePath)) {
                            return $"'{filePath}' is a directory, not a file.";
                        }
                        return $"File '{filePath}' was not found.";
                    }

                    inputs.Add("input", filePath);
                    i += 1;
                }
            }

            if (!(inputs.ContainsKey("input"))) {
                // error: input direction not specified
                return "No input was given.";
            }

            // set default flags
            if (!(inputs.ContainsKey("direction"))) {
                // if direction not specified, use default "reverse"
                inputs.Add("direction", "reverse");
            }

            if (!(inputs.ContainsKey("divisor"))) {
                // if divisor not specified, use default "ieee"
                inputs.Add("divisor", "ieee");
            }

            if (!(inputs.ContainsKey("view"))) {
                // if view not specified, use default hex
                inputs.Add("view", "hex");
            }

            // parse successful
            return null;
        }

        // get divisor and properties
        private static (uint Divisor, bool IsReverse) GetDivisor() {
            if (inputs["divisor"] == "ieee") {
                // ieee divisor

                if (inputs["direction"] == "reverse") {
                    // reverse polynomial, LSB -> MSB
                    // (used in modern x86, serial comms, Gzip, Python, Go)
                    return (0xEDB88320, true);
                } else {
                    // forward "normal" polynomial, MSB -> LSB (used in MPEG2)
                    return (0x04C11DB7, false); // BZIP2, Ethernet
                }
            } else {
                // castagnoli divisor (iSCSI, ext4, Btrfs)

                if (inputs["direction"] == "reverse") {
                    // reverse polynomial, LSB -> MSB
                    return (0x82F63B78, true);
                } else {
                    // forward polynomial, MSB -> LSB
                    return (0x1EDC6F41, false);
                }
            }
        }

        // calculate and return CRC-32 based on internal dictionary
        private static uint Calculate() {
            uint crc;

            if (isText) {
                // text mode
                byte[] data = Encoding.UTF8.GetBytes(inputs["input"]);
                crc = CRC32String(data);
            } else {
                // file mode
                string data = inputs["input"];
                crc = CRC32File(data);
            }
            return crc;
        }
    }
}
