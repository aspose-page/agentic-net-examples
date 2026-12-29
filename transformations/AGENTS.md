---
name: transformations
description: C# examples for Transformations using Aspose.Page for .NET
language: csharp
framework: net10.0
parent: ../AGENTS.md
---

# AGENTS -- Transformations

> **Transformations** with Aspose.Page for .NET in C# -- **28** verified examples for `Aspose.Page` 26.10.0. Each `.cs` file is a standalone console program that was built and executed by the Aspose.Page examples agent before it was published.

## Persona

You are a C# developer working with Aspose.Page for .NET in the **Transformations** category.
Read the root [AGENTS.md](../AGENTS.md) first for repository-wide rules and anti-patterns.

## Scope

- 28 standalone `.cs` examples, stored directly in this folder.
- API families: PostScript/EPS (24), XPS (4).
- 24 of 28 need Windows (PostScript/EPS rendering or `System.Drawing.Common`).

## Namespaces used

- `using System;` (28/28 files)
- `using Aspose.Page.EPS;` (24/28 files)
- `using Aspose.Page.EPS.Device;` (24/28 files)
- `using System.IO;` (23/28 files)
- `using System.Drawing;` (20/28 files)
- `using System.Drawing.Drawing2D;` (5/28 files)
- `using Aspose.Page.XPS;` (4/28 files)
- `using Aspose.Page.XPS.XpsModel;` (4/28 files)

## Key APIs in this category

`PsSaveOptions` (24), `PsDocument` (24), `Save` (24), `AddRectangle` (22), `XpsDocument` (4), `CreateRectangle` (3), `XpsPathGeometry` (2), `XpsPath` (2), `AddPage` (2), `XpsMatrix` (1), `AddCanvas` (1), `CreateSolidColorBrush` (1)

## Starter example

The shortest verified program in this folder, [`create-pssaveoptions-default-values-apply-rotation.cs`](./create-pssaveoptions-default-values-apply-rotation.cs):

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
        using (var outStream = new FileStream(outputPath, FileMode.Create))
        {
            var options = new PsSaveOptions();
            var document = new PsDocument(outStream, options);
            document.Rotate(45);
            document.SetPaint(new SolidBrush(Color.Red));
            document.FillRect(100, 100, 200, 150);
            document.ClosePage();
            document.Save();
        }
        Console.WriteLine($"Saved {outputPath}");
    }
}
```

## Files in this folder

| File | Title | Key APIs | Runs on |
|---|---|---|---|
| [apply-rotation-transformation-scaling-orange-paint](./apply-rotation-transformation-scaling-orange-paint.cs) | Apply rotation transformation | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [apply-scaling-transformation-translation-returning-left](./apply-scaling-transformation-translation-returning-left.cs) | Apply scaling transformation | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [apply-shearing-transformation-translation-200-units](./apply-shearing-transformation-translation-200-units.cs) | Apply shearing transformation | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [apply-shearing-transformation-within-saved-graphics](./apply-shearing-transformation-within-saved-graphics.cs) | Apply shearing transformation within saved graphics state | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [apply-translation-200-units-down-fill](./apply-translation-200-units-down-fill.cs) | Apply translation of 200 units down | `XpsDocument`, `XpsPathGeometry`, `XpsMatrix`, `XpsPath` | Any OS |
| [apply-translation-200-units-down-scaling](./apply-translation-200-units-down-scaling.cs) | Apply translation of 200 units down | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [apply-translation-250-units-right-current](./apply-translation-250-units-right-current.cs) | Apply translation of 250 units right | `XpsDocument`, `AddPage`, `AddCanvas`, `CreateRectangle` | Any OS |
| [apply-translation-250-units-right-shearing](./apply-translation-250-units-right-shearing.cs) | Apply translation of 250 units right | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [apply-translation-returning-left-200-units](./apply-translation-returning-left-200-units.cs) | Apply translation returning left | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [create-output-stream-initialize-psdocument-save-state](./create-output-stream-initialize-psdocument-save-state.cs) | Create output stream | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [create-output-stream-initialize-psdocument-save](./create-output-stream-initialize-psdocument-save.cs) | Create output stream | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [create-output-stream-start-psdocument-save](./create-output-stream-start-psdocument-save.cs) | Create output stream | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [create-pssaveoptions-default-values-apply-rotation](./create-pssaveoptions-default-values-apply-rotation.cs) | Create PsSaveOptions with default values | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [create-pssaveoptions-default-values-apply-scaling](./create-pssaveoptions-default-values-apply-scaling.cs) | Create PsSaveOptions with default values | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [create-pssaveoptions-default-values-apply-translation](./create-pssaveoptions-default-values-apply-translation.cs) | Create PsSaveOptions with default values | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [current-paint-color-red-apply-shearing](./current-paint-color-red-apply-shearing.cs) | Set current paint color to red | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [initialize-psdocument-write-graphics-save-apply](./initialize-psdocument-write-graphics-save-apply.cs) | Initialize PsDocument | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [orange-color-current-paint-apply-scaling](./orange-color-current-paint-apply-scaling.cs) | Set orange color as current paint | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [output-stream-save-graphics-state-apply](./output-stream-save-graphics-state-apply.cs) | With output stream | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [paint-color-blue-apply-translation-250](./paint-color-blue-apply-translation-250.cs) | Set paint color to blue | `XpsDocument`, `AddPage`, `CreateSolidColorBrush`, `CreateRectangle` | Any OS |
| [use-graphicspath-define-shape-apply-rotation](./use-graphicspath-define-shape-apply-rotation.cs) | Use GraphicsPath to define shape | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [use-rectanglef-define-rectangle-apply-rotation](./use-rectanglef-define-rectangle-apply-rotation.cs) | Use RectangleF to define rectangle | `XpsDocument`, `XpsPathGeometry`, `XpsPath`, `CreateRectangle` | Any OS |
| [use-rectanglef-define-rectangle-apply-translation](./use-rectanglef-define-rectangle-apply-translation.cs) | Use RectangleF to define rectangle | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [use-writegraphicssave-begin-graphics-state-apply](./use-writegraphicssave-begin-graphics-state-apply.cs) | Use WriteGraphicsSave to begin graphics state | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [use-writegraphicssave-writegraphicsrestore-isolate-rotation-transformation](./use-writegraphicssave-writegraphicsrestore-isolate-rotation-transformation.cs) | Use WriteGraphicsSave | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [use-writegraphicssave-writegraphicsrestore-isolate-translation-shearing](./use-writegraphicssave-writegraphicsrestore-isolate-translation-shearing.cs) | Use WriteGraphicsSave | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [write-graphics-save-apply-rotation-shearing](./write-graphics-save-apply-rotation-shearing.cs) | Write graphics save | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [write-graphics-save-apply-translation-scaling](./write-graphics-save-apply-translation-scaling.cs) | Write graphics save | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
