---
name: merging
description: C# examples for Merging using Aspose.Page for .NET
language: csharp
framework: net10.0
parent: ../AGENTS.md
---

# AGENTS -- Merging

> **Merging** with Aspose.Page for .NET in C# -- **75** verified examples for `Aspose.Page` 26.10.0. Each `.cs` file is a standalone console program that was built and executed by the Aspose.Page examples agent before it was published.

## Persona

You are a C# developer working with Aspose.Page for .NET in the **Merging** category.
Read the root [AGENTS.md](../AGENTS.md) first for repository-wide rules and anti-patterns.

## Scope

- 75 standalone `.cs` examples, stored directly in this folder.
- API families: PostScript/EPS (57), XPS (18).
- 57 of 75 need Windows (PostScript/EPS rendering or `System.Drawing.Common`).

## Namespaces used

- `using System;` (75/75 files)
- `using Aspose.Page.EPS;` (57/75 files)
- `using Aspose.Page.EPS.Device;` (57/75 files)
- `using System.IO;` (54/75 files)
- `using Aspose.Page.Drawing;` (29/75 files)
- `using Aspose.Page.XPS;` (18/75 files)
- `using System.Drawing;` (17/75 files)
- `using System.Collections.Generic;` (16/75 files)
- `using System.Linq;` (14/75 files)
- `using Aspose.Page.XPS.Presentation.Pdf;` (10/75 files)

## Key APIs in this category

`PdfSaveOptions` (67), `MergeToPdf` (61), `PsDocument` (57), `XpsDocument` (18), `Add` (15), `Save` (10), `Merge` (7), `SaveAsPdf` (2), `AddPage` (2), `AddRange` (1), `AddCanvas` (1), `CreateRectangle` (1)

## Starter example

The shortest verified program in this folder, [`merge-several-xps-files-single-xps.cs`](./merge-several-xps-files-single-xps.cs):

```csharp
using System;
using System.IO;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        string firstInput = "data/sample.xps";
        string[] additionalInputs = { "data/sample.alt.xps" };
        string outputPath = "merged.xps";

        XpsDocument document = new XpsDocument(firstInput);
        document.Merge(additionalInputs, outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
```

## Files in this folder

| File | Title | Key APIs | Runs on |
|---|---|---|---|
| [add-array-six-eps-paths-generate](./add-array-six-eps-paths-generate.cs) | Add an array of six EPS paths | `PsDocument`, `PdfSaveOptions`, `MergeToPdf` | Windows |
| [add-array-three-eps-paths-save](./add-array-three-eps-paths-save.cs) | Add an array of three EPS paths | `PsDocument`, `PdfSaveOptions`, `MergeToPdf` | Windows |
| [combine-eight-eps-files-ps-files](./combine-eight-eps-files-ps-files.cs) | Combine eight EPS files | `PsDocument`, `PdfSaveOptions`, `Add`, `MergeToPdf` | Windows |
| [combine-eps-files-two-ps-files](./combine-eps-files-two-ps-files.cs) | Combine EPS files | `PsDocument`, `PdfSaveOptions`, `MergeToPdf` | Windows |
| [combine-five-eps-files-ps-file](./combine-five-eps-files-ps-file.cs) | Combine five EPS files | `PsDocument`, `PdfSaveOptions`, `Add`, `MergeToPdf` | Windows |
| [combine-ps-files-five-eps-files](./combine-ps-files-five-eps-files.cs) | Combine PS files | `PdfSaveOptions`, `PsDocument`, `Add`, `AddRange` | Windows |
| [combine-ps-files-three-eps-files](./combine-ps-files-three-eps-files.cs) | Combine PS files | `PsDocument`, `PdfSaveOptions`, `MergeToPdf` | Windows |
| [combine-two-eps-files-ps-files](./combine-two-eps-files-ps-files.cs) | Combine two EPS files | `PsDocument`, `PdfSaveOptions`, `MergeToPdf` | Windows |
| [combine-two-ps-files-three-eps](./combine-two-ps-files-three-eps.cs) | Combine two PS files | `PsDocument`, `PdfSaveOptions`, `MergeToPdf` | Windows |
| [convert-array-postscript-files-single-pdf-document](./convert-array-postscript-files-single-pdf-document.cs) | Convert an array of PostScript files to a single PDF document using PdfSaveOpti… | `PdfSaveOptions`, `PsDocument`, `MergeToPdf` | Windows |
| [convert-xps-files-pdf-document-providing](./convert-xps-files-pdf-document-providing.cs) | Convert XPS files to a PDF document | `XpsDocument`, `PdfSaveOptions`, `MergeToPdf` | Any OS |
| [create-pdf-eight-eps-files-custom](./create-pdf-eight-eps-files-custom.cs) | Create a PDF from eight EPS files | `PdfSaveOptions`, `PsDocument`, `Add`, `MergeToPdf` | Windows |
| [create-pdf-five-eps-files-custom](./create-pdf-five-eps-files-custom.cs) | Create a PDF from five EPS files | `PdfSaveOptions`, `PsDocument`, `Add`, `MergeToPdf` | Windows |
| [create-pdf-four-eps-files-explicitly-custom](./create-pdf-four-eps-files-explicitly-custom.cs) | Create a PDF from four EPS files | `PsDocument`, `PdfSaveOptions`, `MergeToPdf` | Windows |
| [create-pdf-four-eps-files-explicitly](./create-pdf-four-eps-files-explicitly.cs) | Create a PDF from four EPS files | `PdfSaveOptions`, `PsDocument`, `MergeToPdf` | Windows |
| [create-pdf-seven-eps-files-custom](./create-pdf-seven-eps-files-custom.cs) | Create a PDF from seven EPS files | `PdfSaveOptions`, `PsDocument`, `Add`, `MergeToPdf` | Windows |
| [create-pdf-six-eps-files-specifying](./create-pdf-six-eps-files-specifying.cs) | Create a PDF from six EPS files | `PsDocument`, `PdfSaveOptions`, `MergeToPdf` | Windows |
| [create-pdf-six-ps-files-explicitly](./create-pdf-six-ps-files-explicitly.cs) | Create a PDF from six PS files | `PdfSaveOptions`, `PsDocument`, `Add`, `MergeToPdf` | Windows |
| [create-pdf-three-eps-files-custom](./create-pdf-three-eps-files-custom.cs) | Create a PDF from three EPS files | `PdfSaveOptions`, `PsDocument`, `MergeToPdf` | Windows |
| [create-pdf-three-eps-files-explicitly](./create-pdf-three-eps-files-explicitly.cs) | Create a PDF from three EPS files | `PdfSaveOptions`, `PsDocument`, `MergeToPdf` | Windows |
| [create-pdf-three-ps-files-explicitly](./create-pdf-three-ps-files-explicitly.cs) | Create a PDF from three PS files | `PdfSaveOptions`, `PsDocument`, `MergeToPdf` | Windows |
| [create-pdf-two-ps-files-explicitly](./create-pdf-two-ps-files-explicitly.cs) | Create a PDF from two PS files | `PsDocument`, `PdfSaveOptions`, `MergeToPdf` | Windows |
| [define-array-five-eps-files-generate](./define-array-five-eps-files-generate.cs) | Define an array of five EPS files | `PsDocument`, `PdfSaveOptions`, `Add`, `MergeToPdf` | Windows |
| [define-array-three-eps-files-save](./define-array-three-eps-files-save.cs) | Define an array of three EPS files | `PsDocument`, `PdfSaveOptions`, `MergeToPdf` | Windows |
| [define-array-two-eps-files-save](./define-array-two-eps-files-save.cs) | Define an array of two EPS files | `PsDocument`, `PdfSaveOptions`, `MergeToPdf` | Windows |
| [generate-pdf-merging-four-ps-files](./generate-pdf-merging-four-ps-files.cs) | Generate a PDF by merging four PS files | `PdfSaveOptions`, `PsDocument`, `MergeToPdf` | Windows |
| [initialize-psdocument-ps-file-merge-ps-files-save-pdf](./initialize-psdocument-ps-file-merge-ps-files-save-pdf.cs) | Initialize a PsDocument with the PS file | `PsDocument`, `PdfSaveOptions`, `SaveAsPdf` | Windows |
| [initialize-psdocument-ps-file-merge-ps](./initialize-psdocument-ps-file-merge-ps.cs) | Initialize a PsDocument with the PS file | `PsDocument`, `PdfSaveOptions`, `MergeToPdf` | Windows |
| [load-first-eps-file-psdocument-merge-thirteen](./load-first-eps-file-psdocument-merge-thirteen.cs) | Load first EPS file with PsDocument | `PsDocument`, `PdfSaveOptions`, `MergeToPdf` | Windows |
| [load-first-local-xps-file-merge-two](./load-first-local-xps-file-merge-two.cs) | Load the first local XPS file | `XpsDocument`, `Merge`, `Save` | Any OS |
| [load-first-local-xps-file-merge](./load-first-local-xps-file-merge.cs) | Load the first local XPS file | `XpsDocument`, `AddCanvas`, `CreateRectangle`, `AddPath` | Any OS |
| [load-first-ps-file-psdocument-add](./load-first-ps-file-psdocument-add.cs) | Load first PS file with PsDocument | `PsDocument`, `PdfSaveOptions`, `MergeToPdf` | Windows |
| [load-first-xps-file-merge-additional](./load-first-xps-file-merge-additional.cs) | Load the first XPS file | `XpsDocument`, `Merge` | Any OS |
| [merge-additional-files-path-array-save](./merge-additional-files-path-array-save.cs) | Merge the additional files from a path array | `XpsDocument`, `Merge`, `Save` | Any OS |
| [merge-five-eps-files-pdf-page-size](./merge-five-eps-files-pdf-page-size.cs) | Merge five EPS files into a PDF using page size of 700x950 points | `PsDocument`, `PdfSaveOptions`, `MergeToPdf` | Windows |
| [merge-five-eps-files-pdf-page](./merge-five-eps-files-pdf-page.cs) | Merge five EPS files into a PDF with page size of 720x960 points | `PsDocument`, `PdfSaveOptions`, `Add`, `MergeToPdf` | Windows |
| [merge-five-ps-files-pdf-save](./merge-five-ps-files-pdf-save.cs) | Merge five PS files into a PDF | `PdfSaveOptions`, `PsDocument`, `MergeToPdf` | Windows |
| [merge-four-eps-files-pdf-page-size](./merge-four-eps-files-pdf-page-size.cs) | Merge four EPS files into a PDF with page size of 720x960 points | `PdfSaveOptions`, `PsDocument`, `MergeToPdf` | Windows |
| [merge-four-ps-files-pdf-custom](./merge-four-ps-files-pdf-custom.cs) | Merge four PS files into a PDF | `PsDocument`, `PdfSaveOptions`, `MergeToPdf` | Windows |
| [merge-four-ps-files-pdf-save](./merge-four-ps-files-pdf-save.cs) | Merge four PS files into a PDF | `PsDocument`, `PdfSaveOptions`, `MergeToPdf` | Windows |
| [merge-multiple-postscript-files-single-pdf-document-default](./merge-multiple-postscript-files-single-pdf-document-default.cs) | Merge multiple PostScript files into a single PDF document | `PsDocument`, `PdfSaveOptions`, `MergeToPdf` | Windows |
| [merge-multiple-postscript-files-single-pdf-document-providing](./merge-multiple-postscript-files-single-pdf-document-providing.cs) | Merge multiple PostScript files into a single PDF document | `PsDocument`, `PdfSaveOptions`, `MergeToPdf` | Windows |
| [merge-multiple-postscript-files-single-pdf-document](./merge-multiple-postscript-files-single-pdf-document.cs) | Merge multiple PostScript files into a single PDF document while specifying a c… | `PdfSaveOptions`, `PsDocument`, `MergeToPdf` | Windows |
| [merge-multiple-xps-files-documented-xps](./merge-multiple-xps-files-documented-xps.cs) | Merge multiple XPS files using the documented XPS merge method | `XpsDocument`, `Save`, `Merge` | Any OS |
| [merge-multiple-xps-files-single-pdf](./merge-multiple-xps-files-single-pdf.cs) | Merge multiple XPS files into a single PDF document | `XpsDocument`, `PdfSaveOptions`, `CreateDirectory`, `Save` | Any OS |
| [merge-nine-eps-files-pdf-page](./merge-nine-eps-files-pdf-page.cs) | Merge nine EPS files into a PDF using page size of 950x1300 points | `PdfSaveOptions`, `PsDocument`, `Add`, `MergeToPdf` | Windows |
| [merge-several-xps-files-save-one](./merge-several-xps-files-save-one.cs) | Merge several XPS files | `XpsDocument`, `Merge` | Any OS |
| [merge-several-xps-files-single-pdf-document-flate](./merge-several-xps-files-single-pdf-document-flate.cs) | Merge several XPS files into a single PDF document | `XpsDocument`, `PdfSaveOptions`, `PdfTextCompression`, `AddPage` | Any OS |
| [merge-several-xps-files-single-pdf-document-providing](./merge-several-xps-files-single-pdf-document-providing.cs) | Merge several XPS files into a single PDF document | `XpsDocument`, `PdfSaveOptions`, `Save`, `MergeToPdf` | Any OS |
| [merge-several-xps-files-single-pdf-document](./merge-several-xps-files-single-pdf-document.cs) | Merge several XPS files into a single PDF document while specifying a custom pa… | `XpsDocument`, `PdfSaveOptions`, `Save`, `MergeToPdf` | Any OS |
| [merge-several-xps-files-single-pdf](./merge-several-xps-files-single-pdf.cs) | Merge several XPS files into a single PDF document using default Flate compress… | `XpsDocument`, `PdfSaveOptions`, `Save`, `MergeToPdf` | Any OS |
| [merge-several-xps-files-single-xps](./merge-several-xps-files-single-xps.cs) | Merge several XPS files into a single XPS document | `XpsDocument`, `Merge` | Any OS |
| [merge-three-eps-files-pdf-custom](./merge-three-eps-files-pdf-custom.cs) | Merge three EPS files into a PDF | `PdfSaveOptions`, `PsDocument`, `MergeToPdf` | Windows |
| [merge-three-eps-files-pdf-page](./merge-three-eps-files-pdf-page.cs) | Merge three EPS files into a PDF with page size of 595x842 points | `PsDocument`, `PdfSaveOptions`, `MergeToPdf` | Windows |
| [merge-three-ps-files-pdf-custom](./merge-three-ps-files-pdf-custom.cs) | Merge three PS files into a PDF | `PsDocument`, `PdfSaveOptions`, `MergeToPdf` | Windows |
| [merge-three-ps-files-two-eps](./merge-three-ps-files-two-eps.cs) | Merge three PS files | `PdfSaveOptions`, `PsDocument`, `MergeToPdf` | Windows |
| [merge-xps-files-path-array-one](./merge-xps-files-path-array-one.cs) | Merge XPS files from a path array into one XPS output file | `XpsDocument`, `Merge` | Any OS |
| [provide-array-xps-file-paths-merge-them](./provide-array-xps-file-paths-merge-them.cs) | Provide an array of XPS file paths | `XpsDocument`, `PdfSaveOptions`, `MergeToPdf` | Any OS |
| [provide-array-xps-file-paths-merge](./provide-array-xps-file-paths-merge.cs) | Provide an array of XPS file paths | `XpsDocument`, `PdfSaveOptions`, `Save`, `MergeToPdf` | Any OS |
| [provide-postscript-file-paths-merge-them](./provide-postscript-file-paths-merge-them.cs) | Provide PostScript file paths | `PdfSaveOptions`, `PsDocument`, `MergeToPdf` | Windows |
| [psdocument-merge-eight-ps-files-defined](./psdocument-merge-eight-ps-files-defined.cs) | With PsDocument | `PsDocument`, `PdfSaveOptions`, `MergeToPdf` | Windows |
| [psdocument-merge-five-additional-ps-files](./psdocument-merge-five-additional-ps-files.cs) | With PsDocument | `PsDocument`, `PdfSaveOptions`, `MergeToPdf` | Windows |
| [psdocument-merge-nine-additional-ps-files](./psdocument-merge-nine-additional-ps-files.cs) | With PsDocument | `PsDocument`, `PdfSaveOptions`, `Add`, `MergeToPdf` | Windows |
| [psdocument-merge-six-ps-files-defined](./psdocument-merge-six-ps-files-defined.cs) | With PsDocument | `PsDocument`, `PdfSaveOptions`, `SaveAsPdf` | Windows |
| [use-pdfsaveoptions-merge-multiple-xps-files-single](./use-pdfsaveoptions-merge-multiple-xps-files-single.cs) | Use PdfSaveOptions to merge multiple XPS files into a single PDF document with… | `XpsDocument`, `PdfSaveOptions`, `AddPage`, `Save` | Any OS |
| [use-pdfsaveoptions-merge-multiple-xps-files](./use-pdfsaveoptions-merge-multiple-xps-files.cs) | Use PdfSaveOptions to merge multiple XPS files into a single PDF document with… | `XpsDocument`, `PdfSaveOptions`, `Save`, `MergeToPdf` | Any OS |
| [use-psdocument-mergetopdf-combine-eight-eps-files](./use-psdocument-mergetopdf-combine-eight-eps-files.cs) | Use PsDocument | `PdfSaveOptions`, `PsDocument`, `Add`, `MergeToPdf` | Windows |
| [use-psdocument-mergetopdf-combine-eight-eps](./use-psdocument-mergetopdf-combine-eight-eps.cs) | Use PsDocument | `PdfSaveOptions`, `PsDocument`, `Add`, `MergeToPdf` | Windows |
| [use-psdocument-mergetopdf-combine-seven-eps](./use-psdocument-mergetopdf-combine-seven-eps.cs) | Use PsDocument | `PdfSaveOptions`, `PsDocument`, `Add`, `MergeToPdf` | Windows |
| [use-psdocument-mergetopdf-combine-six-ps](./use-psdocument-mergetopdf-combine-six-ps.cs) | Use PsDocument | `PdfSaveOptions`, `PsDocument`, `Add`, `MergeToPdf` | Windows |
| [use-psdocument-mergetopdf-combine-three-ps-files-eps](./use-psdocument-mergetopdf-combine-three-ps-files-eps.cs) | Use PsDocument | `PdfSaveOptions`, `PsDocument`, `MergeToPdf` | Windows |
| [use-psdocument-mergetopdf-combine-three-ps](./use-psdocument-mergetopdf-combine-three-ps.cs) | Use PsDocument | `PsDocument`, `PdfSaveOptions`, `MergeToPdf` | Windows |
| [use-psdocument-mergetopdf-merge-two-eps](./use-psdocument-mergetopdf-merge-two-eps.cs) | Use PsDocument | `PsDocument`, `PdfSaveOptions`, `MergeToPdf` | Windows |
| [use-psdocument-open-ps-file-merge-four](./use-psdocument-open-ps-file-merge-four.cs) | Use PsDocument to open a PS file | `PdfSaveOptions`, `PsDocument`, `MergeToPdf` | Windows |
| [use-psdocument-open-ps-file-merge](./use-psdocument-open-ps-file-merge.cs) | Use PsDocument to open a PS file | `PsDocument`, `PdfSaveOptions`, `MergeToPdf` | Windows |
