---
name: conversion
description: C# examples for Conversion using Aspose.Page for .NET
language: csharp
framework: net10.0
parent: ../AGENTS.md
---

# AGENTS -- Conversion

> **Conversion** with Aspose.Page for .NET in C# -- **289** verified examples for `Aspose.Page` 26.9.0. Each `.cs` file is a standalone console program that was built and executed by the Aspose.Page examples agent before it was published.

## Persona

You are a C# developer working with Aspose.Page for .NET in the **Conversion** category.
Read the root [AGENTS.md](../AGENTS.md) first for repository-wide rules and anti-patterns.

## Scope

- 289 standalone `.cs` examples, stored directly in this folder.
- API families: PostScript/EPS (235), XPS (51), XPS + PostScript/EPS (3).
- 275 of 289 need Windows (PostScript/EPS rendering or `System.Drawing.Common`).

## Namespaces used

- `using System;` (289/289 files)
- `using Aspose.Page.EPS;` (238/289 files)
- `using System.IO;` (230/289 files)
- `using Aspose.Page.EPS.Device;` (217/289 files)
- `using System.Drawing;` (103/289 files)
- `using Aspose.Page.XPS;` (54/289 files)
- `using Aspose.Page.XPS.Presentation.Pdf;` (38/289 files)
- `using Aspose.Page.Drawing.Imaging;` (28/289 files)
- `using Aspose.Page.XPS.Features.EventBasedModifications;` (28/289 files)
- `using Aspose.Page.EPS.XMP;` (17/289 files)
- `using Aspose.Page.XPS.XpsModel;` (16/289 files)
- `using Aspose.Page.XPS.Presentation.Image;` (14/289 files)
- `using Aspose.Page.Drawing;` (12/289 files)
- `using System.Drawing.Drawing2D;` (7/289 files)
- `using System.Xml;` (3/289 files)
- `using Aspose.Page.Drawing.Drawing2D;` (2/289 files)
- `using System.Linq;` (2/289 files)
- `using Aspose.Page;` (1/289 files)
- `using System.Text;` (1/289 files)

## Key APIs in this category

`PsDocument` (236), `PsSaveOptions` (171), `SaveImageAsEps` (154), `XpsDocument` (49), `PdfSaveOptions` (41), `CreateDirectory` (40), `ImageSaveOptions` (32), `BeforePageSavingEventHandler` (28), `PageAPI` (28), `ImageFormat` (28), `XmpMetadata` (17), `SaveAsPdf` (16)

## Starter example

The shortest verified program in this folder, [`convert-jpg-eps-only-string-parameters.cs`](./convert-jpg-eps-only-string-parameters.cs):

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

## Files in this folder

| File | Title | Key APIs | Runs on |
|---|---|---|---|
| [add-comment-document-number-page-via](./add-comment-document-number-page-via.cs) | Add a comment document number to page via a BeforePageSavingEventHandler | `BeforePageSavingEventHandler`, `PageAPI`, `XpsGlyphs`, `XpsDocument` | Windows |
| [add-footer-absolute-page-number-handle](./add-footer-absolute-page-number-handle.cs) | Add a footer with the absolute page number in Handle | `XpsDocument`, `XpsCanvas`, `XpsGlyphs`, `PdfSaveOptions` | Windows |
| [add-footer-relative-page-number-beforepagesavingeventhandler](./add-footer-relative-page-number-beforepagesavingeventhandler.cs) | Add a footer showing the relative page number in a BeforePageSavingEventHandler | `BeforePageSavingEventHandler`, `PageAPI`, `XpsDocument`, `PdfSaveOptions` | Windows |
| [add-header-document-number-page-via](./add-header-document-number-page-via.cs) | Add a header with document number to page via a BeforePageSavingEventHandler | `BeforePageSavingEventHandler`, `PageAPI`, `XpsGlyphs`, `XpsDocument` | Windows |
| [add-header-output-page-number-beforepagesavingeventhandler](./add-header-output-page-number-beforepagesavingeventhandler.cs) | Add a header using the output page number in a BeforePageSavingEventHandler | `BeforePageSavingEventHandler`, `PageAPI`, `XpsDocument`, `PdfSaveOptions` | Windows |
| [add-header-page-number-1-3](./add-header-page-number-1-3.cs) | Add a header with page number to 1‑3 via a BeforePageSavingEventHandler | `BeforePageSavingEventHandler`, `PageAPI`, `XpsGlyphs`, `XpsDocument` | Windows |
| [add-hyperlink-next-page-beforepagesavingeventhandler-convert](./add-hyperlink-next-page-beforepagesavingeventhandler-convert.cs) | Add a hyperlink to the next page in a BeforePageSavingEventHandler | `BeforePageSavingEventHandler`, `PageAPI`, `XpsPathGeometry`, `XpsPath` | Windows |
| [add-hyperlink-page-last-page-via](./add-hyperlink-page-last-page-via.cs) | Add a hyperlink on page to last page via a BeforePageSavingEventHandler | `BeforePageSavingEventHandler`, `XpsDocument`, `PageAPI`, `XpsPathGeometry` | Windows |
| [add-range-indicator-output-page-number](./add-range-indicator-output-page-number.cs) | Add a range indicator output page number in a BeforePageSavingEventHandler | `BeforePageSavingEventHandler`, `PageAPI`, `XpsDocument`, `PdfSaveOptions` | Windows |
| [add-watermark-each-page-overriding-handle](./add-watermark-each-page-overriding-handle.cs) | Add a watermark to each page by overriding Handle in a BeforePageSavingEventHan… | `BeforePageSavingEventHandler`, `PageAPI`, `XpsDocument`, `PdfSaveOptions` | Windows |
| [add-watermark-page-number-beforepagesavingeventhandler-convert](./add-watermark-page-number-beforepagesavingeventhandler-convert.cs) | Add a watermark containing the page number in a BeforePageSavingEventHandler | `XpsDocument`, `PdfSaveOptions`, `BeforePageSavingEventHandler`, `PageAPI` | Windows |
| [add-watermark-page-number-even-pages](./add-watermark-page-number-even-pages.cs) | Add a watermark page number to even pages via a BeforePageSavingEventHandler | `BeforePageSavingEventHandler`, `PageAPI`, `XpsDocument`, `PdfSaveOptions` | Windows |
| [add-watermark-pages-3-5-beforepagesavingeventhandler](./add-watermark-pages-3-5-beforepagesavingeventhandler.cs) | Add a watermark to pages 3‑5 using a BeforePageSavingEventHandler | `BeforePageSavingEventHandler`, `PageAPI`, `XpsDocument`, `PdfSaveOptions` | Windows |
| [additionalfontsfolders-export-document-png](./additionalfontsfolders-export-document-png.cs) | Set AdditionalFontsFolders | `XpsDocument`, `XpsLoadOptions`, `PngSaveOptions`, `SmoothingMode` | Any OS |
| [additionalfontsfolders-export-pdf](./additionalfontsfolders-export-pdf.cs) | Set AdditionalFontsFolders | `PsDocument`, `PdfSaveOptions`, `CreateDirectory`, `SaveAsPdf` | Windows |
| [additionalfontsfolders-missing-fonts](./additionalfontsfolders-missing-fonts.cs) | Set AdditionalFontsFolders for missing fonts | `PsDocument`, `ImageSaveOptions`, `ImageFormat`, `SaveAsImagesBytes` | Windows |
| [additionalfontsfolders-save-converted-image-png](./additionalfontsfolders-save-converted-image-png.cs) | Set AdditionalFontsFolders | `PsDocument`, `ImageSaveOptions`, `SaveAsImage` | Windows |
| [apply-additionalfontsfolders-convert-tiff-imagesaveoptions](./apply-additionalfontsfolders-convert-tiff-imagesaveoptions.cs) | Apply AdditionalFontsFolders | `XpsDocument`, `TiffSaveOptions`, `SmoothingMode`, `CreateDirectory` | Any OS |
| [apply-default-imagesaveoptions-export-result-tiff](./apply-default-imagesaveoptions-export-result-tiff.cs) | Apply default ImageSaveOptions | `PsDocument`, `ImageSaveOptions`, `ImageFormat`, `SaveAsImagesBytes` | Windows |
| [apply-imagesaveoptions-additionalfontsfolders](./apply-imagesaveoptions-additionalfontsfolders.cs) | Apply ImageSaveOptions with AdditionalFontsFolders | `PsDocument`, `ImageSaveOptions`, `ImageFormat`, `SaveAsImage` | Windows |
| [apply-imagesaveoptions-convert-png](./apply-imagesaveoptions-convert-png.cs) | Apply ImageSaveOptions | `PsDocument`, `ImageSaveOptions`, `ImageFormat`, `SaveAsImagesBytes` | Windows |
| [apply-watermark-output-page-number-pages](./apply-watermark-output-page-number-pages.cs) | Apply a watermark output page number to pages via a BeforePageSavingEventHandler | `BeforePageSavingEventHandler`, `PageAPI`, `XpsGlyphs`, `XpsDocument` | Windows |
| [attach-custom-beforepagesavingeventhandler-inserts-navigation-hyperlinks](./attach-custom-beforepagesavingeventhandler-inserts-navigation-hyperlinks.cs) | Attach a custom BeforePageSavingEventHandler that inserts navigation hyperlinks | `BeforePageSavingEventHandler`, `PageAPI`, `XpsPathGeometry`, `XpsPath` | Windows |
| [batch-convert-eps-files-bmp-specifying](./batch-convert-eps-files-bmp-specifying.cs) | Batch convert EPS files to BMP while specifying AdditionalFontsFolders for font… | `PsDocument`, `ImageSaveOptions`, `ImageFormat`, `CreateDirectory` | Windows |
| [batch-convert-eps-files-pdf-applying](./batch-convert-eps-files-pdf-applying.cs) | Batch convert EPS files to PDF while applying PdfSaveOptions with default confi… | `PsDocument`, `PdfSaveOptions`, `SaveAsPdf` | Windows |
| [batch-convert-eps-files-png-applying](./batch-convert-eps-files-png-applying.cs) | Batch convert EPS files to PNG while applying AdditionalFontsFolders for missin… | `PsDocument`, `ImageSaveOptions`, `ImageFormat`, `CreateDirectory` | Windows |
| [batch-convert-gif-files-one-pssaveoptions](./batch-convert-gif-files-one-pssaveoptions.cs) | Batch convert GIF files using one PsSaveOptions configuration | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [batch-convert-local-outline-bitmap-type3](./batch-convert-local-outline-bitmap-type3.cs) | Batch convert local outline | `PsDocument`, `CreateDirectory` | Windows |
| [batch-convert-local-type1-pfb-files](./batch-convert-local-type1-pfb-files.cs) | Batch convert local Type1 PFB files to TTF | `PsDocument`, `CreateDirectory` | Windows |
| [batch-convert-multiple-eps-files-pdf](./batch-convert-multiple-eps-files-pdf.cs) | Batch convert multiple EPS files to PDF by iterating through a directory | `PsDocument`, `PdfSaveOptions`, `CreateDirectory`, `SaveAsPdf` | Windows |
| [batch-convert-multiple-ps-files-jpg](./batch-convert-multiple-ps-files-jpg.cs) | Batch convert multiple PS files to JPG while using default ImageSaveOptions con… | `PsDocument`, `ImageSaveOptions`, `ImageFormat`, `SaveAsImagesBytes` | Windows |
| [batch-convert-multiple-ps-files-pdf](./batch-convert-multiple-ps-files-pdf.cs) | Batch convert multiple PS files to PDF while using default PdfSaveOptions confi… | `PsDocument`, `PdfSaveOptions`, `SaveAsPdf` | Windows |
| [batch-convert-multiple-ps-files-png](./batch-convert-multiple-ps-files-png.cs) | Batch convert multiple PS files to PNG while using default ImageSaveOptions set… | `PsDocument`, `ImageSaveOptions`, `SaveAsImagesBytes` | Windows |
| [batch-convert-multiple-xps-files-bmp](./batch-convert-multiple-xps-files-bmp.cs) | Batch convert multiple XPS files to BMP while using default ImageSaveOptions | `XpsDocument`, `BmpSaveOptions`, `CreateDirectory`, `SaveAsImage` | Any OS |
| [batch-convert-type1-fonts-subdirectory-ttf](./batch-convert-type1-fonts-subdirectory-ttf.cs) | Batch convert Type1 fonts from a subdirectory to TTF | `PsDocument`, `CreateDirectory` | Windows |
| [batch-load-local-xps-files-xpsdocument](./batch-load-local-xps-files-xpsdocument.cs) | Batch load local XPS files with XpsDocument | `XpsDocument`, `XpsLoadOptions`, `BmpSaveOptions`, `SaveAsImageBytes` | Any OS |
| [batch-process-emf-files-creating-single](./batch-process-emf-files-creating-single.cs) | Batch process EMF files by creating a single PsSaveOptions object | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [call-saveimagetoeps-bitmap-output-stream-convert](./call-saveimagetoeps-bitmap-output-stream-convert.cs) | Call SaveImageToEps using a Bitmap | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [call-saveimagetoeps-bitmap-string-path-convert](./call-saveimagetoeps-bitmap-string-path-convert.cs) | Call SaveImageToEps using a Bitmap | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [call-saveimagetoeps-filestream-output-convert-png](./call-saveimagetoeps-filestream-output-convert-png.cs) | Call SaveImageToEps with a FileStream output to convert a PNG image to EPS | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [call-saveimagetoeps-gif-input-stream-eps](./call-saveimagetoeps-gif-input-stream-eps.cs) | Call SaveImageToEps for a GIF input stream | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [call-saveimagetoeps-string-output-path-convert](./call-saveimagetoeps-string-output-path-convert.cs) | Call SaveImageToEps with a string output path to convert a JPG image to EPS | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [configure-imagesaveoptions-default-settings-save-bmp](./configure-imagesaveoptions-default-settings-save-bmp.cs) | Configure ImageSaveOptions with default settings | `XpsDocument`, `BmpSaveOptions`, `Save`, `SaveAsImageBytes` | Any OS |
| [configure-pdfsaveoptions-default-settings-export-pdf](./configure-pdfsaveoptions-default-settings-export-pdf.cs) | Configure PdfSaveOptions with default settings | `PsDocument`, `PdfSaveOptions`, `SaveAsPdf` | Windows |
| [configure-pdfsaveoptions-default-settings](./configure-pdfsaveoptions-default-settings.cs) | Configure PdfSaveOptions with default settings | `PsDocument`, `PdfSaveOptions`, `SaveAsPdf` | Windows |
| [configure-pdfsaveoptions-select-odd-pages-add](./configure-pdfsaveoptions-select-odd-pages-add.cs) | Configure PdfSaveOptions to select odd pages | `BeforePageSavingEventHandler`, `PageAPI`, `XpsDocument`, `PdfSaveOptions` | Windows |
| [configure-pdfsaveoptions-specify-additionalfontsfolders-convert-ps](./configure-pdfsaveoptions-specify-additionalfontsfolders-convert-ps.cs) | Configure PdfSaveOptions to specify AdditionalFontsFolders | `PsDocument`, `PdfSaveOptions`, `SaveAsPdf` | Windows |
| [configure-pssaveoptions-convert-bmp-image-eps](./configure-pssaveoptions-convert-bmp-image-eps.cs) | Configure PsSaveOptions | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [configure-pssaveoptions-convert-jpg-image-eps](./configure-pssaveoptions-convert-jpg-image-eps.cs) | Configure PsSaveOptions | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [configure-pssaveoptions-convert-png-image-eps](./configure-pssaveoptions-convert-png-image-eps.cs) | Configure PsSaveOptions | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [configure-pssaveoptions-convert-tiff-image-eps](./configure-pssaveoptions-convert-tiff-image-eps.cs) | Configure PsSaveOptions | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [convert-bitmap-based-type3-font-local](./convert-bitmap-based-type3-font-local.cs) | Convert a bitmap-based Type3 font from a local source path to TTF | `PsDocument`, `CreateDirectory` | Windows |
| [convert-bmp-eps-only-string-parameters](./convert-bmp-eps-only-string-parameters.cs) | Convert BMP to EPS using only string parameters while applying default PsSaveOp… | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [convert-bmp-image-eps-bitmap-object](./convert-bmp-image-eps-bitmap-object.cs) | Convert a BMP image to EPS using a Bitmap object as source | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [convert-bmp-image-eps-calculating-point](./convert-bmp-image-eps-calculating-point.cs) | Convert a BMP image to EPS | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [convert-bmp-image-eps-default-pssaveoptions](./convert-bmp-image-eps-default-pssaveoptions.cs) | Convert a BMP image to EPS using default PsSaveOptions with Bitmap input | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [convert-bmp-image-eps-loading-file](./convert-bmp-image-eps-loading-file.cs) | Convert a BMP image to EPS by loading from a file path | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [convert-bmp-image-eps-loading-stream](./convert-bmp-image-eps-loading-stream.cs) | Convert a BMP image to EPS by loading from a stream | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [convert-bmp-image-file-eps-string](./convert-bmp-image-file-eps-string.cs) | Convert a BMP image file to EPS using string paths for input | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [convert-emf-bitmap-eps-providing-output](./convert-emf-bitmap-eps-providing-output.cs) | Convert an EMF Bitmap to EPS by providing an output stream | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [convert-emf-file-eps-default-save](./convert-emf-file-eps-default-save.cs) | Convert an EMF file to EPS with default save options | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [convert-emf-image-eps-file-path](./convert-emf-image-eps-file-path.cs) | Convert an EMF image to EPS using file path strings with default PsSaveOptions | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [convert-emf-image-eps-passing-input](./convert-emf-image-eps-passing-input.cs) | Convert an EMF image to EPS by passing input | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [convert-emf-image-eps-without-requesting](./convert-emf-image-eps-without-requesting.cs) | Convert an EMF image to EPS without requesting font embedding | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [convert-emf-image-located-nested-folder](./convert-emf-image-located-nested-folder.cs) | Convert an EMF image located in a nested folder to EPS | `PsDocument`, `PsSaveOptions`, `CreateDirectory`, `SaveImageAsEps` | Windows |
| [convert-first-last-pages-adding-header](./convert-first-last-pages-adding-header.cs) | Convert the first | `BeforePageSavingEventHandler`, `PageAPI`, `XpsDocument`, `PdfSaveOptions` | Windows |
| [convert-gif-bitmap-eps-output-stream](./convert-gif-bitmap-eps-output-stream.cs) | Convert a GIF Bitmap to EPS using an output stream together with a custom PsSav… | `PsSaveOptions`, `PsSaveFormat`, `PsDocument`, `SaveImageAsEps` | Windows |
| [convert-gif-file-eps-input-output](./convert-gif-file-eps-input-output.cs) | Convert a GIF file to EPS using input | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [convert-gif-image-eps-calling-saveimagetoeps](./convert-gif-image-eps-calling-saveimagetoeps.cs) | Convert a GIF image to EPS by calling SaveImageToEps overload with Bitmap source | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [convert-gif-image-eps-custom-save](./convert-gif-image-eps-custom-save.cs) | Convert a GIF image to EPS with custom save options | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [convert-gif-image-eps-providing-input](./convert-gif-image-eps-providing-input.cs) | Convert a GIF image to EPS by providing input | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [convert-gif-image-eps-without-requesting](./convert-gif-image-eps-without-requesting.cs) | Convert a GIF image to EPS without requesting font embedding | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [convert-jpeg-image-eps-format-store](./convert-jpeg-image-eps-format-store.cs) | Convert a JPEG image to EPS format | `PsSaveOptions`, `PsDocument`, `CreateDirectory`, `SaveImageAsEps` | Windows |
| [convert-jpg-eps-only-string-parameters](./convert-jpg-eps-only-string-parameters.cs) | Convert JPG to EPS using only string parameters while applying default PsSaveOp… | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [convert-jpg-image-eps-bitmap-object](./convert-jpg-image-eps-bitmap-object.cs) | Convert a JPG image to EPS using a Bitmap object as source | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [convert-jpg-image-eps-default-pssaveoptions](./convert-jpg-image-eps-default-pssaveoptions.cs) | Convert a JPG image to EPS using default PsSaveOptions with string input | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [convert-jpg-image-eps-deriving-physical](./convert-jpg-image-eps-deriving-physical.cs) | Convert a JPG image to EPS | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [convert-jpg-image-eps-loading-stream](./convert-jpg-image-eps-loading-stream.cs) | Convert a JPG image to EPS by loading from a stream | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [convert-jpg-image-file-eps-string](./convert-jpg-image-file-eps-string.cs) | Convert a JPG image file to EPS using string paths for input | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [convert-local-type1-font-file-ttf](./convert-local-type1-font-file-ttf.cs) | Convert a local Type1 font file to TTF | `PsDocument`, `CreateDirectory` | Windows |
| [convert-local-type1-font-ttf-rename](./convert-local-type1-font-ttf-rename.cs) | Convert a local Type1 font to TTF | `PsDocument`, `CreateDirectory` | Windows |
| [convert-local-type3-font-ttf-rename](./convert-local-type3-font-ttf-rename.cs) | Convert a local Type3 font to TTF | `PsDocument`, `CreateDirectory` | Windows |
| [convert-png-eps-only-string-parameters](./convert-png-eps-only-string-parameters.cs) | Convert PNG to EPS using only string parameters while applying default PsSaveOp… | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [convert-png-image-eps-bitmap-object](./convert-png-image-eps-bitmap-object.cs) | Convert a PNG image to EPS using a Bitmap object as source | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [convert-png-image-eps-default-pssaveoptions](./convert-png-image-eps-default-pssaveoptions.cs) | Convert a PNG image to EPS using default PsSaveOptions with FileStream input | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [convert-png-image-eps-format-save](./convert-png-image-eps-format-save.cs) | Convert a PNG image to EPS format | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [convert-png-image-eps-loading-bitmap](./convert-png-image-eps-loading-bitmap.cs) | Convert a PNG image to EPS by loading from a Bitmap object | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [convert-png-image-eps-loading-stream](./convert-png-image-eps-loading-stream.cs) | Convert a PNG image to EPS by loading from a stream | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [convert-png-image-file-eps-string](./convert-png-image-file-eps-string.cs) | Convert a PNG image file to EPS using string paths for input | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [convert-tiff-eps-only-string-parameters](./convert-tiff-eps-only-string-parameters.cs) | Convert TIFF to EPS using only string parameters while applying default PsSaveO… | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [convert-tiff-image-eps-bitmap-object](./convert-tiff-image-eps-bitmap-object.cs) | Convert a TIFF image to EPS using a Bitmap object as source | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [convert-tiff-image-eps-default-pssaveoptions](./convert-tiff-image-eps-default-pssaveoptions.cs) | Convert a TIFF image to EPS using default PsSaveOptions with Bitmap input | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [convert-tiff-image-eps-loading-file](./convert-tiff-image-eps-loading-file.cs) | Convert a TIFF image to EPS by loading from a file path | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [convert-tiff-image-eps-loading-stream](./convert-tiff-image-eps-loading-stream.cs) | Convert a TIFF image to EPS by loading from a stream | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [convert-tiff-image-file-eps-string](./convert-tiff-image-file-eps-string.cs) | Convert a TIFF image file to EPS using string paths for input | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [convert-type1-font-c-net-api](./convert-type1-font-c-net-api.cs) | Convert a Type1 font using C# | `PsDocument`, `CreateDirectory` | Windows |
| [convert-type1-font-local-source-path](./convert-type1-font-local-source-path.cs) | Convert a Type1 font from a local source path | `PsDocument`, `CreateDirectory` | Windows |
| [convert-type3-font-c-net-api](./convert-type3-font-c-net-api.cs) | Convert a Type3 font using C# | `PsDocument`, `PsDocumentException`, `CreateDirectory` | Windows |
| [convert-type3-font-local-path-write](./convert-type3-font-local-path-write.cs) | Convert a Type3 font from a local path | `PsDocument` | Windows |
| [convert-type3-font-local-source-path](./convert-type3-font-local-source-path.cs) | Convert a Type3 font from a local source path | `PsDocument`, `CreateDirectory` | Windows |
| [convert-vector-based-type3-font-local](./convert-vector-based-type3-font-local.cs) | Convert a vector-based Type3 font from a local source path to TTF | `PsDocument`, `CreateDirectory` | Windows |
| [create-bitmap-bmp-file-save-eps](./create-bitmap-bmp-file-save-eps.cs) | Create a Bitmap from a BMP file | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [create-bitmap-emf-file-generate-eps](./create-bitmap-emf-file-generate-eps.cs) | Create a Bitmap from an EMF file | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [create-bitmap-jpg-file-convert-eps-store](./create-bitmap-jpg-file-convert-eps-store.cs) | Create a Bitmap from a JPG file | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [create-bitmap-jpg-file-convert-eps](./create-bitmap-jpg-file-convert-eps.cs) | Create a Bitmap from a JPG file | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [create-bitmap-png-file-convert-eps-store](./create-bitmap-png-file-convert-eps-store.cs) | Create a Bitmap from a PNG file | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [create-bitmap-png-file-convert-eps](./create-bitmap-png-file-convert-eps.cs) | Create a Bitmap from a PNG file | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [create-bitmap-tiff-file-save-eps](./create-bitmap-tiff-file-save-eps.cs) | Create a Bitmap from a TIFF file | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [create-default-pssaveoptions-load-bmp-image](./create-default-pssaveoptions-load-bmp-image.cs) | Create default PsSaveOptions | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [create-default-pssaveoptions-open-bmp-image](./create-default-pssaveoptions-open-bmp-image.cs) | Create default PsSaveOptions | `PsSaveOptions`, `PsDocument`, `XmpMetadata`, `XmpValue` | Windows |
| [create-footer-relative-output-page-numbers](./create-footer-relative-output-page-numbers.cs) | Create a footer with relative‑output page numbers in a BeforePageSavingEventHan… | `BeforePageSavingEventHandler`, `PageAPI`, `XpsDocument`, `PdfSaveOptions` | Windows |
| [create-input-filestream-emf-output-filestream](./create-input-filestream-emf-output-filestream.cs) | Create input FileStream for EMF | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [create-input-filestream-gif-output-filestream](./create-input-filestream-gif-output-filestream.cs) | Create input FileStream for GIF | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [create-input-filestream-jpg-source-convert](./create-input-filestream-jpg-source-convert.cs) | Create input FileStream for a JPG source | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [create-input-filestream-png-source-convert](./create-input-filestream-png-source-convert.cs) | Create input FileStream for a PNG source | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [create-input-output-filestream-objects-different](./create-input-output-filestream-objects-different.cs) | Create input | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [create-pssaveoptions-instance-apply-when-converting](./create-pssaveoptions-instance-apply-when-converting.cs) | Create a PsSaveOptions instance | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [create-pssaveoptions-instance-needed-properties-use](./create-pssaveoptions-instance-needed-properties-use.cs) | Create a PsSaveOptions instance | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [create-pssaveoptions-instance-reuse-convert-multiple](./create-pssaveoptions-instance-reuse-convert-multiple.cs) | Create a PsSaveOptions instance | `PsSaveOptions`, `PsDocument`, `CreateDirectory`, `SaveImageAsEps` | Windows |
| [create-pssaveoptions-object-convert-gif-bitmap](./create-pssaveoptions-object-convert-gif-bitmap.cs) | Create a PsSaveOptions object | `PsSaveOptions`, `PsDocument`, `CreateDirectory`, `SaveImageAsEps` | Windows |
| [create-pssaveoptions-object-keep-defaults-apply](./create-pssaveoptions-object-keep-defaults-apply.cs) | Create a PsSaveOptions object | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [create-pssaveoptions-open-bmp-image-convert](./create-pssaveoptions-open-bmp-image-convert.cs) | Create PsSaveOptions | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [draw-page-number-stamp-page-number](./draw-page-number-stamp-page-number.cs) | Draw a page‑number stamp using the page number in a BeforePageSavingEventHandler | `BeforePageSavingEventHandler`, `PageAPI`, `XpsDocument`, `PdfSaveOptions` | Windows |
| [eps-file-additionalfontsfolders-convert-tiff](./eps-file-additionalfontsfolders-convert-tiff.cs) | From an EPS file | `PsDocument`, `ImageSaveOptions`, `ImageFormat`, `SaveAsImage` | Windows |
| [eps-file-additionalfontsfolders](./eps-file-additionalfontsfolders.cs) | From an EPS file | `PsDocument`, `ImageSaveOptions`, `ImageFormat`, `SaveAsImagesBytes` | Windows |
| [execute-emf-eps-conversion-programmatically-within](./execute-emf-eps-conversion-programmatically-within.cs) | Execute EMF to EPS conversion programmatically within a C# application using Sa… | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [execute-emf-eps-conversion-saveimagetoeps-overload](./execute-emf-eps-conversion-saveimagetoeps-overload.cs) | Execute EMF to EPS conversion using SaveImageToEps overload that accepts Bitmap… | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [generate-bitmap-gif-source-produce-eps](./generate-bitmap-gif-source-produce-eps.cs) | Generate a Bitmap from a GIF source | `PsSaveOptions`, `PsSaveFormat`, `PsDocument`, `Save` | Windows |
| [generate-eps-bmp-image-default-pssaveoptions](./generate-eps-bmp-image-default-pssaveoptions.cs) | Generate EPS from a BMP image using default PsSaveOptions without additional pa… | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [generate-eps-jpg-image-default-pssaveoptions](./generate-eps-jpg-image-default-pssaveoptions.cs) | Generate EPS from a JPG image using default PsSaveOptions without additional pa… | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [generate-eps-output-emf-bitmap-preserving](./generate-eps-output-emf-bitmap-preserving.cs) | Generate EPS output from an EMF Bitmap while preserving original image resoluti… | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [generate-eps-png-image-default-pssaveoptions](./generate-eps-png-image-default-pssaveoptions.cs) | Generate EPS from a PNG image using default PsSaveOptions without additional pa… | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [generate-eps-tiff-image-default-pssaveoptions](./generate-eps-tiff-image-default-pssaveoptions.cs) | Generate EPS from a TIFF image using default PsSaveOptions without additional p… | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [image-resolution-150-dpi-save-rendered](./image-resolution-150-dpi-save-rendered.cs) | Set image resolution to 150 DPI | `PsDocument`, `ImageSaveOptions`, `ImageFormat`, `SaveAsImage` | Windows |
| [imagesaveoptions-default-settings-save-jpg](./imagesaveoptions-default-settings-save-jpg.cs) | Set ImageSaveOptions with default settings | `PsDocument`, `ImageSaveOptions`, `ImageFormat`, `SaveAsImagesBytes` | Windows |
| [imagesaveoptions-resolution-300-dpi-render-png](./imagesaveoptions-resolution-300-dpi-render-png.cs) | Set ImageSaveOptions | `PsDocument`, `ImageSaveOptions`, `ImageFormat`, `CreateDirectory` | Windows |
| [imagesaveoptions-resolution-600-dpi-save-rendered](./imagesaveoptions-resolution-600-dpi-save-rendered.cs) | Set ImageSaveOptions | `PsDocument`, `ImageSaveOptions`, `ImageFormat`, `SaveAsImagesBytes` | Windows |
| [imagesaveoptions-resolution-72-dpi-save-rendered](./imagesaveoptions-resolution-72-dpi-save-rendered.cs) | Set ImageSaveOptions | `PsDocument`, `ImageSaveOptions`, `SaveAsImage` | Windows |
| [initialize-default-pssaveoptions-apply-them-convert-jpg](./initialize-default-pssaveoptions-apply-them-convert-jpg.cs) | Initialize default PsSaveOptions | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [initialize-default-pssaveoptions-apply-them-convert-png](./initialize-default-pssaveoptions-apply-them-convert-png.cs) | Initialize default PsSaveOptions | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [initialize-default-pssaveoptions-apply-them-convert-tiff](./initialize-default-pssaveoptions-apply-them-convert-tiff.cs) | Initialize default PsSaveOptions | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [initialize-default-pssaveoptions-apply-them-convert](./initialize-default-pssaveoptions-apply-them-convert.cs) | Initialize default PsSaveOptions | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [insert-document-number-page-label-during](./insert-document-number-page-label-during.cs) | Insert its document number into a page label during conversion | `XpsDocument`, `PdfSaveOptions`, `AddGlyphs`, `SaveAsPdf` | Windows |
| [insert-label-document-number-pages-2](./insert-label-document-number-pages-2.cs) | Insert a label with the document number on pages 2 | `BeforePageSavingEventHandler`, `PageAPI`, `XpsDocument`, `PdfSaveOptions` | Windows |
| [insert-marker-relative-page-number-beforepagesavingeventhandler](./insert-marker-relative-page-number-beforepagesavingeventhandler.cs) | Insert a marker using the relative page number in a BeforePageSavingEventHandler | `BeforePageSavingEventHandler`, `PageAPI`, `XpsDocument`, `PdfSaveOptions` | Windows |
| [insert-navigation-hyperlink-first-page-beforepagesavingeventhandler](./insert-navigation-hyperlink-first-page-beforepagesavingeventhandler.cs) | Insert a navigation hyperlink on the first page using a BeforePageSavingEventHa… | `BeforePageSavingEventHandler`, `PageAPI`, `XpsPathGeometry`, `XpsPath` | Windows |
| [insert-title-overlay-first-page-via](./insert-title-overlay-first-page-via.cs) | Insert a title overlay on the first page via a BeforePageSavingEventHandler | `BeforePageSavingEventHandler`, `PageAPI`, `XpsDocument`, `PdfSaveOptions` | Windows |
| [instantiate-pssaveoptions-once-apply-converting-several](./instantiate-pssaveoptions-once-apply-converting-several.cs) | Instantiate PsSaveOptions once | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [instantiate-pssaveoptions-use-gif-eps-conversion](./instantiate-pssaveoptions-use-gif-eps-conversion.cs) | Instantiate PsSaveOptions | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [iterate-over-emf-files-folder-convert](./iterate-over-emf-files-folder-convert.cs) | Iterate over EMF files in a folder | `PsDocument`, `PsSaveOptions`, `CreateDirectory`, `SaveImageAsEps` | Windows |
| [iterate-over-eps-files-additionalfontsfolders-batch](./iterate-over-eps-files-additionalfontsfolders-batch.cs) | Iterate over EPS files | `PsDocument`, `PdfSaveOptions`, `SaveAsPdf` | Windows |
| [iterate-over-eps-files-apply-additionalfontsfolders](./iterate-over-eps-files-apply-additionalfontsfolders.cs) | Iterate over EPS files | `PsDocument`, `ImageSaveOptions`, `ImageFormat`, `CreateDirectory` | Windows |
| [iterate-over-folder-eps-files-load](./iterate-over-folder-eps-files-load.cs) | Iterate over a folder of EPS files | `PsDocument`, `ImageSaveOptions`, `ImageFormat`, `SaveAsImage` | Windows |
| [iterate-over-xps-files-load-each](./iterate-over-xps-files-load-each.cs) | Iterate over XPS files | `XpsDocument`, `PngSaveOptions`, `SaveAsImageBytes` | Any OS |
| [iterate-through-collection-ps-files-load](./iterate-through-collection-ps-files-load.cs) | Iterate through a collection of PS files | `PsDocument`, `ImageSaveOptions`, `ImageFormat`, `SaveAsImage` | Windows |
| [load-bmp-image-file-path-string](./load-bmp-image-file-path-string.cs) | Load a BMP image from a file path string | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [load-bmp-image-stream-map-dimensions](./load-bmp-image-stream-map-dimensions.cs) | Load a BMP image from a stream | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [load-emf-file-path-save-eps](./load-emf-file-path-save-eps.cs) | Load an EMF file from a path | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [load-emf-image-bitmap-save-eps](./load-emf-image-bitmap-save-eps.cs) | Load an EMF image into a Bitmap | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [load-emf-image-convert-custom-pssaveoptions](./load-emf-image-convert-custom-pssaveoptions.cs) | Load an EMF image | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [load-emf-image-convert-eps-bitmap-overload](./load-emf-image-convert-eps-bitmap-overload.cs) | Load EMF image | `PsSaveOptions`, `PsDocument`, `CreateDirectory`, `SaveImageAsEps` | Windows |
| [load-emf-image-convert-eps-bitmap](./load-emf-image-convert-eps-bitmap.cs) | Load EMF image | `PsSaveOptions`, `PsDocument`, `CreateDirectory`, `SaveImageAsEps` | Windows |
| [load-emf-image-memory-write-eps](./load-emf-image-memory-write-eps.cs) | Load an EMF image into memory | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [load-emf-image-relative-path-convert](./load-emf-image-relative-path-convert.cs) | Load an EMF image from a relative path | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [load-emf-image-via-filestream-convert](./load-emf-image-via-filestream-convert.cs) | Load EMF image via FileStream | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [load-eps-memorystream-pdf-output-page](./load-eps-memorystream-pdf-output-page.cs) | Load EPS from a MemoryStream | `PsDocument`, `PdfSaveOptions`, `SaveAsPdf` | Windows |
| [load-gif-image-bitmap-write-eps](./load-gif-image-bitmap-write-eps.cs) | Load a GIF image into a Bitmap | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [load-gif-image-convert-default-pssaveoptions](./load-gif-image-convert-default-pssaveoptions.cs) | Load a GIF image | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [load-gif-image-convert-eps-bitmap-overload](./load-gif-image-convert-eps-bitmap-overload.cs) | Load GIF image | `PsSaveOptions`, `PsDocument`, `CreateDirectory`, `SaveImageAsEps` | Windows |
| [load-gif-image-convert-eps-bitmap](./load-gif-image-convert-eps-bitmap.cs) | Load GIF image | `PsSaveOptions`, `PsDocument`, `CreateDirectory`, `SaveImageAsEps` | Windows |
| [load-gif-image-file-path-convert](./load-gif-image-file-path-convert.cs) | Load a GIF image from a file path | `PsSaveOptions`, `PsSaveFormat`, `PsDocument`, `SaveImageAsEps` | Windows |
| [load-gif-image-via-filestream-convert](./load-gif-image-via-filestream-convert.cs) | Load GIF image via FileStream | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [load-jpg-image-convert-eps-default](./load-jpg-image-convert-eps-default.cs) | Load a JPG image | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [load-jpg-image-convert-eps-embed](./load-jpg-image-convert-eps-embed.cs) | Load a JPG image | `PsSaveOptions`, `PsDocument`, `XmpMetadata`, `XmpValue` | Windows |
| [load-jpg-image-convert-eps-modify](./load-jpg-image-convert-eps-modify.cs) | Load a JPG image | `PsSaveOptions`, `PsDocument`, `XmpMetadata`, `XmpValue` | Windows |
| [load-jpg-image-file-path-string](./load-jpg-image-file-path-string.cs) | Load a JPG image from a file path string | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [load-jpg-image-stream-map-dimensions](./load-jpg-image-stream-map-dimensions.cs) | Load a JPG image from a stream | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [load-jpg-image-via-filestream-convert](./load-jpg-image-via-filestream-convert.cs) | Load a JPG image via FileStream | `PsSaveOptions`, `PsDocument`, `XmpMetadata`, `XmpValue` | Windows |
| [load-jpg-through-input-stream-convert](./load-jpg-through-input-stream-convert.cs) | Load a JPG through an input stream | `PsSaveOptions`, `PsDocument`, `Create`, `SaveImageAsEps` | Windows |
| [load-multi-page-ps-file-render](./load-multi-page-ps-file-render.cs) | Load a multi-page PS file | `PsDocument`, `ImageSaveOptions`, `ImageFormat`, `CreateDirectory` | Windows |
| [load-multi-page-xps-file-render](./load-multi-page-xps-file-render.cs) | Load a multi-page XPS file | `XpsDocument`, `PdfSaveOptions`, `AddPage`, `Save` | Windows |
| [load-multi-page-xps-file-transform](./load-multi-page-xps-file-transform.cs) | Load a multi-page XPS file | `XpsDocument`, `XpsPage`, `XpsMatrix`, `XpsContentElement` | Windows |
| [load-png-bitmap-convert-image-content](./load-png-bitmap-convert-image-content.cs) | Load a PNG bitmap | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [load-png-convert-eps-pssaveoptions-open](./load-png-convert-eps-pssaveoptions-open.cs) | Load a PNG | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `SaveImageAsEps` | Windows |
| [load-png-image-convert-eps-embed](./load-png-image-convert-eps-embed.cs) | Load a PNG image | `PsSaveOptions`, `PsDocument`, `XmpMetadata`, `XmpValue` | Windows |
| [load-png-image-file-path-convert](./load-png-image-file-path-convert.cs) | Load a PNG image from a file path | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [load-png-image-filestream-save-eps](./load-png-image-filestream-save-eps.cs) | Load a PNG image from a FileStream | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [load-png-image-stream-map-dimensions](./load-png-image-stream-map-dimensions.cs) | Load a PNG image from a stream | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [load-png-stream-convert-eps-extract](./load-png-stream-convert-eps-extract.cs) | Load a PNG stream | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `SaveImageAsEps` | Windows |
| [load-ps-input-stream-render-tiff](./load-ps-input-stream-render-tiff.cs) | Load a PS input stream | `PsDocument`, `ImageSaveOptions`, `ImageFormat`, `SaveAsImagesBytes` | Windows |
| [load-tiff-bitmap-convert-image-content](./load-tiff-bitmap-convert-image-content.cs) | Load a TIFF bitmap | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [load-tiff-image-convert-eps-duplicate](./load-tiff-image-convert-eps-duplicate.cs) | Load a TIFF image | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [load-tiff-image-convert-eps-embed](./load-tiff-image-convert-eps-embed.cs) | Load a TIFF image | `PsSaveOptions`, `PsDocument`, `XmpMetadata`, `XmpValue` | Windows |
| [load-tiff-image-file-path-convert](./load-tiff-image-file-path-convert.cs) | Load a TIFF image from a file path | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [load-tiff-image-filestream-convert-eps](./load-tiff-image-filestream-convert-eps.cs) | Load a TIFF image from a FileStream | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [load-tiff-image-stream-map-dimensions](./load-tiff-image-stream-map-dimensions.cs) | Load a TIFF image from a stream | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [load-tiff-stream-convert-eps-extract](./load-tiff-stream-convert-eps-extract.cs) | Load a TIFF stream | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `XmpValue` | Windows |
| [load-type1-font-file-convert-truetype](./load-type1-font-file-convert-truetype.cs) | Load a Type1 font file | `PsDocument`, `CreateDirectory` | Windows |
| [load-type1-font-used-postscript-document](./load-type1-font-used-postscript-document.cs) | Load a Type1 font used in a PostScript document | `PsDocument`, `CreateDirectory` | Windows |
| [load-type1-pfb-file-convert-truetype](./load-type1-pfb-file-convert-truetype.cs) | Load a Type1 | `PsDocument`, `CreateDirectory` | Windows |
| [load-type3-font-file-convert-truetype](./load-type3-font-file-convert-truetype.cs) | Load a Type3 font file | `PsDocument` | Windows |
| [load-type3-font-path-convert-ttf](./load-type3-font-path-convert-ttf.cs) | Load a Type3 font from a path | `PsDocument` | Windows |
| [load-xps-input-stream-render-pdf](./load-xps-input-stream-render-pdf.cs) | Load XPS from an input stream | `XpsDocument`, `XpsLoadOptions`, `PdfSaveOptions`, `AddPage` | Windows |
| [load-xps-memorystream-rotate-page-content](./load-xps-memorystream-rotate-page-content.cs) | Load XPS from a MemoryStream | `XpsDocument`, `XpsLoadOptions`, `XpsPage`, `PdfSaveOptions` | Windows |
| [loop-through-gif-images-directory-convert](./loop-through-gif-images-directory-convert.cs) | Loop through GIF images in a directory | `PsSaveOptions`, `PsDocument`, `CreateDirectory`, `SaveImageAsEps` | Windows |
| [open-bmp-image-filestream-convert-eps](./open-bmp-image-filestream-convert-eps.cs) | Open a BMP image FileStream | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [open-emf-file-input-stream-convert](./open-emf-file-input-stream-convert.cs) | Open an EMF file as an input stream | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [open-gif-file-input-stream-configure](./open-gif-file-input-stream-configure.cs) | Open a GIF file as an input stream | `PsSaveOptions`, `PsDocument`, `Create`, `SaveImageAsEps` | Windows |
| [open-gif-input-filestream-read-mode](./open-gif-input-filestream-read-mode.cs) | Open GIF input FileStream in read mode | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [open-jpg-file-convert-eps-reopen](./open-jpg-file-convert-eps-reopen.cs) | Open a JPG file | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `XmpValue` | Windows |
| [open-jpg-image-stream-convert-eps](./open-jpg-image-stream-convert-eps.cs) | Open a JPG image stream | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [open-png-image-stream-convert-eps](./open-png-image-stream-convert-eps.cs) | Open a PNG image stream | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [pdfsaveoptions-pagenumbers-list-annotate-selected-pages](./pdfsaveoptions-pagenumbers-list-annotate-selected-pages.cs) | Set PdfSaveOptions | `BeforePageSavingEventHandler`, `PageAPI`, `PdfSaveOptions`, `XpsDocument` | Windows |
| [perform-type1-ttf-conversion-c-net](./perform-type1-ttf-conversion-c-net.cs) | Perform Type1 to TTF conversion using C# | `PsDocument`, `CreateDirectory` | Windows |
| [perform-type3-ttf-conversion-c-net](./perform-type3-ttf-conversion-c-net.cs) | Perform Type3 to TTF conversion using C# | `PsDocument`, `CreateDirectory` | Windows |
| [pngsaveoptions-resolution-72-dpi-save-rendered](./pngsaveoptions-resolution-72-dpi-save-rendered.cs) | Set PngSaveOptions | `XpsDocument`, `PngSaveOptions`, `AddPage`, `Save` | Any OS |
| [prefix-each-page-title-document-number](./prefix-each-page-title-document-number.cs) | Prefix each page title with the document number in a BeforePageSavingEventHandl… | `BeforePageSavingEventHandler`, `PageAPI`, `XpsGlyphs`, `XpsDocument` | Windows |
| [produce-eps-file-gif-bitmap-ensuring](./produce-eps-file-gif-bitmap-ensuring.cs) | Produce EPS file from a GIF Bitmap | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [programmatically-convert-gif-image-eps-inside](./programmatically-convert-gif-image-eps-inside.cs) | Programmatically convert a GIF image to EPS inside a C# project by calling Save… | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [programmatically-invoke-saveimagetoeps-emf-input-stream](./programmatically-invoke-saveimagetoeps-emf-input-stream.cs) | Programmatically invoke SaveImageToEps with EMF input stream | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [ps-file-additionalfontsfolders-export-bmp](./ps-file-additionalfontsfolders-export-bmp.cs) | From a PS file | `PsDocument`, `ImageSaveOptions`, `ImageFormat`, `CreateDirectory` | Windows |
| [ps-file-configure-imagesaveoptions-export-bmp](./ps-file-configure-imagesaveoptions-export-bmp.cs) | From a PS file | `PsDocument`, `ImageSaveOptions`, `ImageFormat`, `SaveAsImage` | Windows |
| [ps-file-configure-imagesaveoptions-export-tiff](./ps-file-configure-imagesaveoptions-export-tiff.cs) | From a PS file | `PsDocument`, `ImageSaveOptions`, `ImageFormat`, `SaveAsImagesBytes` | Windows |
| [psdocument-configure-documented-save-options-save-bmp](./psdocument-configure-documented-save-options-save-bmp.cs) | With PsDocument | `PsDocument`, `ImageSaveOptions`, `ImageFormat`, `SaveAsImage` | Windows |
| [psdocument-configure-documented-save-options-save-jpg](./psdocument-configure-documented-save-options-save-jpg.cs) | With PsDocument | `PsDocument`, `ImageSaveOptions`, `ImageFormat`, `SaveAsImagesBytes` | Windows |
| [psdocument-configure-documented-save-options-save-png](./psdocument-configure-documented-save-options-save-png.cs) | With PsDocument | `PsDocument`, `ImageSaveOptions`, `ImageFormat`, `SaveAsImagesBytes` | Windows |
| [psdocument-configure-documented-save-options-save-tiff](./psdocument-configure-documented-save-options-save-tiff.cs) | With PsDocument | `PsDocument`, `ImageSaveOptions`, `ImageFormat`, `SaveAsImagesBytes` | Windows |
| [psdocument-configure-documented-save-options-save](./psdocument-configure-documented-save-options-save.cs) | With PsDocument | `PsDocument`, `PdfSaveOptions`, `CreateDirectory`, `SaveAsPdf` | Windows |
| [psdocument-configure-imagesaveoptions-save-bmp](./psdocument-configure-imagesaveoptions-save-bmp.cs) | Using PsDocument | `PsDocument`, `ImageSaveOptions`, `ImageFormat`, `SaveAsImage` | Windows |
| [psdocument-enable-convertfontstottf-save-options-save-png](./psdocument-enable-convertfontstottf-save-options-save-png.cs) | With PsDocument | `PsDocument`, `ImageSaveOptions`, `SaveAsImage` | Windows |
| [psdocument-enable-convertfontstottf-save-options-save](./psdocument-enable-convertfontstottf-save-options-save.cs) | With PsDocument | `PsDocument`, `PdfSaveOptions`, `SaveAsPdf` | Windows |
| [read-bmp-image-stream-convert-eps](./read-bmp-image-stream-convert-eps.cs) | Read a BMP image stream | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `XmpValue` | Windows |
| [read-emf-through-input-stream-apply](./read-emf-through-input-stream-apply.cs) | Read an EMF through an input stream | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [read-gif-file-absolute-path-transform](./read-gif-file-absolute-path-transform.cs) | Read a GIF file using an absolute path | `PsSaveOptions`, `PsDocument`, `CreateDirectory`, `SaveImageAsEps` | Windows |
| [read-gif-image-via-filestream-pipe](./read-gif-image-via-filestream-pipe.cs) | Read a GIF image via FileStream | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [read-gif-through-input-stream-apply](./read-gif-through-input-stream-apply.cs) | Read a GIF through an input stream | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [read-jpg-image-bitmap-convert-eps](./read-jpg-image-bitmap-convert-eps.cs) | Read a JPG image into a Bitmap | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `XmpValue` | Windows |
| [read-jpg-image-stream-convert-eps](./read-jpg-image-stream-convert-eps.cs) | Read a JPG image stream | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `SaveImageAsEps` | Windows |
| [read-jpg-image-via-filestream-convert](./read-jpg-image-via-filestream-convert.cs) | Read a JPG image via FileStream | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [read-jpg-stream-convert-eps-pssaveoptions](./read-jpg-stream-convert-eps-pssaveoptions.cs) | Read a JPG stream | `PsSaveOptions`, `PsDocument`, `XmpMetadata`, `XmpValue` | Windows |
| [read-png-bitmap-convert-eps-embed](./read-png-bitmap-convert-eps-embed.cs) | Read a PNG into a Bitmap | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `XmpValue` | Windows |
| [read-png-file-convert-eps-add](./read-png-file-convert-eps-add.cs) | Read a PNG file | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `XmpValue` | Windows |
| [read-png-image-via-filestream-convert](./read-png-image-via-filestream-convert.cs) | Read a PNG image via FileStream | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [read-png-via-filestream-convert-eps](./read-png-via-filestream-convert-eps.cs) | Read a PNG via FileStream | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `SaveImageAsEps` | Windows |
| [read-tiff-image-bitmap-convert-eps](./read-tiff-image-bitmap-convert-eps.cs) | Read a TIFF image into a Bitmap | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [render-content-pdf-save-options-save](./render-content-pdf-save-options-save.cs) | Render its content with PDF save options | `XpsDocument`, `PdfSaveOptions`, `AddPage`, `Save` | Windows |
| [render-pdf-save-options-save-local](./render-pdf-save-options-save-local.cs) | Render it with PDF save options | `PsDocument`, `PdfSaveOptions`, `SaveAsPdf` | Windows |
| [save-bmp-image-eps-default-pssaveoptions](./save-bmp-image-eps-default-pssaveoptions.cs) | Save a BMP image as EPS using default PsSaveOptions with standard settings | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [save-eps-generated-bmp-image-file](./save-eps-generated-bmp-image-file.cs) | Save EPS generated from a BMP image to a file using a string path for output lo… | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [save-eps-generated-bmp-image-memory](./save-eps-generated-bmp-image-memory.cs) | Save EPS generated from a BMP image to a memory stream for further processing | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [save-eps-generated-jpg-image-file](./save-eps-generated-jpg-image-file.cs) | Save EPS generated from a JPG image to a file using a string path for output lo… | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [save-eps-generated-jpg-image-memory](./save-eps-generated-jpg-image-memory.cs) | Save EPS generated from a JPG image to a memory stream for further processing | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [save-eps-generated-png-image-file](./save-eps-generated-png-image-file.cs) | Save EPS generated from a PNG image to a file using a string path for output lo… | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [save-eps-generated-png-image-memory](./save-eps-generated-png-image-memory.cs) | Save EPS generated from a PNG image to a memory stream for further processing | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [save-eps-generated-tiff-image-file](./save-eps-generated-tiff-image-file.cs) | Save EPS generated from a TIFF image to a file using a string path for output l… | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [save-eps-generated-tiff-image-memory](./save-eps-generated-tiff-image-memory.cs) | Save EPS generated from a TIFF image to a memory stream for further processing | `PsSaveOptions`, `PsDocument`, `CreateDirectory`, `SaveImageAsEps` | Windows |
| [save-eps-output-bitmap-object-stream](./save-eps-output-bitmap-object-stream.cs) | Save EPS output using Bitmap object with stream after converting a PNG image | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [save-eps-output-bitmap-object-string](./save-eps-output-bitmap-object-string.cs) | Save EPS output using Bitmap object with string path after converting a JPG ima… | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [save-eps-output-file-path-strings](./save-eps-output-file-path-strings.cs) | Save EPS output using file path strings after converting a BMP image with defau… | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [save-eps-output-filestream-streams-after](./save-eps-output-filestream-streams-after.cs) | Save EPS output using FileStream streams after converting a TIFF image with def… | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [save-jpg-image-eps-default-pssaveoptions](./save-jpg-image-eps-default-pssaveoptions.cs) | Save a JPG image as EPS using default PsSaveOptions with standard settings | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [save-png-image-eps-default-pssaveoptions](./save-png-image-eps-default-pssaveoptions.cs) | Save a PNG image as EPS using default PsSaveOptions with standard settings | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [save-tiff-image-eps-default-pssaveoptions](./save-tiff-image-eps-default-pssaveoptions.cs) | Save a TIFF image as EPS using default PsSaveOptions with standard settings | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [select-even-numbered-pages-pdfsaveoptions-add](./select-even-numbered-pages-pdfsaveoptions-add.cs) | Select even-numbered pages with PdfSaveOptions | `BeforePageSavingEventHandler`, `PageAPI`, `XpsDocument`, `PdfSaveOptions` | Windows |
| [select-pages-3-5-7-add](./select-pages-3-5-7-add.cs) | Select pages 3 | `BeforePageSavingEventHandler`, `PageAPI`, `XpsDocument`, `PdfSaveOptions` | Windows |
| [select-tiff-output-default-image-resolution](./select-tiff-output-default-image-resolution.cs) | Select TIFF output with default image resolution | `PsDocument`, `ImageSaveOptions`, `ImageFormat`, `SaveAsImagesBytes` | Windows |
| [shear-page-content-xps-element-transforms](./shear-page-content-xps-element-transforms.cs) | Shear page content using XPS element transforms | `XpsDocument`, `XpsPage`, `XpsContentElement`, `PngSaveOptions` | Any OS |
| [specify-output-image-width-height-through](./specify-output-image-width-height-through.cs) | Specify the output image width | `PsDocument`, `ImageSaveOptions`, `ImageFormat`, `SaveAsImage` | Windows |
| [specify-portrait-pdf-page-size-save](./specify-portrait-pdf-page-size-save.cs) | Specify a portrait PDF page size in save options | `PsDocument`, `PdfSaveOptions`, `SaveAsPdf` | Windows |
| [stream-bmp-source-convert-image-eps](./stream-bmp-source-convert-image-eps.cs) | Stream for a BMP source | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [stream-objects-emf-source-eps-destination](./stream-objects-emf-source-eps-destination.cs) | Stream objects for an EMF source | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps` | Windows |
| [stream-objects-gif-source-eps-destination](./stream-objects-gif-source-eps-destination.cs) | Stream objects for a GIF source | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [subclass-beforepagesavingeventhandler-override-handle-add-watermark](./subclass-beforepagesavingeventhandler-override-handle-add-watermark.cs) | Subclass BeforePageSavingEventHandler | `BeforePageSavingEventHandler`, `PageAPI`, `XpsDocument`, `PdfSaveOptions` | Windows |
| [use-pdfsaveoptions-pagenumbers-convert-pages-2](./use-pdfsaveoptions-pagenumbers-convert-pages-2.cs) | Use PdfSaveOptions | `BeforePageSavingEventHandler`, `PageAPI`, `XpsGlyphs`, `XpsPageLinkTarget` | Windows |
| [use-psdocument-open-eps-file-save](./use-psdocument-open-eps-file-save.cs) | Use PsDocument to open an EPS file | `PsDocument`, `PdfSaveOptions`, `SaveAsPdf` | Windows |
| [use-xpsdocument-open-xps-file-render](./use-xpsdocument-open-xps-file-render.cs) | Use XpsDocument to open an XPS file | `XpsDocument`, `PdfSaveOptions`, `AddPage`, `Save` | Windows |
| [wrap-bmp-image-psdocument-canvas-generate](./wrap-bmp-image-psdocument-canvas-generate.cs) | Wrap a BMP image in a PsDocument canvas | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [wrap-jpg-image-psdocument-canvas-generate](./wrap-jpg-image-psdocument-canvas-generate.cs) | Wrap a JPG image in a PsDocument canvas | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [wrap-png-image-psdocument-canvas-generate](./wrap-png-image-psdocument-canvas-generate.cs) | Wrap a PNG image in a PsDocument canvas | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [wrap-tiff-image-psdocument-canvas-generate](./wrap-tiff-image-psdocument-canvas-generate.cs) | Wrap a TIFF image in a PsDocument canvas | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps` | Windows |
| [xps-file-convert-png-documented-image](./xps-file-convert-png-documented-image.cs) | From an XPS file | `XpsDocument`, `XpsLoadOptions`, `PngSaveOptions`, `SmoothingMode` | Any OS |
| [xpsdocument-configure-documented-save-options-save-bmp](./xpsdocument-configure-documented-save-options-save-bmp.cs) | With XpsDocument | `XpsDocument`, `XpsLoadOptions`, `BmpSaveOptions`, `SmoothingMode` | Any OS |
| [xpsdocument-configure-documented-save-options-save-jpg](./xpsdocument-configure-documented-save-options-save-jpg.cs) | With XpsDocument | `XpsDocument`, `JpegSaveOptions`, `SmoothingMode`, `SaveAsImageBytes` | Any OS |
| [xpsdocument-configure-documented-save-options-save-png](./xpsdocument-configure-documented-save-options-save-png.cs) | With XpsDocument | `XpsDocument`, `PngSaveOptions`, `SmoothingMode`, `SaveAsImage` | Any OS |
| [xpsdocument-configure-documented-save-options-save-tiff](./xpsdocument-configure-documented-save-options-save-tiff.cs) | With XpsDocument | `XpsDocument`, `XpsLoadOptions`, `TiffSaveOptions`, `AddPage` | Any OS |
| [xpsdocument-configure-documented-save-options-save](./xpsdocument-configure-documented-save-options-save.cs) | With XpsDocument | `XpsDocument`, `PdfSaveOptions`, `PdfImageCompression`, `PdfTextCompression` | Windows |
| [xpsdocument-enable-convertfontstottf-save-options-save-png](./xpsdocument-enable-convertfontstottf-save-options-save-png.cs) | With XpsDocument | `XpsDocument`, `XpsLoadOptions`, `PngSaveOptions`, `AddPage` | Any OS |
| [xpsdocument-enable-convertfontstottf-save-options-save](./xpsdocument-enable-convertfontstottf-save-options-save.cs) | With XpsDocument | `XpsDocument`, `PdfSaveOptions`, `Save`, `SaveAsPdf` | Windows |
| [xpsdocument-use-ps-save-options-save](./xpsdocument-use-ps-save-options-save.cs) | With XpsDocument | `XpsDocument`, `PsSaveOptions`, `AddPage`, `Save` | Windows |
