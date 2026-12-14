# Aspose.Page for .NET -- Agentic Examples

Verified C# examples for **[Aspose.Page for .NET](https://products.aspose.com/page/net/)**: create, edit and
convert **XPS**, **PostScript (PS)** and **EPS** documents -- brushes, gradients,
clipping, transformations, text, images, merging, conversion to PDF and images,
metadata and more. Every example was **built and executed** by the Aspose.Page
examples agent before it was published, and the repository is laid out for AI
coding agents as much as for people.

| | |
|---|---|
| Examples | **924** |
| Categories | 19 |
| Package | [`Aspose.Page` 26.9.0](https://www.nuget.org/packages/Aspose.Page) |
| Target framework | `net10.0` |
| XPS / PostScript-EPS examples | 282 / 646 |
| Last updated | 2026-12-14 |

## For AI coding agents

- **[`AGENTS.md`](./AGENTS.md)** -- repository-wide rules, verified anti-patterns and commands
- **Per-category `AGENTS.md`** -- namespaces, key APIs and a starter program for each folder
- **[`llms.txt`](./llms.txt)** (also `llm.txt`) -- a Markdown map of the repository for LLM tools
- **[`index.json`](./index.json)** -- every example with its title, description, APIs and platform;
  each category has its own `index.json` too
- **[`.well-known/agent.json`](./.well-known/agent.json)**, **[`sitemap.xml`](./sitemap.xml)** --
  agent-card and crawler discovery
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
| [Clipping](./clipping/README.md) | 25 | [AGENTS.md](./clipping/AGENTS.md) |
| [Conversion](./conversion/README.md) | 288 | [AGENTS.md](./conversion/AGENTS.md) |
| [Cropping](./cropping/README.md) | 16 | [AGENTS.md](./cropping/AGENTS.md) |
| [Documents](./documents/README.md) | 44 | [AGENTS.md](./documents/AGENTS.md) |
| [Gradients](./gradients/README.md) | 40 | [AGENTS.md](./gradients/AGENTS.md) |
| [Graphics](./graphics/README.md) | 30 | [AGENTS.md](./graphics/AGENTS.md) |
| [Hatch Patterns](./hatch-patterns/README.md) | 33 | [AGENTS.md](./hatch-patterns/AGENTS.md) |
| [Images](./images/README.md) | 56 | [AGENTS.md](./images/AGENTS.md) |
| [Merging](./merging/README.md) | 108 | [AGENTS.md](./merging/AGENTS.md) |
| [Metadata](./metadata/README.md) | 11 | [AGENTS.md](./metadata/AGENTS.md) |
| [Pages](./pages/README.md) | 29 | [AGENTS.md](./pages/AGENTS.md) |
| [Print Tickets](./print-tickets/README.md) | 25 | [AGENTS.md](./print-tickets/AGENTS.md) |
| [Resizing](./resizing/README.md) | 3 | [AGENTS.md](./resizing/AGENTS.md) |
| [Shapes](./shapes/README.md) | 29 | [AGENTS.md](./shapes/AGENTS.md) |
| [Text](./text/README.md) | 69 | [AGENTS.md](./text/AGENTS.md) |
| [Textures](./textures/README.md) | 27 | [AGENTS.md](./textures/AGENTS.md) |
| [Transformations](./transformations/README.md) | 28 | [AGENTS.md](./transformations/AGENTS.md) |
| [Transparency](./transparency/README.md) | 29 | [AGENTS.md](./transparency/AGENTS.md) |

## How the examples are verified

1. **Generated** by the Aspose.Page examples agent from a catalogue of tasks, grounded
   in the Aspose documentation (via Aspose.MCP) and in the public API surface
   reflected from the shipped `Aspose.Page.dll`, which outranks the documentation.
2. **Built and executed** with a licensed `Aspose.Page` 26.9.0 on Windows. An example
   is released only if it compiles, exits with code 0, and writes the output its task
   asks for. A `catch` that hides a failure does not count as success.
3. **Checked against its task.** A reviewer compares the code with every concrete
   promise in the task -- the operation, the inputs, counts, named types and options,
   visual effects -- and rejects placeholders, simulated work and output files written
   by hand. An example that does not do what its title says is regenerated, not
   published.
4. **Checked again on every pull request** to this repository: GitHub Actions builds and
   runs each added or changed example on Windows (without a licence, so in evaluation
   mode), and refuses a deleted or renamed example, because every path here is a
   permanent URL.

## Platform notes

- **XPS** examples run on any OS, except those that call `XpsDocument.SaveAsPdf`, which
  rasterises through GDI+. 238 of the 924 examples run on any OS.
- **PostScript/EPS** rendering in Aspose.Page uses `System.Drawing.Common` (Bitmap, Brush,
  Pen, Font), which .NET supports only on **Windows**. Those examples are marked
  *Windows* in each category's table.
- Without a licence Aspose.Page runs in **evaluation mode**: output is watermarked and a
  page or canvas accepts at most four child elements. Request a free
  [temporary licence](https://purchase.aspose.com/temporary-license) to evaluate without limits.

## Frequently asked questions

### How do I convert PostScript (PS) to PDF?

From [`conversion/psdocument-enable-convertfontstottf-save-options-save.cs`](./conversion/psdocument-enable-convertfontstottf-save-options-save.cs) (Windows): Load a PS file with PsDocument, enable ConvertFontsToTTF in save options, and save PDF output using PdfSaveOptions. 7 more examples cover the same operation.

```csharp
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string psPath = "sample.ps";
        string pdfPath = "output.pdf";

        if (!File.Exists(psPath))
        {
            string psContent = "%!PS-Adobe-3.0\n/Helvetica findfont 12 scalefont setfont\n72 720 moveto (Hello, PDF!) show\nshowpage";
            File.WriteAllText(psPath, psContent);
        }

        PsDocument document = new PsDocument(psPath);
        PdfSaveOptions options = new PdfSaveOptions();
        options.ConvertFontsToTTF = true;

        document.SaveAsPdf(pdfPath, options);
        Console.WriteLine($"Saved {pdfPath}");
    }
}
```

### How do I convert EPS to PNG or JPEG?

From [`conversion/image-resolution-150-dpi-save-rendered.cs`](./conversion/image-resolution-150-dpi-save-rendered.cs) (Windows): Load an EPS file, set image resolution to 150 DPI, and save the rendered PNG image. 5 more examples cover the same operation.

```csharp
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing.Imaging;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.eps");
        var document = new PsDocument(inputPath);

        var options = new ImageSaveOptions(ImageFormat.Png);
        options.Resolution = 150f;

        string outputDir = ".";
        string fileNameTemplate = "output.png";

        document.SaveAsImage(options, outputDir, fileNameTemplate);

        Console.WriteLine($"Saved {Path.Combine(outputDir, fileNameTemplate)}");
    }
}
```

### How do I convert XPS to PDF?

From [`conversion/draw-page-number-stamp-page-number.cs`](./conversion/draw-page-number-stamp-page-number.cs) (Windows): Draw a page‑number stamp using the page number in a BeforePageSavingEventHandler, then convert XPS to PDF and store. 30 more examples cover the same operation.

```csharp
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;
using Aspose.Page.XPS.Features.EventBasedModifications;

class Stamp : BeforePageSavingEventHandler
{
    public override void Handle(BeforeSavingEventArgs<PageAPI> args)
    {
        var page = args.ElementAPI;
        var glyph = page.AddGlyphs("Arial", 14, FontStyle.Regular, 40, 40, $"Page {args.OutputPageNumber}");
        glyph.Fill = page.CreateSolidColorBrush(Color.DarkBlue);
    }
}

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xps";
        string outputPath = "output.pdf";

        var document = new XpsDocument(inputPath);
        var options = new PdfSaveOptions();
        options.BeforePageSavingEventHandlers.Add(new Stamp());

        document.SaveAsPdf(outputPath, options);
        Console.WriteLine($"Saved {outputPath}");
    }
}
```

### How do I merge several XPS files into one?

From [`merging/merge-multiple-xps-files-documented-xps.cs`](./merging/merge-multiple-xps-files-documented-xps.cs) (Any OS): Merge multiple XPS files using the documented XPS merge method and save the combined XPS file. 6 more examples cover the same operation.

```csharp
using System;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        string doc1Path = "doc1.xps";
        string doc2Path = "doc2.xps";
        string mergedPath = "merged.xps";

        // Create first XPS document and save it
        var doc1 = new XpsDocument();
        doc1.Save(doc1Path);

        // Create second XPS document and save it
        var doc2 = new XpsDocument();
        doc2.Save(doc2Path);

        // Load the first document for merging
        var merger = new XpsDocument(doc1Path);

        // Files to merge with the first document
        string[] filesToMerge = new string[] { doc2Path };

        // Merge and save the combined XPS document
        merger.Merge(filesToMerge, mergedPath);

        Console.WriteLine($"Saved {mergedPath}");
    }
}
```

### How do I add text to an XPS document?

From [`conversion/draw-page-number-stamp-page-number.cs`](./conversion/draw-page-number-stamp-page-number.cs) (Windows): Draw a page‑number stamp using the page number in a BeforePageSavingEventHandler, then convert XPS to PDF and store. 26 more examples cover the same operation.

```csharp
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;
using Aspose.Page.XPS.Features.EventBasedModifications;

class Stamp : BeforePageSavingEventHandler
{
    public override void Handle(BeforeSavingEventArgs<PageAPI> args)
    {
        var page = args.ElementAPI;
        var glyph = page.AddGlyphs("Arial", 14, FontStyle.Regular, 40, 40, $"Page {args.OutputPageNumber}");
        glyph.Fill = page.CreateSolidColorBrush(Color.DarkBlue);
    }
}

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xps";
        string outputPath = "output.pdf";

        var document = new XpsDocument(inputPath);
        var options = new PdfSaveOptions();
        options.BeforePageSavingEventHandlers.Add(new Stamp());

        document.SaveAsPdf(outputPath, options);
        Console.WriteLine($"Saved {outputPath}");
    }
}
```

### How do I convert an image to EPS?

From [`conversion/convert-jpg-eps-only-string-parameters.cs`](./conversion/convert-jpg-eps-only-string-parameters.cs) (Windows): Convert JPG to EPS using only string parameters while applying default PsSaveOptions. 144 more examples cover the same operation.

```csharp
using System;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.jpg";
        string outputPath = "output.eps";
        var options = new PsSaveOptions();
        PsDocument.SaveImageAsEps(inputPath, outputPath, options);
        Console.WriteLine($"Saved {outputPath}");
    }
}
```

### How do I read XMP metadata from an EPS file?

From [`conversion/open-jpg-file-convert-eps-reopen.cs`](./conversion/open-jpg-file-convert-eps-reopen.cs) (Windows): Open a JPG file, convert to EPS, then reopen the EPS to edit its XMP metadata and save. 15 more examples cover the same operation.

```csharp
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        string jpgPath = "data/sample.jpg";
        string epsPath = "converted.eps";
        string epsWithXmpPath = "with-xmp.eps";

        // Convert JPG to EPS
        PsDocument.SaveImageAsEps(jpgPath, epsPath, new PsSaveOptions());

        // Open the EPS, edit XMP metadata, and save to a new file
        using (FileStream input = new FileStream(epsPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument epsDoc = new PsDocument(input);
            XmpMetadata xmp = epsDoc.GetXmpMetadata();

            // Modify metadata
            xmp["dc:title"] = new XmpValue("Converted image");
            xmp["dc:creator"] = new XmpValue("MyApp");

            using (FileStream output = new FileStream(epsWithXmpPath, FileMode.Create, FileAccess.Write))
            {
                epsDoc.Save(output);
            }
        }

        Console.WriteLine($"Saved {epsWithXmpPath}");
    }
}
```

### Is each file a complete program?

Yes. Each `.cs` file is a self-contained console
application with `class Program` and `static void Main`, and needs only the
`Aspose.Page` NuGet package.

### Which version do the examples target?

`Aspose.Page` 26.9.0 on `net10.0`. Every
example was verified against exactly that version.

### Where do input files come from?

From [`data/`](./data/): raster images in five formats, PNG and TIFF with an alpha
channel, two-page XPS documents, multi-page PostScript and EPS files. Examples read
them by the relative path `data/sample.<ext>`; everything else creates its input in
code.

### Can AI coding agents use this repository?

Yes. Point Claude, Copilot, Cursor or Codex at it: the root and per-category
[`AGENTS.md`](./AGENTS.md) files carry the conventions and verified anti-patterns,
[`llms.txt`](./llms.txt) maps the repository, and [`index.json`](./index.json) plus a
per-category `index.json` list every example with its APIs.

### Can I contribute?

Yes, see [CONTRIBUTING.md](./CONTRIBUTING.md). Most of this repository
is regenerated by the agent, so read that first. Report a problem with an example or
ask for a new one through the [issue templates](https://github.com/aspose-page/agentic-net-examples/issues/new/choose).

## Code patterns

### Open an XPS document, add text, save it

```csharp
using System.Drawing;
using Aspose.Page.XPS;

var document = new XpsDocument("data/sample.xps");
document.AddGlyphs("Arial", 18f, FontStyle.Regular, 60f, 600f, "Added with Aspose.Page");
document.Save("output.xps");
```

### Convert PostScript to PDF

```csharp
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

var document = new PsDocument("data/sample.ps");
document.SaveAsPdf("output.pdf", new PdfSaveOptions());
```

### Apply a licence (removes the evaluation limits)

```csharp
new Aspose.Page.License().SetLicense("Aspose.Page.lic");
```

### Things that trip people up

- Namespaces are `Aspose.Page.XPS` and `Aspose.Page.EPS`, in capitals.
- Save options live in device namespaces: `Aspose.Page.EPS.Device.PdfSaveOptions` for
  PostScript, `Aspose.Page.XPS.Presentation.Pdf.PdfSaveOptions` for XPS.
- `PdfDevice` appears in older documentation but does not exist in this package.
- See [`AGENTS.md`](./AGENTS.md) for the full list of verified anti-patterns.

## Agentic .NET ecosystem

Other Aspose products with agentic, verified example repositories:

| Product | Repository | Focus |
|---|---|---|
| Aspose.PDF | [aspose-pdf/agentic-net-examples](https://github.com/aspose-pdf/agentic-net-examples) | PDF creation, conversion, editing, forms |
| Aspose.Words | [aspose-words/agentic-net-examples](https://github.com/aspose-words/agentic-net-examples) | Word documents, mail merge, conversion |
| Aspose.Cells | [aspose-cells/agentic-net-examples](https://github.com/aspose-cells/agentic-net-examples) | Excel workbooks, formulas, charts |
| Aspose.Slides | [aspose-slides/agentic-net-examples](https://github.com/aspose-slides/agentic-net-examples) | PowerPoint presentations |
| Aspose.Email | [aspose-email/agentic-net-examples](https://github.com/aspose-email/agentic-net-examples) | Email messages, Outlook formats |
| Aspose.BarCode | [aspose-barcode/agentic-net-examples](https://github.com/aspose-barcode/agentic-net-examples) | Barcode generation and recognition |
| Aspose.HTML | [aspose-html/agentic-net-examples](https://github.com/aspose-html/agentic-net-examples) | HTML parsing, rendering, conversion |
| Aspose.Imaging | [aspose-imaging/agentic-net-examples](https://github.com/aspose-imaging/agentic-net-examples) | Raster and vector images |
| Aspose.SVG | [aspose-svg/agentic-net-examples](https://github.com/aspose-svg/agentic-net-examples) | SVG documents and conversion |
| Aspose.Diagram | [aspose-diagram/agentic-net-examples](https://github.com/aspose-diagram/agentic-net-examples) | Visio diagrams |
| Aspose.CAD | [aspose-cad/agentic-net-examples](https://github.com/aspose-cad/agentic-net-examples) | DWG, DXF and other CAD drawings |
| Aspose.ZIP | [aspose-zip/agentic-net-examples](https://github.com/aspose-zip/agentic-net-examples) | ZIP, 7z, TAR and other archives |

## Resources

**Documentation** -- [Aspose.Page for .NET documentation](https://docs.aspose.com/page/net/) ·
[API reference](https://reference.aspose.com/page/net/) · [Release notes](https://releases.aspose.com/page/net/release-notes/)

**Downloads** -- [NuGet package](https://www.nuget.org/packages/Aspose.Page) (`dotnet add package Aspose.Page`) ·
[Direct downloads](https://releases.aspose.com/page/net/)

**Community and support** -- [Support forum](https://forum.aspose.com/c/page/) · [Blog](https://blog.aspose.com/categories/aspose.page-product-family/) ·
[Issues](https://github.com/aspose-page/agentic-net-examples/issues)

**Licensing** -- [Product page](https://products.aspose.com/page/net/) · [Temporary licence](https://purchase.aspose.com/temporary-license)

**This programme** -- [Live metrics for the agentic examples](https://metrics.aspose.com/agents/sections/examples)

## License

The examples are released under the [MIT License](./LICENSE). Aspose.Page itself is a
commercial product; see the [product page](https://products.aspose.com/page/net/) for licensing.

---

*Generated by the Aspose.Page examples agent from the 924 published examples on
2026-12-14. Every number above is a count of files in this repository.*
