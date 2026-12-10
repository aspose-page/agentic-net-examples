---
name: textures
description: C# examples for Textures using Aspose.Page for .NET
language: csharp
framework: net10.0
parent: ../AGENTS.md
---

# AGENTS -- Textures

> **Textures** with Aspose.Page for .NET in C# -- **28** verified examples for `Aspose.Page` 26.9.0. Each `.cs` file is a standalone console program that was built and executed by the Aspose.Page examples agent before it was published.

## Persona

You are a C# developer working with Aspose.Page for .NET in the **Textures** category.
Read the root [AGENTS.md](../AGENTS.md) first for repository-wide rules and anti-patterns.

## Scope

- 28 standalone `.cs` examples, stored directly in this folder.
- API families: PostScript/EPS (28).
- 28 of 28 need Windows (PostScript/EPS rendering or `System.Drawing.Common`).

## Namespaces used

- `using Aspose.Page.EPS;` (28/28 files)
- `using Aspose.Page.EPS.Device;` (28/28 files)
- `using System;` (28/28 files)
- `using System.Drawing;` (28/28 files)
- `using System.IO;` (28/28 files)
- `using System.Drawing.Drawing2D;` (20/28 files)

## Key APIs in this category

`PsSaveOptions` (28), `PsDocument` (28), `AddRectangle` (25), `Save` (25), `AddEllipse` (2), `PageConstants` (1)

## Starter example

The shortest verified program in this folder, [`load-image-bitmap-create-texturebrush-use.cs`](./load-image-bitmap-create-texturebrush-use.cs):

```csharp
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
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

            document.WriteGraphicsSave();

            string imagePath = Path.Combine("data", "sample.bmp");
            using (Bitmap image = new Bitmap(imagePath))
            {
                TextureBrush textureBrush = new TextureBrush(image, WrapMode.Tile);
                Pen outlinePen = new Pen(textureBrush, 5);
                Font font = new Font("Arial", 72, FontStyle.Bold);
                document.OutlineText("Sample Text", font, 100, 300, outlinePen);
            }

            document.WriteGraphicsRestore();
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
| [add-rectangle-filled-texture-brush-close](./add-rectangle-filled-texture-brush-close.cs) | Add a rectangle filled with a texture brush | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [apply-graphics-state-translation-position-multiple](./apply-graphics-state-translation-position-multiple.cs) | Apply graphics state translation to position multiple textured rectangles at di… | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [apply-translation-graphics-state-render-two](./apply-translation-graphics-state-render-two.cs) | Apply a translation to the graphics state | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [apply-translation-transformation-graphics-state-before](./apply-translation-transformation-graphics-state-before.cs) | Apply a translation transformation to the graphics state before painting a rect… | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [bold-system-drawing-font-outline-text](./bold-system-drawing-font-outline-text.cs) | Set a bold System | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [both-filled-shapes-outlined-text-multiple](./both-filled-shapes-outlined-text-multiple.cs) | With both filled shapes and outlined text using multiple System | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `AddEllipse` | Windows |
| [combine-solidbrush-texturebrush-fill-adjacent-rectangles](./combine-solidbrush-texturebrush-fill-adjacent-rectangles.cs) | Combine SolidBrush | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [combines-texture-filled-rectangles-texture-outlined](./combines-texture-filled-rectangles-texture-outlined.cs) | That combines texture‑filled rectangles | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [configure-default-pssaveoptions-fill-rectangle-texture](./configure-default-pssaveoptions-fill-rectangle-texture.cs) | Configure default PsSaveOptions | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [configure-pssaveoptions-a4-page-size-create](./configure-pssaveoptions-a4-page-size-create.cs) | Configure PsSaveOptions for A4 page size | `PsSaveOptions`, `PageConstants`, `PsDocument`, `AddRectangle` | Windows |
| [configure-pssaveoptions-default-settings-render-rectangle](./configure-pssaveoptions-default-settings-render-rectangle.cs) | Configure PsSaveOptions with default settings | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [create-graphics-state-translate-100-50](./create-graphics-state-translate-100-50.cs) | Create a new graphics state | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [create-pathgradientbrush-apply-circular-path-overlay](./create-pathgradientbrush-apply-circular-path-overlay.cs) | Create a PathGradientBrush | `PsSaveOptions`, `PsDocument`, `AddEllipse`, `AddRectangle` | Windows |
| [create-rectangle-fill-pathgradientbrush-outline-same](./create-rectangle-fill-pathgradientbrush-outline-same.cs) | Create a rectangle | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [custom-output-stream-render-textured-graphics](./custom-output-stream-render-textured-graphics.cs) | Using a custom output stream | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [demonstrates-both-filling-shapes-texturebrush-outlining](./demonstrates-both-filling-shapes-texturebrush-outlining.cs) | That demonstrates both filling shapes with TextureBrush | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [load-bitmap-create-texturebrush-apply-translation](./load-bitmap-create-texturebrush-apply-translation.cs) | Load a bitmap | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [load-bitmap-image-file-create-texturebrush](./load-bitmap-image-file-create-texturebrush.cs) | Load a bitmap image file | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [load-image-bitmap-create-texturebrush-use](./load-image-bitmap-create-texturebrush-use.cs) | Load an image as a bitmap | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [load-image-file-bitmap-create-texturebrush](./load-image-file-bitmap-create-texturebrush.cs) | Load an image file as bitmap | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [outline-text-texture-pattern-filling-background](./outline-text-texture-pattern-filling-background.cs) | Outline text with a texture pattern while filling the background rectangle usin… | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [rectangle-filled-texture-brush-bold-text](./rectangle-filled-texture-brush-bold-text.cs) | That contains a rectangle filled with a texture brush | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [render-text-lineargradientbrush-outline-texture-pattern](./render-text-lineargradientbrush-outline-texture-pattern.cs) | Render text using a LinearGradientBrush and outline it with a texture pattern | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [translate-graphics-state-render-rectangle-hatchbrush](./translate-graphics-state-render-rectangle-hatchbrush.cs) | Translate the graphics state | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [use-cross-platform-drawing-backend-namespace](./use-cross-platform-drawing-backend-namespace.cs) | Use the cross-platform drawing backend namespace to create a TextureBrush on no… | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [use-hatchbrush-fill-rectangle-overlay-text](./use-hatchbrush-fill-rectangle-overlay-text.cs) | Use a HatchBrush to fill a rectangle | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [use-system-drawing-texturebrush-fill-rectangle](./use-system-drawing-texturebrush-fill-rectangle.cs) | Use System | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [use-texturebrush-fill-shape-non-windows](./use-texturebrush-fill-shape-non-windows.cs) | Use TextureBrush to fill a shape on non‑Windows platforms | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
