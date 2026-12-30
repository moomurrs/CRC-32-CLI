# CRC-32 CLI ![GitHub Actions Workflow Status](https://img.shields.io/github/actions/workflow/status/moomurrs/CRC-32-CLI/build.yml?branch=master&style=flat&logo=github&label=build%20status) ![GitHub Actions Workflow Status](https://img.shields.io/github/actions/workflow/status/moomurrs/CRC-32-CLI/test.yml?branch=master&style=flat&logo=github&label=test%20suite)


Compute CRC-32 checksum forwards and backwards

## Background
Files can be corrupted in transit or in storage (an interrupted download, a failing disk, a noisy link). Comparing a file's checksum against its known value reveals such accidental changes.

Cyclic Redundancy Check (CRC) is one family of checksums, with many variants developed over the decades. This project implements the [IEEE CRC-32](https://en.wikipedia.org/wiki/Cyclic_redundancy_check) (the divisor is fixed to specification).

Regardless of the divisor, CRC can be calculated forwards (MSB -> LSB) or backwards (LSB -> MSB). Most common application is the "reverse" direction (which is the default for this program).

This project uses C# to implement CRC-32 supporting both text input and file input, calculating either forward and reverse CRC.

A test suite is provided to ensure correct implementation.

See the manual page below to get started.

## Build and run

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). Run these from the repository root.

```
git clone https://github.com/moomurrs/CRC-32-CLI.git
cd CRC-32-CLI
dotnet build -c Release
dotnet test -c Release
```

The build places the `CRC-32` executable in `CRC-32-CLI/bin/Release/net10.0/`. You can also run it through `dotnet run`, putting the program's arguments after `--`:

```
$ dotnet run --project CRC-32-CLI -c Release -- --text "123456789"
0xCBF43926

$ dotnet run --project CRC-32-CLI -c Release -- --text "123456789" --forward
0xFC891918

$ dotnet run --project CRC-32-CLI -c Release -- --text "123456789" --decimal
3421780262

$ dotnet run --project CRC-32-CLI -c Release -- TestSuiteCRC32/46_Olympus.wav
0x9BB5E842

$ dotnet run --project CRC-32-CLI -c Release -- missing.bin
Error: File 'missing.bin' was not found.
Run 'CRC-32 --help' for usage.
```

The exit code is `0` on success and `1` on any error.

## Synopsis

CRC-32 <FILE_INPUT> [-][SWITCH] <STRING_INPUT>

## Description

A commandline interface for generating IEEE CRC-32 on a given file or string.

## Switches

### --text or -t

    Compute checksum on a string input.
    Default is file-mode if this switch is NOT specified.

### --forward or -f

    Compute the check using a forward divisor.
    Default is reverse divisor if this switch is NOT specified.

### --decimal or -d

    Output the checksum in decimal format.
    Default is hexadecimal if this switch is NOT specified.

## Examples

### Example 1

`CRC-32 -t "ABC"`

Compute the checksum on string "ABC" using the default reverse divisor.
Show the checksum in default hexadecimal.

### Example 2
`CRC-32 file.mp3 -f`

Compute the checksum on file "file.mp3" using the forward divisor.
Show the checksum in default hexadecimal.

### Example 3
`CRC-32 -t "ABC" -f -d`

Compute the checksum on string "ABC" using the forward divisor.
Show the checksum in decimal.


## References:
- https://fuchsia.googlesource.com/third_party/wuffs/+/HEAD/std/crc32/README.md
- https://emn178.github.io/online-tools/crc/
- https://crccalc.com/
- Test music file provided by [Ross Bugden](https://www.youtube.com/watch?v=BnmglWHoVrk) (for test suite)
