---
name: merging
description: C# examples for Merging using Aspose.Page for .NET
language: csharp
framework: net10.0
parent: ../AGENTS.md
---

# AGENTS -- Merging

> **Merging** with Aspose.Page for .NET in C# -- **67** verified examples for `Aspose.Page` 26.9.0. Each `.cs` file is a standalone console program that was built and executed by the Aspose.Page examples agent before it was published.

## Persona

You are a C# developer working with Aspose.Page for .NET in the **Merging** category.
Read the root [AGENTS.md](../AGENTS.md) first for repository-wide rules and anti-patterns.

## Scope

- 67 standalone `.cs` examples, stored directly in this folder.
- API families: PostScript/EPS (49), XPS (18).
- 49 of 67 need Windows (PostScript/EPS rendering or `System.Drawing.Common`).

## Namespaces used

- `using System;` (67/67 files)
- `using System.IO;` (60/67 files)
- `using Aspose.Page.EPS;` (49/67 files)
- `using Aspose.Page.EPS.Device;` (49/67 files)
- `using Aspose.Page.XPS;` (18/67 files)
- `using Aspose.Page.Drawing;` (17/67 files)
- `using System.Drawing;` (15/67 files)
- `using Aspose.Page.XPS.Presentation.Pdf;` (10/67 files)
- `using System.Collections.Generic;` (1/67 files)
- `using System.Linq;` (1/67 files)

## Key APIs in this category

`PdfSaveOptions` (59), `PsDocument` (49), `SaveAsPdf` (45), `CreateDirectory` (36), `XpsDocument` (18), `Save` (15), `MergeToPdf` (8), `Merge` (6), `AddPage` (4), `PsSaveOptions` (2), `Add` (1), `AddCanvas` (1)

## Starter example

The shortest verified program in this folder, [`convert-xps-files-pdf-document-providing.cs`](./convert-xps-files-pdf-document-providing.cs):

```csharp
using System;
using System.IO;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;

class Program
{
    static void Main()
    {
        // Create sample XPS files to ensure they exist
        string[] sampleXps = { "sample1.xps", "sample2.xps" };
        foreach (var path in sampleXps)
        {
            var doc = new XpsDocument();
            doc.Save(path);
        }

        // Convert the XPS files to a single PDF using default Flate compression
        string outputPdf = "merged.pdf";
        var options = new PdfSaveOptions(); // defaults use Flate text compression
        var converter = new XpsDocument();
        converter.MergeToPdf(sampleXps, outputPdf, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
```

## Files in this folder

| File | Title | Key APIs | Runs on |
|---|---|---|---|
| [add-array-eight-eps-paths-generate](./add-array-eight-eps-paths-generate.cs) | Add an array of eight EPS paths | `PsDocument`, `PdfSaveOptions`, `SaveAsPdf` | Windows |
| [add-array-six-eps-paths-generate](./add-array-six-eps-paths-generate.cs) | Add an array of six EPS paths | `PsDocument`, `PdfSaveOptions`, `CreateDirectory`, `SaveAsPdf` | Windows |
| [add-array-three-eps-paths-save](./add-array-three-eps-paths-save.cs) | Add an array of three EPS paths | `PsDocument`, `PdfSaveOptions`, `CreateDirectory`, `SaveAsPdf` | Windows |
| [add-string-array-four-eps-paths](./add-string-array-four-eps-paths.cs) | Add a string array of four EPS paths | `PsDocument`, `PdfSaveOptions`, `SaveAsPdf` | Windows |
| [combine-six-ps-files-pdf-default](./combine-six-ps-files-pdf-default.cs) | Combine six PS files into a PDF using default page size without custom settings | `PsDocument`, `PdfSaveOptions`, `CreateDirectory`, `SaveAsPdf` | Windows |
| [convert-array-postscript-files-single-pdf-document](./convert-array-postscript-files-single-pdf-document.cs) | Convert an array of PostScript files to a single PDF document using PdfSaveOpti… | `PsDocument`, `PdfSaveOptions`, `CreateDirectory`, `SaveAsPdf` | Windows |
| [convert-array-postscript-files-single-pdf](./convert-array-postscript-files-single-pdf.cs) | Convert an array of PostScript files to a single PDF document using PdfSaveOpti… | `PdfSaveOptions`, `PsDocument`, `SaveAsPdf` | Windows |
| [convert-postscript-files-pdf-document-providing](./convert-postscript-files-pdf-document-providing.cs) | Convert PostScript files to a PDF document | `PsDocument`, `PdfSaveOptions`, `CreateDirectory`, `SaveAsPdf` | Windows |
| [convert-xps-files-pdf-document-providing](./convert-xps-files-pdf-document-providing.cs) | Convert XPS files to a PDF document | `XpsDocument`, `PdfSaveOptions`, `Save`, `MergeToPdf` | Any OS |
| [create-pdf-eight-eps-files-custom](./create-pdf-eight-eps-files-custom.cs) | Create a PDF from eight EPS files | `PsDocument`, `PdfSaveOptions`, `CreateDirectory`, `SaveAsPdf` | Windows |
| [create-pdf-five-eps-files-explicitly](./create-pdf-five-eps-files-explicitly.cs) | Create a PDF from five EPS files | `PsDocument`, `PdfSaveOptions`, `CreateDirectory`, `Add` | Windows |
| [create-pdf-seven-eps-files-custom](./create-pdf-seven-eps-files-custom.cs) | Create a PDF from seven EPS files | `PsDocument`, `PdfSaveOptions`, `SaveAsPdf` | Windows |
| [create-pdf-six-eps-files-specifying](./create-pdf-six-eps-files-specifying.cs) | Create a PDF from six EPS files | `PsDocument`, `PdfSaveOptions`, `CreateDirectory`, `SaveAsPdf` | Windows |
| [create-pdf-six-ps-files-specifying](./create-pdf-six-ps-files-specifying.cs) | Create a PDF from six PS files | `PsSaveOptions`, `PsDocument`, `PdfSaveOptions`, `CreateDirectory` | Windows |
| [create-pdf-three-eps-files-custom](./create-pdf-three-eps-files-custom.cs) | Create a PDF from three EPS files | `PdfSaveOptions`, `PsDocument`, `CreateDirectory`, `SaveAsPdf` | Windows |
| [define-array-three-eps-files-save](./define-array-three-eps-files-save.cs) | Define an array of three EPS files | `PsDocument`, `PdfSaveOptions`, `CreateDirectory`, `SaveAsPdf` | Windows |
| [define-array-two-eps-files-save](./define-array-two-eps-files-save.cs) | Define an array of two EPS files | `PsDocument`, `PdfSaveOptions`, `SaveAsPdf` | Windows |
| [generate-pdf-merging-four-ps-files](./generate-pdf-merging-four-ps-files.cs) | Generate a PDF by merging four PS files | `PsDocument`, `PdfSaveOptions`, `MergeToPdf` | Windows |
| [initialize-psdocument-primary-ps-file-merge](./initialize-psdocument-primary-ps-file-merge.cs) | Initialize a PsDocument with the primary PS file | `PsDocument`, `PdfSaveOptions`, `CreateDirectory`, `SaveAsPdf` | Windows |
| [initialize-psdocument-ps-file-merge-ps-files-save](./initialize-psdocument-ps-file-merge-ps-files-save.cs) | Initialize a PsDocument with the PS file | `PsDocument`, `PdfSaveOptions`, `CreateDirectory`, `SaveAsPdf` | Windows |
| [initialize-psdocument-ps-file-merge-ps-files](./initialize-psdocument-ps-file-merge-ps-files.cs) | Initialize a PsDocument with the PS file | `PsDocument`, `PdfSaveOptions`, `CreateDirectory`, `SaveAsPdf` | Windows |
| [load-first-eps-file-define-string](./load-first-eps-file-define-string.cs) | Load first EPS file | `PsDocument`, `PdfSaveOptions`, `CreateDirectory`, `SaveAsPdf` | Windows |
| [load-first-eps-file-psdocument-add](./load-first-eps-file-psdocument-add.cs) | Load the first EPS file with PsDocument | `PsDocument`, `PdfSaveOptions`, `SaveAsPdf` | Windows |
| [load-first-eps-file-psdocument-merge-fourteen](./load-first-eps-file-psdocument-merge-fourteen.cs) | Load first EPS file with PsDocument | `PsDocument`, `PdfSaveOptions`, `CreateDirectory`, `SaveAsPdf` | Windows |
| [load-first-eps-file-psdocument-merge-thirteen](./load-first-eps-file-psdocument-merge-thirteen.cs) | Load first EPS file with PsDocument | `PsDocument`, `PdfSaveOptions`, `CreateDirectory`, `SaveAsPdf` | Windows |
| [load-first-eps-file-psdocument-merge-twelve](./load-first-eps-file-psdocument-merge-twelve.cs) | Load first EPS file with PsDocument | `PsDocument`, `PdfSaveOptions`, `CreateDirectory`, `SaveAsPdf` | Windows |
| [load-first-eps-file-psdocument-merge](./load-first-eps-file-psdocument-merge.cs) | Load first EPS file with PsDocument | `PsDocument`, `PdfSaveOptions`, `CreateDirectory`, `SaveAsPdf` | Windows |
| [load-first-local-xps-file-merge-two](./load-first-local-xps-file-merge-two.cs) | Load the first local XPS file | `XpsDocument`, `Merge`, `Save` | Any OS |
| [load-first-local-xps-file-merge](./load-first-local-xps-file-merge.cs) | Load the first local XPS file | `XpsDocument`, `AddCanvas`, `CreateRectangle`, `AddPath` | Any OS |
| [load-first-ps-file-psdocument-add](./load-first-ps-file-psdocument-add.cs) | Load first PS file with PsDocument | `PsDocument`, `PdfSaveOptions`, `CreateDirectory`, `SaveAsPdf` | Windows |
| [load-first-ps-file-psdocument-merge](./load-first-ps-file-psdocument-merge.cs) | Load the first PS file using PsDocument | `PsDocument`, `PdfSaveOptions`, `CreateDirectory`, `SaveAsPdf` | Windows |
| [load-first-xps-file-merge-additional](./load-first-xps-file-merge-additional.cs) | Load the first XPS file | `XpsDocument`, `CreateDirectory`, `Save`, `Merge` | Any OS |
| [merge-additional-files-path-array-save](./merge-additional-files-path-array-save.cs) | Merge the additional files from a path array | `XpsDocument`, `Merge`, `Save` | Any OS |
| [merge-five-eps-files-pdf-save](./merge-five-eps-files-pdf-save.cs) | Merge five EPS files into a PDF | `PdfSaveOptions`, `PsDocument`, `CreateDirectory`, `SaveAsPdf` | Windows |
| [merge-five-ps-files-pdf-save](./merge-five-ps-files-pdf-save.cs) | Merge five PS files into a PDF | `PsDocument`, `PdfSaveOptions`, `CreateDirectory`, `SaveAsPdf` | Windows |
| [merge-four-eps-files-pdf-default](./merge-four-eps-files-pdf-default.cs) | Merge four EPS files into a PDF using default page dimensions | `PsDocument`, `PdfSaveOptions`, `CreateDirectory`, `SaveAsPdf` | Windows |
| [merge-four-eps-files-pdf-page-size](./merge-four-eps-files-pdf-page-size.cs) | Merge four EPS files into a PDF with page size of 720x960 points | `PdfSaveOptions`, `PsDocument`, `CreateDirectory`, `SaveAsPdf` | Windows |
| [merge-four-ps-files-pdf-save](./merge-four-ps-files-pdf-save.cs) | Merge four PS files into a PDF | `PsDocument`, `PdfSaveOptions`, `SaveAsPdf` | Windows |
| [merge-multiple-postscript-files-single-pdf-document-default](./merge-multiple-postscript-files-single-pdf-document-default.cs) | Merge multiple PostScript files into a single PDF document | `PsDocument`, `PdfSaveOptions`, `CreateDirectory`, `SaveAsPdf` | Windows |
| [merge-multiple-postscript-files-single-pdf-document-providing](./merge-multiple-postscript-files-single-pdf-document-providing.cs) | Merge multiple PostScript files into a single PDF document | `PsDocument`, `PdfSaveOptions`, `CreateDirectory`, `SaveAsPdf` | Windows |
| [merge-multiple-postscript-files-single-pdf-document](./merge-multiple-postscript-files-single-pdf-document.cs) | Merge multiple PostScript files into a single PDF document while specifying a c… | `PsDocument`, `PdfSaveOptions`, `SaveAsPdf` | Windows |
| [merge-multiple-postscript-files-single-pdf](./merge-multiple-postscript-files-single-pdf.cs) | Merge multiple PostScript files into a single PDF document using PdfSaveOptions… | `PsDocument`, `PdfSaveOptions`, `SaveAsPdf` | Windows |
| [merge-multiple-xps-files-documented-xps](./merge-multiple-xps-files-documented-xps.cs) | Merge multiple XPS files using the documented XPS merge method | `XpsDocument`, `Save`, `Merge` | Any OS |
| [merge-multiple-xps-files-single-pdf](./merge-multiple-xps-files-single-pdf.cs) | Merge multiple XPS files into a single PDF document | `XpsDocument`, `PdfSaveOptions`, `CreateDirectory`, `Save` | Any OS |
| [merge-several-xps-files-save-one](./merge-several-xps-files-save-one.cs) | Merge several XPS files | `XpsDocument`, `CreateDirectory`, `AddPage`, `Save` | Any OS |
| [merge-several-xps-files-single-pdf-document-flate](./merge-several-xps-files-single-pdf-document-flate.cs) | Merge several XPS files into a single PDF document | `XpsDocument`, `PdfSaveOptions`, `PdfTextCompression`, `AddPage` | Any OS |
| [merge-several-xps-files-single-pdf-document-providing](./merge-several-xps-files-single-pdf-document-providing.cs) | Merge several XPS files into a single PDF document | `XpsDocument`, `PdfSaveOptions`, `Save`, `MergeToPdf` | Any OS |
| [merge-several-xps-files-single-pdf-document](./merge-several-xps-files-single-pdf-document.cs) | Merge several XPS files into a single PDF document while specifying a custom pa… | `XpsDocument`, `PdfSaveOptions`, `Save`, `MergeToPdf` | Any OS |
| [merge-several-xps-files-single-pdf](./merge-several-xps-files-single-pdf.cs) | Merge several XPS files into a single PDF document using default Flate compress… | `XpsDocument`, `PdfSaveOptions`, `Save`, `MergeToPdf` | Any OS |
| [merge-several-xps-files-single-xps](./merge-several-xps-files-single-xps.cs) | Merge several XPS files into a single XPS document | `XpsDocument`, `Save`, `Merge` | Any OS |
| [merge-three-ps-files-pdf-custom](./merge-three-ps-files-pdf-custom.cs) | Merge three PS files into a PDF | `PsDocument`, `PdfSaveOptions`, `SaveAsPdf` | Windows |
| [merge-three-ps-files-pdf-document](./merge-three-ps-files-pdf-document.cs) | Merge three PS files into a PDF document | `PsDocument`, `PdfSaveOptions`, `CreateDirectory`, `SaveAsPdf` | Windows |
| [merge-xps-files-path-array-one](./merge-xps-files-path-array-one.cs) | Merge XPS files from a path array into one XPS output file | `XpsDocument`, `Save`, `Merge` | Any OS |
| [provide-array-xps-file-paths-merge-them](./provide-array-xps-file-paths-merge-them.cs) | Provide an array of XPS file paths | `XpsDocument`, `PdfSaveOptions`, `MergeToPdf`, `AddPage` | Any OS |
| [provide-array-xps-file-paths-merge](./provide-array-xps-file-paths-merge.cs) | Provide an array of XPS file paths | `XpsDocument`, `PdfSaveOptions`, `Save`, `MergeToPdf` | Any OS |
| [provide-postscript-file-paths-merge-them](./provide-postscript-file-paths-merge-them.cs) | Provide PostScript file paths | `PsDocument`, `PdfSaveOptions`, `CreateDirectory`, `SaveAsPdf` | Windows |
| [psdocument-merge-eight-ps-files-defined](./psdocument-merge-eight-ps-files-defined.cs) | With PsDocument | `PsDocument`, `PdfSaveOptions`, `SaveAsPdf` | Windows |
| [psdocument-merge-five-additional-ps-files](./psdocument-merge-five-additional-ps-files.cs) | With PsDocument | `PsDocument`, `PdfSaveOptions`, `CreateDirectory`, `SaveAsPdf` | Windows |
| [psdocument-merge-nine-additional-ps-files](./psdocument-merge-nine-additional-ps-files.cs) | With PsDocument | `PsDocument`, `PdfSaveOptions`, `SaveAsPdf` | Windows |
| [psdocument-merge-seven-additional-eps-files](./psdocument-merge-seven-additional-eps-files.cs) | With PsDocument | `PdfSaveOptions`, `PsDocument`, `SaveAsPdf` | Windows |
| [psdocument-merge-six-ps-files-defined](./psdocument-merge-six-ps-files-defined.cs) | With PsDocument | `PsDocument`, `PdfSaveOptions`, `SaveAsPdf` | Windows |
| [use-pdfsaveoptions-merge-multiple-xps-files-single](./use-pdfsaveoptions-merge-multiple-xps-files-single.cs) | Use PdfSaveOptions to merge multiple XPS files into a single PDF document with… | `XpsDocument`, `PdfSaveOptions`, `AddPage`, `Save` | Any OS |
| [use-pdfsaveoptions-merge-multiple-xps-files](./use-pdfsaveoptions-merge-multiple-xps-files.cs) | Use PdfSaveOptions to merge multiple XPS files into a single PDF document with… | `XpsDocument`, `PdfSaveOptions`, `Save`, `MergeToPdf` | Any OS |
| [use-psdocument-mergetopdf-combine-three-ps](./use-psdocument-mergetopdf-combine-three-ps.cs) | Use PsDocument | `PsDocument`, `PsSaveOptions`, `PdfSaveOptions`, `CreateDirectory` | Windows |
| [use-psdocument-mergetopdf-merge-two-eps](./use-psdocument-mergetopdf-merge-two-eps.cs) | Use PsDocument | `PdfSaveOptions`, `PsDocument`, `CreateDirectory`, `SaveAsPdf` | Windows |
| [use-psdocument-open-ps-file-merge-four](./use-psdocument-open-ps-file-merge-four.cs) | Use PsDocument to open a PS file | `PsDocument`, `PdfSaveOptions`, `SaveAsPdf` | Windows |
| [use-psdocument-open-ps-file-merge](./use-psdocument-open-ps-file-merge.cs) | Use PsDocument to open a PS file | `PsDocument`, `PdfSaveOptions`, `CreateDirectory`, `SaveAsPdf` | Windows |
