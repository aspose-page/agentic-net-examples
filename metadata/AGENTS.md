---
name: metadata
description: C# examples for Metadata using Aspose.Page for .NET
language: csharp
framework: net10.0
parent: ../AGENTS.md
---

# AGENTS -- Metadata

> **Metadata** with Aspose.Page for .NET in C# -- **126** verified examples for `Aspose.Page` 26.9.0. Each `.cs` file is a standalone console program that was built and executed by the Aspose.Page examples agent before it was published.

## Persona

You are a C# developer working with Aspose.Page for .NET in the **Metadata** category.
Read the root [AGENTS.md](../AGENTS.md) first for repository-wide rules and anti-patterns.

## Scope

- 126 standalone `.cs` examples, stored directly in this folder.
- API families: PostScript/EPS (125), XPS + PostScript/EPS (1).
- 126 of 126 need Windows (PostScript/EPS rendering or `System.Drawing.Common`).

## Namespaces used

- `using Aspose.Page.EPS;` (126/126 files)
- `using System;` (126/126 files)
- `using System.IO;` (126/126 files)
- `using Aspose.Page.EPS.XMP;` (125/126 files)
- `using Aspose.Page.EPS.Device;` (52/126 files)
- `using System.Drawing;` (32/126 files)
- `using System.Xml.Linq;` (6/126 files)
- `using System.Collections.Generic;` (5/126 files)
- `using System.Xml;` (3/126 files)
- `using Aspose.Page.XPS;` (1/126 files)
- `using System.Reflection;` (1/126 files)

## Key APIs in this category

`PsDocument` (125), `XmpMetadata` (120), `XmpValue` (112), `Add` (44), `PsSaveOptions` (32), `Save` (23), `AddArrayItem` (21), `AddNamedValue` (12), `CreateElement` (3), `CreateDirectory` (1)

## Starter example

The shortest verified program in this folder, [`initialize-input-stream-eps-create-psdocument-change.cs`](./initialize-input-stream-eps-create-psdocument-change.cs):

```csharp
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.eps";
        string outputPath = "output_changed_array_items.eps";

        using (FileStream inStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(inStream);
            XmpMetadata xmp = document.GetXmpMetadata();

            xmp.SetArrayItem("dc:title", 0, new XmpValue("NewTitle"));
            xmp.SetArrayItem("dc:creator", 0, new XmpValue("NewCreator"));

            using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outStream);
            }

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
```

## Files in this folder

| File | Title | Key APIs | Runs on |
|---|---|---|---|
| [add-multiple-xmp-property-values-save](./add-multiple-xmp-property-values-save.cs) | Add multiple XMP property values | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `XmpValue` | Windows |
| [add-named-value-existing-xmp-structure](./add-named-value-existing-xmp-structure.cs) | Add a named value to an existing XMP structure | `PsDocument`, `XmpMetadata`, `XmpValue`, `AddNamedValue` | Windows |
| [add-named-value-modify-another-xmp](./add-named-value-modify-another-xmp.cs) | Add a named value | `PsDocument`, `XmpMetadata`, `XmpValue`, `AddNamedValue` | Windows |
| [add-named-value-multiple-xml-namespaces](./add-named-value-multiple-xml-namespaces.cs) | Add a named value | `PsDocument`, `XmpMetadata`, `XmpValue`, `AddNamedValue` | Windows |
| [add-several-named-values-xmp-structure](./add-several-named-values-xmp-structure.cs) | Add several named values to an XMP structure | `PsDocument`, `XmpMetadata`, `XmpValue`, `AddNamedValue` | Windows |
| [add-two-xmp-entries-modify-one](./add-two-xmp-entries-modify-one.cs) | Add two new XMP entries | `PsDocument`, `XmpMetadata`, `XmpValue`, `Add` | Windows |
| [add-xmp-entries-modify-four-simple](./add-xmp-entries-modify-four-simple.cs) | Add new XMP entries | `PsDocument`, `XmpMetadata`, `XmpValue`, `Add` | Windows |
| [add-xmp-metadata-entries-modify-three](./add-xmp-metadata-entries-modify-three.cs) | Add new XMP metadata entries | `PsDocument`, `XmpMetadata`, `XmpValue`, `AddArrayItem` | Windows |
| [add-xmp-metadata-entries-save-eps](./add-xmp-metadata-entries-save-eps.cs) | Add new XMP metadata entries | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `XmpValue` | Windows |
| [add-xmp-metadata-field-save-eps](./add-xmp-metadata-field-save-eps.cs) | Add a new XMP metadata field | `PsDocument`, `XmpMetadata`, `XmpValue`, `Add` | Windows |
| [add-xmp-property-update-existing-property](./add-xmp-property-update-existing-property.cs) | Add an XMP property | `PsDocument`, `XmpMetadata`, `XmpValue`, `Add` | Windows |
| [call-method-retrieve-xmp-metadata-export](./call-method-retrieve-xmp-metadata-export.cs) | Call method to retrieve XMP metadata | `PsDocument`, `XmpMetadata`, `CreateElement`, `Save` | Windows |
| [change-named-value-xmp-metadata-add](./change-named-value-xmp-metadata-add.cs) | Change a named value in XMP metadata | `PsDocument`, `XmpMetadata`, `XmpValue`, `AddArrayItem` | Windows |
| [create-timeline-xml-file-creation-conversion](./create-timeline-xml-file-creation-conversion.cs) | Create a timeline XML file showing creation | `PsDocument`, `XmpMetadata`, `Save` | Windows |
| [create-xml-file-listing-file-history](./create-xml-file-listing-file-history.cs) | Create an XML file listing file history events in chronological order from extr… | `PsDocument`, `XmpMetadata`, `XmpValue`, `Add` | Windows |
| [edit-xmp-metadata-add-keywords](./edit-xmp-metadata-add-keywords.cs) | Edit XMP metadata to add keywords | `PsDocument`, `XmpMetadata`, `XmpValue`, `Add` | Windows |
| [eps-input-add-simple-xmp-properties](./eps-input-add-simple-xmp-properties.cs) | From EPS input | `PsDocument`, `XmpValue`, `Add`, `Save` | Windows |
| [eps-input-change-array-items-save](./eps-input-change-array-items-save.cs) | From EPS input | `PsDocument`, `XmpMetadata`, `XmpValue`, `Save` | Windows |
| [eps-input-modify-xmp-metadata-adding](./eps-input-modify-xmp-metadata-adding.cs) | From EPS input | `PsDocument`, `XmpMetadata`, `XmpValue`, `Add` | Windows |
| [eps-input-stream-add-multiple-simple](./eps-input-stream-add-multiple-simple.cs) | From EPS input stream | `PsDocument`, `XmpMetadata`, `XmpValue`, `Add` | Windows |
| [eps-input-stream-add-simple-xmp](./eps-input-stream-add-simple-xmp.cs) | From EPS input stream | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `XmpValue` | Windows |
| [eps-input-stream-add-xmp-properties](./eps-input-stream-add-xmp-properties.cs) | From EPS input stream | `PsSaveOptions`, `PsDocument`, `XmpMetadata`, `XmpValue` | Windows |
| [eps-input-stream-change-array-items-save](./eps-input-stream-change-array-items-save.cs) | From EPS input stream | `PsDocument`, `XmpValue`, `AddArrayItem`, `Save` | Windows |
| [eps-input-stream-change-array-items](./eps-input-stream-change-array-items.cs) | From EPS input stream | `PsDocument`, `XmpMetadata`, `XmpValue`, `AddArrayItem` | Windows |
| [eps-input-stream-change-several-array](./eps-input-stream-change-several-array.cs) | From EPS input stream | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `XmpValue` | Windows |
| [extract-conversion-date-file-history-xmp](./extract-conversion-date-file-history-xmp.cs) | Extract the conversion date from file history in XMP metadata | `PsDocument`, `XmpMetadata`, `CreateElement`, `Save` | Windows |
| [extract-creation-date-file-history-write](./extract-creation-date-file-history-write.cs) | Extract the creation date from file history | `PsDocument`, `XmpMetadata`, `Save` | Windows |
| [extract-file-history-information-xmp-metadata](./extract-file-history-information-xmp-metadata.cs) | Extract file history information from XMP metadata | `PsDocument`, `XmpMetadata`, `CreateElement`, `Save` | Windows |
| [extract-specific-metadata-properties-xmp-xml](./extract-specific-metadata-properties-xmp-xml.cs) | Extract specific metadata properties from XMP XML | `PsDocument`, `XmpMetadata`, `Add` | Windows |
| [filestream-change-xmp-metadata-write-eps](./filestream-change-xmp-metadata-write-eps.cs) | With a FileStream | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `XmpValue` | Windows |
| [generate-xml-timeline-both-creation-conversion](./generate-xml-timeline-both-creation-conversion.cs) | Generate an XML timeline containing both creation | `PsDocument`, `XmpMetadata`, `Add`, `Save` | Windows |
| [initialize-input-output-streams-add-xmp](./initialize-input-output-streams-add-xmp.cs) | Initialize input | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `XmpValue` | Windows |
| [initialize-input-output-streams-create-psdocument-modify](./initialize-input-output-streams-create-psdocument-modify.cs) | Initialize input | `PsDocument`, `XmpMetadata`, `XmpValue`, `Save` | Windows |
| [initialize-input-output-streams-create-psdocument](./initialize-input-output-streams-create-psdocument.cs) | Initialize input | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `XmpValue` | Windows |
| [initialize-input-output-streams-read-xmp-metadata](./initialize-input-output-streams-read-xmp-metadata.cs) | Initialize input | `PsDocument`, `XmpMetadata`, `XmpValue`, `Add` | Windows |
| [initialize-input-output-streams-read-xmp](./initialize-input-output-streams-read-xmp.cs) | Initialize input | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `XmpValue` | Windows |
| [initialize-input-stream-create-psdocument-add-array](./initialize-input-stream-create-psdocument-add-array.cs) | Initialize input stream | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `XmpValue` | Windows |
| [initialize-input-stream-create-psdocument-add-simple](./initialize-input-stream-create-psdocument-add-simple.cs) | Initialize input stream | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `XmpValue` | Windows |
| [initialize-input-stream-create-psdocument-add-xmp](./initialize-input-stream-create-psdocument-add-xmp.cs) | Initialize input stream | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `XmpValue` | Windows |
| [initialize-input-stream-create-psdocument-add](./initialize-input-stream-create-psdocument-add.cs) | Initialize input stream | `PsDocument`, `XmpMetadata`, `XmpValue`, `Add` | Windows |
| [initialize-input-stream-create-psdocument-change](./initialize-input-stream-create-psdocument-change.cs) | Initialize input stream | `PsDocument`, `XmpMetadata`, `XmpValue`, `Save` | Windows |
| [initialize-input-stream-create-psdocument-modify-array](./initialize-input-stream-create-psdocument-modify-array.cs) | Initialize input stream | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `XmpValue` | Windows |
| [initialize-input-stream-create-psdocument-modify](./initialize-input-stream-create-psdocument-modify.cs) | Initialize input stream | `PsDocument`, `XmpMetadata`, `XmpValue`, `Save` | Windows |
| [initialize-input-stream-eps-create-psdocument-change](./initialize-input-stream-eps-create-psdocument-change.cs) | Initialize input stream for EPS | `PsDocument`, `XmpMetadata`, `XmpValue`, `Save` | Windows |
| [initialize-input-stream-eps-create-psdocument](./initialize-input-stream-eps-create-psdocument.cs) | Initialize input stream for EPS | `PsDocument`, `XmpMetadata`, `XmpValue`, `Add` | Windows |
| [initialize-input-stream-eps-file-create-psdocument](./initialize-input-stream-eps-file-create-psdocument.cs) | Initialize input stream for EPS file | `PsDocument`, `XmpMetadata`, `XmpValue`, `AddArrayItem` | Windows |
| [initialize-input-stream-eps-file-create](./initialize-input-stream-eps-file-create.cs) | Initialize input stream for EPS file | `PsDocument`, `XmpMetadata`, `Add`, `Save` | Windows |
| [initialize-input-stream-read-eps-xmp-metadata](./initialize-input-stream-read-eps-xmp-metadata.cs) | Initialize input stream | `PsDocument`, `XmpMetadata`, `XmpValue`, `Save` | Windows |
| [initialize-input-stream-read-eps-xmp](./initialize-input-stream-read-eps-xmp.cs) | Initialize input stream | `PsDocument`, `XmpMetadata`, `XmpValue`, `AddArrayItem` | Windows |
| [initialize-input-stream-read-xmp-metadata](./initialize-input-stream-read-xmp-metadata.cs) | Initialize input stream | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `XmpValue` | Windows |
| [initialize-output-stream-write-eps-after-adding](./initialize-output-stream-write-eps-after-adding.cs) | Initialize output stream | `PsDocument`, `XmpMetadata`, `XmpValue`, `AddArrayItem` | Windows |
| [initialize-output-stream-write-eps-after-modifying](./initialize-output-stream-write-eps-after-modifying.cs) | Initialize output stream | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `XmpValue` | Windows |
| [initialize-output-stream-write-eps-after-reading](./initialize-output-stream-write-eps-after-reading.cs) | Initialize output stream | `PsDocument`, `XmpMetadata`, `XmpValue`, `AddArrayItem` | Windows |
| [initialize-output-stream-write-eps-after](./initialize-output-stream-write-eps-after.cs) | Initialize output stream | `PsDocument`, `XmpMetadata`, `XmpValue`, `AddNamedValue` | Windows |
| [initialize-streams-create-psdocument-add-named](./initialize-streams-create-psdocument-add-named.cs) | Initialize streams | `PsDocument`, `XmpMetadata`, `XmpValue`, `AddNamedValue` | Windows |
| [initialize-streams-create-psdocument-add-xml](./initialize-streams-create-psdocument-add-xml.cs) | Initialize streams | `PsDocument`, `XmpMetadata`, `XmpValue`, `Add` | Windows |
| [initialize-streams-create-psdocument-add-xmp](./initialize-streams-create-psdocument-add-xmp.cs) | Initialize streams | `PsDocument`, `XmpMetadata`, `XmpValue`, `Add` | Windows |
| [initialize-streams-create-psdocument-modify-existing](./initialize-streams-create-psdocument-modify-existing.cs) | Initialize streams | `PsDocument`, `XmpValue`, `Save` | Windows |
| [initialize-streams-create-psdocument-retrieve-metadata](./initialize-streams-create-psdocument-retrieve-metadata.cs) | Initialize streams | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `XmpValue` | Windows |
| [initialize-streams-retrieve-metadata-modify-two](./initialize-streams-retrieve-metadata-modify-two.cs) | Initialize streams | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `XmpValue` | Windows |
| [input-stream-add-multiple-array-items](./input-stream-add-multiple-array-items.cs) | From input stream | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `XmpValue` | Windows |
| [instance-change-two-named-values-xmp](./instance-change-two-named-values-xmp.cs) | Instance | `PsDocument`, `XmpMetadata`, `XmpValue`, `Save` | Windows |
| [load-eps-add-array-items-xmp](./load-eps-add-array-items-xmp.cs) | Load EPS | `PsDocument`, `XmpMetadata`, `XmpValue`, `AddArrayItem` | Windows |
| [load-eps-add-multiple-named-values](./load-eps-add-multiple-named-values.cs) | Load EPS | `PsDocument`, `XmpValue`, `AddNamedValue`, `Add` | Windows |
| [load-eps-add-multiple-xml-namespaces](./load-eps-add-multiple-xml-namespaces.cs) | Load EPS | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `XmpValue` | Windows |
| [load-eps-add-named-value-xml](./load-eps-add-named-value-xml.cs) | Load EPS | `PsDocument`, `XmpMetadata`, `XmpValue`, `AddNamedValue` | Windows |
| [load-eps-add-three-xmp-metadata](./load-eps-add-three-xmp-metadata.cs) | Load EPS | `PsDocument`, `XmpMetadata`, `XmpValue`, `Add` | Windows |
| [load-eps-add-xmp-metadata-entries](./load-eps-add-xmp-metadata-entries.cs) | Load EPS | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `XmpValue` | Windows |
| [load-eps-input-stream-add-simple](./load-eps-input-stream-add-simple.cs) | Load EPS using input stream | `PsDocument`, `XmpMetadata`, `XmpValue`, `Add` | Windows |
| [load-eps-input-stream-change-array](./load-eps-input-stream-change-array.cs) | Load EPS using input stream | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `XmpValue` | Windows |
| [load-eps-input-stream-retrieve-xmp](./load-eps-input-stream-retrieve-xmp.cs) | Load an EPS input stream | `PsDocument`, `XmpMetadata`, `Add` | Windows |
| [load-eps-modify-four-simple-xmp](./load-eps-modify-four-simple-xmp.cs) | Load EPS | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `XmpValue` | Windows |
| [load-eps-modify-several-xmp-metadata](./load-eps-modify-several-xmp-metadata.cs) | Load EPS | `PsDocument`, `XmpMetadata`, `XmpValue`, `Add` | Windows |
| [load-eps-retrieve-metadata-add-entries](./load-eps-retrieve-metadata-add-entries.cs) | Load EPS | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `XmpValue` | Windows |
| [load-eps-retrieve-metadata-add-three](./load-eps-retrieve-metadata-add-three.cs) | Load EPS | `PsDocument`, `XmpMetadata`, `XmpValue`, `Add` | Windows |
| [load-eps-stream-update-xmp-metadata](./load-eps-stream-update-xmp-metadata.cs) | Load an EPS stream | `PsDocument`, `XmpMetadata`, `XmpValue`, `Add` | Windows |
| [load-eps-through-input-stream-add](./load-eps-through-input-stream-add.cs) | Load EPS through an input stream | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `XmpValue` | Windows |
| [load-eps-via-input-stream-add-array](./load-eps-via-input-stream-add-array.cs) | Load EPS via input stream | `PsDocument`, `XmpMetadata`, `XmpValue`, `AddArrayItem` | Windows |
| [load-eps-via-input-stream-add-simple](./load-eps-via-input-stream-add-simple.cs) | Load EPS via input stream | `PsDocument`, `XmpMetadata`, `XmpValue`, `Add` | Windows |
| [load-eps-via-input-stream-add](./load-eps-via-input-stream-add.cs) | Load EPS via input stream | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `XmpValue` | Windows |
| [load-eps-via-input-stream-change](./load-eps-via-input-stream-change.cs) | Load EPS via input stream | `PsDocument`, `XmpMetadata`, `XmpValue`, `AddArrayItem` | Windows |
| [load-eps-via-input-stream-first](./load-eps-via-input-stream-first.cs) | Load EPS via input stream | `PsDocument`, `XmpMetadata`, `XmpValue`, `Add` | Windows |
| [load-eps-via-stream-change-multiple](./load-eps-via-stream-change-multiple.cs) | Load EPS via stream | `PsDocument`, `XmpMetadata`, `XmpValue`, `AddNamedValue` | Windows |
| [load-locally-created-eps-file-add](./load-locally-created-eps-file-add.cs) | Load a locally created EPS file | `PsSaveOptions`, `PsDocument`, `XmpMetadata`, `XmpValue` | Windows |
| [modify-existing-xmp-property-value-save](./modify-existing-xmp-property-value-save.cs) | Modify an existing XMP property value | `PsDocument`, `XmpMetadata`, `XmpValue`, `Save` | Windows |
| [modify-simple-xmp-metadata-values-only](./modify-simple-xmp-metadata-values-only.cs) | Modify simple XMP metadata values only | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `XmpValue` | Windows |
| [modify-xmp-metadata-add-author-information](./modify-xmp-metadata-add-author-information.cs) | Modify its XMP metadata to add author information | `PsDocument`, `XmpMetadata`, `XmpValue`, `Add` | Windows |
| [modify-xmp-metadata-adding-items-changing](./modify-xmp-metadata-adding-items-changing.cs) | Modify XMP metadata by adding items | `PsDocument`, `XmpMetadata`, `XmpValue`, `Add` | Windows |
| [modify-xmp-metadata-custom-author-save](./modify-xmp-metadata-custom-author-save.cs) | Modify its XMP metadata to set a custom author | `PsDocument`, `XmpMetadata`, `XmpValue`, `Add` | Windows |
| [read-xmp-metadata-add-array-item](./read-xmp-metadata-add-array-item.cs) | Read XMP metadata | `PsDocument`, `XmpMetadata`, `XmpValue`, `AddArrayItem` | Windows |
| [read-xmp-metadata-add-array-items-change](./read-xmp-metadata-add-array-items-change.cs) | Read XMP metadata | `PsDocument`, `XmpMetadata`, `XmpValue`, `AddArrayItem` | Windows |
| [read-xmp-metadata-add-array-items-preserve-existing](./read-xmp-metadata-add-array-items-preserve-existing.cs) | Read XMP metadata | `PsDocument`, `XmpMetadata`, `XmpValue`, `AddArrayItem` | Windows |
| [read-xmp-metadata-add-array-items-preserve](./read-xmp-metadata-add-array-items-preserve.cs) | Read XMP metadata | `PsDocument`, `XmpMetadata`, `XmpValue`, `AddArrayItem` | Windows |
| [read-xmp-metadata-add-array-items](./read-xmp-metadata-add-array-items.cs) | Read XMP metadata | `PsDocument`, `XmpMetadata`, `XmpValue`, `AddArrayItem` | Windows |
| [read-xmp-metadata-add-several-array](./read-xmp-metadata-add-several-array.cs) | Read XMP metadata | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `XmpValue` | Windows |
| [read-xmp-metadata-change-named-value](./read-xmp-metadata-change-named-value.cs) | Read XMP metadata | `PsDocument`, `XmpMetadata`, `XmpValue`, `AddArrayItem` | Windows |
| [read-xmp-metadata-eps-via-psdocument](./read-xmp-metadata-eps-via-psdocument.cs) | Read XMP metadata from EPS via PsDocument | `PsDocument`, `XmpMetadata`, `XmpValue`, `Save` | Windows |
| [read-xmp-metadata-replace-named-value-add](./read-xmp-metadata-replace-named-value-add.cs) | Read XMP metadata | `PsDocument`, `XmpMetadata`, `XmpValue`, `AddArrayItem` | Windows |
| [read-xmp-metadata-replace-named-value](./read-xmp-metadata-replace-named-value.cs) | Read XMP metadata | `PsDocument`, `XmpMetadata`, `XmpValue`, `Save` | Windows |
| [register-custom-xml-namespace-xmp-metadata](./register-custom-xml-namespace-xmp-metadata.cs) | Register a custom XML namespace in XMP metadata | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `XmpValue` | Windows |
| [register-custom-xmp-namespace-add-text](./register-custom-xmp-namespace-add-text.cs) | Register a custom XMP namespace | `PsDocument`, `XmpMetadata`, `XmpValue`, `Add` | Windows |
| [register-multiple-custom-namespaces-xmp-metadata](./register-multiple-custom-namespaces-xmp-metadata.cs) | Register multiple custom namespaces in XMP metadata | `PsDocument`, `XmpMetadata`, `XmpValue`, `Add` | Windows |
| [register-xmp-namespace-add-named-structure](./register-xmp-namespace-add-named-structure.cs) | Register an XMP namespace | `PsDocument`, `XmpMetadata`, `XmpValue`, `AddNamedValue` | Windows |
| [remove-xmp-metadata-entry-save-cleaned](./remove-xmp-metadata-entry-save-cleaned.cs) | Remove an XMP metadata entry | `PsDocument`, `XmpMetadata`, `Save` | Windows |
| [retrieve-existing-xmp-metadata-add-two](./retrieve-existing-xmp-metadata-add-two.cs) | Retrieve existing XMP metadata | `PsDocument`, `XmpMetadata`, `XmpValue`, `Add` | Windows |
| [retrieve-metadata-add-entries-modify-values-save](./retrieve-metadata-add-entries-modify-values-save.cs) | Retrieve metadata | `PsDocument`, `XmpMetadata`, `XmpValue`, `Add` | Windows |
| [retrieve-metadata-add-entries-modify-values](./retrieve-metadata-add-entries-modify-values.cs) | Retrieve metadata | `PsDocument`, `XmpMetadata`, `XmpValue`, `Add` | Windows |
| [retrieve-metadata-add-xmp-entry-modify](./retrieve-metadata-add-xmp-entry-modify.cs) | Retrieve metadata | `PsDocument`, `XmpValue`, `AddArrayItem`, `Add` | Windows |
| [retrieve-xmp-metadata-add-named-value-xml](./retrieve-xmp-metadata-add-named-value-xml.cs) | Retrieve XMP metadata | `PsDocument`, `XmpMetadata`, `XmpValue`, `Add` | Windows |
| [retrieve-xmp-metadata-add-named-value](./retrieve-xmp-metadata-add-named-value.cs) | Retrieve XMP metadata | `PsDocument`, `XmpMetadata`, `XmpValue`, `AddNamedValue` | Windows |
| [retrieve-xmp-metadata-add-xml-namespace](./retrieve-xmp-metadata-add-xml-namespace.cs) | Retrieve XMP metadata | `PsDocument`, `XmpMetadata`, `XmpValue`, `Add` | Windows |
| [retrieve-xmp-metadata-extract-creation-date](./retrieve-xmp-metadata-extract-creation-date.cs) | Retrieve XMP metadata | `PsDocument`, `XmpMetadata` | Windows |
| [retrieve-xmp-metadata-modify-multiple-values](./retrieve-xmp-metadata-modify-multiple-values.cs) | Retrieve XMP metadata | `PsDocument`, `XmpMetadata`, `XmpValue`, `Add` | Windows |
| [retrieve-xmp-metadata-modify-value-add-xml](./retrieve-xmp-metadata-modify-value-add-xml.cs) | Retrieve XMP metadata | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `XmpValue` | Windows |
| [retrieve-xmp-metadata-modify-value-add](./retrieve-xmp-metadata-modify-value-add.cs) | Retrieve XMP metadata | `PsDocument`, `XmpMetadata`, `XmpValue`, `AddNamedValue` | Windows |
| [save-eps-document-updated-xmp-metadata](./save-eps-document-updated-xmp-metadata.cs) | Save the EPS document with updated XMP metadata to the output stream successful… | `PsSaveOptions`, `PsDocument`, `XmpMetadata`, `XmpValue` | Windows |
| [save-modified-eps-file-xmp-metadata](./save-modified-eps-file-xmp-metadata.cs) | Save the modified EPS file with new XMP metadata to disk locally | `PsDocument`, `PsSaveOptions`, `XmpMetadata`, `XmpValue` | Windows |
| [save-psdocument-output-stream-producing-eps](./save-psdocument-output-stream-producing-eps.cs) | Save the PsDocument to the output stream | `PsDocument`, `XmpMetadata`, `XmpValue`, `Add` | Windows |
| [stream-add-array-items-multiple-xmp](./stream-add-array-items-multiple-xmp.cs) | From stream | `PsDocument`, `XmpMetadata`, `XmpValue`, `AddArrayItem` | Windows |
| [stream-eps-file-create-psdocument-generate](./stream-eps-file-create-psdocument-generate.cs) | Stream for the EPS file | `PsDocument`, `XmpMetadata`, `Add`, `Save` | Windows |
| [stream-modify-xmp-metadata-adding-items](./stream-modify-xmp-metadata-adding-items.cs) | From stream | `PsDocument`, `XmpMetadata`, `XmpValue`, `AddArrayItem` | Windows |
| [update-several-xmp-metadata-fields-save](./update-several-xmp-metadata-fields-save.cs) | Update several XMP metadata fields | `PsDocument`, `XmpMetadata`, `XmpValue`, `Add` | Windows |
| [update-xmp-author-property-save-resulting](./update-xmp-author-property-save-resulting.cs) | Update its XMP author property | `PsDocument`, `XmpMetadata`, `XmpValue`, `Add` | Windows |
| [update-xmp-author-title-description-properties](./update-xmp-author-title-description-properties.cs) | Update its XMP author | `PsDocument`, `XmpMetadata`, `XmpValue`, `Add` | Windows |
| [write-both-creation-conversion-dates-file](./write-both-creation-conversion-dates-file.cs) | Write both creation | `Save` | Windows |
| [write-extracted-metadata-property-values-xmp](./write-extracted-metadata-property-values-xmp.cs) | Write extracted metadata property values from XMP XML to a plain text file | `PsDocument`, `XmpMetadata`, `CreateDirectory`, `Add` | Windows |
