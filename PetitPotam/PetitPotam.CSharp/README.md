# PetitPotam C# (.NET 4.7.2)

C# port of [PetitPotam](https://github.com/topotam/PetitPotam) (EFS RPC coercion). Same usage and behavior as the original C++ version.

## Build

- **Visual Studio**: Open `PetitPotam.sln` (in the parent folder). Build the solution. The C# project depends on the native stub project; the stub DLL is output to `PetitPotam.CSharp\bin\Debug\` (or `Release\`).
- **C# only** (after stub was built once): `dotnet build PetitPotam.CSharp.csproj -c Debug`. Ensure `PetitPotam.EfsStub.dll` is present in the output folder (copy from a full solution build if needed).

## Run

```
PetitPotam.exe <captureServerIP> <targetServerIP> <EFS-API-to-use>
```

Example: `PetitPotam.exe 192.168.1.100 192.168.1.50 1`

The executable is 32-bit (x86) and requires `PetitPotam.EfsStub.dll` in the same directory.

## Requirements

- .NET Framework 4.7.2
- Windows (uses Windows RPC and EFS RPC)
