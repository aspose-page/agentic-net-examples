---
name: metadata
description: C# examples for Metadata using Aspose.Page for .NET
language: csharp
framework: net10.0
parent: ../AGENTS.md
---

# AGENTS -- Metadata

> **Metadata** with Aspose.Page for .NET in C# -- **11** verified examples for `Aspose.Page` 26.9.0. Each `.cs` file is a standalone console program that was built and executed by the Aspose.Page examples agent before it was published.

## Persona

You are a C# developer working with Aspose.Page for .NET in the **Metadata** category.
Read the root [AGENTS.md](../AGENTS.md) first for repository-wide rules and anti-patterns.

## Scope

- 11 standalone `.cs` examples, stored directly in this folder.
- API families: PostScript/EPS (10), XPS + PostScript/EPS (1).
- 11 of 11 need Windows (PostScript/EPS rendering or `System.Drawing.Common`).

## Namespaces used

- `using Aspose.Page.EPS;` (11/11 files)
- `using System;` (11/11 files)
- `using System.IO;` (11/11 files)
- `using Aspose.Page.EPS.XMP;` (10/11 files)
- `using System.Collections.Generic;` (4/11 files)
- `using Aspose.Page.EPS.Device;` (3/11 files)
- `using System.Xml.Linq;` (3/11 files)
- `using System.Xml;` (2/11 files)
- `using Aspose.Page.XPS;` (1/11 files)

## Key APIs in this category

`PsDocument` (10), `XmpMetadata` (10), `Save` (5), `Add` (4), `PsSaveOptions` (3), `XmpValue` (3), `CreateElement` (2), `CreateDirectory` (2)

## Starter example

The shortest verified program in this folder, [`write-both-creation-conversion-dates-file.cs`](./write-both-creation-conversion-dates-file.cs):

```csharp
using System;
using System.IO;
using System.Xml.Linq;
using Aspose.Page.EPS;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        // Input file from the provided samples
        string inputPath = Path.Combine("data", "sample.tif");
        if (!File.Exists(inputPath))
            throw new FileNotFoundException($"Input file not found: {inputPath}");

        // Get file history dates
        FileInfo info = new FileInfo(inputPath);
        DateTime creationDate = info.CreationTimeUtc;
        DateTime conversionDate = info.LastWriteTimeUtc;

        // Build XML with separate elements
        XDocument doc = new XDocument(
            new XElement("FileHistory",
                new XElement("CreationDate", creationDate.ToString("o")),
                new XElement("ConversionDate", conversionDate.ToString("o"))
            )
        );

        // Save XML to current directory
        string outputPath = "filehistory.xml";
        doc.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
```

## Files in this folder

| File | Title | Key APIs | Runs on |
|---|---|---|---|
| [call-method-retrieve-xmp-metadata-export](./call-method-retrieve-xmp-metadata-export.cs) | Call method to retrieve XMP metadata | `PsDocument`, `XmpMetadata`, `CreateElement`, `Save` | Windows |
| [extract-creation-date-file-history-write](./extract-creation-date-file-history-write.cs) | Extract the creation date from file history | `PsDocument`, `XmpMetadata`, `CreateDirectory`, `Save` | Windows |
| [extract-file-history-information-xmp-metadata](./extract-file-history-information-xmp-metadata.cs) | Extract file history information from XMP metadata | `PsDocument`, `XmpMetadata`, `CreateElement`, `Save` | Windows |
| [extract-specific-metadata-properties-xmp-xml](./extract-specific-metadata-properties-xmp-xml.cs) | Extract specific metadata properties from XMP XML | `PsDocument`, `XmpMetadata`, `Add` | Windows |
| [initialize-input-stream-create-psdocument-add-simple](./initialize-input-stream-create-psdocument-add-simple.cs) | Initialize input stream | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `XmpValue` | Windows |
| [initialize-input-stream-create-psdocument-add-xmp](./initialize-input-stream-create-psdocument-add-xmp.cs) | Initialize input stream | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `XmpValue` | Windows |
| [initialize-input-stream-create-psdocument-modify-array](./initialize-input-stream-create-psdocument-modify-array.cs) | Initialize input stream | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `XmpValue` | Windows |
| [load-eps-input-stream-retrieve-xmp](./load-eps-input-stream-retrieve-xmp.cs) | Load an EPS input stream | `PsDocument`, `XmpMetadata`, `Add` | Windows |
| [stream-eps-file-create-psdocument-generate](./stream-eps-file-create-psdocument-generate.cs) | Stream for the EPS file | `PsDocument`, `XmpMetadata`, `Add`, `Save` | Windows |
| [write-both-creation-conversion-dates-file](./write-both-creation-conversion-dates-file.cs) | Write both creation | `Save` | Windows |
| [write-extracted-metadata-property-values-xmp](./write-extracted-metadata-property-values-xmp.cs) | Write extracted metadata property values from XMP XML to a plain text file | `PsDocument`, `XmpMetadata`, `CreateDirectory`, `Add` | Windows |
