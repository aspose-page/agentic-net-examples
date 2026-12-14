---
name: shapes
description: C# examples for Shapes using Aspose.Page for .NET
language: csharp
framework: net10.0
parent: ../AGENTS.md
---

# AGENTS -- Shapes

> **Shapes** with Aspose.Page for .NET in C# -- **29** verified examples for `Aspose.Page` 26.9.0. Each `.cs` file is a standalone console program that was built and executed by the Aspose.Page examples agent before it was published.

## Persona

You are a C# developer working with Aspose.Page for .NET in the **Shapes** category.
Read the root [AGENTS.md](../AGENTS.md) first for repository-wide rules and anti-patterns.

## Scope

- 29 standalone `.cs` examples, stored directly in this folder.
- API families: PostScript/EPS (29).
- 29 of 29 need Windows (PostScript/EPS rendering or `System.Drawing.Common`).

## Namespaces used

- `using Aspose.Page.EPS;` (29/29 files)
- `using Aspose.Page.EPS.Device;` (29/29 files)
- `using System;` (29/29 files)
- `using System.Drawing;` (27/29 files)
- `using System.IO;` (27/29 files)
- `using System.Drawing.Drawing2D;` (20/29 files)
- `using Aspose.Page.Drawing;` (1/29 files)

## Key APIs in this category

`PsSaveOptions` (29), `PsDocument` (29), `Save` (24), `AddRectangle` (19), `AddEllipse` (14), `PageConstants` (1)

## Starter example

The shortest verified program in this folder, [`add-ellipse-shape-fill-color-save.cs`](./add-ellipse-shape-fill-color-save.cs):

```csharp
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using System.Drawing;

class Program
{
    static void Main()
    {
        string outputPath = "ellipse.ps";
        using (var outStream = new FileStream(outputPath, FileMode.Create))
        {
            var options = new PsSaveOptions();
            var document = new PsDocument(outStream, options, false);

            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddEllipse(new System.Drawing.RectangleF(100, 100, 200, 150));

            document.SetPaint(new System.Drawing.SolidBrush(System.Drawing.Color.Blue));
            document.Fill(path);

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
```

## Files in this folder

| File | Title | Key APIs | Runs on |
|---|---|---|---|
| [add-both-rectangle-ellipse-assign-fill](./add-both-rectangle-ellipse-assign-fill.cs) | Add both rectangle | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `AddEllipse` | Windows |
| [add-ellipse-both-fill-stroke-colors](./add-ellipse-both-fill-stroke-colors.cs) | Add an ellipse | `PsSaveOptions`, `PsDocument`, `AddEllipse`, `Save` | Windows |
| [add-ellipse-fill-solid-color-export](./add-ellipse-fill-solid-color-export.cs) | Add an ellipse | `PsSaveOptions`, `PsDocument`, `AddEllipse`, `Save` | Windows |
| [add-ellipse-graphicspath-stroke-path](./add-ellipse-graphicspath-stroke-path.cs) | Add an ellipse to a GraphicsPath | `PsSaveOptions`, `PsDocument`, `AddEllipse`, `Save` | Windows |
| [add-ellipse-shape-fill-color-save](./add-ellipse-shape-fill-color-save.cs) | Add an ellipse shape | `PsSaveOptions`, `PsDocument`, `AddEllipse`, `Save` | Windows |
| [add-rectangle-apply-stroke-outline-close](./add-rectangle-apply-stroke-outline-close.cs) | Add a rectangle | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [add-rectangle-ellipse-shapes-distinct-fill](./add-rectangle-ellipse-shapes-distinct-fill.cs) | Add rectangle | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `AddEllipse` | Windows |
| [add-rectangle-fill-paint-add-ellipse](./add-rectangle-fill-paint-add-ellipse.cs) | Add a rectangle with fill paint | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `AddEllipse` | Windows |
| [add-rectangle-graphicspath-fill-path](./add-rectangle-graphicspath-fill-path.cs) | Add a rectangle to a GraphicsPath | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [apply-custom-pssaveoptions-add-filled-rectangle](./apply-custom-pssaveoptions-add-filled-rectangle.cs) | Apply custom PsSaveOptions | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [apply-custom-pssaveoptions-page-size-draw](./apply-custom-pssaveoptions-page-size-draw.cs) | Apply custom PsSaveOptions for page size | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [build-one-page-psdocument-draw-ellipse](./build-one-page-psdocument-draw-ellipse.cs) | Build a one‑page PsDocument | `PsSaveOptions`, `PsDocument`, `AddEllipse`, `Save` | Windows |
| [create-one-page-psdocument-draw-rectangle](./create-one-page-psdocument-draw-rectangle.cs) | Create a one‑page PsDocument | `PsSaveOptions`, `PageConstants`, `PsDocument`, `AddRectangle` | Windows |
| [create-one-paged-psdocument-add-both](./create-one-paged-psdocument-add-both.cs) | Create a one‑paged PsDocument | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `AddEllipse` | Windows |
| [create-output-stream-build-ps-document](./create-output-stream-build-ps-document.cs) | Create an output stream | `PsSaveOptions`, `PsDocument`, `AddEllipse`, `Save` | Windows |
| [create-output-stream-configure-pssaveoptions-custom](./create-output-stream-configure-pssaveoptions-custom.cs) | Create an output stream | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [create-output-stream-initialize-psdocument-add](./create-output-stream-initialize-psdocument-add.cs) | Create an output stream | `PsSaveOptions`, `PsDocument`, `AddEllipse`, `Save` | Windows |
| [create-output-stream-instantiate-psdocument-add](./create-output-stream-instantiate-psdocument-add.cs) | Create an output stream | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [create-output-stream-instantiate-pssaveoptions-a4](./create-output-stream-instantiate-pssaveoptions-a4.cs) | Create an output stream | `PsSaveOptions`, `PsDocument`, `AddEllipse`, `Save` | Windows |
| [default-pssaveoptions-draw-rectangle-close-page](./default-pssaveoptions-draw-rectangle-close-page.cs) | With default PsSaveOptions | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [initialize-psdocument-stroke-properties-ellipse-export](./initialize-psdocument-stroke-properties-ellipse-export.cs) | Initialize a PsDocument | `PsSaveOptions`, `PsDocument`, `AddEllipse`, `Save` | Windows |
| [instantiate-psdocument-add-rectangle-fill-paint](./instantiate-psdocument-add-rectangle-fill-paint.cs) | Instantiate PsDocument | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [instantiate-pssaveoptions-default-settings-add-rectangle](./instantiate-pssaveoptions-default-settings-add-rectangle.cs) | Instantiate PsSaveOptions with default settings | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [output-stream-add-rectangle-apply-stroke](./output-stream-add-rectangle-apply-stroke.cs) | Using an output stream | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [output-stream-add-rectangle-shape](./output-stream-add-rectangle-shape.cs) | With an output stream | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [use-cross-platform-drawing-backend-create](./use-cross-platform-drawing-backend-create.cs) | Use the cross-platform drawing backend to create a rectangle | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [use-cross-platform-drawing-backend-namespace](./use-cross-platform-drawing-backend-namespace.cs) | Use the cross-platform drawing backend namespace to draw a rectangle with custo… | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [use-default-pssaveoptions-add-ellipse-fill](./use-default-pssaveoptions-add-ellipse-fill.cs) | Use default PsSaveOptions | `PsSaveOptions`, `PsDocument`, `AddEllipse`, `Save` | Windows |
| [use-default-pssaveoptions-save-ps-document](./use-default-pssaveoptions-save-ps-document.cs) | Use default PsSaveOptions to save a PS document that contains a rectangle with… | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
