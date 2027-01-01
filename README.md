# CRC-32 CLI ![GitHub Actions Workflow Status](https://img.shields.io/github/actions/workflow/status/moomurrs/CRC-32-CLI/build.yml?branch=main&style=flat&logo=github&label=build%20status) ![GitHub Actions Workflow Status](https://img.shields.io/github/actions/workflow/status/moomurrs/CRC-32-CLI/test.yml?branch=main&style=flat&logo=github&label=test%20suite)

A C# command-line tool that computes CRC-32 checksums of files and text.

```
$ CRC-32 --text "123456789"
0xCBF43926
```

## Highlights

- **CRC implemented from scratch** using a 256-entry lookup table, with no CRC library in the application.
- **Four variants**, combining two polynomials (IEEE and Castagnoli) with two bit orders.
- **Streams files** instead of loading them into memory.
- **Tested against a reference:** xUnit tests include random binary files checked against Microsoft's `System.IO.Hashing`.
- **Continuous integration** with GitHub Actions: warnings are treated as errors in the build, and tests run on Linux and Windows.
- **Script friendly:** errors go to standard error, and the exit code reports success or failure.

## Background

Files can be corrupted in transit or in storage (an interrupted download, a failing disk, a noisy link). Comparing a file's checksum against its known value reveals such accidental changes.

[Cyclic Redundancy Check](https://en.wikipedia.org/wiki/Cyclic_redundancy_check) (CRC) is one family of checksums. A CRC variant is defined partly by its polynomial (the divisor) and by the order in which it processes the bits of each byte:

- **Reverse** (LSB to MSB) is the most common order, and the default here.
- **Forward** (MSB to LSB) is selected with `--forward`.

## Usage

```
CRC-32 [switches] <file>
CRC-32 [switches] --text "<string>"
```

| Switch | Effect | Default |
|---|---|---|
| `-t`, `--text <string>` | Checksum the given string (as UTF-8) | Input is a file path |
| `-c`, `--castagnoli` | Use the Castagnoli polynomial | IEEE polynomial |
| `-f`, `--forward` | Use the forward bit order | Reverse bit order |
| `-d`, `--decimal` | Print the checksum in decimal | Hexadecimal |
| `-h`, `--help` | Show the manual page (also shown when no arguments are given) | |

Switches can be given in any order.

### Variants

| Switches | Variant | Checksum of `123456789` |
|---|---|---|
| none | CRC-32/ISO-HDLC (used by gzip and zip) | `0xCBF43926` |
| `-f` | CRC-32/BZIP2 | `0xFC891918` |
| `-c` | CRC-32C (used by iSCSI, ext4 and Btrfs) | `0xE3069283` |
| `-c -f` | Forward Castagnoli (not a standard variant) | `0x05440F15` |

## Build and run

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```
git clone https://github.com/moomurrs/CRC-32-CLI.git
cd CRC-32-CLI
dotnet build -c Release
dotnet test -c Release
```

The build places the `CRC-32` executable in `CRC-32-CLI/bin/Release/net10.0/`. You can also run it from the repository root through `dotnet run`, putting the program's arguments after `--`:

```
$ dotnet run --project CRC-32-CLI -c Release -- --text "123456789"
0xCBF43926

$ dotnet run --project CRC-32-CLI -c Release -- --text "123456789" --castagnoli
0xE3069283

$ dotnet run --project CRC-32-CLI -c Release -- --text "123456789" --decimal
3421780262

$ dotnet run --project CRC-32-CLI -c Release -- missing.bin
Error: File 'missing.bin' was not found.
Run 'CRC-32 --help' for usage.
```

The exit code is `0` on success and `1` on any error.

## References

- [CRC-32 notes from the Wuffs project](https://fuchsia.googlesource.com/third_party/wuffs/+/HEAD/std/crc32/README.md)
- [Online CRC tools](https://emn178.github.io/online-tools/crc/)

## License

Licensed under the [Apache License 2.0](LICENSE.txt).
