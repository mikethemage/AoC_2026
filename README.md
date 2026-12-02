# AoC_2026

Advent of Code 2026 solutions in C# on .NET 11, with one console project per day.

## Project structure

```
AoC_2026/
├── AoC_2026.slnx                 Solution containing the day projects
├── README.md                     This guide
├── .gitignore                    Standard .NET ignores, plus puzzle inputs
├── AoC_2026_Day1/                One day's project (generated from the template)
│   ├── AoC_2026_Day1.csproj
│   ├── Program.cs                Argument handling and file loading
│   ├── Solution.cs               Puzzle logic: Part1 and Part2
│   ├── sample.txt                Example data from the puzzle description
│   ├── input.txt                 Your puzzle input (ignored by git)
│   └── Properties/
│       └── launchSettings.json   Run profiles
└── templates/
    └── AoCDay/                   Source of the `aocday` template
        ├── .template.config/
        │   └── template.json     Template name and parameters
        ├── AoCDayTemplate.csproj
        ├── Program.cs
        ├── Solution.cs
        ├── sample.txt            Empty placeholder
        ├── input.txt             Empty placeholder
        └── Properties/
            └── launchSettings.json
```

The template project is not part of the solution.

## Solving a day

1. Paste the puzzle's example into `sample.txt`.
2. Paste your puzzle input into `input.txt`.
3. Write `Part1` and `Part2` in `Solution.cs`. Each receives the file as an array of lines and returns the answer as a string. Convert numeric answers with `ToString()`.

If the puzzle gives several examples, add more files named `sample*.txt` (for example `sample2.txt`) to the day's folder. Sample runs use every one, in name order, and label each result with its file name.

If a part has its own example, add `samplePart1.txt` and/or `samplePart2.txt` (or `samplePart1*.txt` / `samplePart2*.txt` for several). Sample runs of that part then use those in place of the general samples; a part with no such files falls back to `sample*.txt`.

All `.txt` files in a day's folder are copied to the build output, and the program reads them from there. Build again after editing one (`dotnet run` does this for you).

## Running

From this folder:

```powershell
dotnet run --project AoC_2026_Day1 -- [sample|input] [1|2|both]
```

| Command ending      | Data         | Parts |
|---------------------|--------------|-------|
| `-- sample 1`       | `sample.txt` | 1     |
| `-- sample 2`       | `sample.txt` | 2     |
| `-- sample both`    | `sample.txt` | 1, 2  |
| `-- input 1`        | `input.txt`  | 1     |
| `-- input 2`        | `input.txt`  | 2     |
| `-- input both`     | `input.txt`  | 1, 2  |

Without arguments the program runs `sample both`. An unrecognised argument prints the usage line and exits with code 1, as does a missing data file.

In Visual Studio, set the day as the startup project and pick a profile, such as **Sample - Part 1** or **Input - Both**, from the run button's dropdown.

## Adding a new day

Install the template once on each machine:

```powershell
dotnet new install .\templates\AoCDay
```

Then, for each day:

```powershell
dotnet new aocday -n AoC_2026_Day2 --day 2
dotnet sln add AoC_2026_Day2
```

`-n` sets the folder, project and namespace name. `--day` (required) sets the day number shown in the output.

## Changing the template

Edit the files in `templates/AoCDay`. Changes apply to days created afterwards, not to existing ones. If a new day does not reflect an edit, reinstall:

```powershell
dotnet new install .\templates\AoCDay --force
```

To remove the template, pass the folder's full path:

```powershell
dotnet new uninstall (Resolve-Path .\templates\AoCDay).Path
```

## Code conventions

- File-scoped namespaces
- An explicit `Program.Main`, with no top-level statements
- Target framework `net11.0`, with nullable reference types and implicit usings enabled

## Puzzle inputs and git

Advent of Code asks that puzzle inputs not be redistributed, so `input.txt` is ignored. The template's empty placeholder is the one exception. After a fresh clone, create `input.txt` in each existing day's folder and paste your input into it.
