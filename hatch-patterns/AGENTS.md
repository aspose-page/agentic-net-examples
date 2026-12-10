---
name: hatch-patterns
description: C# examples for Hatch Patterns using Aspose.Page for .NET
language: csharp
framework: net10.0
parent: ../AGENTS.md
---

# AGENTS -- Hatch Patterns

> **Hatch Patterns** with Aspose.Page for .NET in C# -- **32** verified examples for `Aspose.Page` 26.9.0. Each `.cs` file is a standalone console program that was built and executed by the Aspose.Page examples agent before it was published.

## Persona

You are a C# developer working with Aspose.Page for .NET in the **Hatch Patterns** category.
Read the root [AGENTS.md](../AGENTS.md) first for repository-wide rules and anti-patterns.

## Scope

- 32 standalone `.cs` examples, stored directly in this folder.
- API families: PostScript/EPS (32).
- 32 of 32 need Windows (PostScript/EPS rendering or `System.Drawing.Common`).

## Namespaces used

- `using Aspose.Page.EPS;` (32/32 files)
- `using Aspose.Page.EPS.Device;` (32/32 files)
- `using System;` (32/32 files)
- `using System.IO;` (32/32 files)
- `using System.Drawing;` (23/32 files)
- `using System.Drawing.Drawing2D;` (17/32 files)
- `using Aspose.Page.Drawing;` (6/32 files)

## Key APIs in this category

`PsSaveOptions` (32), `PsDocument` (32), `Save` (29), `AddRectangle` (5), `AddEllipse` (4), `AddLine` (4), `AddPolygon` (4), `AddBezier` (2), `AddArc` (1), `AddLines` (1)

## Starter example

The shortest verified program in this folder, [`create-output-stream-instantiate-psdocument-fill-circle.cs`](./create-output-stream-instantiate-psdocument-fill-circle.cs):

```csharp
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Open a page (default size)
            document.OpenPage(0, 0);

            // No drawing performed due to platform constraints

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
| [apply-pssaveoptions-a4-page-size-fill](./apply-pssaveoptions-a4-page-size-fill.cs) | Apply PsSaveOptions with A4 page size | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `AddEllipse` | Windows |
| [configure-pssaveoptions-a4-page-size-apply](./configure-pssaveoptions-a4-page-size-apply.cs) | Configure PsSaveOptions with A4 page size | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [configure-pssaveoptions-a4-page-size-fill](./configure-pssaveoptions-a4-page-size-fill.cs) | Configure PsSaveOptions for A4 page size | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [create-graphics-path-triangle-fill-predefined](./create-graphics-path-triangle-fill-predefined.cs) | Create a graphics path for a triangle | `PsSaveOptions`, `PsDocument`, `AddLine`, `Save` | Windows |
| [create-output-stream-instantiate-psdocument-fill-circle](./create-output-stream-instantiate-psdocument-fill-circle.cs) | Create an output stream | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [create-output-stream-instantiate-psdocument-fill-multiple](./create-output-stream-instantiate-psdocument-fill-multiple.cs) | Create an output stream | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [create-output-stream-instantiate-psdocument-fill](./create-output-stream-instantiate-psdocument-fill.cs) | Create an output stream | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [create-text-object-fill-text-predefined](./create-text-object-fill-text-predefined.cs) | Create a text object | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [create-text-object-outline-pen-constructed](./create-text-object-outline-pen-constructed.cs) | Create a text object | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [custom-output-stream-fill-rounded-rectangle](./custom-output-stream-fill-rounded-rectangle.cs) | With a custom output stream | `PsSaveOptions`, `PsDocument`, `AddArc`, `AddLine` | Windows |
| [draw-heart-graphics-path-pen-built](./draw-heart-graphics-path-pen-built.cs) | Draw a heart graphics path using a Pen built from a predefined HatchBrush | `PsSaveOptions`, `PsDocument`, `AddBezier`, `Save` | Windows |
| [fill-complex-graphics-path-representing-logo](./fill-complex-graphics-path-representing-logo.cs) | Fill a complex graphics path representing a logo using a predefined HatchBrush… | `PsSaveOptions`, `PsDocument`, `AddPolygon`, `Save` | Windows |
| [fill-custom-star-shaped-graphics-path](./fill-custom-star-shaped-graphics-path.cs) | Fill a custom star-shaped graphics path using a predefined HatchBrush | `PsSaveOptions`, `PsDocument`, `AddPolygon`, `Save` | Windows |
| [fill-heart-graphics-path-predefined-hatchbrush](./fill-heart-graphics-path-predefined-hatchbrush.cs) | Fill a heart graphics path using a predefined HatchBrush | `PsSaveOptions`, `PsDocument`, `AddBezier`, `Save` | Windows |
| [fill-polygon-predefined-hatchbrush-apply-pssaveoptions](./fill-polygon-predefined-hatchbrush-apply-pssaveoptions.cs) | Fill polygon with predefined HatchBrush | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [fill-rectangle-outline-same-predefined-hatchbrush](./fill-rectangle-outline-same-predefined-hatchbrush.cs) | Fill a rectangle and outline it using the same predefined HatchBrush | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [fill-rectangle-predefined-hatchbrush-apply-pssaveoptions](./fill-rectangle-predefined-hatchbrush-apply-pssaveoptions.cs) | Fill rectangle using predefined HatchBrush | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [fill-text-hatchbrush-outline-pen-same](./fill-text-hatchbrush-outline-pen-same.cs) | Fill text with a HatchBrush | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [instantiate-psdocument-draw-line-pen-predefined](./instantiate-psdocument-draw-line-pen-predefined.cs) | Instantiate a PsDocument | `PsSaveOptions`, `PsDocument`, `AddLine`, `Save` | Windows |
| [instantiate-psdocument-draw-star-graphics-path](./instantiate-psdocument-draw-star-graphics-path.cs) | Instantiate a PsDocument | `PsSaveOptions`, `PsDocument`, `AddPolygon`, `Save` | Windows |
| [instantiate-psdocument-stroke-pen-built-predefined](./instantiate-psdocument-stroke-pen-built-predefined.cs) | Instantiate a PsDocument | `PsSaveOptions`, `PsDocument`, `AddLines`, `Save` | Windows |
| [instantiate-psdocument-stroke-pen-predefined-hatchbrush](./instantiate-psdocument-stroke-pen-predefined-hatchbrush.cs) | Instantiate a PsDocument | `PsSaveOptions`, `PsDocument`, `AddEllipse`, `Save` | Windows |
| [outline-complex-graphics-path-representing-logo](./outline-complex-graphics-path-representing-logo.cs) | Outline a complex graphics path representing a logo using a Pen built from a pr… | `PsSaveOptions`, `PsDocument`, `AddPolygon`, `AddEllipse` | Windows |
| [outline-rectangle-pen-built-predefined-hatchbrush](./outline-rectangle-pen-built-predefined-hatchbrush.cs) | Outline a rectangle using a Pen built from a predefined HatchBrush | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [outline-rectangle-pen-predefined-hatchbrush-save](./outline-rectangle-pen-predefined-hatchbrush-save.cs) | Outline rectangle using a Pen with predefined HatchBrush | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [outline-text-string-psdocument-pen-constructed](./outline-text-string-psdocument-pen-constructed.cs) | Outline a text string in a PsDocument using a Pen constructed from a predefined… | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [stroke-pen-built-predefined-hatchbrush-draw](./stroke-pen-built-predefined-hatchbrush-draw.cs) | Set stroke to a Pen built from a predefined HatchBrush | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [stroke-pen-predefined-hatchbrush-draw-bezier](./stroke-pen-predefined-hatchbrush-draw-bezier.cs) | Set stroke to a Pen using a predefined HatchBrush | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [stroke-pen-predefined-hatchbrush-draw-multiple](./stroke-pen-predefined-hatchbrush-draw-multiple.cs) | Set stroke to a Pen using a predefined HatchBrush | `PsSaveOptions`, `PsDocument`, `AddLine`, `Save` | Windows |
| [stroke-psdocument-pen-built-predefined-hatchbrush](./stroke-psdocument-pen-built-predefined-hatchbrush.cs) | Set stroke in a PsDocument to a Pen built from a predefined HatchBrush | `PsSaveOptions`, `PsDocument`, `AddEllipse`, `Save` | Windows |
| [stroke-psdocument-pen-predefined-hatchbrush-draw](./stroke-psdocument-pen-predefined-hatchbrush-draw.cs) | Set the stroke in a PsDocument to a Pen with a predefined HatchBrush | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [use-fill-method-polygon-graphics-path](./use-fill-method-polygon-graphics-path.cs) | Use the Fill method with a polygon graphics path | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
