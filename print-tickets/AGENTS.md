---
name: print-tickets
description: C# examples for Print Tickets using Aspose.Page for .NET
language: csharp
framework: net10.0
parent: ../AGENTS.md
---

# AGENTS -- Print Tickets

> **Print Tickets** with Aspose.Page for .NET in C# -- **4** verified examples for `Aspose.Page` 26.9.0. Each `.cs` file is a standalone console program that was built and executed by the Aspose.Page examples agent before it was published.

## Persona

You are a C# developer working with Aspose.Page for .NET in the **Print Tickets** category.
Read the root [AGENTS.md](../AGENTS.md) first for repository-wide rules and anti-patterns.

## Scope

- 4 standalone `.cs` examples, stored directly in this folder.
- API families: XPS (4).
- 0 of 4 need Windows (PostScript/EPS rendering or `System.Drawing.Common`).

## Namespaces used

- `using Aspose.Page.XPS;` (4/4 files)
- `using System;` (4/4 files)
- `using Aspose.Page.XPS.XpsMetadata;` (3/4 files)
- `using System.IO;` (2/4 files)
- `using System.Drawing;` (1/4 files)

## Key APIs in this category

`XpsDocument` (4), `JobPrintTicket` (3), `AddPage` (3), `IJobPrintTicketItem` (2), `Save` (1), `PageOrientation` (1), `PageOrientationOption` (1)

## Starter example

The shortest verified program in this folder, [`construct-pageorientation-feature-pageorientation-pageorientationoption-add-jobprintticket.cs`](./construct-pageorientation-feature-pageorientation-pageorientationoption-add-jobprintticket.cs):

```csharp
using System;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsMetadata;

class Program
{
    static void Main()
    {
        // Create a new XPS document with a default page
        var document = new XpsDocument();
        document.AddDocument();

        // Construct a PageOrientation feature using the Landscape option
        var orientationFeature = new PageOrientation(PageOrientation.PageOrientationOption.Landscape);

        // Create a JobPrintTicket and add the orientation feature to it
        var jobTicket = new JobPrintTicket(orientationFeature);
        document.JobPrintTicket = jobTicket;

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
| [assign-job-level-print-ticket-jobprintticket](./assign-job-level-print-ticket-jobprintticket.cs) | Assign a new job-level print ticket to JobPrintTicket | `XpsDocument`, `IJobPrintTicketItem`, `JobPrintTicket`, `AddPage` | Any OS |
| [configure-automatically-selected-job-input-bin](./configure-automatically-selected-job-input-bin.cs) | Configure an automatically selected job input bin | `XpsDocument`, `AddPage`, `Save` | Any OS |
| [configure-color-settings-jobprintticket-attach-ticket](./configure-color-settings-jobprintticket-attach-ticket.cs) | Configure color settings on JobPrintTicket | `XpsDocument`, `IJobPrintTicketItem`, `JobPrintTicket`, `AddPage` | Any OS |
| [construct-pageorientation-feature-pageorientation-pageorientationoption-add-jobprintticket](./construct-pageorientation-feature-pageorientation-pageorientationoption-add-jobprintticket.cs) | Construct a PageOrientation feature using PageOrientation | `XpsDocument`, `PageOrientation`, `PageOrientationOption`, `JobPrintTicket` | Any OS |
