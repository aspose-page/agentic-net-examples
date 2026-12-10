# Aspose.Page for .NET -- Agentic Examples

Verified C# examples for **[Aspose.Page for .NET](https://products.aspose.com/page/net/)**: create, edit and
convert **XPS**, **PostScript (PS)** and **EPS** documents -- brushes, gradients,
clipping, transformations, text, images, merging, conversion to PDF and images,
metadata and more. Every example was **built and executed** by the Aspose.Page
examples agent before it was published, and the repository is laid out for AI
coding agents as much as for people.

| | |
|---|---|
| Examples | **798** |
| Categories | 19 |
| Package | [`Aspose.Page` 26.9.0](https://www.nuget.org/packages/Aspose.Page) |
| Target framework | `net10.0` |
| XPS / PostScript-EPS examples | 248 / 554 |
| Last updated | 2026-12-10 |

## For AI coding agents

- **[`AGENTS.md`](./AGENTS.md)** -- repository-wide rules, verified anti-patterns and commands
- **Per-category `AGENTS.md`** -- namespaces, key APIs and a starter program for each folder
- **[`llms.txt`](./llms.txt)** -- a plain-Markdown map of the repository for LLM tools
- **[`index.json`](./index.json)** -- every example with its title, description, APIs and platform
- **[`examples-index.md`](./examples-index.md)** -- examples by task, with common search phrases
- **[`search-index.json`](./search-index.json)**, **[`readiness.json`](./readiness.json)** --
  discovery metadata

## Quick start

```bash
dotnet new console -n PageExample
cd PageExample
dotnet add package Aspose.Page --version 26.9.0
# Replace Program.cs with any example from this repository, then:
dotnet run
```

Examples that read an input file use the samples in [`data/`](./data/) by the
relative path `data/sample.<ext>`; copy that folder next to the project first.

## Categories

| Category | Examples | Agent guide |
|---|---|---|
| [Brushes](./brushes/README.md) | 34 | [AGENTS.md](./brushes/AGENTS.md) |
| [Clipping](./clipping/README.md) | 28 | [AGENTS.md](./clipping/AGENTS.md) |
| [Conversion](./conversion/README.md) | 227 | [AGENTS.md](./conversion/AGENTS.md) |
| [Cropping](./cropping/README.md) | 16 | [AGENTS.md](./cropping/AGENTS.md) |
| [Documents](./documents/README.md) | 44 | [AGENTS.md](./documents/AGENTS.md) |
| [Gradients](./gradients/README.md) | 34 | [AGENTS.md](./gradients/AGENTS.md) |
| [Graphics](./graphics/README.md) | 30 | [AGENTS.md](./graphics/AGENTS.md) |
| [Hatch Patterns](./hatch-patterns/README.md) | 32 | [AGENTS.md](./hatch-patterns/AGENTS.md) |
| [Images](./images/README.md) | 54 | [AGENTS.md](./images/AGENTS.md) |
| [Merging](./merging/README.md) | 67 | [AGENTS.md](./merging/AGENTS.md) |
| [Metadata](./metadata/README.md) | 11 | [AGENTS.md](./metadata/AGENTS.md) |
| [Pages](./pages/README.md) | 29 | [AGENTS.md](./pages/AGENTS.md) |
| [Print Tickets](./print-tickets/README.md) | 4 | [AGENTS.md](./print-tickets/AGENTS.md) |
| [Resizing](./resizing/README.md) | 3 | [AGENTS.md](./resizing/AGENTS.md) |
| [Shapes](./shapes/README.md) | 27 | [AGENTS.md](./shapes/AGENTS.md) |
| [Text](./text/README.md) | 70 | [AGENTS.md](./text/AGENTS.md) |
| [Textures](./textures/README.md) | 28 | [AGENTS.md](./textures/AGENTS.md) |
| [Transformations](./transformations/README.md) | 30 | [AGENTS.md](./transformations/AGENTS.md) |
| [Transparency](./transparency/README.md) | 30 | [AGENTS.md](./transparency/AGENTS.md) |

## How the examples are verified

1. **Generated** by the Aspose.Page examples agent from a catalogue of tasks, grounded
   in the Aspose documentation (via Aspose.MCP) and in the public API surface
   reflected from the shipped `Aspose.Page.dll`, which outranks the documentation.
2. **Built and executed** with a licensed `Aspose.Page` 26.9.0 on Windows. An example
   is released only if it compiles, exits with code 0, and writes the output its task
   asks for. A `catch` that hides a failure does not count as success.
3. **Checked again on every pull request** to this repository: GitHub Actions builds and
   runs each added or changed example on Windows, and refuses a deleted or renamed
   example, because every path here is a permanent URL.

## Platform notes

- **XPS** examples run on any OS, except those that call `XpsDocument.SaveAsPdf`, which
  rasterises through GDI+. 219 of the 798 examples run on any OS.
- **PostScript/EPS** rendering in Aspose.Page uses `System.Drawing.Common` (Bitmap, Brush,
  Pen, Font), which .NET supports only on **Windows**. Those examples are marked
  *Windows* in each category's table.
- Without a licence Aspose.Page runs in **evaluation mode**: output is watermarked and a
  page or canvas accepts at most four child elements. Request a free
  [temporary licence](https://purchase.aspose.com/temporary-license) to evaluate without limits.

## FAQ

**Is each file a complete program?** Yes. Each `.cs` file is a self-contained console
application with `class Program` and `static void Main`, and needs only the
`Aspose.Page` NuGet package.

**Which version do the examples target?** `Aspose.Page` 26.9.0 on `net10.0`. Every
example was verified against exactly that version.

**Where do input files come from?** Examples that need an input image read it from
[`data/`](./data/); everything else creates its input in code.

**Can I contribute?** Yes, see [CONTRIBUTING.md](./CONTRIBUTING.md). Most of this repository
is regenerated by the agent, so read that first.

## Resources

- [Documentation](https://docs.aspose.com/page/net/) · [API reference](https://reference.aspose.com/page/net/) · [Product page](https://products.aspose.com/page/net/)
- [NuGet package](https://www.nuget.org/packages/Aspose.Page) · [Support forum](https://forum.aspose.com/c/page/)
- [Live metrics for the agentic examples programme](https://metrics.aspose.com/agents/sections/examples)

## License

The examples are released under the [MIT License](./LICENSE). Aspose.Page itself is a
commercial product; see the [product page](https://products.aspose.com/page/net/) for licensing.
