---
name: images
description: C# examples for Images using Aspose.Page for .NET
language: csharp
framework: net10.0
parent: ../AGENTS.md
---

# AGENTS -- Images

> **Images** with Aspose.Page for .NET in C# -- **56** verified examples for `Aspose.Page` 26.10.0. Each `.cs` file is a standalone console program that was built and executed by the Aspose.Page examples agent before it was published.

## Persona

You are a C# developer working with Aspose.Page for .NET in the **Images** category.
Read the root [AGENTS.md](../AGENTS.md) first for repository-wide rules and anti-patterns.

## Scope

- 56 standalone `.cs` examples, stored directly in this folder.
- API families: XPS (34), PostScript/EPS (22).
- 23 of 56 need Windows (PostScript/EPS rendering or `System.Drawing.Common`).

## Namespaces used

- `using System;` (56/56 files)
- `using System.Drawing;` (56/56 files)
- `using Aspose.Page.XPS;` (34/56 files)
- `using Aspose.Page.XPS.XpsModel;` (30/56 files)
- `using System.IO;` (28/56 files)
- `using Aspose.Page.EPS;` (22/56 files)
- `using Aspose.Page.EPS.Device;` (22/56 files)
- `using System.Drawing.Drawing2D;` (21/56 files)
- `using Aspose.Page.XPS.Presentation.Image;` (5/56 files)
- `using Aspose.Page.XPS.Presentation.Pdf;` (1/56 files)

## Key APIs in this category

`XpsDocument` (34), `PsSaveOptions` (22), `PsDocument` (22), `Save` (22), `CreateImage` (13), `CreateImageBrush` (13), `ImageMode` (11), `XpsTileMode` (10), `XpsPath` (8), `AddCanvas` (7), `CreateMatrix` (7), `XpsImageBrush` (7)

## Starter example

The shortest verified program in this folder, [`add-image-via-xpspath-save-specified.cs`](./add-image-via-xpspath-save-specified.cs):

```csharp
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        string imagePath = "data/sample.png";
        string outputPath = "output.xps";

        var document = new XpsDocument();
        document.AddPage(true); // create and activate a page

        RectangleF rect = new RectangleF(0, 0, 300, 200);
        XpsPath imgPath = document.Utils.CreateImage(imagePath, rect, ImageMode.FitToBox);
        document.Add(imgPath); // add the image to the active page

        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
```

## Files in this folder

| File | Title | Key APIs | Runs on |
|---|---|---|---|
| [add-image-filled-path-save-xps](./add-image-filled-path-save-xps.cs) | Add an image-filled path | `XpsDocument`, `ImageMode`, `CreateImage`, `AddPath` | Any OS |
| [add-image-via-xpspath-save-custom](./add-image-via-xpspath-save-custom.cs) | Add an image via XpsPath | `XpsDocument`, `ImageMode`, `AddCanvas`, `CreateImage` | Any OS |
| [add-image-via-xpspath-save-default](./add-image-via-xpspath-save-default.cs) | Add an image via XpsPath | `XpsDocument`, `XpsPath`, `ImageMode`, `XpsCanvas` | Any OS |
| [add-image-via-xpspath-save-specified](./add-image-via-xpspath-save-specified.cs) | Add an image via XpsPath | `XpsDocument`, `XpsPath`, `ImageMode`, `AddPage` | Any OS |
| [add-image-xpspath-xpsimagebrush-combine-xpsmatrix-rotation](./add-image-xpspath-xpsimagebrush-combine-xpsmatrix-rotation.cs) | Add an image using XpsPath with XpsImageBrush | `XpsDocument`, `CreateImage`, `CreateImageBrush`, `CreateMatrix` | Any OS |
| [add-image-xpspath-xpsimagebrush-combine-xpsmatrix-scaling](./add-image-xpspath-xpsimagebrush-combine-xpsmatrix-scaling.cs) | Add an image using XpsPath with XpsImageBrush | `XpsDocument`, `CreateImage`, `CreateImageBrush`, `CreateRectangle` | Any OS |
| [add-image-xpspath-xpsimagebrush-combine-xpsmatrix-skew](./add-image-xpspath-xpsimagebrush-combine-xpsmatrix-skew.cs) | Add an image using XpsPath with XpsImageBrush | `XpsDocument`, `XpsImage`, `XpsImageBrush`, `XpsPathGeometry` | Any OS |
| [add-image-xpspath-xpsimagebrush-combine-xpsmatrix](./add-image-xpspath-xpsimagebrush-combine-xpsmatrix.cs) | Add an image using XpsPath with XpsImageBrush | `XpsDocument`, `CreateImage`, `CreateImageBrush`, `CreateMatrix` | Any OS |
| [add-image-xpspath-xpsimagebrush-configure-opacity](./add-image-xpspath-xpsimagebrush-configure-opacity.cs) | Add an image using XpsPath with XpsImageBrush | `XpsDocument`, `XpsCanvas`, `XpsImage`, `XpsImageBrush` | Any OS |
| [add-image-xpspath-xpsimagebrush-configure-tile](./add-image-xpspath-xpsimagebrush-configure-tile.cs) | Add an image using XpsPath with XpsImageBrush | `XpsDocument`, `XpsImage`, `XpsImageBrush`, `XpsTileMode` | Any OS |
| [add-image-xpspath-xpsimagebrush-xpstilemode-tile](./add-image-xpspath-xpsimagebrush-xpstilemode-tile.cs) | Add an image using XpsPath with XpsImageBrush | `XpsDocument`, `XpsTileMode`, `AddPage`, `CreateImage` | Any OS |
| [add-multiple-images-via-xpspath-distinct-xpsimagebrush](./add-multiple-images-via-xpspath-distinct-xpsimagebrush.cs) | Add multiple images via XpsPath with distinct XpsImageBrush settings | `XpsDocument`, `CreateImage`, `CreateImageBrush`, `CreateRectangle` | Any OS |
| [add-multiple-images-via-xpspath-distinct](./add-multiple-images-via-xpspath-distinct.cs) | Add multiple images via XpsPath with distinct XpsMatrix placements | `XpsDocument`, `XpsPage`, `XpsCanvas`, `XpsPath` | Any OS |
| [add-multiple-tiled-images-xpstilemode-tile](./add-multiple-tiled-images-xpstilemode-tile.cs) | Add multiple tiled images using XpsTileMode | `XpsDocument`, `XpsTileMode`, `AddPage`, `AddCanvas` | Any OS |
| [add-three-images-xpspath-distinct-xpsimagebrush](./add-three-images-xpspath-distinct-xpsimagebrush.cs) | Add three images using XpsPath with distinct XpsImageBrush settings | `XpsDocument`, `CreateImage`, `CreateImageBrush`, `CreateRectangle` | Any OS |
| [add-three-images-xpspath-distinct-xpsmatrix](./add-three-images-xpspath-distinct-xpsmatrix.cs) | Add three images using XpsPath with distinct XpsMatrix placements | `XpsDocument`, `XpsCanvas`, `XpsPath`, `ImageMode` | Any OS |
| [add-three-tiled-images-xpstilemode-tile-distinct](./add-three-tiled-images-xpstilemode-tile-distinct.cs) | Add three tiled images using XpsTileMode | `XpsDocument`, `XpsTileMode`, `AddCanvas`, `CreateImageBrush` | Any OS |
| [add-three-tiled-images-xpstilemode-tile](./add-three-tiled-images-xpstilemode-tile.cs) | Add three tiled images using XpsTileMode | `XpsDocument`, `XpsTileMode`, `AddCanvas`, `CreateImageBrush` | Any OS |
| [configure-image-brush-viewbox-viewport](./configure-image-brush-viewbox-viewport.cs) | Configure the image brush viewbox | `XpsDocument`, `XpsCanvas`, `XpsImageBrush`, `AddCanvas` | Any OS |
| [configure-xpsmatrix-image-placement-add-image](./configure-xpsmatrix-image-placement-add-image.cs) | Configure XpsMatrix for image placement | `XpsDocument`, `ImageMode`, `CreateImage`, `CreateMatrix` | Any OS |
| [configure-xpsmatrix-image-rotation-add-image](./configure-xpsmatrix-image-rotation-add-image.cs) | Configure XpsMatrix for image rotation | `XpsDocument`, `XpsPath`, `ImageMode`, `XpsMatrix` | Windows |
| [configure-xpsmatrix-image-scaling-add-image](./configure-xpsmatrix-image-scaling-add-image.cs) | Configure XpsMatrix for image scaling | `XpsDocument`, `ImageMode`, `AddPage`, `CreateImage` | Any OS |
| [configure-xpsmatrix-image-skew-add-image](./configure-xpsmatrix-image-skew-add-image.cs) | Configure XpsMatrix for image skew | `XpsDocument`, `XpsPath`, `ImageMode`, `XpsMatrix` | Any OS |
| [configure-xpsmatrix-image-translation-add-image](./configure-xpsmatrix-image-translation-add-image.cs) | Configure XpsMatrix for image translation | `XpsDocument`, `ImageMode`, `CreateImage`, `CreateMatrix` | Any OS |
| [create-xpsimagebrush-image-source-apply-xpspath](./create-xpsimagebrush-image-source-apply-xpspath.cs) | Create XpsImageBrush with image source | `XpsDocument`, `XpsImage`, `XpsImageBrush`, `CreateImage` | Any OS |
| [create-xpsimagebrush-image-source-combine-xpsmatrix](./create-xpsimagebrush-image-source-combine-xpsmatrix.cs) | Create XpsImageBrush with image source | `XpsDocument`, `CreateImage`, `CreateImageBrush`, `CreateMatrix` | Any OS |
| [create-xpsimagebrush-image-source-opacity-apply](./create-xpsimagebrush-image-source-opacity-apply.cs) | Create XpsImageBrush with image source | `XpsDocument`, `XpsCanvas`, `XpsImage`, `XpsImageBrush` | Any OS |
| [create-xpsimagebrush-image-source-tile-mode](./create-xpsimagebrush-image-source-tile-mode.cs) | Create XpsImageBrush with image source | `XpsDocument`, `XpsPathGeometry`, `XpsPath`, `CreateImageBrush` | Any OS |
| [load-bitmap-bitmap-add-opaque-image-ps-document-close](./load-bitmap-bitmap-add-opaque-image-ps-document-close.cs) | Load a bitmap using Bitmap | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [load-bitmap-bitmap-add-opaque-image-ps-document-save](./load-bitmap-bitmap-add-opaque-image-ps-document-save.cs) | Load a bitmap using Bitmap | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [load-bitmap-bitmap-add-opaque-image-ps-document](./load-bitmap-bitmap-add-opaque-image-ps-document.cs) | Load a bitmap using Bitmap | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [load-bitmap-bitmap-add-opaque-image-ps](./load-bitmap-bitmap-add-opaque-image-ps.cs) | Load a bitmap using Bitmap | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [load-bitmap-bitmap-add-opaque-image](./load-bitmap-bitmap-add-opaque-image.cs) | Load a bitmap using Bitmap | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [load-bitmap-system-drawing-bitmap-add-opaque-image-ps-document](./load-bitmap-system-drawing-bitmap-add-opaque-image-ps-document.cs) | Load a bitmap using System | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [load-bitmap-system-drawing-bitmap-add-opaque-image-ps](./load-bitmap-system-drawing-bitmap-add-opaque-image-ps.cs) | Load a bitmap using System | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [load-bitmap-system-drawing-bitmap-add-opaque-image](./load-bitmap-system-drawing-bitmap-add-opaque-image.cs) | Load a bitmap using System | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [load-bitmap-system-drawing-bitmap-add-opaque](./load-bitmap-system-drawing-bitmap-add-opaque.cs) | Load a bitmap using System | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [load-bitmap-system-drawing-bitmap-add](./load-bitmap-system-drawing-bitmap-add.cs) | Load a bitmap using System | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [load-fully-transparent-bitmap-bitmap-add](./load-fully-transparent-bitmap-bitmap-add.cs) | Load a fully transparent bitmap using Bitmap | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [load-fully-transparent-bitmap-system-drawing](./load-fully-transparent-bitmap-system-drawing.cs) | Load a fully transparent bitmap using System | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [load-transparent-bitmap-bitmap-add-transparent-image-ps-document-close](./load-transparent-bitmap-bitmap-add-transparent-image-ps-document-close.cs) | Load a transparent bitmap using Bitmap | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [load-transparent-bitmap-bitmap-add-transparent-image-ps-document](./load-transparent-bitmap-bitmap-add-transparent-image-ps-document.cs) | Load a transparent bitmap using Bitmap | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [load-transparent-bitmap-bitmap-add-transparent-image-ps](./load-transparent-bitmap-bitmap-add-transparent-image-ps.cs) | Load a transparent bitmap using Bitmap | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [load-transparent-bitmap-bitmap-add-transparent-image](./load-transparent-bitmap-bitmap-add-transparent-image.cs) | Load a transparent bitmap using Bitmap | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [load-transparent-bitmap-bitmap-add-transparent](./load-transparent-bitmap-bitmap-add-transparent.cs) | Load a transparent bitmap using Bitmap | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [load-transparent-bitmap-system-drawing-bitmap-add-transparent-image-ps](./load-transparent-bitmap-system-drawing-bitmap-add-transparent-image-ps.cs) | Load a transparent bitmap using System | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [load-transparent-bitmap-system-drawing-bitmap-add-transparent-image](./load-transparent-bitmap-system-drawing-bitmap-add-transparent-image.cs) | Load a transparent bitmap using System | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [load-transparent-bitmap-system-drawing-bitmap-add-transparent](./load-transparent-bitmap-system-drawing-bitmap-add-transparent.cs) | Load a transparent bitmap using System | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [load-transparent-bitmap-system-drawing-bitmap-add](./load-transparent-bitmap-system-drawing-bitmap-add.cs) | Load a transparent bitmap using System | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [load-transparent-bitmap-system-drawing-bitmap](./load-transparent-bitmap-system-drawing-bitmap.cs) | Load a transparent bitmap using System | `PsSaveOptions`, `PsDocument`, `Save` | Windows |
| [scale-image-filled-path-xps-matrix](./scale-image-filled-path-xps-matrix.cs) | Scale an image-filled path with an XPS matrix | `XpsDocument`, `XpsMatrix`, `XpsPath`, `ImageMode` | Any OS |
| [xpstilemode-tile-configure-xpsmatrix-rotation-add](./xpstilemode-tile-configure-xpsmatrix-rotation-add.cs) | Set XpsTileMode | `XpsDocument`, `XpsTileMode`, `CreateMatrix`, `CreateImageBrush` | Any OS |
| [xpstilemode-tile-configure-xpsmatrix-scaling-add](./xpstilemode-tile-configure-xpsmatrix-scaling-add.cs) | Set XpsTileMode | `XpsDocument`, `XpsTileMode`, `CreateMatrix`, `CreateImageBrush` | Any OS |
| [xpstilemode-tile-configure-xpsmatrix-skew-add](./xpstilemode-tile-configure-xpsmatrix-skew-add.cs) | Set XpsTileMode | `XpsDocument`, `XpsTileMode`, `AddCanvas`, `CreateImageBrush` | Any OS |
| [xpstilemode-tile-configure-xpsmatrix-translation-add](./xpstilemode-tile-configure-xpsmatrix-translation-add.cs) | Set XpsTileMode | `XpsDocument`, `XpsImageBrush`, `XpsTileMode`, `AddCanvas` | Any OS |
| [xpstilemode-tile-tiled-image-pattern-add](./xpstilemode-tile-tiled-image-pattern-add.cs) | Set XpsTileMode | `XpsDocument`, `XpsTileMode`, `AddPage`, `CreateImageBrush` | Any OS |
