---
name: graphics
description: C# examples for Graphics using Aspose.Page for .NET
language: csharp
framework: net10.0
parent: ../AGENTS.md
---

# AGENTS -- Graphics

> **Graphics** with Aspose.Page for .NET in C# -- **30** verified examples for `Aspose.Page` 26.10.0. Each `.cs` file is a standalone console program that was built and executed by the Aspose.Page examples agent before it was published.

## Persona

You are a C# developer working with Aspose.Page for .NET in the **Graphics** category.
Read the root [AGENTS.md](../AGENTS.md) first for repository-wide rules and anti-patterns.

## Scope

- 30 standalone `.cs` examples, stored directly in this folder.
- API families: XPS (30).
- 0 of 30 need Windows (PostScript/EPS rendering or `System.Drawing.Common`).

## Namespaces used

- `using Aspose.Page.XPS;` (30/30 files)
- `using System;` (30/30 files)
- `using System.Drawing;` (30/30 files)
- `using Aspose.Page.XPS.XpsModel;` (19/30 files)
- `using Aspose.Page.XPS.Features.EventBasedModifications;` (1/30 files)
- `using Aspose.Page.XPS.Presentation.Image;` (1/30 files)

## Key APIs in this category

`XpsDocument` (30), `AddPath` (12), `CreateCircle` (11), `CreateSolidColorBrush` (9), `XpsPathGeometry` (9), `XpsPath` (9), `AddPage` (7), `AddCanvas` (6), `XpsCanvas` (4), `ImageMode` (4), `CreateEllipse` (3), `CreateRectangle` (3)

## Starter example

The shortest verified program in this folder, [`first-page-size-draw-solid-green.cs`](./first-page-size-draw-solid-green.cs):

```csharp
using System;
using System.Drawing;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        var document = new XpsDocument();

        // Set the first page size
        var page = document.Page;
        page.Width = 600;
        page.Height = 600;

        // Create a green circle geometry
        var circleGeometry = document.Utils.CreateCircle(new PointF(300f, 300f), 100f);

        // Add a canvas and the circle path with solid green fill
        var canvas = document.AddCanvas();
        var path = canvas.AddPath(circleGeometry);
        path.Fill = document.CreateSolidColorBrush(Color.Green);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
```

## Files in this folder

| File | Title | Key APIs | Runs on |
|---|---|---|---|
| [combine-green-circle-red-stroked-pentagon](./combine-green-circle-red-stroked-pentagon.cs) | Combine a green circle | `XpsDocument`, `CreateSolidColorBrush`, `CreateCircle`, `CreateRegularInscribedNGon` | Any OS |
| [construct-xpsdocument-overlay-black-segment-onto](./construct-xpsdocument-overlay-black-segment-onto.cs) | Construct an XpsDocument | `XpsDocument`, `XpsCanvas`, `XpsPathGeometry`, `XpsPath` | Any OS |
| [create-circumscribed-hexagon-around-green-circle](./create-circumscribed-hexagon-around-green-circle.cs) | Create a circumscribed hexagon around a green circle | `XpsDocument`, `CreateCircle`, `AddPath`, `CreateSolidColorBrush` | Any OS |
| [create-ellipse-centered-point-inscribe-defined](./create-ellipse-centered-point-inscribe-defined.cs) | Create an ellipse centered at point | `XpsDocument`, `CreateEllipse`, `AddCanvas`, `AddPath` | Any OS |
| [create-ellipse-inside-rectangle-apply-green](./create-ellipse-inside-rectangle-apply-green.cs) | Create an ellipse inside a rectangle | `XpsDocument`, `AddPage`, `CreateRectangle`, `CreateEllipse` | Any OS |
| [define-rectangle-path-coordinates-fill-green](./define-rectangle-path-coordinates-fill-green.cs) | Define a rectangle path at coordinates | `XpsDocument`, `XpsPathGeometry`, `XpsSolidColorBrush`, `XpsPath` | Any OS |
| [draw-0-90-sector-red-stroke](./draw-0-90-sector-red-stroke.cs) | Draw a 0‑to‑90° sector with red stroke | `XpsDocument`, `CreatePieSlice`, `AddPath`, `CreateSolidColorBrush` | Any OS |
| [draw-circumscribed-hexagon-around-circle-fill](./draw-circumscribed-hexagon-around-circle-fill.cs) | Draw a circumscribed hexagon around a circle | `XpsDocument`, `XpsPage`, `XpsCanvas`, `XpsSolidColorBrush` | Any OS |
| [draw-ellipse-200-200-radii-100](./draw-ellipse-200-200-radii-100.cs) | Draw a ellipse at (200 | `XpsDocument`, `XpsPathGeometry`, `XpsCanvas`, `XpsPath` | Any OS |
| [draw-ellipse-magenta-stroke-75-opacity](./draw-ellipse-magenta-stroke-75-opacity.cs) | Draw an ellipse with a magenta stroke | `XpsDocument`, `AddCanvas`, `CreateEllipse`, `AddPath` | Any OS |
| [draw-green-circle-80-opacity-draw](./draw-green-circle-80-opacity-draw.cs) | Draw a green circle with 80% opacity | `XpsDocument`, `AddCanvas`, `CreateCircle`, `AddPath` | Any OS |
| [draw-green-circle-draw-circumscribed-hexagon](./draw-green-circle-draw-circumscribed-hexagon.cs) | Draw a green circle | `XpsDocument`, `CreateCircle`, `AddPath`, `CreateSolidColorBrush` | Any OS |
| [draw-green-circle-draw-pentagon-inside](./draw-green-circle-draw-pentagon-inside.cs) | Draw a green circle | `XpsDocument`, `CreateSolidColorBrush`, `CreateCircle`, `CreatePath` | Any OS |
| [draw-pentagon-inscribed-green-circle-apply](./draw-pentagon-inscribed-green-circle-apply.cs) | Draw a pentagon inscribed in a green circle | `XpsDocument`, `CreateSolidColorBrush`, `CreateCircle`, `CreatePath` | Any OS |
| [draw-pentagon-inside-circle-draw-circumscribed](./draw-pentagon-inside-circle-draw-circumscribed.cs) | Draw a pentagon inside a circle | `XpsDocument`, `AddPage`, `CreateCircle`, `AddPath` | Any OS |
| [draw-pentagon-red-stroke-fill-interior](./draw-pentagon-red-stroke-fill-interior.cs) | Draw a pentagon with red stroke | `XpsDocument`, `XpsPathGeometry`, `XpsPath`, `AddPage` | Any OS |
| [draw-red-stroked-pentagon-inside-circle](./draw-red-stroked-pentagon-inside-circle.cs) | Draw a red‑stroked pentagon inside a circle | `XpsDocument`, `AddPage`, `AddCanvas`, `CreateCircle` | Any OS |
| [draw-sector-30-120-degrees-red](./draw-sector-30-120-degrees-red.cs) | Draw a sector from 30 to 120 degrees with a red stroke | `XpsDocument`, `XpsPathGeometry`, `XpsPath`, `CreatePieSlice` | Any OS |
| [first-page-size-draw-solid-green](./first-page-size-draw-solid-green.cs) | Set the first page size | `XpsDocument`, `CreateCircle`, `AddCanvas`, `AddPath` | Any OS |
| [initialize-xpsdocument-size-draw-rectangle-green](./initialize-xpsdocument-size-draw-rectangle-green.cs) | Initialize an XpsDocument | `XpsDocument`, `XpsPage`, `XpsPathGeometry`, `XpsPath` | Any OS |
| [rectangle-path-fill-green-brush-add-image](./rectangle-path-fill-green-brush-add-image.cs) | Rectangle path | `XpsDocument`, `ImageMode`, `AddPage`, `CreateSolidColorBrush` | Any OS |
| [rectangle-path-fill-green-brush-add](./rectangle-path-fill-green-brush-add.cs) | Rectangle path | `XpsDocument`, `XpsPathGeometry`, `XpsPath`, `ImageMode` | Any OS |
| [xpsdocument-add-image-brush-path-fit](./xpsdocument-add-image-brush-path-fit.cs) | XpsDocument | `XpsDocument`, `ImageMode`, `CreateImage`, `CreateCircle` | Any OS |
| [xpsdocument-add-path-apply-image-brush](./xpsdocument-add-path-apply-image-brush.cs) | XpsDocument | `XpsDocument`, `XpsPath`, `ImageMode`, `XpsPathGeometry` | Any OS |
| [xpsdocument-define-path-apply-image-brush](./xpsdocument-define-path-apply-image-brush.cs) | XpsDocument | `XpsDocument`, `AddCanvas`, `CreateRectangle`, `AddPath` | Any OS |
| [xpsdocument-draw-hexagon-around-circle-apply](./xpsdocument-draw-hexagon-around-circle-apply.cs) | XpsDocument | `XpsDocument`, `AddPage`, `CreateCircle`, `AddPath` | Any OS |
| [xpsdocument-draw-pentagon-inscribed-circle-draw](./xpsdocument-draw-pentagon-inscribed-circle-draw.cs) | XpsDocument | `XpsDocument`, `CreateRegularInscribedNGon`, `CreatePath`, `CreateSolidColorBrush` | Any OS |
| [xpsdocument-draw-rectangle-50-50-300x200](./xpsdocument-draw-rectangle-50-50-300x200.cs) | XpsDocument | `XpsDocument`, `XpsCanvas`, `XpsPathGeometry`, `XpsPath` | Any OS |
| [xpsdocument-draw-rectangle-add-pentagon-inside](./xpsdocument-draw-rectangle-add-pentagon-inside.cs) | XpsDocument | `XpsDocument`, `CreateRectangle`, `AddPath`, `CreateSolidColorBrush` | Any OS |
| [xpsdocument-draw-sector-45-135-degrees](./xpsdocument-draw-sector-45-135-degrees.cs) | XpsDocument | `XpsDocument`, `AddPage`, `CreateCircularSegment`, `AddPath` | Any OS |
