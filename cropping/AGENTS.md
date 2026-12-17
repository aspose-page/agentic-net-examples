---
name: cropping
description: C# examples for Cropping using Aspose.Page for .NET
language: csharp
framework: net10.0
parent: ../AGENTS.md
---

# AGENTS -- Cropping

> **Cropping** with Aspose.Page for .NET in C# -- **28** verified examples for `Aspose.Page` 26.9.0. Each `.cs` file is a standalone console program that was built and executed by the Aspose.Page examples agent before it was published.

## Persona

You are a C# developer working with Aspose.Page for .NET in the **Cropping** category.
Read the root [AGENTS.md](../AGENTS.md) first for repository-wide rules and anti-patterns.

## Scope

- 28 standalone `.cs` examples, stored directly in this folder.
- API families: PostScript/EPS (28).
- 28 of 28 need Windows (PostScript/EPS rendering or `System.Drawing.Common`).

## Namespaces used

- `using Aspose.Page.EPS;` (28/28 files)
- `using System;` (28/28 files)
- `using System.IO;` (20/28 files)
- `using Aspose.Page.EPS.Device;` (15/28 files)
- `using System.Drawing;` (9/28 files)
- `using Aspose.Page;` (4/28 files)
- `using Aspose.Page.EPS.XMP;` (3/28 files)
- `using System.Linq;` (1/28 files)

## Key APIs in this category

`PsDocument` (28), `CropEps` (22), `ExtractEpsBoundingBox` (20), `PsSaveOptions` (4), `Units` (4), `ExtractEpsSize` (4), `XmpMetadata` (3), `XmpValue` (3), `SaveImageAsEps` (3), `PsSaveFormat` (2), `Save` (1), `Create` (1)

## Starter example

The shortest verified program in this folder, [`crop-region-save-cropped-eps-document.cs`](./crop-region-save-cropped-eps-document.cs):

```csharp
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string originalPath = "original.eps";
        string croppedPath = "cropped.eps";

        // Create a simple EPS document
        var createOptions = new PsSaveOptions();
        createOptions.SaveFormat = PsSaveFormat.EPS;
        var creator = new PsDocument(originalPath, createOptions);
        creator.Save();

        // Load the EPS document and crop it
        var document = new PsDocument(originalPath);
        // Crop rectangle: left, bottom, right, top (example values)
        float[] cropRect = new float[] { 0f, 0f, 200f, 200f };
        document.CropEps(croppedPath, cropRect);

        Console.WriteLine($"Saved {croppedPath}");
    }
}
```

## Files in this folder

| File | Title | Key APIs | Runs on |
|---|---|---|---|
| [after-cropping-extract-updated-eps-bounding-box](./after-cropping-extract-updated-eps-bounding-box.cs) | After cropping | `PsDocument`, `XmpMetadata`, `XmpValue`, `CropEps` | Windows |
| [after-cropping-extract-updated-eps-bounding](./after-cropping-extract-updated-eps-bounding.cs) | After cropping | `PsDocument`, `PsSaveOptions`, `SaveImageAsEps`, `ExtractEpsBoundingBox` | Windows |
| [after-cropping-resize-eps-content-double](./after-cropping-resize-eps-content-double.cs) | After cropping | `PsDocument`, `Units`, `ExtractEpsSize`, `CropEps` | Windows |
| [after-cropping-use-resize-eps-enlarge](./after-cropping-use-resize-eps-enlarge.cs) | After cropping | `PsDocument`, `Units`, `ExtractEpsSize`, `CropEps` | Windows |
| [after-cropping-use-resize-eps-fit](./after-cropping-use-resize-eps-fit.cs) | After cropping | `PsDocument`, `Units`, `CropEps`, `ExtractEpsBoundingBox` | Windows |
| [after-cropping-use-resize-eps-scale](./after-cropping-use-resize-eps-scale.cs) | After cropping | `PsDocument`, `Units`, `ExtractEpsBoundingBox`, `CropEps` | Windows |
| [create-output-stream-invoke-cropeps-centered](./create-output-stream-invoke-cropeps-centered.cs) | Create an output stream | `PsDocument`, `ExtractEpsSize`, `CropEps` | Windows |
| [crop-portrait-orientation-save-portrait-eps](./crop-portrait-orientation-save-portrait-eps.cs) | Crop it to portrait orientation | `PsDocument`, `ExtractEpsBoundingBox`, `CropEps` | Windows |
| [crop-region-save-cropped-eps-document](./crop-region-save-cropped-eps-document.cs) | Crop a region | `PsSaveOptions`, `PsSaveFormat`, `PsDocument`, `Save` | Windows |
| [define-bounding-box-20-margin-reduction](./define-bounding-box-20-margin-reduction.cs) | Define bounding box with 20% margin reduction from original | `PsDocument`, `ExtractEpsBoundingBox`, `CropEps` | Windows |
| [define-bounding-box-covering-top-half](./define-bounding-box-covering-top-half.cs) | Define bounding box covering top half of EPS image | `PsDocument`, `ExtractEpsBoundingBox`, `CropEps` | Windows |
| [define-bounding-box-isolating-left-third](./define-bounding-box-isolating-left-third.cs) | Define bounding box isolating left third of EPS image | `PsDocument`, `ExtractEpsBoundingBox`, `CropEps` | Windows |
| [define-bounding-box-trimming-15-points](./define-bounding-box-trimming-15-points.cs) | Define a bounding box trimming 15 points from each side | `PsDocument`, `ExtractEpsBoundingBox`, `CropEps` | Windows |
| [extract-eps-bounding-box-calculate-box-reducing](./extract-eps-bounding-box-calculate-box-reducing.cs) | Extract EPS bounding box | `PsDocument`, `ExtractEpsBoundingBox`, `CropEps` | Windows |
| [extract-eps-bounding-box-create-tighter](./extract-eps-bounding-box-create-tighter.cs) | Extract EPS bounding box | `PsDocument`, `ExtractEpsBoundingBox`, `CropEps` | Windows |
| [extract-eps-bounding-box-reduce-height](./extract-eps-bounding-box-reduce-height.cs) | Extract EPS bounding box | `PsDocument`, `ExtractEpsBoundingBox`, `CropEps` | Windows |
| [extract-eps-bounding-box-shift-10](./extract-eps-bounding-box-shift-10.cs) | Extract EPS bounding box | `PsDocument`, `ExtractEpsBoundingBox`, `CropEps` | Windows |
| [initialize-psdocument-apply-cropeps-bounding-box-matching](./initialize-psdocument-apply-cropeps-bounding-box-matching.cs) | Initialize PsDocument | `PsSaveOptions`, `PsDocument`, `SaveImageAsEps`, `ExtractEpsSize` | Windows |
| [initialize-psdocument-apply-cropeps-bounding-box](./initialize-psdocument-apply-cropeps-bounding-box.cs) | Initialize PsDocument | `PsDocument`, `ExtractEpsBoundingBox`, `CropEps` | Windows |
| [initialize-psdocument-define-bounding-box-isolating](./initialize-psdocument-define-bounding-box-isolating.cs) | Initialize PsDocument | `PsDocument`, `ExtractEpsBoundingBox`, `CropEps` | Windows |
| [initialize-psdocument-eps-apply-cropeps-bounding](./initialize-psdocument-eps-apply-cropeps-bounding.cs) | Initialize PsDocument with EPS | `PsSaveOptions`, `PsSaveFormat`, `PsDocument`, `SaveImageAsEps` | Windows |
| [initialize-psdocument-eps-file-extract-bounding](./initialize-psdocument-eps-file-extract-bounding.cs) | Initialize a PsDocument with the EPS file | `PsDocument`, `ExtractEpsBoundingBox`, `CropEps` | Windows |
| [initialize-psdocument-extract-bounding-box-apply](./initialize-psdocument-extract-bounding-box-apply.cs) | Initialize PsDocument | `PsDocument`, `ExtractEpsBoundingBox`, `CropEps` | Windows |
| [load-eps-apply-cropeps-bounding-box](./load-eps-apply-cropeps-bounding-box.cs) | Load EPS | `PsDocument`, `ExtractEpsBoundingBox`, `CropEps` | Windows |
| [load-eps-define-bounding-box-isolating](./load-eps-define-bounding-box-isolating.cs) | Load EPS | `PsDocument`, `ExtractEpsBoundingBox`, `Create`, `CropEps` | Windows |
| [load-eps-extract-bounding-box-shift](./load-eps-extract-bounding-box-shift.cs) | Load EPS | `PsDocument`, `ExtractEpsBoundingBox`, `CropEps` | Windows |
| [load-eps-modify-xmp-metadata-add](./load-eps-modify-xmp-metadata-add.cs) | Load EPS | `PsDocument`, `XmpMetadata`, `XmpValue`, `Add` | Windows |
| [load-eps-modify-xmp-metadata-include](./load-eps-modify-xmp-metadata-include.cs) | Load EPS | `PsDocument`, `XmpMetadata`, `XmpValue`, `ExtractEpsBoundingBox` | Windows |
