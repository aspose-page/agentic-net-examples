---
name: pages
description: C# examples for Pages using Aspose.Page for .NET
language: csharp
framework: net10.0
parent: ../AGENTS.md
---

# AGENTS -- Pages

> **Pages** with Aspose.Page for .NET in C# -- **29** verified examples for `Aspose.Page` 26.9.0. Each `.cs` file is a standalone console program that was built and executed by the Aspose.Page examples agent before it was published.

## Persona

You are a C# developer working with Aspose.Page for .NET in the **Pages** category.
Read the root [AGENTS.md](../AGENTS.md) first for repository-wide rules and anti-patterns.

## Scope

- 29 standalone `.cs` examples, stored directly in this folder.
- API families: PostScript/EPS (19), XPS (10).
- 19 of 29 need Windows (PostScript/EPS rendering or `System.Drawing.Common`).

## Namespaces used

- `using System;` (29/29 files)
- `using Aspose.Page.EPS;` (19/29 files)
- `using Aspose.Page.EPS.Device;` (19/29 files)
- `using System.IO;` (19/29 files)
- `using System.Drawing;` (14/29 files)
- `using Aspose.Page.XPS;` (10/29 files)

## Key APIs in this category

`Save` (29), `PsSaveOptions` (19), `PsDocument` (19), `XpsDocument` (10), `AddPage` (2), `AddDocument` (1)

## Starter example

The shortest verified program in this folder, [`insert-page-index-1-true-flag.cs`](./insert-page-index-1-true-flag.cs):

```csharp
using System;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        var document = new XpsDocument();
        document.InsertPage(1, true);
        string path = "output.xps";
        document.Save(path);
        Console.WriteLine($"Saved {path}");
    }
}
```

## Files in this folder

| File | Title | Key APIs | Runs on |
|---|---|---|---|
| [add-page-call-closepage-save-default](./add-page-call-closepage-save-default.cs) | Add a page | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [add-page-close-add-another-page-different](./add-page-close-add-another-page-different.cs) | Add a page | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [add-page-close-add-another-page](./add-page-close-add-another-page.cs) | Add a page | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [add-page-close-add-second-page](./add-page-close-add-second-page.cs) | Add a page | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [add-page-ps-document-first-documented](./add-page-ps-document-first-documented.cs) | Add a page to a PS document using the first documented approach | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [add-page-ps-document-second-documented](./add-page-ps-document-second-documented.cs) | Add a page to a PS document using the second documented approach | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [add-page-psdocument-second-documented-approach](./add-page-psdocument-second-documented-approach.cs) | Add a page to the PsDocument using the second documented approach | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [add-second-page-different-size-psdocument](./add-second-page-different-size-psdocument.cs) | Add a second page of different size to the PsDocument using the first documente… | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [add-three-pages-distinct-dimensions-close](./add-three-pages-distinct-dimensions-close.cs) | Add three pages of distinct dimensions | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [add-three-pages-indices-1-2](./add-three-pages-indices-1-2.cs) | Add three pages at indices 1 | `XpsDocument`, `Save` | Any OS |
| [build-three-page-psdocument-varying-page](./build-three-page-psdocument-varying-page.cs) | Build a three‑page PsDocument with varying page sizes | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [create-fresh-xpsdocument-add-page-insertpage](./create-fresh-xpsdocument-add-page-insertpage.cs) | Create a fresh XpsDocument | `XpsDocument`, `AddDocument`, `AddPage`, `Save` | Any OS |
| [create-multi-page-ps-document-add](./create-multi-page-ps-document-add.cs) | Create a multi‑page PS document | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [create-output-stream-build-ps-document](./create-output-stream-build-ps-document.cs) | Create an output stream | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [create-output-stream-generate-two-page](./create-output-stream-generate-two-page.cs) | Create an output stream | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [default-pssaveoptions-add-three-pages-distinct](./default-pssaveoptions-add-three-pages-distinct.cs) | Using default PsSaveOptions | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [initialize-xpsdocument-add-page-insertpage-1](./initialize-xpsdocument-add-page-insertpage-1.cs) | Initialize XpsDocument | `XpsDocument`, `Save` | Any OS |
| [initialize-xpsdocument-insert-page-index-1](./initialize-xpsdocument-insert-page-index-1.cs) | Initialize an XpsDocument | `XpsDocument`, `Save` | Any OS |
| [insert-page-index-1-true-flag-save](./insert-page-index-1-true-flag-save.cs) | Insert a page at index 1 with true flag | `XpsDocument`, `Save` | Any OS |
| [insert-page-index-1-true-flag](./insert-page-index-1-true-flag.cs) | Insert a page at index 1 with true flag | `XpsDocument`, `Save` | Any OS |
| [insert-page-index-1-xpsdocument-insert](./insert-page-index-1-xpsdocument-insert.cs) | Insert a page at index 1 in XpsDocument | `XpsDocument`, `Save` | Any OS |
| [insert-pages-indices-1-2-persist](./insert-pages-indices-1-2-persist.cs) | Insert pages at indices 1 | `XpsDocument`, `Save` | Any OS |
| [insert-second-page-index-2-xpsdocument](./insert-second-page-index-2-xpsdocument.cs) | Insert a second page at index 2 in the XpsDocument using InsertPage | `XpsDocument`, `AddPage`, `Save` | Any OS |
| [insert-two-pages-sequentially-index-1](./insert-two-pages-sequentially-index-1.cs) | Insert two pages sequentially at index 1 using InsertPage(1 | `XpsDocument`, `Save` | Any OS |
| [instantiate-pssaveoptions-create-ps-document-three](./instantiate-pssaveoptions-create-ps-document-three.cs) | Instantiate PsSaveOptions | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [instantiate-pssaveoptions-object-default-settings-apply](./instantiate-pssaveoptions-object-default-settings-apply.cs) | Instantiate a PsSaveOptions object with default settings | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [two-pages-close-each-page-closepage](./two-pages-close-each-page-closepage.cs) | With two pages | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [two-pages-different-dimensions-close-each](./two-pages-different-dimensions-close-each.cs) | With two pages of different dimensions | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [use-custom-output-stream-construct-multi](./use-custom-output-stream-construct-multi.cs) | Use a custom output stream to construct a multi‑page PsDocument | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
