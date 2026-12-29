---
name: brushes
description: C# examples for Brushes using Aspose.Page for .NET
language: csharp
framework: net10.0
parent: ../AGENTS.md
---

# AGENTS -- Brushes

> **Brushes** with Aspose.Page for .NET in C# -- **19** verified examples for `Aspose.Page` 26.10.0. Each `.cs` file is a standalone console program that was built and executed by the Aspose.Page examples agent before it was published.

## Persona

You are a C# developer working with Aspose.Page for .NET in the **Brushes** category.
Read the root [AGENTS.md](../AGENTS.md) first for repository-wide rules and anti-patterns.

## Scope

- 19 standalone `.cs` examples, stored directly in this folder.
- API families: XPS (19).
- 0 of 19 need Windows (PostScript/EPS rendering or `System.Drawing.Common`).

## Namespaces used

- `using Aspose.Page.XPS;` (19/19 files)
- `using System;` (19/19 files)
- `using System.Drawing;` (19/19 files)
- `using Aspose.Page.XPS.XpsModel;` (17/19 files)
- `using Aspose.Page.XPS.Presentation.Pdf;` (2/19 files)

## Key APIs in this category

`XpsDocument` (19), `XpsCanvas` (11), `CreateCanvas` (9), `CreateRectangle` (6), `XpsPath` (5), `AddPath` (5), `XpsTileMode` (4), `XpsVisualBrush` (4), `XpsPathGeometry` (3), `CreateCircle` (2), `CreatePath` (2), `XpsPage` (1)

## Starter example

The shortest verified program in this folder, [`paint-path-visual-brush-canvas-custom-background.cs`](./paint-path-visual-brush-canvas-custom-background.cs):

```csharp
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        // Create a new XPS document with a default page
        var document = new XpsDocument();

        // Create a canvas that will serve as the visual source
        var backgroundCanvas = document.CreateCanvas();

        // Add a rectangle to the background canvas
        var bgRectGeometry = document.Utils.CreateRectangle(new RectangleF(0, 0, 200, 200));
        var bgPath = backgroundCanvas.AddPath(bgRectGeometry);
        var bgBrush = document.CreateSolidColorBrush(Color.LightGray);
        bgPath.Fill = bgBrush;

        // Create a visual brush from the background canvas
        var sourceRect = new RectangleF(0, 0, 200, 200);
        var viewboxRect = new RectangleF(0, 0, 200, 200);
        var visualBrush = document.CreateVisualBrush(backgroundCanvas, sourceRect, viewboxRect);

        // Add a larger rectangle to the page and fill it with the visual brush
        var mainRectGeometry = document.Utils.CreateRectangle(new RectangleF(50, 50, 300, 300));
        var mainPath = document.AddPath(mainRectGeometry);
        mainPath.Fill = visualBrush;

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
| [paint-path-visual-brush-canvas-circular](./paint-path-visual-brush-canvas-circular.cs) | Paint a path with a visual brush sourced from a canvas containing circular-grid… | `XpsDocument`, `CreateCanvas`, `CreateEllipse`, `AddPath` | Any OS |
| [paint-path-visual-brush-canvas-concentric-ring](./paint-path-visual-brush-canvas-concentric-ring.cs) | Paint a path with a visual brush sourced from a canvas containing concentric-ri… | `XpsDocument`, `AddPage`, `CreateCanvas`, `CreateCircle` | Any OS |
| [paint-path-visual-brush-canvas-concentric](./paint-path-visual-brush-canvas-concentric.cs) | Paint a path with a visual brush sourced from a canvas containing concentric-ci… | `XpsDocument`, `AddCanvas`, `CreateCircle`, `AddPath` | Any OS |
| [paint-path-visual-brush-canvas-crosshatch](./paint-path-visual-brush-canvas-crosshatch.cs) | Paint a path with a visual brush sourced from a canvas containing crosshatch pa… | `XpsDocument`, `CreateCanvas`, `CreateRectangle`, `CreatePath` | Any OS |
| [paint-path-visual-brush-canvas-custom-background](./paint-path-visual-brush-canvas-custom-background.cs) | Paint a path with a visual brush sourced from a canvas containing custom-backgr… | `XpsDocument`, `CreateCanvas`, `CreateRectangle`, `AddPath` | Any OS |
| [paint-path-visual-brush-canvas-custom](./paint-path-visual-brush-canvas-custom.cs) | Paint a path with a visual brush sourced from a canvas containing custom-sized… | `XpsDocument`, `CreateCanvas`, `CreateRectangle`, `CreatePath` | Any OS |
| [paint-path-visual-brush-canvas-diagonal-cross](./paint-path-visual-brush-canvas-diagonal-cross.cs) | Paint a path with a visual brush sourced from a canvas containing diagonal-cros… | `XpsDocument`, `XpsTileMode`, `CreateCanvas`, `AddPath` | Any OS |
| [paint-path-visual-brush-canvas-diagonal-grid](./paint-path-visual-brush-canvas-diagonal-grid.cs) | Paint a path with a visual brush sourced from a canvas containing diagonal-grid… | `XpsDocument`, `XpsCanvas`, `XpsVisualBrush`, `XpsTileMode` | Any OS |
| [paint-path-visual-brush-canvas-diagonal-stripe](./paint-path-visual-brush-canvas-diagonal-stripe.cs) | Paint a path with a visual brush sourced from a canvas containing diagonal-stri… | `XpsDocument`, `XpsCanvas`, `XpsVisualBrush`, `XpsTileMode` | Any OS |
| [paint-path-visual-brush-canvas-diagonal](./paint-path-visual-brush-canvas-diagonal.cs) | Paint a path with a visual brush sourced from a canvas containing diagonal-line… | `XpsDocument`, `XpsCanvas`, `XpsPath`, `XpsVisualBrush` | Any OS |
| [paint-path-visual-brush-canvas-diamond](./paint-path-visual-brush-canvas-diamond.cs) | Paint a path with a visual brush sourced from a canvas containing diamond paths | `XpsDocument`, `XpsCanvas`, `XpsVisualBrush`, `XpsTileMode` | Any OS |
| [paint-path-visual-brush-canvas-grid-line](./paint-path-visual-brush-canvas-grid-line.cs) | Paint a path with a visual brush sourced from a canvas containing grid-line til… | `XpsDocument`, `XpsCanvas`, `XpsPathGeometry`, `XpsPath` | Any OS |
| [paint-path-visual-brush-canvas-intersecting](./paint-path-visual-brush-canvas-intersecting.cs) | Paint a path with a visual brush sourced from a canvas containing intersecting-… | `XpsDocument`, `XpsCanvas`, `CreateCanvas`, `CreateRectangle` | Any OS |
| [paint-path-visual-brush-canvas-mosaic](./paint-path-visual-brush-canvas-mosaic.cs) | Paint a path with a visual brush sourced from a canvas containing mosaic paths | `XpsDocument`, `XpsCanvas`, `CreateCanvas`, `CreateRectangle` | Any OS |
| [paint-path-visual-brush-canvas-multiple](./paint-path-visual-brush-canvas-multiple.cs) | Paint a path with a visual brush sourced from a canvas containing multiple dist… | `XpsDocument`, `CreateCanvas`, `CreateRectangle`, `AddPath` | Any OS |
| [paint-path-visual-brush-canvas-wave](./paint-path-visual-brush-canvas-wave.cs) | Paint a path with a visual brush sourced from a canvas containing wave paths | `XpsDocument`, `XpsCanvas`, `XpsPathGeometry`, `XpsPath` | Any OS |
| [paint-path-visual-brush-canvas-zigzag](./paint-path-visual-brush-canvas-zigzag.cs) | Paint a path with a visual brush sourced from a canvas containing zigzag paths | `XpsDocument`, `XpsCanvas`, `XpsPathFigure`, `XpsPolyLineSegment` | Any OS |
