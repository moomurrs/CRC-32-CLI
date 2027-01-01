using System.IO.Hashing;
using CRC_32_CLI;

namespace TestSuiteCRC32 {
    public class CRC32Tests {
        // forward (MSB -> LSB) variants for the reference library
        private static readonly Crc32ParameterSet ForwardIeee =
            Crc32ParameterSet.Create(0x04C11DB7, 0xFFFFFFFF, 0xFFFFFFFF, false);
        private static readonly Crc32ParameterSet ForwardCastagnoli =
            Crc32ParameterSet.Create(0x1EDC6F41, 0xFFFFFFFF, 0xFFFFFFFF, false);

        // run the CLI and capture its exit code, standard output and standard error
        private static (int Code, string Output, string Error) Cli(params string[] args) {
            using StringWriter output = new StringWriter();
            using StringWriter error = new StringWriter();
            int code = CRC32.Run(args, output, error);
            return (code, output.ToString().TrimEnd(), error.ToString().TrimEnd());
        }

        private static void AssertChecksum(string expected, params string[] args) {
            var result = Cli(args);
            Assert.Equal("", result.Error);
            Assert.Equal(expected, result.Output);
            Assert.Equal(0, result.Code);
        }

        private static void AssertFailure(string expectedMessage, params string[] args) {
            var result = Cli(args);
            Assert.Equal(1, result.Code);
            Assert.Equal("", result.Output);
            Assert.StartsWith("Error: ", result.Error);
            Assert.Contains(expectedMessage, result.Error);
        }

        // create a file holding data, run the test on it, then delete it
        private static void WithTempFile(byte[] data, Action<string> test) {
            string path = Path.GetTempFileName();
            try {
                File.WriteAllBytes(path, data);
                test(path);
            } finally {
                File.Delete(path);
            }
        }

        [Fact]
        public void LongTextMatchesKnownChecksums() {
            string lorem = @"Lorem ipsum dolor sit amet, consectetur adipiscing elit. Nullam vitae ex sed nulla luctus suscipit quis quis nisl. Mauris sit amet tellus eu eros hendrerit interdum. Fusce sagittis vitae dui sed vestibulum. Curabitur volutpat convallis nisl, vitae pellentesque dolor interdum ut. Vestibulum et lectus vel leo accumsan fermentum. Donec purus lorem, laoreet a scelerisque sit amet, semper ut mi. Donec blandit urna eget magna dictum, eget rhoncus justo tincidunt. In et sapien et augue tincidunt lacinia. Nam ut ultrices sem. Vestibulum mauris eros, semper vitae felis et, euismod ullamcorper tortor. Morbi ut bibendum neque. Duis sem tellus, tempor ut nisl ac, varius luctus mi. Duis sit amet erat ullamcorper justo elementum venenatis. Integer efficitur nisl vel congue rhoncus. Aliquam ut justo sed orci vulputate aliquet. Maecenas id suscipit erat. Nulla eu metus vestibulum lectus accumsan malesuada. Aenean et tincidunt mauris. Suspendisse egestas molestie urna a condimentum. Mauris laoreet fringilla finibus. Ut eu nulla iaculis, egestas dui in, mollis augue. Orci varius natoque penatibus et magnis dis parturient montes, nascetur ridiculus mus. Aliquam dui nunc, sagittis vel lacus quis, pulvinar porttitor enim. Mauris eget risus ut velit ullamcorper ultricies. Aenean id massa gravida, dictum quam et, sollicitudin neque. Mauris ut semper ex. Maecenas at ullamcorper neque. Donec lacinia nulla ut est luctus, ut congue massa rhoncus. Vivamus varius est et efficitur vehicula. Nunc congue mauris in sapien vestibulum, non semper est fringilla. Donec interdum magna vel semper finibus. Fusce dictum felis eros, vitae vehicula purus finibus porta. Etiam ipsum lectus, tincidunt a cursus eu, fringilla sit amet ipsum. Lorem ipsum dolor sit amet, consectetur adipiscing elit. Fusce et pharetra risus. Ut tincidunt id mauris non condimentum. Mauris ultricies ante sed nisl molestie consectetur sit amet at lectus. Vestibulum cursus posuere feugiat. Suspendisse faucibus ex sed diam tristique rutrum nec et dui. Donec quis eros tristique, auctor mi sit amet, gravida eros. Cras eu condimentum nunc. Proin quis sem id felis semper imperdiet eget accumsan tellus. Praesent ut semper quam. Cras mattis ac elit sed euismod. Aenean pellentesque elit et dolor fermentum sollicitudin. Aenean hendrerit nibh augue, ac finibus sem dictum eu. Aliquam dui felis, varius et dictum sit amet, eleifend nec tellus. Donec vehicula tempor mi, mollis venenatis erat ullamcorper sed. Nulla iaculis metus ut blandit eleifend. Mauris iaculis sapien ac imperdiet viverra. Interdum et malesuada fames ac ante ipsum primis in faucibus. Donec placerat feugiat dolor quis aliquam. Ut molestie cursus velit, et cursus eros imperdiet a. Integer congue massa vitae dolor pharetra semper. Interdum et malesuada fames ac ante ipsum primis in faucibus. Pellentesque vulputate consectetur ante et cursus. Nullam lorem diam, placerat non lectus sit amet, rutrum auctor eros. Morbi congue diam ac convallis hendrerit. Curabitur at lectus tellus. Vestibulum at cursus nunc, sit amet congue ligula. Cras egestas finibus est in convallis. Vestibulum sit amet lacinia leo. Pellentesque vel vulputate nisi, a commodo ex. In posuere euismod erat, eget posuere purus malesuada eget. Pellentesque id odio sed orci pulvinar facilisis.";

            // 0x154CC658 - reverse divisor
            // command: CRC-32 -t "..."
            AssertChecksum("0x154CC658", "-t", lorem);

            // 0x81C245B0 - forward divisor
            // command: CRC-32 -t -f "..."
            AssertChecksum("0x81C245B0", "-t", lorem, "-f");
        }

        // standard published check values for the input "123456789"
        [Theory]
        [InlineData("0xCBF43926", "-t", "123456789")]
        [InlineData("0xFC891918", "-t", "123456789", "-f")]
        [InlineData("3421780262", "-t", "123456789", "-d")]
        [InlineData("0xCBF43926", "--text", "123456789")]
        [InlineData("4236843288", "--TEXT", "123456789", "--forward", "--decimal")]
        [InlineData("4236843288", "-d", "-f", "-t", "123456789")]
        public void TextMatchesStandardCheckValues(string expected, params string[] args) {
            AssertChecksum(expected, args);
        }

        // CRC-32C (Castagnoli). 0xE3069283 is the published check value; the forward
        // variant has none, so 0x05440F15 was confirmed with System.IO.Hashing
        [Theory]
        [InlineData("0xE3069283", "-t", "123456789", "-c")]
        [InlineData("0xE3069283", "--text", "123456789", "--castagnoli")]
        [InlineData("0xE3069283", "-C", "-T", "123456789")]
        [InlineData("3808858755", "-t", "123456789", "-c", "-d")]
        [InlineData("0x05440F15", "-t", "123456789", "-c", "-f")]
        [InlineData("88346389", "--TEXT", "123456789", "--CASTAGNOLI", "--forward", "--decimal")]
        public void CastagnoliTextMatchesCheckValues(string expected, params string[] args) {
            AssertChecksum(expected, args);
        }

        // -c, -f and -d in every order
        [Theory]
        [InlineData("-c", "-f", "-d")]
        [InlineData("-c", "-d", "-f")]
        [InlineData("-f", "-c", "-d")]
        [InlineData("-f", "-d", "-c")]
        [InlineData("-d", "-c", "-f")]
        [InlineData("-d", "-f", "-c")]
        public void SwitchOrderDoesNotMatter(string first, string second, string third) {
            AssertChecksum("88346389", first, second, third, "-t", "123456789");
            AssertChecksum("88346389", "-t", "123456789", first, second, third);
        }

        [Fact]
        public void EmptyTextGivesZero() {
            AssertChecksum("0x00000000", "-t", "");
            AssertChecksum("0", "-t", "", "-d");
            AssertChecksum("0x00000000", "-t", "", "-c");
        }

        // hex output is always eight digits
        [Theory]
        [InlineData("0x0A6216D9", "-t", "33")]
        [InlineData("174200537", "-t", "33", "-d")]
        public void HexOutputKeepsLeadingZeros(string expected, params string[] args) {
            AssertChecksum(expected, args);
        }

        [Fact]
        public void FileChecksumsMatchForEverySwitchOrder() {
            // 1 MiB: the bytes 0x00 to 0xFF, repeated
            byte[] data = new byte[1024 * 1024];
            for (int i = 0; i < data.Length; i++) {
                data[i] = (byte)i;   // keeps only the low 8 bits
            }

            WithTempFile(data, path => {
                // expected values were calculated independently with Python's zlib
                // reverse divisor
                AssertChecksum("0x04D0E435", path);
                AssertChecksum("80798773", path, "-d");

                // forward divisor
                AssertChecksum("0x76F0B3EF", path, "-f");
                AssertChecksum("1995486191", path, "-d", "-f");

                // switches before or around the file name
                AssertChecksum("0x76F0B3EF", "-f", path);
                AssertChecksum("80798773", "-d", path);
                AssertChecksum("1995486191", "-d", "-f", path);
                AssertChecksum("1995486191", "--forward", path, "--decimal");
            });
        }

        // file mode is a separate code path from text mode, so check -c there too
        [Fact]
        public void CastagnoliFileChecksumsMatchForEverySwitchOrder() {
            WithTempFile("123456789"u8.ToArray(), path => {
                AssertChecksum("0xE3069283", path, "-c");
                AssertChecksum("0xE3069283", "--castagnoli", path);
                AssertChecksum("3808858755", "-d", "-c", path);
                AssertChecksum("0x05440F15", "-c", path, "-f");
                AssertChecksum("88346389", "--forward", path, "--castagnoli", "--decimal");
            });
        }

        // random binary files in all four modes, checked against Microsoft's implementation.
        // the sizes around 4096 cover common buffer boundaries
        [Theory]
        [InlineData(1)]
        [InlineData(4095)]
        [InlineData(4096)]
        [InlineData(4097)]
        [InlineData(1_000_000)]
        public void FileMatchesReferenceImplementation(int size) {
            byte[] data = new byte[size];
            new Random(size).NextBytes(data);   // same seed for each size

            string Expected(Crc32ParameterSet parameters) =>
                $"0x{Crc32.HashToUInt32(parameters, data):X8}";

            WithTempFile(data, path => {
                AssertChecksum(Expected(Crc32ParameterSet.Crc32), path);
                AssertChecksum(Expected(ForwardIeee), path, "-f");
                AssertChecksum(Expected(Crc32ParameterSet.Crc32C), path, "-c");
                AssertChecksum(Expected(ForwardCastagnoli), path, "-c", "-f");
            });
        }

        [Fact]
        public void SecondInputIsRejected() {
            WithTempFile([1, 2, 3], path => {
                AssertFailure("Only one input", path, path);
                AssertFailure("Only one input", "-t", "ABC", path);
            });
        }

        [Fact]
        public void EmptyFileGivesZero() {
            string path = Path.GetTempFileName();
            try {
                AssertChecksum("0", path, "-d");
            } finally {
                File.Delete(path);
            }
        }

        // a relative file name must resolve against the current directory, not the program's folder
        [Fact]
        public void RelativePathResolvesAgainstCurrentDirectory() {
            string originalDirectory = Directory.GetCurrentDirectory();
            DirectoryInfo tempDirectory = Directory.CreateTempSubdirectory();
            try {
                Directory.SetCurrentDirectory(tempDirectory.FullName);
                File.WriteAllText("check.txt", "123456789");

                AssertChecksum("0xCBF43926", "check.txt");
            } finally {
                Directory.SetCurrentDirectory(originalDirectory);
                tempDirectory.Delete(true);
            }
        }

        [Theory]
        [InlineData("dummy.wav")]
        [InlineData("dummy.wav", "-d")]
        [InlineData("dummy.wav", "-f")]
        [InlineData("dummy.wav", "-d", "-f")]
        public void MissingFileReportsError(params string[] args) {
            AssertFailure("File 'dummy.wav' was not found.", args);
        }

        [Fact]
        public void DirectoryPathReportsError() {
            AssertFailure("is a directory", Path.GetTempPath());
        }

        [Fact]
        public void LockedFileReportsError() {
            string path = Path.GetTempFileName();
            try {
                using (new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.None)) {
                    AssertFailure("Could not read file", path);
                }
            } finally {
                File.Delete(path);
            }
        }

        [Theory]
        [InlineData("must be followed by a string", "-t")]
        [InlineData("Unrecognized switch '-a'", "-t", "ABC", "-a")]
        [InlineData("File 'a' was not found", "a", "-t", "ABC")]
        [InlineData("Only one input", "-t", "-f", "ABC")]
        [InlineData("Unrecognized switch '--bogus'", "--bogus")]
        [InlineData("Only one input", "-t", "ABC", "-t", "XYZ")]
        [InlineData("given more than once", "-t", "ABC", "-f", "-f")]
        [InlineData("given more than once", "-t", "ABC", "-d", "--decimal")]
        [InlineData("No input was given", "-f")]
        [InlineData("File 'dummy.wav' was not found", "-f", "dummy.wav")]
        [InlineData("'-c' was given more than once", "-t", "ABC", "-c", "-c")]
        [InlineData("'-c' was given more than once", "-t", "ABC", "--castagnoli", "-c")]
        [InlineData("'--CASTAGNOLI' was given more than once", "-c", "-t", "ABC", "--CASTAGNOLI")]
        [InlineData("No input was given", "-c")]
        [InlineData("No input was given", "-c", "-f", "-d")]
        [InlineData("File 'dummy.wav' was not found", "-c", "dummy.wav")]
        public void InvalidArgumentsReportError(string expectedMessage, params string[] args) {
            AssertFailure(expectedMessage, args);
        }

        [Fact]
        public void NoArgumentsShowsHelp() {
            var result = Cli();

            Assert.Equal(0, result.Code);
            Assert.Contains("Synopsis", result.Output);
            Assert.Equal("", result.Error);
        }

        [Theory]
        [InlineData("-h")]
        [InlineData("--help")]
        [InlineData("")]
        public void HelpSwitchShowsHelp(string argument) {
            var result = Cli(argument);

            Assert.Equal(0, result.Code);
            Assert.Contains("Synopsis", result.Output);
            Assert.Contains("--castagnoli or -c", result.Output);
            Assert.Equal("", result.Error);
        }
    }

}
