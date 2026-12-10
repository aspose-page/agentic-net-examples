---
name: clipping
description: C# examples for Clipping using Aspose.Page for .NET
language: csharp
framework: net10.0
parent: ../AGENTS.md
---

# AGENTS -- Clipping

> **Clipping** with Aspose.Page for .NET in C# -- **28** verified examples for `Aspose.Page` 26.9.0. Each `.cs` file is a standalone console program that was built and executed by the Aspose.Page examples agent before it was published.

## Persona

You are a C# developer working with Aspose.Page for .NET in the **Clipping** category.
Read the root [AGENTS.md](../AGENTS.md) first for repository-wide rules and anti-patterns.

## Scope

- 28 standalone `.cs` examples, stored directly in this folder.
- API families: PostScript/EPS (26), XPS (2).
- 26 of 28 need Windows (PostScript/EPS rendering or `System.Drawing.Common`).

## Namespaces used

- `using System;` (28/28 files)
- `using System.Drawing;` (27/28 files)
- `using System.IO;` (27/28 files)
- `using Aspose.Page.EPS;` (26/28 files)
- `using Aspose.Page.EPS.Device;` (26/28 files)
- `using System.Drawing.Drawing2D;` (12/28 files)
- `using Aspose.Page.XPS;` (2/28 files)
- `using Aspose.Page.XPS.XpsModel;` (2/28 files)

## Key APIs in this category

`PsSaveOptions` (26), `PsDocument` (26), `AddEllipse` (17), `AddRectangle` (15), `Save` (9), `AddLine` (5), `AddPolygon` (4), `XpsDocument` (2), `AddString` (1), `AddPage` (1), `CreateRectangle` (1), `CreateSolidColorBrush` (1)

## Starter example

The shortest verified program in this folder, [`use-cross-platform-drawing-backend-linux.cs`](./use-cross-platform-drawing-backend-linux.cs):

```csharp
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        using (var document = new XpsDocument())
        {
            // Add a page to the document (required before adding content)
            document.AddPage();

            // Create a rectangle geometry using the document utilities
            var rectGeometry = document.Utils.CreateRectangle(new RectangleF(0, 0, 200, 100));

            // Create a solid red brush
            var redBrush = document.CreateSolidColorBrush(Color.Red);

            // Add the rectangle path to the active page and set its fill
            var rectPath = document.AddPath(rectGeometry);
            rectPath.Fill = redBrush;

            // Save the XPS document
            string outputPath = "output.xps";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
```

## Files in this folder

| File | Title | Key APIs | Runs on |
|---|---|---|---|
| [after-clipping-paint-custom-rgb-value](./after-clipping-paint-custom-rgb-value.cs) | After clipping | `PsSaveOptions`, `PsDocument`, `AddEllipse`, `AddPolygon` | Windows |
| [apply-bold-text-outline-clipping-path-render](./apply-bold-text-outline-clipping-path-render.cs) | Apply a bold text outline clipping path | `PsSaveOptions`, `PsDocument`, `AddString`, `AddRectangle` | Windows |
| [apply-bold-text-outline-clipping-path](./apply-bold-text-outline-clipping-path.cs) | Apply a bold text outline clipping path | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [apply-circular-clipping-path-draw-series](./apply-circular-clipping-path-draw-series.cs) | Apply a circular clipping path | `PsSaveOptions`, `PsDocument`, `AddEllipse`, `AddLine` | Windows |
| [apply-clip-graphicspath-derived-rectanglef-draw](./apply-clip-graphicspath-derived-rectanglef-draw.cs) | Apply Clip to a GraphicsPath derived from a RectangleF | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `AddLine` | Windows |
| [apply-shape-clipping-render-series-concentric](./apply-shape-clipping-render-series-concentric.cs) | Apply shape clipping | `PsSaveOptions`, `PsDocument`, `AddEllipse`, `AddRectangle` | Windows |
| [assign-clipping-path-shape-derived-rectangle](./assign-clipping-path-shape-derived-rectangle.cs) | Assign clipping path using a shape derived from a rectangle | `PsSaveOptions`, `PsDocument`, `AddEllipse`, `Save` | Windows |
| [assign-clipping-path-text-outline-render](./assign-clipping-path-text-outline-render.cs) | Assign clipping path using a text outline | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [clipping-shape-creating-circular-clip-drawing](./clipping-shape-creating-circular-clip-drawing.cs) | Demonstrate clipping by shape by creating a circular clip | `PsSaveOptions`, `PsDocument`, `AddEllipse`, `Save` | Windows |
| [clipping-shape-creating-ellipse-clip-drawing](./clipping-shape-creating-ellipse-clip-drawing.cs) | Demonstrate clipping by shape by creating an ellipse clip | `PsSaveOptions`, `PsDocument`, `AddEllipse`, `AddLine` | Windows |
| [clipping-text-clipping-rectangle-outline-word](./clipping-text-clipping-rectangle-outline-word.cs) | Demonstrate clipping by text by clipping a rectangle with the outline of the wo… | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [configure-default-pssaveoptions-apply-rectangular-clipping](./configure-default-pssaveoptions-apply-rectangular-clipping.cs) | Configure default PsSaveOptions | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `AddLine` | Windows |
| [create-one-page-psdocument-apply-circular](./create-one-page-psdocument-apply-circular.cs) | Create a one‑page PsDocument | `PsSaveOptions`, `PsDocument`, `AddEllipse`, `AddRectangle` | Windows |
| [create-one-page-psdocument-apply-elliptical](./create-one-page-psdocument-apply-elliptical.cs) | Create a one‑page PsDocument | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `AddEllipse` | Windows |
| [output-stream-apply-rectangle-clipping-path](./output-stream-apply-rectangle-clipping-path.cs) | With an output stream | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `AddLine` | Windows |
| [paint-after-clipping-semi-transparent-color](./paint-after-clipping-semi-transparent-color.cs) | Set paint after clipping to a semi‑transparent color | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `AddEllipse` | Windows |
| [paint-current-graphics-state-after-clipping](./paint-current-graphics-state-after-clipping.cs) | Set paint in the current graphics state after clipping | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `AddEllipse` | Windows |
| [replace-system-drawing-drawing2d-graphicspath-graphicspath](./replace-system-drawing-drawing2d-graphicspath-graphicspath.cs) | Replace System | `PsSaveOptions`, `PsDocument`, `AddEllipse`, `Save` | Windows |
| [replace-system-drawing-rectangle-rectangle-clipping](./replace-system-drawing-rectangle-rectangle-clipping.cs) | Replace System | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [use-clip-method-restrict-drawing-star](./use-clip-method-restrict-drawing-star.cs) | Use Clip method to restrict drawing of a star shape within an elliptical clippi… | `PsSaveOptions`, `PsDocument`, `AddPolygon`, `AddEllipse` | Windows |
| [use-clip-method-restrict-drawing-text](./use-clip-method-restrict-drawing-text.cs) | Use Clip method to restrict drawing of text inside a circular region | `PsSaveOptions`, `PsDocument`, `AddEllipse`, `Save` | Windows |
| [use-cross-platform-drawing-backend-linux](./use-cross-platform-drawing-backend-linux.cs) | Use the cross-platform drawing backend on Linux to create a rectangle clipping… | `XpsDocument`, `AddPage`, `CreateRectangle`, `CreateSolidColorBrush` | Any OS |
| [use-cross-platform-drawing-backend-namespace](./use-cross-platform-drawing-backend-namespace.cs) | Use the cross-platform drawing backend namespace on non‑Windows to define a rec… | `XpsDocument`, `XpsPathGeometry`, `XpsPath`, `XpsSolidColorBrush` | Any OS |
| [use-graphicspath-define-custom-polygon-clipping](./use-graphicspath-define-custom-polygon-clipping.cs) | Use GraphicsPath to define a custom polygon clipping path | `PsSaveOptions`, `PsDocument`, `AddPolygon`, `AddRectangle` | Windows |
| [use-graphicspath-define-star-shaped-clipping](./use-graphicspath-define-star-shaped-clipping.cs) | Use GraphicsPath to define a star-shaped clipping path | `PsSaveOptions`, `PsDocument`, `AddPolygon`, `AddEllipse` | Windows |
| [use-system-drawing-define-circular-graphicspath](./use-system-drawing-define-circular-graphicspath.cs) | Use System | `PsSaveOptions`, `PsDocument`, `AddEllipse`, `Save` | Windows |
| [use-system-drawing-define-ellipse-graphicspath](./use-system-drawing-define-ellipse-graphicspath.cs) | Use System | `PsSaveOptions`, `PsDocument`, `AddEllipse`, `AddArc` | Windows |
| [use-system-drawing-windows-create-ellipse](./use-system-drawing-windows-create-ellipse.cs) | Use System | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `AddEllipse` | Windows |
