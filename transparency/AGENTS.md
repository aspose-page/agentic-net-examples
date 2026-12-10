---
name: transparency
description: C# examples for Transparency using Aspose.Page for .NET
language: csharp
framework: net10.0
parent: ../AGENTS.md
---

# AGENTS -- Transparency

> **Transparency** with Aspose.Page for .NET in C# -- **30** verified examples for `Aspose.Page` 26.9.0. Each `.cs` file is a standalone console program that was built and executed by the Aspose.Page examples agent before it was published.

## Persona

You are a C# developer working with Aspose.Page for .NET in the **Transparency** category.
Read the root [AGENTS.md](../AGENTS.md) first for repository-wide rules and anti-patterns.

## Scope

- 30 standalone `.cs` examples, stored directly in this folder.
- API families: PostScript/EPS (15), XPS (15).
- 15 of 30 need Windows (PostScript/EPS rendering or `System.Drawing.Common`).

## Namespaces used

- `using System;` (30/30 files)
- `using System.Drawing;` (29/30 files)
- `using System.IO;` (17/30 files)
- `using Aspose.Page.EPS;` (15/30 files)
- `using Aspose.Page.EPS.Device;` (15/30 files)
- `using Aspose.Page.XPS;` (15/30 files)
- `using Aspose.Page.XPS.XpsModel;` (13/30 files)
- `using System.Drawing.Drawing2D;` (12/30 files)
- `using Aspose.Page.Drawing;` (3/30 files)
- `using Aspose.Page.XPS.Presentation.Image;` (1/30 files)
- `using System.Drawing.Imaging;` (1/30 files)

## Key APIs in this category

`Save` (16), `PsSaveOptions` (15), `PsDocument` (15), `XpsDocument` (15), `CreateRectangle` (10), `AddPath` (7), `XpsPathGeometry` (4), `AddPage` (4), `CreateSolidColorBrush` (4), `AddCanvas` (4), `XpsPath` (3), `ImageMode` (2)

## Starter example

The shortest verified program in this folder, [`add-transparent-object-xpspath-combined-xpspathgeometry.cs`](./add-transparent-object-xpspath-combined-xpspathgeometry.cs):

```csharp
using System;
using System.Drawing;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        string inputPath = "input.xps";
        // Create a simple XPS document to load later
        var creator = new XpsDocument();
        var baseGeom = creator.Utils.CreateRectangle(new RectangleF(0, 0, 500, 500));
        var basePath = creator.AddPath(baseGeom);
        basePath.Fill = creator.CreateSolidColorBrush(Color.LightGray);
        creator.Save(inputPath);

        // Load the existing XPS document
        var document = new XpsDocument(inputPath);

        // Create a transparent rectangle geometry
        var transparentGeom = document.Utils.CreateRectangle(new RectangleF(100, 100, 200, 200));
        var transparentPath = document.AddPath(transparentGeom);
        // Semi‑transparent blue fill (alpha 128)
        transparentPath.Fill = document.CreateSolidColorBrush(Color.FromArgb(128, 0, 0, 255));

        // Save the modified document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
```

## Files in this folder

| File | Title | Key APIs | Runs on |
|---|---|---|---|
| [add-bitmap-supplied-alpha-mask-transparent](./add-bitmap-supplied-alpha-mask-transparent.cs) | Add a bitmap with a supplied alpha mask using the transparent-image drawing ope… | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [add-images-through-documented-transparency-aware](./add-images-through-documented-transparency-aware.cs) | Add images through the documented transparency-aware drawing operation | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [add-multiple-transparent-images-transparent-image](./add-multiple-transparent-images-transparent-image.cs) | Add multiple transparent images using the transparent-image drawing operation | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [add-transparent-object-xpspath-combined-xpspathgeometry-hexagon](./add-transparent-object-xpspath-combined-xpspathgeometry-hexagon.cs) | Add a transparent object using XpsPath combined with XpsPathGeometry of a hexag… | `XpsDocument`, `XpsCanvas`, `XpsPathGeometry`, `XpsPath` | Any OS |
| [add-transparent-object-xpspath-combined-xpspathgeometry-star](./add-transparent-object-xpspath-combined-xpspathgeometry-star.cs) | Add a transparent object using XpsPath combined with XpsPathGeometry of a star | `XpsDocument`, `AddPage`, `CreateRectangle`, `CreatePath` | Any OS |
| [add-transparent-object-xpspath-combined-xpspathgeometry](./add-transparent-object-xpspath-combined-xpspathgeometry.cs) | Add a transparent object using XpsPath combined with XpsPathGeometry | `XpsDocument`, `CreateRectangle`, `AddPath`, `CreateSolidColorBrush` | Any OS |
| [add-transparent-png-image-via-transparent](./add-transparent-png-image-via-transparent.cs) | Add a transparent PNG image via the transparent-image drawing operation | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [add-transparent-xpspath-geometry-cloned-polygon](./add-transparent-xpspath-geometry-cloned-polygon.cs) | Add a transparent XpsPath using geometry cloned from a polygon | `XpsDocument`, `AddPage`, `Save`, `CreateRegularInscribedNGon` | Any OS |
| [apply-image-based-opacity-mask-rectangular](./apply-image-based-opacity-mask-rectangular.cs) | Apply an image‑based opacity mask to a rectangular path | `XpsDocument`, `CreateRectangle`, `AddPath`, `CreateSolidColorBrush` | Any OS |
| [apply-image-opacity-mask-creating-vignette](./apply-image-opacity-mask-creating-vignette.cs) | Apply an image opacity mask creating a vignette effect on a path | `XpsDocument`, `ImageMode`, `CreateRectangle`, `AddPath` | Any OS |
| [apply-opacitymask-path-representing-logo-save](./apply-opacitymask-path-representing-logo-save.cs) | Apply OpacityMask to a path representing a logo | `XpsDocument`, `CreateRectangle`, `AddPath`, `CreateSolidColorBrush` | Any OS |
| [apply-opacitymask-path-texture-brush-save](./apply-opacitymask-path-texture-brush-save.cs) | Apply OpacityMask to a path containing a texture brush | `XpsDocument`, `AddCanvas`, `CreateRectangle`, `CreateImageBrush` | Any OS |
| [apply-opacitymask-path-tiled-brush-pattern](./apply-opacitymask-path-tiled-brush-pattern.cs) | Apply OpacityMask to a path containing a tiled brush pattern | `XpsDocument`, `XpsPathGeometry`, `XpsPath`, `AddPage` | Any OS |
| [apply-pseudo-transparency-several-vector-shapes](./apply-pseudo-transparency-several-vector-shapes.cs) | Apply pseudo‑transparency to several vector shapes | `PsSaveOptions`, `PsDocument`, `GradientBrush`, `AddRectangle` | Windows |
| [apply-pseudo-transparency-vector-rectangle-blending](./apply-pseudo-transparency-vector-rectangle-blending.cs) | Apply pseudo‑transparency to a vector rectangle by blending RGB with Alpha | `PsSaveOptions`, `PsDocument`, `AddRectangle`, `Save` | Windows |
| [clone-geometry-existing-xpspath-create-transparent](./clone-geometry-existing-xpspath-create-transparent.cs) | Clone geometry from an existing XpsPath to create a transparent path | `XpsDocument`, `XpsPathGeometry`, `CreateRectangle`, `AddPath` | Any OS |
| [create-alpha-capable-bitmap-add-transparent](./create-alpha-capable-bitmap-add-transparent.cs) | Create an alpha-capable bitmap | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [create-xpspath-geometry-opacitymask-property-image](./create-xpspath-geometry-opacitymask-property-image.cs) | Create an XpsPath with geometry | `XpsDocument`, `ImageMode`, `AddPage`, `AddCanvas` | Any OS |
| [draw-images-omitting-fully-transparent-source](./draw-images-omitting-fully-transparent-source.cs) | Draw images while omitting fully transparent source bitmaps | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [embed-transparent-bmp-image-transparent-image](./embed-transparent-bmp-image-transparent-image.cs) | Embed a transparent BMP image using the transparent-image drawing operation | `PsSaveOptions`, `PsDocument`, `CreateInstance`, `Save` | Windows |
| [embed-transparent-image-transparent-image-drawing](./embed-transparent-image-transparent-image-drawing.cs) | Embed a transparent image using the transparent-image drawing operation | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [embed-transparent-tiff-image-transparent-image](./embed-transparent-tiff-image-transparent-image.cs) | Embed a transparent TIFF image using the transparent-image drawing operation | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [flip-transparent-bitmap-horizontally-cross-platform](./flip-transparent-bitmap-horizontally-cross-platform.cs) | Flip a transparent bitmap horizontally with the cross-platform drawing backend… | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [opacitymask-path-gradient-fill-save](./opacitymask-path-gradient-fill-save.cs) | Set OpacityMask on a path containing a gradient fill | `XpsDocument`, `AddCanvas`, `CreateRectangle`, `AddPath` | Any OS |
| [opacitymask-path-solid-color-brush-save](./opacitymask-path-solid-color-brush-save.cs) | Set OpacityMask on a path containing a solid color brush | `XpsDocument`, `AddCanvas`, `CreateSolidColorBrush`, `CreateRectangle` | Any OS |
| [rotate-transparent-bitmap-cross-platform-drawing](./rotate-transparent-bitmap-cross-platform-drawing.cs) | Rotate a transparent bitmap using the cross-platform drawing backend matrix bef… | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [simulate-semi-transparent-shading-vector-ellipse](./simulate-semi-transparent-shading-vector-ellipse.cs) | Simulate semi‑transparent shading on a vector ellipse using pseudo‑transparency | `PsSaveOptions`, `PsDocument`, `AddEllipse`, `Save` | Windows |
| [translate-transparent-image-cross-platform-drawing](./translate-transparent-image-cross-platform-drawing.cs) | Translate a transparent image using the cross-platform drawing backend matrix | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [use-blue-hue-image-opacity-mask](./use-blue-hue-image-opacity-mask.cs) | Use a blue‑hue image as opacity mask for a rectangular path | `XpsDocument`, `XpsPage`, `XpsPathGeometry`, `XpsPath` | Any OS |
| [use-red-tinted-image-opacity-mask](./use-red-tinted-image-opacity-mask.cs) | Use a red‑tinted image as opacity mask for a rectangular path | `XpsDocument`, `Save`, `CreateRectangle`, `AddPath` | Any OS |
