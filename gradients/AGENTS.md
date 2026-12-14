---
name: gradients
description: C# examples for Gradients using Aspose.Page for .NET
language: csharp
framework: net10.0
parent: ../AGENTS.md
---

# AGENTS -- Gradients

> **Gradients** with Aspose.Page for .NET in C# -- **40** verified examples for `Aspose.Page` 26.9.0. Each `.cs` file is a standalone console program that was built and executed by the Aspose.Page examples agent before it was published.

## Persona

You are a C# developer working with Aspose.Page for .NET in the **Gradients** category.
Read the root [AGENTS.md](../AGENTS.md) first for repository-wide rules and anti-patterns.

## Scope

- 40 standalone `.cs` examples, stored directly in this folder.
- API families: PostScript/EPS (22), XPS (18).
- 22 of 40 need Windows (PostScript/EPS rendering or `System.Drawing.Common`).

## Namespaces used

- `using System;` (40/40 files)
- `using System.Drawing;` (40/40 files)
- `using Aspose.Page.EPS;` (22/40 files)
- `using Aspose.Page.EPS.Device;` (22/40 files)
- `using System.Drawing.Drawing2D;` (19/40 files)
- `using Aspose.Page.XPS;` (18/40 files)
- `using Aspose.Page.XPS.XpsModel;` (18/40 files)
- `using System.IO;` (18/40 files)
- `using System.Collections.Generic;` (17/40 files)

## Key APIs in this category

`PsSaveOptions` (22), `PsDocument` (22), `XpsDocument` (18), `Save` (16), `XpsGradientStop` (15), `AddRectangle` (11), `CreateGradientStop` (8), `AddPolygon` (6), `XpsPathGeometry` (5), `XpsPath` (4), `AddRange` (4), `AddEllipse` (3)

## Starter example

The shortest verified program in this folder, [`define-orange-purple-gradient-stops-add.cs`](./define-orange-purple-gradient-stops-add.cs):

```csharp
using System;
using System.Collections.Generic;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        var document = new XpsDocument();

        var orangeStop = document.CreateGradientStop(Color.Orange, 0.0f);
        var purpleStop = document.CreateGradientStop(Color.Purple, 1.0f);
        var stops = new List<XpsGradientStop>();
        stops.AddRange(new[] { orangeStop, purpleStop });

        var startPoint = new PointF(0, 0);
        var endPoint = new PointF(200, 0);
        var linearBrush = document.CreateLinearGradientBrush(stops, startPoint, endPoint);

        var ellipseGeometry = document.Utils.CreateEllipse(new PointF(150, 150), 80, 50);
        var ellipsePath = document.CreatePath(ellipseGeometry);
        ellipsePath.Fill = linearBrush;

        var canvas = document.AddCanvas();
        canvas.Add(ellipsePath);

        string outputPath = "gradient_ellipse.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
```

## Files in this folder

| File | Title | Key APIs | Runs on |
|---|---|---|---|
| [apply-diagonal-xpsgradientbrush-rectangle](./apply-diagonal-xpsgradientbrush-rectangle.cs) | Apply a diagonal XpsGradientBrush to a rectangle | `XpsDocument`, `XpsCanvas`, `XpsPathGeometry`, `XpsPath` | Any OS |
| [apply-horizontal-xpsgradientbrush-multiple-rectangles-save](./apply-horizontal-xpsgradientbrush-multiple-rectangles-save.cs) | Apply a horizontal XpsGradientBrush to multiple rectangles | `XpsDocument`, `XpsGradientStop`, `CreateGradientStop`, `CreateLinearGradientBrush` | Any OS |
| [apply-horizontal-xpsgradientbrush-text-block-path](./apply-horizontal-xpsgradientbrush-text-block-path.cs) | Apply a horizontal XpsGradientBrush to a text block path | `XpsDocument`, `XpsCanvas`, `XpsFont`, `XpsGradientStop` | Any OS |
| [apply-lineargradientbrush-rectangle](./apply-lineargradientbrush-rectangle.cs) | Apply a LinearGradientBrush to a rectangle | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [apply-six-color-radial-gradient-brush](./apply-six-color-radial-gradient-brush.cs) | Apply a six‑color radial gradient brush to an ellipse | `PsSaveOptions`, `PsDocument`, `AddEllipse`, `AddRectangle` | Windows |
| [apply-vertical-xpsgradientbrush-stacked-rectangles-save](./apply-vertical-xpsgradientbrush-stacked-rectangles-save.cs) | Apply a vertical XpsGradientBrush to stacked rectangles | `XpsDocument`, `XpsGradientStop`, `XpsLinearGradientBrush`, `XpsPathGeometry` | Any OS |
| [assign-diagonal-xpsgradientbrush-xpspath-save](./assign-diagonal-xpsgradientbrush-xpspath-save.cs) | Assign a diagonal XpsGradientBrush to an XpsPath | `XpsDocument`, `XpsGradientStop`, `CreateRectangle`, `CreatePath` | Any OS |
| [combine-five-xpsgradientstop-objects-via-addrange](./combine-five-xpsgradientstop-objects-via-addrange.cs) | Combine five XpsGradientStop objects via AddRange | `XpsDocument`, `XpsGradientStop`, `CreateGradientStop`, `AddRange` | Any OS |
| [define-cyan-magenta-gradient-stops-add](./define-cyan-magenta-gradient-stops-add.cs) | Define cyan | `XpsDocument`, `XpsGradientStop`, `CreateRectangle`, `CreatePath` | Any OS |
| [define-diagonal-gradient-stops-assign-xpspath](./define-diagonal-gradient-stops-assign-xpspath.cs) | Define diagonal gradient stops | `XpsDocument`, `XpsGradientStop`, `AddPage`, `CreateGradientStop` | Any OS |
| [define-green-yellow-gradient-stops-add](./define-green-yellow-gradient-stops-add.cs) | Define green | `XpsDocument`, `XpsGradientStop`, `AddRange`, `CreateGradientStop` | Any OS |
| [define-orange-purple-gradient-stops-add](./define-orange-purple-gradient-stops-add.cs) | Define orange | `XpsDocument`, `XpsGradientStop`, `CreateGradientStop`, `AddRange` | Any OS |
| [define-red-blue-xpsgradientstop-objects-add](./define-red-blue-xpsgradientstop-objects-add.cs) | Define red | `XpsDocument`, `XpsGradientStop`, `AddPage`, `AddCanvas` | Any OS |
| [draw-line-pen-gradient-brush-save](./draw-line-pen-gradient-brush-save.cs) | Draw a line with a Pen using a gradient brush | `PsSaveOptions`, `PsDocument`, `AddLine`, `Save` | Windows |
| [fill-circle-two-color-pathgradientbrush-save](./fill-circle-two-color-pathgradientbrush-save.cs) | Fill a circle with a two‑color PathGradientBrush | `PsSaveOptions`, `PsDocument`, `AddEllipse`, `Save` | Windows |
| [fill-complex-polygon-six-color-radial](./fill-complex-polygon-six-color-radial.cs) | Fill a complex polygon with a six‑color radial gradient brush | `PsSaveOptions`, `PsDocument`, `AddPolygon`, `Save` | Windows |
| [fill-polygon-two-color-radial-gradient](./fill-polygon-two-color-radial-gradient.cs) | Fill a polygon with a two‑color radial gradient brush | `PsSaveOptions`, `PsDocument`, `AddPolygon`, `AddRectangle` | Windows |
| [fill-rectangle-linear-gradient-brush-current](./fill-rectangle-linear-gradient-brush-current.cs) | Fill a rectangle with a linear gradient brush | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [fill-rectangle-six-color-radial-pathgradientbrush](./fill-rectangle-six-color-radial-pathgradientbrush.cs) | Fill a rectangle using a six‑color radial PathGradientBrush | `PsDocument`, `PsSaveOptions`, `AddRectangle`, `Save` | Windows |
| [fill-rectangle-two-color-radial-gradient](./fill-rectangle-two-color-radial-gradient.cs) | Fill a rectangle with a two‑color radial gradient brush | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [fill-rectangle-vertical-xpsgradientbrush](./fill-rectangle-vertical-xpsgradientbrush.cs) | Fill a rectangle with a vertical XpsGradientBrush | `XpsDocument`, `XpsGradientStop`, `AddPage`, `CreateLinearGradientBrush` | Any OS |
| [gradient-brush-current-stroke-draw-bezier](./gradient-brush-current-stroke-draw-bezier.cs) | Set gradient brush as current stroke | `PsSaveOptions`, `PsDocument`, `AddBezier`, `Save` | Windows |
| [gradient-brush-stroke-draw-polyline-save](./gradient-brush-stroke-draw-polyline-save.cs) | Set gradient brush as stroke | `PsSaveOptions`, `PsDocument`, `AddLines`, `Save` | Windows |
| [gradient-brush-stroke-draw-rectangle-border](./gradient-brush-stroke-draw-rectangle-border.cs) | Set gradient brush as stroke | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [instantiate-psdocument-create-lineargradientbrush-custom-start](./instantiate-psdocument-create-lineargradientbrush-custom-start.cs) | Instantiate a PsDocument | `PsSaveOptions`, `PsDocument`, `AddEllipse`, `Save` | Windows |
| [instantiate-psdocument-create-pathgradientbrush-three-colors](./instantiate-psdocument-create-pathgradientbrush-three-colors.cs) | Instantiate a PsDocument | `PsSaveOptions`, `PsDocument`, `AddPolygon`, `Save` | Windows |
| [instantiate-psdocument-gradient-brush-current-stroke](./instantiate-psdocument-gradient-brush-current-stroke.cs) | Instantiate a PsDocument | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [instantiate-psdocument-use-lineargradientbrush-fill-rounded](./instantiate-psdocument-use-lineargradientbrush-fill-rounded.cs) | Instantiate a PsDocument | `PsSaveOptions`, `PsDocument`, `AddArc`, `AddLine` | Windows |
| [instantiate-psdocument-use-lineargradientbrush-fill-triangle](./instantiate-psdocument-use-lineargradientbrush-fill-triangle.cs) | Instantiate a PsDocument | `PsSaveOptions`, `PsDocument`, `GradientBrush`, `AddPolygon` | Windows |
| [instantiate-psdocument-use-pathgradientbrush-custom-colors](./instantiate-psdocument-use-pathgradientbrush-custom-colors.cs) | Instantiate a PsDocument | `PsDocument`, `PsSaveOptions`, `AddPolygon`, `AddRectangle` | Windows |
| [instantiate-xpsdocument-apply-horizontal-xpsgradientbrush-rectangle](./instantiate-xpsdocument-apply-horizontal-xpsgradientbrush-rectangle.cs) | Instantiate an XpsDocument | `XpsDocument`, `XpsPage`, `XpsPathGeometry`, `XpsPath` | Any OS |
| [instantiate-xpsdocument-apply-vertical-xpsgradientbrush-large](./instantiate-xpsdocument-apply-vertical-xpsgradientbrush-large.cs) | Instantiate an XpsDocument | `XpsDocument`, `XpsPathGeometry`, `XpsPath`, `XpsLinearGradientBrush` | Any OS |
| [instantiate-xpsdocument-assign-horizontal-xpsgradientbrush-multiple](./instantiate-xpsdocument-assign-horizontal-xpsgradientbrush-multiple.cs) | Instantiate an XpsDocument | `XpsDocument`, `XpsGradientStop`, `CreateRectangle`, `CreateGradientStop` | Any OS |
| [instantiate-xpsdocument-combine-gradient-stops-teal](./instantiate-xpsdocument-combine-gradient-stops-teal.cs) | Instantiate an XpsDocument | `XpsDocument`, `XpsPathGeometry`, `XpsPath`, `XpsGradientStop` | Any OS |
| [instantiate-xpsdocument-combine-three-xpsgradientstop-objects](./instantiate-xpsdocument-combine-three-xpsgradientstop-objects.cs) | Instantiate XpsDocument | `XpsDocument`, `XpsGradientStop`, `AddCanvas`, `CreateGradientStop` | Any OS |
| [instantiate-xpsdocument-define-four-xpsgradientstop-objects](./instantiate-xpsdocument-define-four-xpsgradientstop-objects.cs) | Instantiate an XpsDocument | `XpsDocument`, `XpsGradientStop`, `AddRange`, `CreateGradientStop` | Any OS |
| [outline-paragraph-pen-linear-gradient-brush](./outline-paragraph-pen-linear-gradient-brush.cs) | Outline a paragraph using a Pen with a linear gradient brush | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [outline-text-gradient-pen-derived-pathgradientbrush](./outline-text-gradient-pen-derived-pathgradientbrush.cs) | Outline text with a gradient pen derived from a PathGradientBrush | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [outline-text-pen-radial-gradient-brush](./outline-text-pen-radial-gradient-brush.cs) | Outline text using a Pen with a radial gradient brush | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [use-pathgradientbrush-six-colors-fill-complex](./use-pathgradientbrush-six-colors-fill-complex.cs) | Use a PathGradientBrush with six colors to fill a complex path | `PsSaveOptions`, `PsDocument`, `AddPolygon`, `AddRectangle` | Windows |
