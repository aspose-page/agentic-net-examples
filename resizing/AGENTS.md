---
name: resizing
description: C# examples for Resizing using Aspose.Page for .NET
language: csharp
framework: net10.0
parent: ../AGENTS.md
---

# AGENTS -- Resizing

> **Resizing** with Aspose.Page for .NET in C# -- **26** verified examples for `Aspose.Page` 26.9.0. Each `.cs` file is a standalone console program that was built and executed by the Aspose.Page examples agent before it was published.

## Persona

You are a C# developer working with Aspose.Page for .NET in the **Resizing** category.
Read the root [AGENTS.md](../AGENTS.md) first for repository-wide rules and anti-patterns.

## Scope

- 26 standalone `.cs` examples, stored directly in this folder.
- API families: PostScript/EPS (26).
- 26 of 26 need Windows (PostScript/EPS rendering or `System.Drawing.Common`).

## Namespaces used

- `using Aspose.Page.EPS;` (26/26 files)
- `using System;` (26/26 files)
- `using System.Drawing;` (26/26 files)
- `using Aspose.Page;` (25/26 files)
- `using Aspose.Page.EPS.Device;` (10/26 files)
- `using System.IO;` (5/26 files)

## Key APIs in this category

`PsDocument` (26), `Units` (25), `ResizeEps` (23), `ExtractEpsSize` (18), `CreateDirectory` (1), `PsSaveOptions` (1), `SaveImageAsEps` (1)

## Starter example

The shortest verified program in this folder, [`resize-eps-100-percent-percentage-method.cs`](./resize-eps-100-percent-percentage-method.cs):

```csharp
using System;
using System.Drawing;
using Aspose.Page;
using Aspose.Page.EPS;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.eps";
        string outputPath = "original_size.eps";

        var document = new PsDocument(inputPath);
        document.ResizeEps(outputPath, new SizeF(100f, 100f), Units.Percents);
        Console.WriteLine($"Saved {outputPath}");
    }
}
```

## Files in this folder

| File | Title | Key APIs | Runs on |
|---|---|---|---|
| [apply-size-transformation-half-width](./apply-size-transformation-half-width.cs) | Apply size transformation to half its width | `PsDocument`, `Units`, `ExtractEpsSize`, `ResizeEps` | Windows |
| [apply-size-transformation-increase-height-save](./apply-size-transformation-increase-height-save.cs) | Apply size transformation to increase height | `PsDocument`, `Units`, `ExtractEpsSize`, `ResizeEps` | Windows |
| [create-output-stream-resize-eps-sizef](./create-output-stream-resize-eps-sizef.cs) | Create an output stream | `PsDocument`, `Units`, `ResizeEps` | Windows |
| [extract-dimensions-extractepssize-save-dimensions-txt](./extract-dimensions-extractepssize-save-dimensions-txt.cs) | Extract its dimensions with ExtractEpsSize | `PsDocument`, `ExtractEpsSize` | Windows |
| [extract-eps-dimensions-compute-120-percent](./extract-eps-dimensions-compute-120-percent.cs) | Extract EPS dimensions | `PsDocument`, `Units`, `ExtractEpsSize`, `ResizeEps` | Windows |
| [extract-eps-dimensions-compute-size-0](./extract-eps-dimensions-compute-size-0.cs) | Extract EPS dimensions | `PsDocument`, `Units`, `CreateDirectory`, `ExtractEpsSize` | Windows |
| [extract-eps-size-convert-dimensions-points](./extract-eps-size-convert-dimensions-points.cs) | Extract EPS size | `PsDocument`, `Units`, `ExtractEpsSize`, `ResizeEps` | Windows |
| [extract-eps-size-increase-dimensions-10](./extract-eps-size-increase-dimensions-10.cs) | Extract EPS size | `PsDocument`, `Units`, `ExtractEpsSize`, `ResizeEps` | Windows |
| [load-eps-calculate-dimensions-inches-based](./load-eps-calculate-dimensions-inches-based.cs) | Load EPS | `PsDocument`, `Units`, `ExtractEpsSize`, `ResizeEps` | Windows |
| [load-eps-extract-dimensions-size-millimeters](./load-eps-extract-dimensions-size-millimeters.cs) | Load EPS | `PsDocument`, `Units`, `ExtractEpsSize`, `ResizeEps` | Windows |
| [resize-double-size-save-resized-eps](./resize-double-size-save-resized-eps.cs) | Resize it to double its size | `PsDocument`, `Units`, `ExtractEpsSize`, `ResizeEps` | Windows |
| [resize-eps-100-percent-percentage-method](./resize-eps-100-percent-percentage-method.cs) | Resize EPS to 100 percent using percentage method | `PsDocument`, `Units`, `ResizeEps` | Windows |
| [resize-eps-150-percent-original-dimensions](./resize-eps-150-percent-original-dimensions.cs) | Resize EPS to 150 percent of original dimensions by calculating percentages | `PsDocument`, `Units`, `ExtractEpsSize`, `ResizeEps` | Windows |
| [resize-eps-2-5-inches-width](./resize-eps-2-5-inches-width.cs) | Resize EPS to 2 | `PsDocument`, `Units`, `ResizeEps` | Windows |
| [resize-eps-200-points-width-300](./resize-eps-200-points-width-300.cs) | Resize EPS to 200 points width | `PsDocument`, `Units`, `ResizeEps` | Windows |
| [resize-eps-250-points-width-maintaining](./resize-eps-250-points-width-maintaining.cs) | Resize EPS to 250 points width while maintaining original height using SizeF | `PsDocument`, `Units`, `ExtractEpsSize`, `ResizeEps` | Windows |
| [resize-eps-exact-300-points-width](./resize-eps-exact-300-points-width.cs) | Resize EPS to exact 300 points width | `PsDocument`, `Units`, `ExtractEpsSize`, `ResizeEps` | Windows |
| [resize-eps-separate-percentage-values-width](./resize-eps-separate-percentage-values-width.cs) | Resize EPS using separate percentage values for width | `PsDocument`, `Units`, `ExtractEpsSize`, `ResizeEps` | Windows |
| [resize-eps-sizef-defined-inches-close](./resize-eps-sizef-defined-inches-close.cs) | Resize EPS using SizeF defined in inches | `PsDocument`, `Units`, `ResizeEps` | Windows |
| [resize-eps-sizef-object-dimensions-points](./resize-eps-sizef-object-dimensions-points.cs) | Resize EPS using SizeF object with dimensions in points | `PsDocument`, `Units`, `ResizeEps` | Windows |
| [resize-eps-specifying-height-only-millimeters](./resize-eps-specifying-height-only-millimeters.cs) | Resize EPS by specifying new height only in millimeters | `PsDocument`, `Units`, `ExtractEpsSize`, `ResizeEps` | Windows |
| [resize-eps-specifying-width-points-height](./resize-eps-specifying-width-points-height.cs) | Resize EPS by specifying width in points | `PsDocument`, `Units`, `ExtractEpsSize`, `ResizeEps` | Windows |
| [resize-specific-dimensions-save-dimensioned-eps](./resize-specific-dimensions-save-dimensioned-eps.cs) | Resize it to specific dimensions | `PsDocument`, `Units`, `ResizeEps` | Windows |
| [scale-eps-factor-1-2-adjust](./scale-eps-factor-1-2-adjust.cs) | Scale EPS by factor 1 | `PsSaveOptions`, `PsDocument`, `Units`, `SaveImageAsEps` | Windows |
| [scale-eps-factor-two-original-dimensions](./scale-eps-factor-two-original-dimensions.cs) | Scale EPS by a factor of two using original dimensions multiplication | `PsDocument`, `Units`, `ExtractEpsSize`, `ResizeEps` | Windows |
| [scale-eps-three-times-original-size](./scale-eps-three-times-original-size.cs) | Scale EPS by three times original size using multiplicative factor | `PsDocument`, `Units`, `ExtractEpsSize`, `ResizeEps` | Windows |
