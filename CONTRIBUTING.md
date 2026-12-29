# Contributing

Thank you for helping improve the Aspose.Page for .NET examples.

This repository is **mostly generated** by the Aspose.Page examples agent. The
agent writes the `.cs` examples, the root and per-category `README.md` and
`AGENTS.md`, `llms.txt`, `index.json`, `examples-index.md`, `search-index.json`
and `readiness.json`. Hand edits to those generated files are overwritten at the
next release, so please change examples rather than generated documentation.

## Adding or fixing one example

1. **Pick the category folder** that matches the API the example exercises
   (kebab-case, for example `brushes/`).
2. **Write one self-contained `.cs` file**: `class Program` with
   `static void Main`, only the `Aspose.Page` package, kebab-case filename.
3. **Start with the header** every example carries:

   ```csharp
   // Title: Paint a path with a solid colour brush
   // Description: Create an XPS document, fill a rectangle path with a solid brush, and save it.
   // Category: Brushes
   // Tags: aspose-page, dotnet, csharp, brushes, xps
   ```

4. **Follow [AGENTS.md](./AGENTS.md)**: its rules and anti-patterns come from
   real build and runtime failures.
5. **Build and run it locally** against the version in `index.json`:

   ```bash
   dotnet new console -n Check && cd Check
   dotnet add package Aspose.Page --version 26.10.0
   # copy your file over Program.cs, and data/ next to it if it reads a sample
   dotnet run
   ```

   It must exit with code 0, print a confirmation line, and write the output its
   task describes. Do not set a licence in the example.

## Pull requests

- Open the pull request against the release branch (named after the package
  version, for example `26.10.0`), not `main`.
- CI builds **and runs** every added or changed example on Windows. A failing
  example blocks the merge.
- **Never rename or delete an existing example.** Every path is a published URL;
  CI refuses deletions unless a maintainer adds the `allow-delete` label.
- Fill in the [pull request template](./.github/pull_request_template.md).

## Requesting an example

Use the **Request a new example** issue template. Accepted requests are queued
for the next generation run.

## Code of conduct

By participating you agree to the [Code of Conduct](./CODE_OF_CONDUCT.md).
