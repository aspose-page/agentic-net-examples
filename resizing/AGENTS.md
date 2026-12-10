---
name: resizing
description: C# examples for Resizing using Aspose.Page for .NET
language: csharp
framework: net10.0
parent: ../AGENTS.md
---

# AGENTS -- Resizing

> **Resizing** with Aspose.Page for .NET in C# -- **3** verified examples for `Aspose.Page` 26.9.0. Each `.cs` file is a standalone console program that was built and executed by the Aspose.Page examples agent before it was published.

## Persona

You are a C# developer working with Aspose.Page for .NET in the **Resizing** category.
Read the root [AGENTS.md](../AGENTS.md) first for repository-wide rules and anti-patterns.

## Scope

- 3 standalone `.cs` examples, stored directly in this folder.
- API families: PostScript/EPS (3).
- 3 of 3 need Windows (PostScript/EPS rendering or `System.Drawing.Common`).

## Namespaces used

- `using Aspose.Page.EPS;` (3/3 files)
- `using System;` (3/3 files)
- `using System.Drawing;` (3/3 files)
- `using Aspose.Page;` (2/3 files)
- `using Aspose.Page.EPS.Device;` (2/3 files)
- `using System.IO;` (2/3 files)

## Key APIs in this category

`PsDocument` (3), `ExtractEpsSize` (2), `Units` (2), `CreateDirectory` (1), `PsSaveOptions` (1), `SaveImageAsEps` (1)

## Starter example

The shortest verified program in this folder, [`extract-dimensions-extractepssize-save-dimensions-txt.cs`](./extract-dimensions-extractepssize-save-dimensions-txt.cs):

```csharp
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;

class Program
{
    static void Main()
    {
        // Create a simple EPS file if it does not exist
        string epsPath = "sample.eps";
        if (!File.Exists(epsPath))
        {
            string epsContent = "%!PS-Adobe-3.0 EPSF-3.0\n" +
                                "%%BoundingBox: 0 0 200 100\n" +
                                "%%EndComments\n" +
                                "newpath 0 0 moveto 200 0 lineto 200 100 lineto 0 100 lineto closepath stroke\n" +
                                "showpage\n";
            File.WriteAllText(epsPath, epsContent);
        }

        // Load the EPS document
        PsDocument document = new PsDocument(epsPath);

        // Extract dimensions
        Size size = document.ExtractEpsSize();

        // Save dimensions to a text file
        string outputPath = "dimensions.txt";
        File.WriteAllText(outputPath, $"{size.Width} {size.Height}");

        // Confirmation message
        Console.WriteLine($"Saved {outputPath}");
    }
}
```

## Files in this folder

| File | Title | Key APIs | Runs on |
|---|---|---|---|
| [extract-dimensions-extractepssize-save-dimensions-txt](./extract-dimensions-extractepssize-save-dimensions-txt.cs) | Extract its dimensions with ExtractEpsSize | `PsDocument`, `ExtractEpsSize` | Windows |
| [extract-eps-dimensions-compute-size-0](./extract-eps-dimensions-compute-size-0.cs) | Extract EPS dimensions | `PsDocument`, `Units`, `CreateDirectory`, `ExtractEpsSize` | Windows |
| [scale-eps-factor-1-2-adjust](./scale-eps-factor-1-2-adjust.cs) | Scale EPS by factor 1 | `PsSaveOptions`, `PsDocument`, `Units`, `SaveImageAsEps` | Windows |
