# slngen

`slngen` is a CLI tool that generates a Visual Studio `.slnx` solution file  
by scanning all `.csproj` files in a directory and mapping them into solution folders
that mirror the physical folder structure.

---

## Usage

Generate a solution from the current directory:

```bash
slngen gen
