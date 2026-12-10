---
name: aspose-page-examples
description: Verified C# examples for Aspose.Page for .NET (XPS, PostScript, EPS)
language: csharp
framework: net10.0
package: Aspose.Page 26.9.0
---

# Aspose.Page for .NET Examples -- Agent Guide

## Persona

You are a C# developer working with **Aspose.Page for .NET** 26.9.0 to create, edit and
convert XPS, PostScript and EPS documents. In this repository:

- Each `.cs` file is a **standalone console application** (`class Program`,
  `static void Main`). Do not turn examples into a multi-file project.
- Every example must **build and run** with only the `Aspose.Page` package.
- Follow the rules and anti-patterns below. Each one comes from a failure the
  generator actually hit, not from guesswork.

## Repository overview

**798** examples in **19** categories (as of 2026-12-10).

| Category | Examples | API families |
|---|---|---|
| [brushes](./brushes/AGENTS.md) | 34 | XPS 34 |
| [clipping](./clipping/AGENTS.md) | 28 | PostScript/EPS 26, XPS 2 |
| [conversion](./conversion/AGENTS.md) | 227 | PostScript/EPS 194, XPS 31, XPS + PostScript/EPS 2 |
| [cropping](./cropping/AGENTS.md) | 16 | PostScript/EPS 16 |
| [documents](./documents/AGENTS.md) | 44 | PostScript/EPS 42, XPS 2 |
| [gradients](./gradients/AGENTS.md) | 34 | XPS 18, PostScript/EPS 16 |
| [graphics](./graphics/AGENTS.md) | 30 | XPS 30 |
| [hatch-patterns](./hatch-patterns/AGENTS.md) | 32 | PostScript/EPS 32 |
| [images](./images/AGENTS.md) | 54 | XPS 34, PostScript/EPS 20 |
| [merging](./merging/AGENTS.md) | 67 | PostScript/EPS 49, XPS 18 |
| [metadata](./metadata/AGENTS.md) | 11 | PostScript/EPS 10, XPS + PostScript/EPS 1 |
| [pages](./pages/AGENTS.md) | 29 | PostScript/EPS 19, XPS 10 |
| [print-tickets](./print-tickets/AGENTS.md) | 4 | XPS 4 |
| [resizing](./resizing/AGENTS.md) | 3 | PostScript/EPS 3 |
| [shapes](./shapes/AGENTS.md) | 27 | PostScript/EPS 27 |
| [text](./text/AGENTS.md) | 70 | XPS 39, PostScript/EPS 30, XPS + PostScript/EPS 1 |
| [textures](./textures/AGENTS.md) | 28 | PostScript/EPS 28 |
| [transformations](./transformations/AGENTS.md) | 30 | PostScript/EPS 23, XPS 7 |
| [transparency](./transparency/AGENTS.md) | 30 | PostScript/EPS 15, XPS 15 |

## Command reference

```bash
dotnet new console -n PageExample
cd PageExample
dotnet add package Aspose.Page --version 26.9.0
# Replace Program.cs with any example from this repository, then:
dotnet run
```

Examples that read an input file use the samples in [`data/`](./data/) by the
relative path `data/sample.<ext>`; copy that folder next to the project first.

## API orientation

- **XPS** lives in `Aspose.Page.XPS` and `Aspose.Page.XPS.XpsModel`. Start from
  `new XpsDocument()`. Most XPS objects (`XpsSolidColorBrush`, `XpsPathGeometry`,
  `XpsCanvas`, colours) have **no public constructor**: create them with factory
  methods on `XpsDocument` (`CreateSolidColorBrush`, `CreatePathGeometry`,
  `CreateCanvas`, `CreateColor`, ...).
- `document.Utils` holds exactly eight shape helpers (`CreateRectangle`, `CreateEllipse`,
  `CreateCircle`, `CreateRegularInscribedNGon`, `CreateRegularCircumscribedNGon`,
  `CreatePieSlice`, `CreateCircularSegment`, `CreateImage`). Every other factory is on
  `XpsDocument` itself.
- **PostScript/EPS** lives in `Aspose.Page.EPS`, with save options in
  `Aspose.Page.EPS.Device` and XMP metadata in `Aspose.Page.EPS.XMP`. `PsDocument` is not
  `IDisposable`.
- **Trust the assembly over the documentation.** Some published Aspose pages show types
  that do not exist in 26.9.0 (for example `PdfDevice`; use `SaveAsPdf`).

## Boundaries

### Always

- Keep each example one self-contained console program: `class Program` with
  `static void Main`, and no NuGet package other than `Aspose.Page`.
- Read input files from `data/sample.<ext>`; never embed a file's bytes in code.
- Write output beside the program with a relative path, and save only the format
  the task asks for.
- Print one confirmation line, after the work has actually succeeded.
- Let a failure of the operation propagate: a `catch` that only logs makes a broken
  example exit 0. Catch only when handling the error is the point of the example.
- Use the factory methods on `XpsDocument` for XPS objects, and `SaveAsPdf` /
  `SaveImageAsEps` for conversions.

### Ask first

- Adding a NuGet package other than `Aspose.Page`.
- Creating a multi-file project, or changing the CI workflow in `.github/`.
- Renaming or deleting an example: every path is a published URL.

### Never

- Never set a licence inside an example. Applications apply their own licence once, at
  start-up; the examples stay licence-neutral.
- Never call `XpsDocument.SaveAsPdf` unless the task asks for PDF: it needs Windows.
- Never use `System.Drawing.Graphics` or printing. `System.Drawing.Common` types are used
  only where an Aspose.Page member takes them.
- Never edit the generated `README.md`, `AGENTS.md`, `llms.txt` or `*index*.json` files by
  hand; they are regenerated with every release.

## Common mistakes (anti-patterns)

Each pair below is a mistake that really broke a build or a run, with the fix.

### PdfDevice does not exist in Aspose.Page 26.9.0 despite appearing in the official document…

PdfDevice does not exist in Aspose.Page 26.9.0 despite appearing in the official documentation.

```csharp
// WRONG
new Aspose.Page.EPS.Device.PdfDevice(stream); document.Save(device, options);
```

```csharp
// CORRECT
document.SaveAsPdf(outputPath, new PdfSaveOptions());
```

### Namespace casing is EPS and XPS in capitals, never Eps or Xps

Namespace casing is EPS and XPS in capitals, never Eps or Xps.

```csharp
// WRONG
using Aspose.Page.Eps; using Aspose.Page.Xps;
```

```csharp
// CORRECT
using Aspose.Page.EPS; using Aspose.Page.XPS;
```

### The System.Drawing primitives are required by Aspose.Page and are safe on every platform

The System.Drawing primitives are required by Aspose.Page and are safe on every platform. System.Drawing.Common is Windows-only: use its types (Bitmap, Brush, HatchBrush, LinearGradientBrush, TextureBrush, Pen, Font, GraphicsPath, Matrix) only where an Aspose.Page member takes them, and never draw with Graphics.

```csharp
// WRONG
Graphics.FromImage(bitmap); drawing the picture with GDI+ and saving it instead of using Aspose.Page;
```

```csharp
// CORRECT
using System.Drawing; document.CreateSolidColorBrush(Color.Red); document.CreatePathFigure(new PointF(0, 0), points, true); psDocument.SetPaint(new HatchBrush(HatchStyle.Cross, Color.Red, Color.White)); psDocument.DrawImage(new Bitmap("input.png"));
```

### Save only the format the task asks for

Save only the format the task asks for. An extra export is work nobody requested, and XpsDocument.SaveAsPdf rasterises through Windows-only GDI+, so an unasked-for PDF turns a working example into a crash off Windows.

```csharp
// WRONG
document.Save("output.xps"); document.SaveAsPdf("output.pdf", options); when no PDF was asked for;
```

```csharp
// CORRECT
document.Save("output.xps"); when the task says save XPS output;
```

### Save options live in a Device namespace, not beside the document type

Save options live in a Device namespace, not beside the document type.

```csharp
// WRONG
new Aspose.Page.EPS.PdfSaveOptions();
```

```csharp
// CORRECT
using Aspose.Page.EPS.Device; new PdfSaveOptions();
```

### Read image inputs from the provided samples in the data folder; never embed a file's byte…

Read image inputs from the provided samples in the data folder; never embed a file's bytes in code. A small text input such as EPS that is not provided may be written first.

```csharp
// WRONG
byte[] tiff = Convert.FromBase64String("SUkqAAgAAAA..."); File.WriteAllBytes("input.tif", tiff);
```

```csharp
// CORRECT
PsDocument.SaveImageAsEps("data/sample.tif", "output.eps", new PsSaveOptions());
```

### Write output beside the program using a relative path

Write output beside the program using a relative path.

```csharp
// WRONG
document.SaveAsPdf(@"C:\temp\output.pdf", options);
```

```csharp
// CORRECT
document.SaveAsPdf("output.pdf", options);
```

### Print one confirmation line to stdout so a successful run is observable

Print one confirmation line to stdout so a successful run is observable.

```csharp
// WRONG
a program that produces no output;
```

```csharp
// CORRECT
Console.WriteLine($"Saved {path}");
```

### Catch only where handling the error is itself the task, and rethrow after reporting other…

Catch only where handling the error is itself the task, and rethrow after reporting otherwise.

```csharp
// WRONG
try { document.Save("output.xps"); } catch (Exception ex) { Console.WriteLine(ex.Message); }
```

```csharp
// CORRECT
catch (Exception ex) { Console.WriteLine(ex.Message); throw; }
```

### The entry point is class Program with static void Main, not top-level statements

The entry point is class Program with static void Main, not top-level statements.

```csharp
// WRONG
using Aspose.Page.XPS; var document = new XpsDocument();
```

```csharp
// CORRECT
using Aspose.Page.XPS; class Program { static void Main() { var document = new XpsDocument(); } }
```

### Never print a success message the run has not earned

Never print a success message the run has not earned. The confirmation line belongs after the work, on the path where it actually succeeded.

```csharp
// WRONG
printing "Saved output.xps" from a catch block or after swallowing an exception;
```

```csharp
// CORRECT
document.Save(path); Console.WriteLine($"Saved {path}");
```

### PsDocument is constructed from a stream or a path, optionally with PsSaveOptions

PsDocument is constructed from a stream or a path, optionally with PsSaveOptions.

```csharp
// WRONG
new PsDocument(path, true);
```

```csharp
// CORRECT
new PsDocument(stream) or new PsDocument(path, new PsSaveOptions());
```

### To convert PS or EPS to PDF call SaveAsPdf directly on the document

To convert PS or EPS to PDF call SaveAsPdf directly on the document.

```csharp
// WRONG
document.Save(pdfDevice, options);
```

```csharp
// CORRECT
document.SaveAsPdf("out.pdf", new PdfSaveOptions());
```

### To convert an image to EPS use the static SaveImageAsEps overloads

To convert an image to EPS use the static SaveImageAsEps overloads.

```csharp
// WRONG
new PsDocument(imagePath).Save(epsPath);
```

```csharp
// CORRECT
PsDocument.SaveImageAsEps(inputPath, outputPath, new PsSaveOptions());
```

### PsDocument does not implement IDisposable

PsDocument does not implement IDisposable.

```csharp
// WRONG
using (var document = new PsDocument(...)) { }
```

```csharp
// CORRECT
a plain local variable;
```

### XpsDocument() with no arguments creates an empty document with a default page

XpsDocument() with no arguments creates an empty document with a default page.

```csharp
// WRONG
new XpsDocument(null);
```

```csharp
// CORRECT
var document = new XpsDocument();
```

### Saving XPS to PDF requires the options argument

Saving XPS to PDF requires the options argument.

```csharp
// WRONG
document.SaveAsPdf("out.pdf");
```

```csharp
// CORRECT
document.SaveAsPdf("out.pdf", new PdfSaveOptions());
```

### PdfSaveOptions for XPS comes from Aspose.Page.XPS.Presentation.Pdf

PdfSaveOptions for XPS comes from Aspose.Page.XPS.Presentation.Pdf.

```csharp
// WRONG
using Aspose.Page.EPS.Device; for an XPS document;
```

```csharp
// CORRECT
using Aspose.Page.XPS.Presentation.Pdf;
```

### XpsDocument.SaveAsPdf rasterises through Windows-only GDI+ and throws PlatformNotSupporte…

XpsDocument.SaveAsPdf rasterises through Windows-only GDI+ and throws PlatformNotSupportedException elsewhere, so call it only when the task asks for PDF output. Save and the XPS object model itself are cross-platform.

```csharp
// WRONG
adding document.SaveAsPdf(...) to a task that only asked for XPS;
```

```csharp
// CORRECT
document.Save("output.xps"); for a task that asks for XPS;
```

### Colours and points for the XPS factories are System.Drawing primitives, not Aspose types

Colours and points for the XPS factories are System.Drawing primitives, not Aspose types.

```csharp
// WRONG
new XpsRgbColor(255, 0, 0); new Aspose.Page.Drawing.PointF(0, 0);
```

```csharp
// CORRECT
document.CreateColor(Color.FromArgb(255, 255, 0, 0)); document.CreatePathFigure(new PointF(0, 0), pts, true);
```

### document.Utils holds only these eight ready-made shape geometries: CreateRectangle, Creat…

document.Utils holds only these eight ready-made shape geometries: CreateRectangle, CreateEllipse, CreateCircle, CreateRegularInscribedNGon, CreateRegularCircumscribedNGon, CreatePieSlice, CreateCircularSegment, CreateImage. Every other factory, including all brushes, colours, paths, canvases and segments, is a method on the document itself.

```csharp
// WRONG
document.Utils.CreateSolidColorBrush(Color.Red); document.Utils.CreateCanvas();
```

```csharp
// CORRECT
document.CreateSolidColorBrush(Color.Red); document.Utils.CreateRectangle(rect);
```

### CreateSolidColorBrush accepts a System.Drawing.Color directly, so no separate colour obje…

CreateSolidColorBrush accepts a System.Drawing.Color directly, so no separate colour object is needed for a plain colour.

```csharp
// WRONG
document.CreateSolidColorBrush(document.CreateColor(Color.Red)); when nothing else needs the XpsColor;
```

```csharp
// CORRECT
document.CreateSolidColorBrush(Color.Red);
```

### ImageSaveOptions and the image format enum come from the Device namespace of the document…

ImageSaveOptions and the image format enum come from the Device namespace of the document being saved.

```csharp
// WRONG
new Aspose.Page.ImageSaveOptions();
```

```csharp
// CORRECT
using Aspose.Page.EPS.Device; new ImageSaveOptions();
```

### EPS metadata is reached through the XMP namespace

EPS metadata is reached through the XMP namespace.

```csharp
// WRONG
using Aspose.Page.Metadata;
```

```csharp
// CORRECT
using Aspose.Page.EPS.XMP;
```

## Platform and licence

- PostScript/EPS examples and XPS examples that save to PDF run on **Windows** only.
- Without a licence, evaluation mode watermarks output and throws
  `IndexOutOfRangeException` (*"4 elements maximum ... in evaluation mode"*) on the fifth
  child of a page or canvas.

## Contribution workflow

See [CONTRIBUTING.md](./CONTRIBUTING.md) and the
[pull request template](./.github/pull_request_template.md).
