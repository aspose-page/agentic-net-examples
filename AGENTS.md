---
name: aspose-page-examples
description: Verified C# examples for Aspose.Page for .NET (XPS, PostScript, EPS)
language: csharp
framework: net10.0
package: Aspose.Page 26.10.0
---

# Aspose.Page for .NET Examples -- Agent Guide

## Persona

You are a C# developer working with **Aspose.Page for .NET** 26.10.0 to create, edit and
convert XPS, PostScript and EPS documents. In this repository:

- Each `.cs` file is a **standalone console application** (`class Program`,
  `static void Main`). Do not turn examples into a multi-file project.
- Every example must **build and run** with only the `Aspose.Page` package.
- Follow the rules and anti-patterns below. Each one comes from a failure the
  generator actually hit, not from guesswork.

## Repository overview

**1010** examples in **19** categories (as of 2026-12-29).

| Category | Examples | API families |
|---|---|---|
| [brushes](./brushes/AGENTS.md) | 19 | XPS 19 |
| [clipping](./clipping/AGENTS.md) | 25 | PostScript/EPS 25 |
| [conversion](./conversion/AGENTS.md) | 268 | PostScript/EPS 216, XPS 50, XPS + PostScript/EPS 2 |
| [cropping](./cropping/AGENTS.md) | 28 | PostScript/EPS 28 |
| [documents](./documents/AGENTS.md) | 49 | PostScript/EPS 47, XPS 2 |
| [gradients](./gradients/AGENTS.md) | 39 | PostScript/EPS 22, XPS 17 |
| [graphics](./graphics/AGENTS.md) | 30 | XPS 30 |
| [hatch-patterns](./hatch-patterns/AGENTS.md) | 33 | PostScript/EPS 33 |
| [images](./images/AGENTS.md) | 56 | XPS 34, PostScript/EPS 22 |
| [merging](./merging/AGENTS.md) | 75 | PostScript/EPS 57, XPS 18 |
| [metadata](./metadata/AGENTS.md) | 126 | PostScript/EPS 125, XPS + PostScript/EPS 1 |
| [pages](./pages/AGENTS.md) | 29 | PostScript/EPS 19, XPS 10 |
| [print-tickets](./print-tickets/AGENTS.md) | 28 | XPS 28 |
| [resizing](./resizing/AGENTS.md) | 26 | PostScript/EPS 26 |
| [shapes](./shapes/AGENTS.md) | 28 | PostScript/EPS 28 |
| [text](./text/AGENTS.md) | 69 | XPS 37, PostScript/EPS 32 |
| [textures](./textures/AGENTS.md) | 27 | PostScript/EPS 27 |
| [transformations](./transformations/AGENTS.md) | 28 | PostScript/EPS 24, XPS 4 |
| [transparency](./transparency/AGENTS.md) | 27 | PostScript/EPS 15, XPS 12 |

## Command reference

```bash
dotnet new console -n PageExample
cd PageExample
dotnet add package Aspose.Page --version 26.10.0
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
  that do not exist in 26.10.0 (for example `PdfDevice`; use `SaveAsPdf`).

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

### Do not import Aspose.Page.Drawing alongside System.Drawing: Color, Size and SizeF become…

Do not import Aspose.Page.Drawing alongside System.Drawing: Color, Size and SizeF become ambiguous (CS0104). Import System.Drawing and write Aspose.Page.Drawing.Size in full where a save option needs it.

```csharp
// WRONG
adding using Aspose.Page.Drawing; next to using System.Drawing; and then writing Color.Red;
```

```csharp
// CORRECT
using System.Drawing; new PdfSaveOptions(true, new Aspose.Page.Drawing.Size(595, 842));
```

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

### Name each sample file the example reads; never collect inputs with a pattern over the dat…

Name each sample file the example reads; never collect inputs with a pattern over the data folder. data/ also holds fonts (sample.type3.ps is a Type 3 font, not a page document) and alternate copies, so Directory.GetFiles("data", "*.ps") picks up a file that is not a document. For a batch, list the files.

```csharp
// WRONG
Directory.GetFiles("data", "*.ps"); Directory.EnumerateFiles("data");
```

```csharp
// CORRECT
string[] inputs = { "data/sample.ps", "data/sample.alt.ps" };
```

### Read inputs from the provided samples in the data folder; never embed a file's bytes in c…

Read inputs from the provided samples in the data folder; never embed a file's bytes in code or write an input inline. data/sample.xps and data/sample.alt.xps are two-page XPS documents with text and shapes; data/sample.ps, data/sample.alt.ps, data/sample.eps and data/sample.alt.eps are real PostScript and EPS files; data/sample.xmp.eps is an EPS that already carries XMP metadata; data/sample.transparent.png and data/sample.transparent.tif carry an alpha channel.

```csharp
// WRONG
byte[] tiff = Convert.FromBase64String("SUkqAAgAAAA..."); File.WriteAllBytes("input.tif", tiff); File.WriteAllText("input.eps", "%!PS-Adobe-3.0 ..."); if (!File.Exists(input)) { new XpsDocument().Save(input); } — the samples always exist, so load one directly and keep no branch that makes an input.
```

```csharp
// CORRECT
PsDocument.SaveImageAsEps("data/sample.tif", "output.eps", new PsSaveOptions()); new XpsDocument("data/sample.xps");
```

### Merge, convert and transparency tasks need real content

Merge, convert and transparency tasks need real content. Merging freshly created empty documents, or showing transparency with an image that has no alpha channel, compiles and runs but demonstrates nothing.

```csharp
// WRONG
new XpsDocument().Save("a.xps"); new XpsDocument().Save("b.xps"); merging those empty files;
```

```csharp
// CORRECT
XpsDocument.Merge(new[] { "data/sample.alt.xps" }, "merged.xps") on new XpsDocument("data/sample.xps"); psDocument.DrawTransparentImage(new Bitmap("data/sample.transparent.png"), ...);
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

### PsDocument has no path-construction methods such as MoveTo, LineTo or Stroke

PsDocument has no path-construction methods such as MoveTo, LineTo or Stroke. Build a System.Drawing.Drawing2D.GraphicsPath, set the pen or brush, then call Draw or Fill. A gradient stroke is a Pen made from a gradient brush.

```csharp
// WRONG
document.MoveTo(50, 300); document.Stroke(); document.SetStroke(gradientBrush);
```

```csharp
// CORRECT
var path = new GraphicsPath(); path.AddBezier(50, 300, 150, 100, 350, 500, 450, 300); document.SetStroke(new Pen(new LinearGradientBrush(new PointF(50, 0), new PointF(450, 0), Color.Red, Color.Blue), 5)); document.Draw(path);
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

### Give a converted or merged output its page size through the save options

Give a converted or merged output its page size through the save options. SetPageSize belongs to a document being written and throws NullReferenceException on one opened from a file: eleven merge tasks failed that way on Windows.

```csharp
// WRONG
var document = new PsDocument("data/sample.ps"); document.SetPageSize(650, 900);
```

```csharp
// CORRECT
var options = new PdfSaveOptions(true, new Aspose.Page.Drawing.Size(650, 900)); new PsDocument("data/sample.ps").MergeToPdf("merged.pdf", new[] { "data/sample.alt.ps" }, options);
```

### PdfSaveOptions and ImageSaveOptions take Aspose.Page.Drawing.Size, not System.Drawing.Size

PdfSaveOptions and ImageSaveOptions take Aspose.Page.Drawing.Size, not System.Drawing.Size.

```csharp
// WRONG
new ImageSaveOptions(new System.Drawing.Size(800, 600));
```

```csharp
// CORRECT
new ImageSaveOptions(new Aspose.Page.Drawing.Size(800, 600));
```

### When a task names more input files than data/ provides ("merge eight EPS files"), make th…

When a task names more input files than data/ provides ("merge eight EPS files"), make the extra inputs by copying the shipped samples with File.Copy, then merge them all in one call into one output. Never invent a path that does not exist, never write one output per input, and never call the copies placeholders: they are real input files.

```csharp
// WRONG
foreach (var eps in files) new PsDocument(eps).SaveAsPdf($"output{n}.pdf", options); or new[] { "data/sample1.eps", "data/sample2.eps" };
```

```csharp
// CORRECT
var files = new List<string>(); for (int i = 0; i < 8; i++) { string path = $"input{i + 1}.eps"; File.Copy(i % 2 == 0 ? "data/sample.eps" : "data/sample.alt.eps", path, true); files.Add(path); } new PsDocument(files[0]).MergeToPdf("merged.pdf", files.Skip(1).ToArray(), new PdfSaveOptions(true));
```

### MergeToPdf is called on the first document and takes the other files as an array; it merg…

MergeToPdf is called on the first document and takes the other files as an array; it merges every file into one PDF.

```csharp
// WRONG
converting each file to its own PDF;
```

```csharp
// CORRECT
new PsDocument("data/sample.ps").MergeToPdf("merged.pdf", new[] { "data/sample.alt.ps", "data/sample.eps" }, new PdfSaveOptions(true));
```

### To edit the XMP metadata of an EPS made from an image, convert to an intermediate file, o…

To edit the XMP metadata of an EPS made from an image, convert to an intermediate file, open it with a read stream, and save to a different file while that stream is still open. Saving over the file being read throws IOException; disposing the input before Save throws ObjectDisposedException.

```csharp
// WRONG
eps.Save("converted.eps") on the file it was read from; PsDocument eps; using (var input = ...) { eps = new PsDocument(input); } eps.Save(...);
```

```csharp
// CORRECT
PsDocument.SaveImageAsEps("data/sample.jpg", "converted.eps", new PsSaveOptions()); using (var input = new FileStream("converted.eps", FileMode.Open, FileAccess.Read)) { var eps = new PsDocument(input); XmpMetadata xmp = eps.GetXmpMetadata(); xmp.Add("dc:title", new XmpValue("Converted image")); using (var output = new FileStream("with-xmp.eps", FileMode.Create, FileAccess.Write)) { eps.Save(output); } }
```

### Bracket transformations that the task says to restore with WriteGraphicsSave and WriteGra…

Bracket transformations that the task says to restore with WriteGraphicsSave and WriteGraphicsRestore, and apply them with Translate, Scale, Rotate or Shear rather than by moving coordinates by hand.

```csharp
// WRONG
document.FillRect(0, 200, 100, 50); to fake a translation; DocumentUtils.CreateRectangle(...);
```

```csharp
// CORRECT
document.WriteGraphicsSave(); document.Translate(0, 200); document.Scale(1.5f, 1.5f); document.Rotate(30); document.SetPaint(new SolidBrush(Color.Green)); document.FillRect(0, 0, 100, 50); document.WriteGraphicsRestore();
```

### HatchBrush and HatchStyle live in System.Drawing.Drawing2D; text is filled with a hatch b…

HatchBrush and HatchStyle live in System.Drawing.Drawing2D; text is filled with a hatch by passing the brush to FillText.

```csharp
// WRONG
Aspose.Page.EPS.HatchBrush; a solid brush;
```

```csharp
// CORRECT
using System.Drawing.Drawing2D; document.FillText("Hatched", new Font("Arial", 72, FontStyle.Bold), 50, 150, new HatchBrush(HatchStyle.DiagonalCross, Color.Red, Color.Yellow));
```

### XPS page numbers are 1-based: the first page is 1, and ActivePage reports 1 for it

XPS page numbers are 1-based: the first page is 1, and ActivePage reports 1 for it. Page 0 throws ArgumentException "Invalid page number: 0".

```csharp
// WRONG
document.SelectActivePage(0); for (int n = 0; n < document.PageCount; n++)
```

```csharp
// CORRECT
document.SelectActivePage(1); for (int n = 1; n <= document.PageCount; n++) document.SelectActivePage(n);
```

### Transform an XPS element by assigning its RenderTransform property, inherited by every ca…

Transform an XPS element by assigning its RenderTransform property, inherited by every canvas, path and glyphs from XpsContentElement. Build the matrix with document.CreateMatrix and adjust it with Translate, Rotate, Scale and Skew. To transform existing page content, set RenderTransform on each element of document.Page.

```csharp
// WRONG
canvas.Transform(...); new XpsMatrix(...); canvas.Transform = m;
```

```csharp
// CORRECT
var m = document.CreateMatrix(1, 0, 0, 1, 0, 0); m.Translate(100, 200); m.Rotate(30); canvas.RenderTransform = m; for (int i = 0; i < document.Page.Count; i++) document.Page[i].RenderTransform = document.CreateMatrix(1, 0, 0.3f, 1, 0, 0);
```

### Transparency is the Opacity property (0 to 1) that every XPS element inherits

Transparency is the Opacity property (0 to 1) that every XPS element inherits.

```csharp
// WRONG
a brush colour with an alpha channel standing in for an element's opacity when the task asks for a transparent object;
```

```csharp
// CORRECT
path.Opacity = 0.5f;
```

### XPS model objects come from document factories, never from new: geometry from CreatePathG…

XPS model objects come from document factories, never from new: geometry from CreatePathGeometry (with or without abbreviated syntax) or document.Utils shapes, gradient stops from CreateGradientStop(color, offset), and PageAPI only arrives in a page-saving event handler. Fill and Stroke take a brush, never a colour.

```csharp
// WRONG
new XpsPathGeometry(); new XpsGradientStop(Color.Green, 0f); new PageAPI(); path.Fill = document.CreateColor(Color.Red);
```

```csharp
// CORRECT
document.AddPath(document.CreatePathGeometry("M 10,10 L 110,10 L 110,60 Z")).Fill = document.CreateSolidColorBrush(Color.Red); var stops = new List<XpsGradientStop> { document.CreateGradientStop(Color.Green, 0f), document.CreateGradientStop(Color.Yellow, 1f) }; path.Fill = document.CreateLinearGradientBrush(stops, new PointF(0, 0), new PointF(200, 0));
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

### When a task names more XPS files than data/ provides, copy data/sample.xps and data/sampl…

When a task names more XPS files than data/ provides, copy data/sample.xps and data/sample.alt.xps with File.Copy to make the extra inputs, then merge them in one call into one output. Merge appends the listed files to the document it is called on. Never merge freshly created empty documents and never invent a path.

```csharp
// WRONG
new XpsDocument().Save("a.xps"); merging empty documents; one output file per input;
```

```csharp
// CORRECT
string[] extra = { "input2.xps", "input3.xps" }; File.Copy("data/sample.alt.xps", extra[0], true); File.Copy("data/sample.xps", extra[1], true); new XpsDocument("data/sample.xps").Merge(extra, "merged.xps");
```

### For an XpsDocument, ImageSaveOptions is abstract: use PngSaveOptions, JpegSaveOptions, Bm…

For an XpsDocument, ImageSaveOptions is abstract: use PngSaveOptions, JpegSaveOptions, BmpSaveOptions or TiffSaveOptions from Aspose.Page.XPS.Presentation.Image, and SaveAsImage with an output folder and a file-name template.

```csharp
// WRONG
new ImageSaveOptions(); new ImageDevice(); Aspose.Page.EPS.Device.ImageSaveOptions for an XPS document;
```

```csharp
// CORRECT
using Aspose.Page.XPS.Presentation.Image; new XpsDocument("data/sample.xps").SaveAsImage(new PngSaveOptions { PageNumbers = new[] { 1 } }, ".", "page");
```

### XPS model types (XpsGlyphs, XpsPath, XpsCanvas, XpsPage, XpsMatrix, XpsColor) live in Asp…

XPS model types (XpsGlyphs, XpsPath, XpsCanvas, XpsPage, XpsMatrix, XpsColor) live in Aspose.Page.XPS.XpsModel.

```csharp
// WRONG
omitting the XpsModel using directive;
```

```csharp
// CORRECT
using Aspose.Page.XPS; using Aspose.Page.XPS.XpsModel;
```

### A page-saving handler derives from BeforePageSavingEventHandler and overrides Handle(Befo…

A page-saving handler derives from BeforePageSavingEventHandler and overrides Handle(BeforeSavingEventArgs<PageAPI> args). The page being saved is args.ElementAPI; the numbers are args.DocumentNumber, args.RelativePageNumber, args.AbsolutePageNumber and args.OutputPageNumber. Thirteen conversion tasks failed guessing other names.

```csharp
// WRONG
args.Page, args.Target, args.Object, args.Modification, reflection or dynamic;
```

```csharp
// CORRECT
class Stamp : BeforePageSavingEventHandler { public override void Handle(BeforeSavingEventArgs<PageAPI> args) { PageAPI page = args.ElementAPI; XpsGlyphs label = page.AddGlyphs("Arial", 14, FontStyle.Regular, 40, page.Height - 30, $"Page {args.OutputPageNumber} of {page.TotalPageCount}"); label.Fill = page.CreateSolidColorBrush(Color.DarkBlue); } }
```

### Register handlers by adding to the save options' list; the property itself is read-only

Register handlers by adding to the save options' list; the property itself is read-only.

```csharp
// WRONG
options.BeforePageSavingEventHandlers = new List<BeforePageSavingEventHandler>();
```

```csharp
// CORRECT
var options = new PdfSaveOptions(); options.BeforePageSavingEventHandlers.Add(new Stamp()); new XpsDocument("data/sample.xps").SaveAsPdf("out.pdf", options);
```

### The handler must do on args.ElementAPI the work the task names: add the header, footer, w…

The handler must do on args.ElementAPI the work the task names: add the header, footer, watermark or number with AddGlyphs or AddPath, and a hyperlink by setting HyperlinkTarget on an element it adds (XpsPageLinkTarget for another page). An empty Handle, a comment or a placeholder is a failed example.

```csharp
// WRONG
public override void Handle(BeforeSavingEventArgs<PageAPI> args) { }
```

```csharp
// CORRECT
XpsPath link = page.AddPath(page.CreatePathGeometry("M 20,20 L 180,20 L 180,50 L 20,50 Z")); link.Fill = page.CreateSolidColorBrush(Color.LightBlue); link.HyperlinkTarget = new XpsPageLinkTarget(page.TotalPageCount);
```

### PageAPI is only ever obtained from args.ElementAPI inside a handler

PageAPI is only ever obtained from args.ElementAPI inside a handler. It has no public constructor and XpsDocument has no PageAPI property.

```csharp
// WRONG
new PageAPI(document); document.PageAPI;
```

```csharp
// CORRECT
PageAPI page = args.ElementAPI;
```

### A visual brush paints with the contents of a canvas

A visual brush paints with the contents of a canvas. Build the canvas with CreateCanvas, add the paths the task names to it, create the brush from it and use it as a fill. Set TileMode when the motif should repeat.

```csharp
// WRONG
a solid colour brush or a single rectangle standing in for the named motif; new XpsPathGeometry();
```

```csharp
// CORRECT
XpsCanvas motif = doc.CreateCanvas(); XpsPath star = motif.AddPath(doc.CreatePathGeometry("M 25,0 L 31,18 L 50,18 L 35,29 L 41,47 L 25,36 L 9,47 L 15,29 L 0,18 L 19,18 Z")); star.Fill = doc.CreateSolidColorBrush(Color.Gold); XpsVisualBrush brush = doc.CreateVisualBrush(motif, new RectangleF(0, 0, 50, 50), new RectangleF(0, 0, 60, 60)); brush.TileMode = XpsTileMode.Tile; doc.AddPath(doc.CreatePathGeometry("M 50,50 L 450,50 L 450,350 L 50,350 Z")).Fill = brush;
```

### Draw geometry with the abbreviated path syntax of CreatePathGeometry (M move, L line, C c…

Draw geometry with the abbreviated path syntax of CreatePathGeometry (M move, L line, C cubic Bezier, Q quadratic, A arc, Z close), and draw exactly the shape the task names: a star has ten alternating outer and inner points, diagonal stripes or a diagonal grid are slanted lines, a wave uses C segments.

```csharp
// WRONG
new XpsPathFigure(); new XpsPathGeometry(); CreateRegularInscribedNGon for a star;
```

```csharp
// CORRECT
doc.CreatePathGeometry("M 0,50 C 25,0 75,100 100,50");
```

### Every print-ticket type is in one namespace, Aspose.Page.XPS.XpsMetadata; there is no oth…

Every print-ticket type is in one namespace, Aspose.Page.XPS.XpsMetadata; there is no other print-schema namespace in the library.

```csharp
// WRONG
using Aspose.Page.PrintSchema; using System.Printing;
```

```csharp
// CORRECT
using Aspose.Page.XPS; using Aspose.Page.XPS.XpsMetadata;
```

### Document and page indexes for print tickets are 1-based: the first page of the first docu…

Document and page indexes for print tickets are 1-based: the first page of the first document is (1, 1). Index 0 throws ArgumentOutOfRangeException.

```csharp
// WRONG
doc.GetPagePrintTicket(0, 0);
```

```csharp
// CORRECT
doc.GetDocumentPrintTicket(1); doc.SetPagePrintTicket(1, 2, ticket);
```

### Build a job ticket from feature objects whose options are static members of nested types

Build a job ticket from feature objects whose options are static members of nested types. Clone a predefined option before adding items to it.

```csharp
// WRONG
new InputBinOption(); InputBinOption.Manual; DuplexOption.TwoSidedLongEdge; new OutputBin.BinType();
```

```csharp
// CORRECT
doc.JobPrintTicket = new JobPrintTicket(new JobInputBin(InputBin.InputBinOption.Manual.Clone().Add(InputBin.BinType.SheetFeed, InputBin.FeedDirection.LongEdgeFirst)), new JobOutputBin(new OutputBin.OutputBinOption(OutputBin.BinType.Sorter, new OutputBin.MediaSheetCapacity(250))), new PageOrientation(PageOrientation.PageOrientationOption.Landscape), new JobDuplexAllDocumentsContiguously(Duplex.DuplexOption.TwoSidedLongEdge(Duplex.DuplexMode.Automatic)), new PageOutputColor(PageOutputColor.PageOutputColorOption.Grayscale(8, 8)));
```

### Document- and page-level tickets use their own feature classes

Document- and page-level tickets use their own feature classes.

```csharp
// WRONG
putting JobInputBin in a DocumentPrintTicket;
```

```csharp
// CORRECT
doc.SetDocumentPrintTicket(1, new DocumentPrintTicket(new DocumentInputBin(InputBin.InputBinOption.AutoSelect))); doc.SetPagePrintTicket(1, 2, new PagePrintTicket(new PageOrientation(PageOrientation.PageOrientationOption.Portrait)));
```

### Every print-ticket feature has a typed class for its level, and InputBin, OutputBin and D…

Every print-ticket feature has a typed class for its level, and InputBin, OutputBin and Duplex are only containers for nested option types: never construct a raw Feature, never new an InputBin or OutputBin, and never use dynamic. Nested types are always written with their outer type.

```csharp
// WRONG
new Feature("psk:JobInputBin", ...); new InputBin(...); dynamic ticket = ...; IOutputBinItem; DuplexOption.OneSided;
```

```csharp
// CORRECT
new JobInputBin(...); new DocumentOutputBin(...); new PageInputBin(...); InputBin.IInputBinItem; OutputBin.IOutputBinItem; Duplex.DuplexOption.OneSided;
```

### Never write classes that implement the print-ticket interfaces and never cast a Feature t…

Never write classes that implement the print-ticket interfaces and never cast a Feature to a specific feature type: the library rejects both at run time. Enumerating a ticket yields the feature names as strings.

```csharp
// WRONG
class DuplexItem : IJobPrintTicketItem { ... }; (JobInputBin)feature;
```

```csharp
// CORRECT
foreach (string name in doc.JobPrintTicket) Console.WriteLine(name);
```

### Font conversion reads the shipped sample fonts: data/sample.pfb and data/sample.pfa are a…

Font conversion reads the shipped sample fonts: data/sample.pfb and data/sample.pfa are a Type 1 font, data/sample.type3.ps is a Type 3 font. Never search the system fonts folder and never invent a font path.

```csharp
// WRONG
Directory.GetFiles(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "*.pfb"); "data/sample.typ3";
```

```csharp
// CORRECT
"data/sample.pfb" for a Type 1 task, "data/sample.type3.ps" for a Type 3 task;
```

### ConvertType1FontToTTF and ConvertType3FontToTTF are instance methods: call them on new Ps…

ConvertType1FontToTTF and ConvertType3FontToTTF are instance methods: call them on new PsDocument(). The output directory is joined to the font's file name without a separator, so it must end with one; the result is named after the input (sample.ttf).

```csharp
// WRONG
PsDocument.ConvertType1FontToTTF(...); ConvertType1FontToTTF("data/sample.pfb", "fonts") which writes fontssample.ttf;
```

```csharp
// CORRECT
string outDir = "fonts" + Path.DirectorySeparatorChar; Directory.CreateDirectory(outDir); new PsDocument().ConvertType1FontToTTF("data/sample.pfb", outDir);
```

### To write a Type 3 conversion to a stream use the stream overload; for several fonts, copy…

To write a Type 3 conversion to a stream use the stream overload; for several fonts, copy the shipped samples to make the inputs.

```csharp
// WRONG
converting a font file that does not exist;
```

```csharp
// CORRECT
using (var ttf = new FileStream("sample3.ttf", FileMode.Create)) new PsDocument().ConvertType3FontToTTF("data/sample.type3.ps", ttf);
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

### A task that changes, extends or reads existing XMP metadata loads data/sample.xmp.eps

A task that changes, extends or reads existing XMP metadata loads data/sample.xmp.eps. It already holds dc:title, dc:description, dc:creator (an rdf:Seq array), dc:subject (an rdf:Bag array), dc:format, xmp:CreatorTool, xmp:CreateDate, xmp:ModifyDate, xmp:MetadataDate, xmpTPg:NPages and the structure xmpTPg:MaxPageSize with the named values stDim:w, stDim:h and stDim:unit. data/sample.eps has no XMP: Aspose creates a fresh block from its header comments, which holds none of the arrays or structures.

```csharp
// WRONG
modifying xmpTPg:MaxPageSize or dc:subject in data/sample.eps; inventing a key such as xmp:Rating and then setting a named value in it
```

```csharp
// CORRECT
var eps = new PsDocument(input); XmpMetadata xmp = eps.GetXmpMetadata(); xmp.SetNamedValue("xmpTPg:MaxPageSize", "stDim:unit", new XmpValue("Inches")); xmp.AddArrayItem("dc:subject", new XmpValue("metadata"));
```

### SetNamedValue, SetArrayItem and AddArrayItem need the key to exist; for a key that may be…

SetNamedValue, SetArrayItem and AddArrayItem need the key to exist; for a key that may be missing, check Contains first and create it with Add. A key whose prefix the metadata does not already declare (a custom one such as ex:) needs RegisterNamespaceUri before it is used, or Add throws "Unknown prefix".

```csharp
// WRONG
xmp.Add("ex:Reviewer", ...) before RegisterNamespaceUri; xmp.SetNamedValue("my:MyStruct", ...) on a structure nobody created
```

```csharp
// CORRECT
if (!xmp.Contains("dc:rights")) xmp.Add("dc:rights", new XmpValue("Public domain")); xmp.RegisterNamespaceUri("ex", "http://example.com/ns/1.0/"); xmp.Add("ex:Reviewer", new XmpValue("QA"));
```

### Open the EPS through a read stream, and save it to a different path while that stream is…

Open the EPS through a read stream, and save it to a different path while that stream is still open: XMP is written by PsDocument.Save(Stream) into the copy.

```csharp
// WRONG
saving over data/sample.xmp.eps; disposing the input stream before Save; reading input.eps or another file data/ does not ship
```

```csharp
// CORRECT
using (var input = new FileStream("data/sample.xmp.eps", FileMode.Open, FileAccess.Read)) { var eps = new PsDocument(input); XmpMetadata xmp = eps.GetXmpMetadata(); xmp["xmp:CreatorTool"] = new XmpValue("Example"); using (var output = new FileStream("output.eps", FileMode.Create, FileAccess.Write)) { eps.Save(output); } }
```

## Platform and licence

- PostScript/EPS examples and XPS examples that save to PDF run on **Windows** only.
- Without a licence, evaluation mode watermarks output and throws
  `IndexOutOfRangeException` (*"4 elements maximum ... in evaluation mode"*) on the fifth
  child of a page or canvas.

## Contribution workflow

See [CONTRIBUTING.md](./CONTRIBUTING.md) and the
[pull request template](./.github/pull_request_template.md).
