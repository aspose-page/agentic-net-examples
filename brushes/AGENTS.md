---
name: brushes
description: C# examples for Brushes using Aspose.Page for .NET
language: csharp
framework: net10.0
parent: ../AGENTS.md
---

# AGENTS -- Brushes

> **Brushes** with Aspose.Page for .NET in C# -- **34** verified examples for `Aspose.Page` 26.9.0. Each `.cs` file is a standalone console program that was built and executed by the Aspose.Page examples agent before it was published.

## Persona

You are a C# developer working with Aspose.Page for .NET in the **Brushes** category.
Read the root [AGENTS.md](../AGENTS.md) first for repository-wide rules and anti-patterns.

## Scope

- 34 standalone `.cs` examples, stored directly in this folder.
- API families: XPS (34).
- 0 of 34 need Windows (PostScript/EPS rendering or `System.Drawing.Common`).

## Namespaces used

- `using Aspose.Page.XPS;` (34/34 files)
- `using System;` (34/34 files)
- `using System.Drawing;` (34/34 files)
- `using Aspose.Page.XPS.XpsModel;` (31/34 files)
- `using Aspose.Page.XPS.Presentation.Pdf;` (3/34 files)

## Key APIs in this category

`XpsDocument` (34), `CreateCanvas` (19), `XpsCanvas` (15), `CreateRectangle` (13), `AddPath` (13), `AddCanvas` (8), `XpsPath` (6), `XpsPathGeometry` (4), `AddPage` (4), `CreateSolidColorBrush` (4), `CreateCircle` (3), `CreateRegularInscribedNGon` (3)

## Starter example

The shortest verified program in this folder, [`paint-path-visual-brush-canvas-radial-line.cs`](./paint-path-visual-brush-canvas-radial-line.cs):

```csharp
using System;
using System.Drawing;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        // Create a new XPS document with a default page
        var document = new XpsDocument();

        // Create a canvas that will hold radial-like graphics (using an ellipse here)
        var visualCanvas = document.CreateCanvas();

        // Create an ellipse geometry and add it to the canvas
        var ellipseGeometry = document.Utils.CreateEllipse(new PointF(100f, 100f), 80f, 80f);
        var ellipsePath = visualCanvas.AddPath(ellipseGeometry);
        ellipsePath.Fill = document.CreateSolidColorBrush(Color.Blue);

        // Create a visual brush from the canvas
        var viewbox = new RectangleF(0f, 0f, 200f, 200f);
        var viewport = new RectangleF(0f, 0f, 200f, 200f);
        var visualBrush = document.CreateVisualBrush(visualCanvas, viewbox, viewport);

        // Create a rectangle path on the page and fill it with the visual brush
        var rectGeometry = document.Utils.CreateRectangle(new RectangleF(50f, 50f, 200f, 200f));
        var rectPath = document.AddPath(rectGeometry);
        rectPath.Fill = visualBrush;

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
| [paint-path-visual-brush-canvas-background-tile](./paint-path-visual-brush-canvas-background-tile.cs) | Paint a path with a visual brush sourced from a canvas containing background ti… | `XpsDocument`, `XpsPage`, `XpsCanvas`, `XpsPath` | Any OS |
| [paint-path-visual-brush-canvas-background](./paint-path-visual-brush-canvas-background.cs) | Paint a path with a visual brush sourced from a canvas containing background mo… | `XpsDocument`, `XpsCanvas`, `XpsPathGeometry`, `XpsPath` | Any OS |
| [paint-path-visual-brush-canvas-checkerboard](./paint-path-visual-brush-canvas-checkerboard.cs) | Paint a path with a visual brush sourced from a canvas containing checkerboard… | `XpsDocument`, `AddPage`, `CreateCanvas`, `CreateRectangle` | Any OS |
| [paint-path-visual-brush-canvas-circular](./paint-path-visual-brush-canvas-circular.cs) | Paint a path with a visual brush sourced from a canvas containing circular-grid… | `XpsDocument`, `CreateCanvas`, `CreateEllipse`, `AddPath` | Any OS |
| [paint-path-visual-brush-canvas-concentric-ring](./paint-path-visual-brush-canvas-concentric-ring.cs) | Paint a path with a visual brush sourced from a canvas containing concentric-ri… | `XpsDocument`, `AddPage`, `CreateCanvas`, `CreateCircle` | Any OS |
| [paint-path-visual-brush-canvas-concentric](./paint-path-visual-brush-canvas-concentric.cs) | Paint a path with a visual brush sourced from a canvas containing concentric-ci… | `XpsDocument`, `AddCanvas`, `CreateCircle`, `AddPath` | Any OS |
| [paint-path-visual-brush-canvas-crosshatch](./paint-path-visual-brush-canvas-crosshatch.cs) | Paint a path with a visual brush sourced from a canvas containing crosshatch pa… | `XpsDocument`, `XpsCanvas`, `XpsPathGeometry`, `XpsPath` | Any OS |
| [paint-path-visual-brush-canvas-custom-background](./paint-path-visual-brush-canvas-custom-background.cs) | Paint a path with a visual brush sourced from a canvas containing custom-backgr… | `XpsDocument`, `CreateCanvas`, `CreateRectangle`, `AddPath` | Any OS |
| [paint-path-visual-brush-canvas-custom-star](./paint-path-visual-brush-canvas-custom-star.cs) | Paint a path with a visual brush sourced from a canvas containing custom-star p… | `XpsDocument`, `CreateCanvas`, `CreateRegularInscribedNGon`, `AddPath` | Any OS |
| [paint-path-visual-brush-canvas-custom](./paint-path-visual-brush-canvas-custom.cs) | Paint a path with a visual brush sourced from a canvas containing custom-sized… | `XpsDocument`, `CreateCanvas`, `CreateRectangle`, `CreatePath` | Any OS |
| [paint-path-visual-brush-canvas-detailed](./paint-path-visual-brush-canvas-detailed.cs) | Paint a path with a visual brush sourced from a canvas containing detailed-grid… | `XpsDocument`, `XpsCanvas`, `CreateCanvas`, `CreateSolidColorBrush` | Any OS |
| [paint-path-visual-brush-canvas-diagonal-cross](./paint-path-visual-brush-canvas-diagonal-cross.cs) | Paint a path with a visual brush sourced from a canvas containing diagonal-cros… | `XpsDocument`, `CreateCanvas`, `CreateRectangle`, `AddPath` | Any OS |
| [paint-path-visual-brush-canvas-diagonal-grid](./paint-path-visual-brush-canvas-diagonal-grid.cs) | Paint a path with a visual brush sourced from a canvas containing diagonal-grid… | `XpsDocument`, `AddPage`, `CreateCanvas`, `CreateRectangle` | Any OS |
| [paint-path-visual-brush-canvas-diagonal-stripe](./paint-path-visual-brush-canvas-diagonal-stripe.cs) | Paint a path with a visual brush sourced from a canvas containing diagonal-stri… | `XpsDocument`, `XpsCanvas`, `AddCanvas`, `CreateRectangle` | Any OS |
| [paint-path-visual-brush-canvas-diagonal](./paint-path-visual-brush-canvas-diagonal.cs) | Paint a path with a visual brush sourced from a canvas containing diagonal-line… | `XpsDocument`, `AddCanvas`, `CreateRectangle`, `AddPath` | Any OS |
| [paint-path-visual-brush-canvas-diamond](./paint-path-visual-brush-canvas-diamond.cs) | Paint a path with a visual brush sourced from a canvas containing diamond paths | `XpsDocument`, `CreateRegularInscribedNGon`, `AddPath`, `CreateSolidColorBrush` | Any OS |
| [paint-path-visual-brush-canvas-grid-line](./paint-path-visual-brush-canvas-grid-line.cs) | Paint a path with a visual brush sourced from a canvas containing grid-line til… | `XpsDocument`, `AddCanvas`, `CreateRectangle`, `AddPath` | Any OS |
| [paint-path-visual-brush-canvas-grid](./paint-path-visual-brush-canvas-grid.cs) | Paint a path with a visual brush sourced from a canvas containing grid-line pat… | `XpsDocument`, `XpsCanvas`, `XpsSolidColorBrush`, `AddCanvas` | Any OS |
| [paint-path-visual-brush-canvas-intersecting](./paint-path-visual-brush-canvas-intersecting.cs) | Paint a path with a visual brush sourced from a canvas containing intersecting-… | `XpsDocument`, `XpsCanvas`, `CreateCanvas`, `CreateRectangle` | Any OS |
| [paint-path-visual-brush-canvas-lattice-grid](./paint-path-visual-brush-canvas-lattice-grid.cs) | Paint a path with a visual brush sourced from a canvas containing lattice-grid… | `XpsDocument`, `XpsCanvas`, `AddCanvas`, `CreateSolidColorBrush` | Any OS |
| [paint-path-visual-brush-canvas-lattice](./paint-path-visual-brush-canvas-lattice.cs) | Paint a path with a visual brush sourced from a canvas containing lattice paths | `XpsDocument`, `XpsCanvas`, `XpsVisualBrush`, `XpsPath` | Any OS |
| [paint-path-visual-brush-canvas-mosaic](./paint-path-visual-brush-canvas-mosaic.cs) | Paint a path with a visual brush sourced from a canvas containing mosaic paths | `XpsDocument`, `XpsCanvas`, `CreateCanvas`, `CreateRectangle` | Any OS |
| [paint-path-visual-brush-canvas-multi](./paint-path-visual-brush-canvas-multi.cs) | Paint a path with a visual brush sourced from a canvas containing multi-page gr… | `XpsDocument`, `CreateCanvas`, `CreateRectangle`, `AddPath` | Any OS |
| [paint-path-visual-brush-canvas-multiple](./paint-path-visual-brush-canvas-multiple.cs) | Paint a path with a visual brush sourced from a canvas containing multiple dist… | `XpsDocument`, `CreateCanvas`, `CreateRectangle`, `AddPath` | Any OS |
| [paint-path-visual-brush-canvas-page](./paint-path-visual-brush-canvas-page.cs) | Paint a path with a visual brush sourced from a canvas containing new-page grid… | `XpsDocument`, `XpsCanvas`, `XpsPathGeometry`, `XpsPath` | Any OS |
| [paint-path-visual-brush-canvas-parallel](./paint-path-visual-brush-canvas-parallel.cs) | Paint a path with a visual brush sourced from a canvas containing parallel-line… | `XpsDocument`, `AddPage`, `AddCanvas`, `CreateCanvas` | Any OS |
| [paint-path-visual-brush-canvas-radial-line](./paint-path-visual-brush-canvas-radial-line.cs) | Paint a path with a visual brush sourced from a canvas containing radial-line p… | `XpsDocument`, `CreateCanvas`, `CreateEllipse`, `AddPath` | Any OS |
| [paint-path-visual-brush-canvas-radial](./paint-path-visual-brush-canvas-radial.cs) | Paint a path with a visual brush sourced from a canvas containing radial-grid p… | `XpsDocument`, `XpsCanvas`, `XpsSolidColorBrush`, `XpsVisualBrush` | Any OS |
| [paint-path-visual-brush-canvas-rectangular](./paint-path-visual-brush-canvas-rectangular.cs) | Paint a path with a visual brush sourced from a canvas containing rectangular-g… | `XpsDocument`, `XpsCanvas`, `XpsPathGeometry`, `XpsPath` | Any OS |
| [paint-path-visual-brush-canvas-repeated](./paint-path-visual-brush-canvas-repeated.cs) | Paint a path with a visual brush sourced from a canvas containing repeated mult… | `XpsDocument`, `CreateCanvas`, `CreateSolidColorBrush`, `CreateCircle` | Any OS |
| [paint-path-visual-brush-canvas-star](./paint-path-visual-brush-canvas-star.cs) | Paint a path with a visual brush sourced from a canvas containing star paths | `XpsDocument`, `CreateCanvas`, `CreateRegularInscribedNGon`, `AddPath` | Any OS |
| [paint-path-visual-brush-canvas-vertical](./paint-path-visual-brush-canvas-vertical.cs) | Paint a path with a visual brush sourced from a canvas containing vertical-line… | `XpsDocument`, `CreateCanvas`, `CreateRectangle`, `AddPath` | Any OS |
| [paint-path-visual-brush-canvas-wave](./paint-path-visual-brush-canvas-wave.cs) | Paint a path with a visual brush sourced from a canvas containing wave paths | `XpsDocument`, `XpsCanvas`, `AddCanvas`, `CreateCanvas` | Any OS |
| [paint-path-visual-brush-canvas-zigzag](./paint-path-visual-brush-canvas-zigzag.cs) | Paint a path with a visual brush sourced from a canvas containing zigzag paths | `XpsDocument`, `XpsCanvas`, `XpsPathFigure`, `XpsPolyLineSegment` | Any OS |
