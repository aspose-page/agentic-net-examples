---
name: text
description: C# examples for Text using Aspose.Page for .NET
language: csharp
framework: net10.0
parent: ../AGENTS.md
---

# AGENTS -- Text

> **Text** with Aspose.Page for .NET in C# -- **70** verified examples for `Aspose.Page` 26.9.0. Each `.cs` file is a standalone console program that was built and executed by the Aspose.Page examples agent before it was published.

## Persona

You are a C# developer working with Aspose.Page for .NET in the **Text** category.
Read the root [AGENTS.md](../AGENTS.md) first for repository-wide rules and anti-patterns.

## Scope

- 70 standalone `.cs` examples, stored directly in this folder.
- API families: XPS (39), PostScript/EPS (30), XPS + PostScript/EPS (1).
- 31 of 70 need Windows (PostScript/EPS rendering or `System.Drawing.Common`).

## Namespaces used

- `using System;` (70/70 files)
- `using System.Drawing;` (70/70 files)
- `using Aspose.Page.XPS;` (40/70 files)
- `using Aspose.Page.XPS.XpsModel;` (38/70 files)
- `using Aspose.Page.EPS.Device;` (31/70 files)
- `using Aspose.Page.EPS;` (30/70 files)
- `using System.IO;` (27/70 files)
- `using Aspose.Page;` (11/70 files)
- `using Aspose.Page.Font;` (10/70 files)
- `using Aspose.Page.Drawing;` (1/70 files)

## Key APIs in this category

`XpsDocument` (40), `PsSaveOptions` (31), `PsDocument` (30), `CreateSolidColorBrush` (26), `Save` (22), `CreateGlyphs` (20), `CreateFont` (17), `XpsGlyphs` (11), `ExternalFontCache` (10), `XpsFont` (10), `AddPage` (9), `DrFont` (8)

## Starter example

The shortest verified program in this folder, [`add-system-font-text-fill-orange.cs`](./add-system-font-text-fill-orange.cs):

```csharp
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outStream, options);
            Font font = new Font("Times New Roman", 48, FontStyle.Bold);
            document.FillText("Hello, Aspose!", font, 50, 100, new SolidBrush(Color.Orange));
            document.ClosePage();
            document.Save();
        }
        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
```

## Files in this folder

| File | Title | Key APIs | Runs on |
|---|---|---|---|
| [add-custom-drfont-text-fill-default](./add-custom-drfont-text-fill-default.cs) | Add custom DrFont text | `PsSaveOptions`, `PsDocument`, `DrFont`, `ExternalFontCache` | Windows |
| [add-custom-drfont-text-fill-orange](./add-custom-drfont-text-fill-orange.cs) | Add custom DrFont text | `PsSaveOptions`, `PsDocument`, `DrFont`, `ExternalFontCache` | Windows |
| [add-custom-drfont-text-outline-custom](./add-custom-drfont-text-outline-custom.cs) | Add custom DrFont text | `PsSaveOptions`, `PsDocument`, `DrFont`, `ExternalFontCache` | Windows |
| [add-custom-fonts-folder-pssaveoptions-use](./add-custom-fonts-folder-pssaveoptions-use.cs) | Add a custom fonts folder to PsSaveOptions | `PsSaveOptions`, `PsDocument`, `DrFont`, `ExternalFontCache` | Windows |
| [add-glyph-text-change-origin-coordinates](./add-glyph-text-change-origin-coordinates.cs) | Add glyph text | `XpsDocument`, `XpsCanvas`, `XpsFont`, `XpsGlyphs` | Any OS |
| [add-glyphs-custom-advances-fill-orange](./add-glyphs-custom-advances-fill-orange.cs) | Add glyphs with custom advances | `PsSaveOptions`, `PsDocument`, `DrFont`, `ExternalFontCache` | Windows |
| [add-glyphs-custom-advances-fill-system](./add-glyphs-custom-advances-fill-system.cs) | Add glyphs with custom advances | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [add-glyphs-custom-advances-outline-custom](./add-glyphs-custom-advances-outline-custom.cs) | Add glyphs with custom advances | `PsSaveOptions`, `PsDocument`, `DrFont`, `ExternalFontCache` | Windows |
| [add-individual-glyphs-specified-positions](./add-individual-glyphs-specified-positions.cs) | Add individual glyphs with specified positions | `XpsDocument`, `CreateGlyphs`, `CreateSolidColorBrush`, `Add` | Any OS |
| [add-multiple-pages-each-custom-drfont](./add-multiple-pages-each-custom-drfont.cs) | Add multiple pages | `PsSaveOptions`, `PsDocument`, `DrFont`, `ExternalFontCache` | Windows |
| [add-multiple-pages-each-glyphs-having](./add-multiple-pages-each-glyphs-having.cs) | Add multiple pages | `XpsDocument`, `PsSaveOptions`, `AddDocument`, `AddPage` | Windows |
| [add-multiple-pages-place-system-font](./add-multiple-pages-place-system-font.cs) | Add multiple pages | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [add-second-page-different-text-direction](./add-second-page-different-text-direction.cs) | Add a second page with a different text direction | `XpsDocument`, `CreateFont`, `CreateGlyphs`, `CreateSolidColorBrush` | Any OS |
| [add-second-page-place-text-different](./add-second-page-place-text-different.cs) | Add a second page | `XpsDocument`, `AddCanvas`, `CreateSolidColorBrush`, `AddGlyphs` | Any OS |
| [add-system-font-text-apply-bold](./add-system-font-text-apply-bold.cs) | Add system font text | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [add-system-font-text-apply-combined](./add-system-font-text-apply-combined.cs) | Add system font text | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [add-system-font-text-apply-italic](./add-system-font-text-apply-italic.cs) | Add system font text | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [add-system-font-text-apply-underline](./add-system-font-text-apply-underline.cs) | Add system font text | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [add-system-font-text-close-current](./add-system-font-text-close-current.cs) | Add system font text | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [add-system-font-text-documented-text](./add-system-font-text-documented-text.cs) | Add system-font text using documented text origin coordinates | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [add-system-font-text-fill-orange-outline](./add-system-font-text-fill-orange-outline.cs) | Add system font text | `PsSaveOptions`, `PsDocument`, `ExternalFontCache`, `Save` | Windows |
| [add-system-font-text-fill-orange](./add-system-font-text-fill-orange.cs) | Add system font text | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [add-system-font-text-outline-custom](./add-system-font-text-outline-custom.cs) | Add system font text | `PsSaveOptions`, `PsDocument`, `DrFont`, `ExternalFontCache` | Windows |
| [add-system-font-text-specify-system-drawing](./add-system-font-text-specify-system-drawing.cs) | Add system font text | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [add-system-font-text-specify-system](./add-system-font-text-specify-system.cs) | Add system font text | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [add-text-add-individual-glyphs-positions-page](./add-text-add-individual-glyphs-positions-page.cs) | Add text | `XpsDocument`, `AddPage`, `CreateSolidColorBrush`, `CreateFont` | Any OS |
| [add-text-add-individual-glyphs-positions](./add-text-add-individual-glyphs-positions.cs) | Add text | `XpsDocument`, `CreateSolidColorBrush`, `CreateFont`, `CreateGlyphs` | Any OS |
| [add-text-additional-glyph-runs-positioned](./add-text-additional-glyph-runs-positioned.cs) | Add text | `XpsDocument`, `CreateSolidColorBrush`, `CreateFont`, `CreateGlyphs` | Any OS |
| [add-text-adjust-custom-advances-glyphs](./add-text-adjust-custom-advances-glyphs.cs) | Add text | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [add-text-custom-fonts-folder-pssaveoptions](./add-text-custom-fonts-folder-pssaveoptions.cs) | Add text | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [add-text-first-page-close-page](./add-text-first-page-close-page.cs) | Add text on first page | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [add-text-first-page-default-brush](./add-text-first-page-default-brush.cs) | Add text on first page with default brush | `XpsDocument`, `CreateSolidColorBrush`, `AddGlyphs`, `AddPage` | Any OS |
| [add-text-first-page-red-brush](./add-text-first-page-red-brush.cs) | Add text on first page with red brush | `XpsDocument`, `AddGlyphs`, `CreateSolidColorBrush`, `AddPage` | Any OS |
| [add-text-system-drawing-font-embed](./add-text-system-drawing-font-embed.cs) | Add text using System | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [add-text-two-pages-different-fill](./add-text-two-pages-different-fill.cs) | Add text on two pages using different fill brushes | `XpsDocument`, `XpsPage`, `XpsCanvas`, `XpsSolidColorBrush` | Any OS |
| [add-text-xpsglyphs-add-additional-glyphs](./add-text-xpsglyphs-add-additional-glyphs.cs) | Add text using XpsGlyphs | `XpsDocument`, `CreateSolidColorBrush`, `CreateGlyphs`, `Add` | Any OS |
| [add-text-xpsglyphs-apply-bold-font](./add-text-xpsglyphs-apply-bold-font.cs) | Add text using XpsGlyphs | `XpsDocument`, `CreateSolidColorBrush`, `CreateGlyphs`, `Add` | Any OS |
| [add-text-xpsglyphs-apply-bold-italic](./add-text-xpsglyphs-apply-bold-italic.cs) | Add text using XpsGlyphs | `XpsDocument`, `CreateGlyphs`, `CreateSolidColorBrush`, `AddCanvas` | Any OS |
| [add-text-xpsglyphs-apply-combined-bold](./add-text-xpsglyphs-apply-combined-bold.cs) | Add text using XpsGlyphs | `XpsDocument`, `AddPage`, `CreateFont`, `CreateGlyphs` | Any OS |
| [add-text-xpsglyphs-apply-combined-fontstyle](./add-text-xpsglyphs-apply-combined-fontstyle.cs) | Add text using XpsGlyphs | `XpsDocument`, `CreateGlyphs`, `CreateSolidColorBrush`, `Add` | Any OS |
| [add-text-xpsglyphs-apply-italic-font](./add-text-xpsglyphs-apply-italic-font.cs) | Add text using XpsGlyphs | `XpsDocument`, `XpsFont`, `XpsGlyphs`, `CreateFont` | Any OS |
| [add-text-xpsglyphs-apply-regular-font](./add-text-xpsglyphs-apply-regular-font.cs) | Add text using XpsGlyphs | `XpsDocument`, `XpsFont`, `XpsGlyphs`, `CreateFont` | Any OS |
| [add-text-xpsglyphs-apply-underline-font-styling](./add-text-xpsglyphs-apply-underline-font-styling.cs) | Add text using XpsGlyphs | `XpsDocument`, `XpsFont`, `XpsGlyphs`, `CreateFont` | Any OS |
| [add-text-xpsglyphs-apply-underline-font](./add-text-xpsglyphs-apply-underline-font.cs) | Add text using XpsGlyphs | `XpsDocument`, `CreateGlyphs`, `CreateSolidColorBrush`, `Add` | Any OS |
| [add-text-xpsglyphs-bidilevel-0-fill](./add-text-xpsglyphs-bidilevel-0-fill.cs) | Add text using XpsGlyphs | `XpsDocument`, `CreateSolidColorBrush`, `CreateGlyphs`, `AddCanvas` | Any OS |
| [add-text-xpsglyphs-bidilevel-1-fill](./add-text-xpsglyphs-bidilevel-1-fill.cs) | Add text using XpsGlyphs | `XpsDocument`, `CreateFont`, `CreateSolidColorBrush`, `CreateGlyphs` | Any OS |
| [add-text-xpsglyphs-bidilevel-1-right](./add-text-xpsglyphs-bidilevel-1-right.cs) | Add text using XpsGlyphs | `XpsDocument`, `CreateSolidColorBrush`, `CreateFont`, `CreateGlyphs` | Any OS |
| [add-text-xpsglyphs-change-brush-different](./add-text-xpsglyphs-change-brush-different.cs) | Add text using XpsGlyphs | `XpsDocument`, `AddPage`, `AddCanvas`, `CreateSolidColorBrush` | Any OS |
| [add-text-xpsglyphs-fill-xpssolidcolorbrush-blue](./add-text-xpsglyphs-fill-xpssolidcolorbrush-blue.cs) | Add text using XpsGlyphs | `XpsDocument`, `XpsSolidColorBrush`, `XpsGlyphs`, `CreateSolidColorBrush` | Any OS |
| [add-text-xpsglyphs-fill-xpssolidcolorbrush-green](./add-text-xpsglyphs-fill-xpssolidcolorbrush-green.cs) | Add text using XpsGlyphs | `XpsDocument`, `CreateSolidColorBrush`, `CreateGlyphs`, `AddCanvas` | Any OS |
| [add-text-xpsglyphs-fill-xpssolidcolorbrush-orange](./add-text-xpsglyphs-fill-xpssolidcolorbrush-orange.cs) | Add text using XpsGlyphs | `XpsDocument`, `XpsSolidColorBrush`, `XpsGlyphs`, `AddPage` | Any OS |
| [add-text-xpsglyphs-fill-xpssolidcolorbrush-purple](./add-text-xpsglyphs-fill-xpssolidcolorbrush-purple.cs) | Add text using XpsGlyphs | `XpsDocument`, `XpsCanvas`, `XpsSolidColorBrush`, `XpsFont` | Any OS |
| [add-text-xpsglyphs-fill-xpssolidcolorbrush-red](./add-text-xpsglyphs-fill-xpssolidcolorbrush-red.cs) | Add text using XpsGlyphs | `XpsDocument`, `XpsSolidColorBrush`, `XpsFont`, `XpsGlyphs` | Any OS |
| [add-text-xpsglyphs-keep-default-bidilevel](./add-text-xpsglyphs-keep-default-bidilevel.cs) | Add text using XpsGlyphs | `XpsDocument`, `XpsFont`, `XpsGlyphs`, `XpsCanvas` | Any OS |
| [add-text-xpsglyphs-replace-system-drawing](./add-text-xpsglyphs-replace-system-drawing.cs) | Add text using XpsGlyphs | `XpsDocument`, `CreateSolidColorBrush`, `CreateFont`, `CreateGlyphs` | Any OS |
| [add-text-xpsglyphs-use-documented-glyph](./add-text-xpsglyphs-use-documented-glyph.cs) | Add text using XpsGlyphs | `XpsDocument`, `AddPage`, `CreateSolidColorBrush`, `CreateGlyphs` | Any OS |
| [add-text-xpsglyphs-use-glyph-origin-coordinates-position](./add-text-xpsglyphs-use-glyph-origin-coordinates-position.cs) | Add text using XpsGlyphs | `XpsDocument`, `XpsFont`, `XpsGlyphs`, `CreateFont` | Any OS |
| [add-text-xpsglyphs-use-glyph-origin-coordinates-precise](./add-text-xpsglyphs-use-glyph-origin-coordinates-precise.cs) | Add text using XpsGlyphs | `XpsDocument`, `CreateSolidColorBrush`, `CreateFont`, `CreateGlyphs` | Any OS |
| [add-text-xpsglyphs-use-glyph-origin-coordinates](./add-text-xpsglyphs-use-glyph-origin-coordinates.cs) | Add text using XpsGlyphs | `XpsDocument`, `XpsFont`, `XpsGlyphs`, `CreateFont` | Any OS |
| [add-text-xpsglyphs-use-glyph-origin](./add-text-xpsglyphs-use-glyph-origin.cs) | Add text using XpsGlyphs | `XpsDocument`, `XpsPage`, `XpsFont`, `XpsGlyphs` | Any OS |
| [add-text-xpsglyphs-use-system-drawing](./add-text-xpsglyphs-use-system-drawing.cs) | Add text using XpsGlyphs | `XpsDocument`, `AddPage`, `CreateSolidColorBrush`, `CreateFont` | Any OS |
| [italic-font-add-glyph-text-save](./italic-font-add-glyph-text-save.cs) | With an italic font | `XpsDocument`, `CreateFont`, `CreateGlyphs`, `CreateSolidColorBrush` | Any OS |
| [italic-font-add-text-save-ps](./italic-font-add-text-save-ps.cs) | With an italic font | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [linux-replace-system-drawing-fontstyle-fontstyle](./linux-replace-system-drawing-fontstyle-fontstyle.cs) | On Linux | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [macos-replace-system-drawing-fontstyle-fontstyle](./macos-replace-system-drawing-fontstyle-fontstyle.cs) | On macOS | `XpsDocument`, `CreateFont`, `CreateGlyphs`, `CreateSolidColorBrush` | Any OS |
| [page-size-a4-pssaveoptions-add-system](./page-size-a4-pssaveoptions-add-system.cs) | Set page size A4 using PsSaveOptions | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [place-individual-glyph-runs-origins-calculated](./place-individual-glyph-runs-origins-calculated.cs) | Place individual glyph runs at origins calculated from custom advances | `XpsDocument`, `CreateSolidColorBrush`, `CreateGlyphs`, `Add` | Any OS |
| [position-system-font-text-chosen-origin](./position-system-font-text-chosen-origin.cs) | Position system-font text at chosen origin coordinates | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [write-glyphs-custom-advances-fill-default](./write-glyphs-custom-advances-fill-default.cs) | Write glyphs with custom advances | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [write-glyphs-custom-advances-fill-orange](./write-glyphs-custom-advances-fill-orange.cs) | Write glyphs with custom advances | `PsSaveOptions`, `PsDocument`, `ExternalFontCache`, `Save` | Windows |
