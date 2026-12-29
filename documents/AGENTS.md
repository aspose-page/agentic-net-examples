---
name: documents
description: C# examples for Documents using Aspose.Page for .NET
language: csharp
framework: net10.0
parent: ../AGENTS.md
---

# AGENTS -- Documents

> **Documents** with Aspose.Page for .NET in C# -- **49** verified examples for `Aspose.Page` 26.10.0. Each `.cs` file is a standalone console program that was built and executed by the Aspose.Page examples agent before it was published.

## Persona

You are a C# developer working with Aspose.Page for .NET in the **Documents** category.
Read the root [AGENTS.md](../AGENTS.md) first for repository-wide rules and anti-patterns.

## Scope

- 49 standalone `.cs` examples, stored directly in this folder.
- API families: PostScript/EPS (47), XPS (2).
- 47 of 49 need Windows (PostScript/EPS rendering or `System.Drawing.Common`).

## Namespaces used

- `using System;` (49/49 files)
- `using Aspose.Page.EPS;` (47/49 files)
- `using Aspose.Page.EPS.Device;` (44/49 files)
- `using System.IO;` (39/49 files)
- `using System.Drawing;` (24/49 files)
- `using Aspose.Page;` (4/49 files)
- `using System.Drawing.Drawing2D;` (4/49 files)
- `using Aspose.Page.EPS.XMP;` (2/49 files)
- `using Aspose.Page.XPS;` (2/49 files)
- `using System.IO.Compression;` (2/49 files)
- `using System.Text;` (2/49 files)
- `using Aspose.Page.Drawing;` (1/49 files)

## Key APIs in this category

`PsDocument` (46), `PsSaveOptions` (40), `Save` (32), `PsSaveFormat` (13), `PageConstants` (12), `Margins` (6), `AddRectangle` (6), `Units` (3), `ResizeEps` (3), `Add` (3), `AddEllipse` (3), `CropEps` (2)

## Starter example

The shortest verified program in this folder, [`keep-default-a4-size-multipaged-false.cs`](./keep-default-a4-size-multipaged-false.cs):

```csharp
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";
        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions(); // defaults to A4 size
            PsDocument document = new PsDocument(outPsStream, options, false);
            document.ClosePage(); // close the single opened page
            document.Save();
        }
        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
```

## Files in this folder

| File | Title | Key APIs | Runs on |
|---|---|---|---|
| [a3-landscape-dimensions-via-pagesize-pageconstants](./a3-landscape-dimensions-via-pagesize-pageconstants.cs) | With A3 landscape dimensions via PageSize | `PsSaveOptions`, `PsSaveFormat`, `PageConstants`, `Margins` | Windows |
| [apply-both-size-bounds-transformations-sequentially](./apply-both-size-bounds-transformations-sequentially.cs) | Apply both size | `PsDocument`, `Units`, `ResizeEps`, `CropEps` | Windows |
| [apply-size-bounds-transformations-sequentially](./apply-size-bounds-transformations-sequentially.cs) | Apply size | `PsDocument`, `Units`, `ResizeEps`, `ExtractEpsBoundingBox` | Windows |
| [close-page-after-adding-content-save](./close-page-after-adding-content-save.cs) | Close the page after adding content | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [create-multi-page-ps-document-multipaged](./create-multi-page-ps-document-multipaged.cs) | Create a multi‑page PS document by setting multiPaged to true | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [create-single-page-postscript-document-default](./create-single-page-postscript-document-default.cs) | Create a single‑page PostScript document with default settings | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [crop-central-region-edit-xmp-metadata](./crop-central-region-edit-xmp-metadata.cs) | Crop central region | `PsDocument`, `XmpMetadata`, `XmpValue`, `Add` | Windows |
| [crop-square-region-resize-save-final](./crop-square-region-resize-save-final.cs) | Crop a square region | `PsDocument`, `Units`, `CropEps`, `ResizeEps` | Windows |
| [default-a4-portrait-size-zero-margins](./default-a4-portrait-size-zero-margins.cs) | With default A4 portrait size | `PsSaveOptions`, `PageConstants`, `Margins`, `PsDocument` | Windows |
| [default-margins-add-three-pages-multipaged](./default-margins-add-three-pages-multipaged.cs) | With default margins | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [default-settings-ensuring-remains-single-page](./default-settings-ensuring-remains-single-page.cs) | Using default settings | `PsSaveOptions`, `PsSaveFormat`, `PsDocument`, `Save` | Windows |
| [define-eps-document-letter-page-size](./define-eps-document-letter-page-size.cs) | Define an EPS document with Letter page size using PageConstants | `PsSaveOptions`, `PageConstants`, `Margins`, `PsDocument` | Windows |
| [define-ps-document-a3-landscape-size](./define-ps-document-a3-landscape-size.cs) | Define a PS document with A3 landscape size using PageSize | `PsSaveOptions`, `PageConstants`, `Margins`, `PsDocument` | Windows |
| [define-ps-document-letter-page-size](./define-ps-document-letter-page-size.cs) | Define a PS document with Letter page size via PageConstants | `PsSaveOptions`, `PageConstants`, `PsDocument`, `Save` | Windows |
| [edit-both-structural-comments-xmp-metadata](./edit-both-structural-comments-xmp-metadata.cs) | Edit both structural comments | `PsDocument`, `XmpMetadata`, `XmpValue`, `Add` | Windows |
| [edit-structural-comments-add-custom-tags](./edit-structural-comments-add-custom-tags.cs) | Edit structural comments to add custom tags | `PsDocument` | Windows |
| [edit-structural-comments-include-revision-number](./edit-structural-comments-include-revision-number.cs) | Edit structural comments to include revision number | `PsDocument` | Windows |
| [explicitly-saveformat-ps-save-resulting-file](./explicitly-saveformat-ps-save-resulting-file.cs) | Explicitly set SaveFormat to PS | `PsSaveOptions`, `PsSaveFormat`, `PsDocument`, `Save` | Windows |
| [extract-document-parts-write-part-names](./extract-document-parts-write-part-names.cs) | Extract document parts | `XpsDocument`, `AddPage`, `Save`, `Add` | Any OS |
| [generate-single-page-eps-document-default](./generate-single-page-eps-document-default.cs) | Generate a single‑page EPS document using default page size | `PsSaveOptions`, `PsSaveFormat`, `PsDocument`, `Save` | Windows |
| [generate-static-ps-file-multiple-graphic](./generate-static-ps-file-multiple-graphic.cs) | Generate a static PS file with multiple graphic elements | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `AddEllipse` | Windows |
| [keep-default-a4-size-multipaged-false](./keep-default-a4-size-multipaged-false.cs) | Keep default A4 size | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [landscape-orientation-pageconstants-save-file-default](./landscape-orientation-pageconstants-save-file-default.cs) | With landscape orientation by using PageConstants | `PsSaveOptions`, `PageConstants`, `PsDocument`, `AddRectangle` | Windows |
| [multipaged-true-generate-five-pages-save](./multipaged-true-generate-five-pages-save.cs) | With multiPaged set to true | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [page-size-a3-landscape-via-pageconstants](./page-size-a3-landscape-via-pageconstants.cs) | Set page size to A3 landscape via PageConstants | `PsSaveOptions`, `PageConstants`, `PsDocument`, `Save` | Windows |
| [page-size-a3-portrait-pageconstants-save](./page-size-a3-portrait-pageconstants-save.cs) | Set page size to A3 portrait using PageConstants | `PsSaveOptions`, `PageConstants`, `PsDocument`, `Save` | Windows |
| [page-size-a4-ensure-single-page](./page-size-a4-ensure-single-page.cs) | Set page size to A4 | `PsSaveOptions`, `PsSaveFormat`, `PsDocument`, `Save` | Windows |
| [page-size-a4-margins-zero](./page-size-a4-margins-zero.cs) | Set page size to A4 | `PsSaveOptions`, `PageConstants`, `Margins`, `PsDocument` | Windows |
| [page-size-a4-orientation-landscape](./page-size-a4-orientation-landscape.cs) | Set page size to A4 | `PsSaveOptions`, `PageConstants`, `PsDocument`, `Save` | Windows |
| [page-size-a4-orientation-portrait](./page-size-a4-orientation-portrait.cs) | Set page size to A4 | `PsSaveOptions`, `PageConstants`, `PsDocument`, `Save` | Windows |
| [page-size-letter-ensure-single-page](./page-size-letter-ensure-single-page.cs) | Set page size to Letter | `PsSaveOptions`, `PsSaveFormat`, `PsDocument`, `Save` | Windows |
| [page-size-letter-keep-default-margins](./page-size-letter-keep-default-margins.cs) | Set page size to Letter | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [page-size-letter-margins-zero](./page-size-letter-margins-zero.cs) | Set page size to Letter | `PsSaveOptions`, `Margins`, `PsDocument`, `Save` | Windows |
| [page-size-letter-orientation-landscape](./page-size-letter-orientation-landscape.cs) | Set page size to Letter | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [page-size-letter-orientation-portrait](./page-size-letter-orientation-portrait.cs) | Set page size to Letter | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [portrait-orientation-pageconstants-default-a4-size](./portrait-orientation-pageconstants-default-a4-size.cs) | With portrait orientation using PageConstants | `PsSaveOptions`, `PageConstants`, `PsDocument`, `Save` | Windows |
| [psdocument-add-gradient-fill-save-stream](./psdocument-add-gradient-fill-save-stream.cs) | Using PsDocument | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [psdocument-add-text-annotation](./psdocument-add-text-annotation.cs) | Using PsDocument | `PsSaveOptions`, `PsSaveFormat`, `PsDocument`, `Save` | Windows |
| [psdocument-draw-circle](./psdocument-draw-circle.cs) | Using PsDocument | `PsSaveOptions`, `PsSaveFormat`, `PsDocument`, `AddEllipse` | Windows |
| [psdocument-draw-line-chart-save-stream](./psdocument-draw-line-chart-save-stream.cs) | Using PsDocument | `PsSaveOptions`, `PsDocument`, `AddLine`, `Save` | Windows |
| [psdocument-draw-overlapping-shapes-save-stream](./psdocument-draw-overlapping-shapes-save-stream.cs) | Using PsDocument | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `AddEllipse` | Windows |
| [psdocument-draw-rectangle-save-stream](./psdocument-draw-rectangle-save-stream.cs) | Using PsDocument | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [psdocument-draw-text-custom-font-save](./psdocument-draw-text-custom-font-save.cs) | Using PsDocument | `PsSaveOptions`, `PsSaveFormat`, `PsDocument`, `Save` | Windows |
| [psdocument-embed-bitmap-image](./psdocument-embed-bitmap-image.cs) | Using PsDocument | `PsSaveOptions`, `PsSaveFormat`, `PsDocument`, `SaveImageAsEps` | Windows |
| [psdocument-embed-vector-graphics](./psdocument-embed-vector-graphics.cs) | Using PsDocument | `PsSaveOptions`, `PsSaveFormat`, `PsDocument`, `Save` | Windows |
| [psdocument-insert-text-save-stream](./psdocument-insert-text-save-stream.cs) | Using PsDocument | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [rename-xps-file-extension-zip-extract](./rename-xps-file-extension-zip-extract.cs) | Rename an XPS file extension to | `XpsDocument`, `AddPage`, `Save`, `ExtractToDirectory` | Any OS |
| [saveformat-eps-save-eps-file-respecting](./saveformat-eps-save-eps-file-respecting.cs) | Set SaveFormat to EPS | `PsSaveOptions`, `PsSaveFormat`, `PsDocument`, `Save` | Windows |
| [scratch-eps-save-options-save-single](./scratch-eps-save-options-save-single.cs) | From scratch with EPS save options | `PsSaveOptions`, `PsSaveFormat`, `PsDocument`, `Save` | Windows |
