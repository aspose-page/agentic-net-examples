---
name: print-tickets
description: C# examples for Print Tickets using Aspose.Page for .NET
language: csharp
framework: net10.0
parent: ../AGENTS.md
---

# AGENTS -- Print Tickets

> **Print Tickets** with Aspose.Page for .NET in C# -- **28** verified examples for `Aspose.Page` 26.10.0. Each `.cs` file is a standalone console program that was built and executed by the Aspose.Page examples agent before it was published.

## Persona

You are a C# developer working with Aspose.Page for .NET in the **Print Tickets** category.
Read the root [AGENTS.md](../AGENTS.md) first for repository-wide rules and anti-patterns.

## Scope

- 28 standalone `.cs` examples, stored directly in this folder.
- API families: XPS (28).
- 0 of 28 need Windows (PostScript/EPS rendering or `System.Drawing.Common`).

## Namespaces used

- `using Aspose.Page.XPS;` (28/28 files)
- `using System;` (28/28 files)
- `using Aspose.Page.XPS.XpsMetadata;` (27/28 files)
- `using System.Drawing;` (16/28 files)
- `using Aspose.Page.XPS.XpsModel;` (5/28 files)
- `using System.IO;` (3/28 files)

## Key APIs in this category

`XpsDocument` (28), `JobPrintTicket` (18), `InputBin` (11), `JobInputBin` (11), `OutputBin` (7), `JobDuplexAllDocumentsContiguously` (5), `Duplex` (5), `IJobPrintTicketItem` (4), `JobOutputBin` (4), `Save` (3), `PageOutputColor` (3), `PageOrientation` (3)

## Starter example

The shortest verified program in this folder, [`configure-color-settings-jobprintticket-attach-ticket.cs`](./configure-color-settings-jobprintticket-attach-ticket.cs):

```csharp
using System;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsMetadata;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xps";
        string outputPath = "output.xps";

        var document = new XpsDocument(inputPath);

        var colorOption = PageOutputColor.PageOutputColorOption.Grayscale(8, 8);
        var pageOutputColor = new PageOutputColor(colorOption);
        var jobTicket = new JobPrintTicket(new IJobPrintTicketItem[] { pageOutputColor });
        document.JobPrintTicket = jobTicket;

        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
```

## Files in this folder

| File | Title | Key APIs | Runs on |
|---|---|---|---|
| [add-both-inputbin-outputbin-features-jobprintticket](./add-both-inputbin-outputbin-features-jobprintticket.cs) | Add both InputBin | `XpsDocument`, `InputBin`, `JobInputBin`, `OutputBin` | Any OS |
| [add-inputbin-outputbin-pageorientation-features-jobprintticket](./add-inputbin-outputbin-pageorientation-features-jobprintticket.cs) | Add InputBin | `XpsDocument`, `InputBin`, `JobInputBin`, `OutputBin` | Any OS |
| [add-job-input-bin-feature-automatic](./add-job-input-bin-feature-automatic.cs) | Add a job input-bin feature with automatic bin selection | `XpsDocument`, `JobPrintTicket`, `JobInputBin`, `InputBin` | Any OS |
| [assign-job-level-print-ticket-jobprintticket](./assign-job-level-print-ticket-jobprintticket.cs) | Assign a new job-level print ticket to JobPrintTicket | `XpsDocument`, `JobPrintTicket`, `IJobPrintTicketItem`, `JobInputBin` | Any OS |
| [attach-document-level-print-ticket-automatic](./attach-document-level-print-ticket-automatic.cs) | Attach a document-level print ticket with automatic input-bin selection | `XpsDocument`, `DocumentInputBin`, `InputBin`, `DocumentPrintTicket` | Any OS |
| [attach-document-level-print-ticket-input](./attach-document-level-print-ticket-input.cs) | Attach a document-level print ticket with input | `XpsDocument`, `InputBin`, `JobInputBin`, `OutputBin` | Any OS |
| [attach-document-level-print-ticket-through](./attach-document-level-print-ticket-through.cs) | Attach a document-level print ticket through SetDocumentPrintTicket | `XpsDocument`, `DocumentPrintTicket`, `IDocumentPrintTicketItem`, `Save` | Any OS |
| [clone-inputbin-inputbinoption-add-bintype-feeddirection](./clone-inputbin-inputbinoption-add-bintype-feeddirection.cs) | Clone InputBin | `XpsDocument`, `InputBin`, `JobInputBin`, `JobPrintTicket` | Any OS |
| [clone-inputbin-inputbinoption-add-bintype-property](./clone-inputbin-inputbinoption-add-bintype-property.cs) | Clone InputBin | `XpsDocument`, `InputBin`, `JobInputBin`, `JobPrintTicket` | Any OS |
| [clone-inputbin-inputbinoption-add-feeddirection-property](./clone-inputbin-inputbinoption-add-feeddirection-property.cs) | Clone InputBin | `XpsDocument`, `InputBin`, `JobInputBin`, `JobPrintTicket` | Any OS |
| [color-settings-jobprintticket-add-outputbin-feature](./color-settings-jobprintticket-add-outputbin-feature.cs) | Set color settings on JobPrintTicket | `XpsDocument`, `JobPrintTicket`, `PageOutputColor`, `JobOutputBin` | Any OS |
| [configure-automatically-selected-job-input-bin](./configure-automatically-selected-job-input-bin.cs) | Configure an automatically selected job input bin | `XpsDocument`, `InputBin`, `JobInputBin`, `JobPrintTicket` | Any OS |
| [configure-color-settings-jobprintticket-attach-ticket](./configure-color-settings-jobprintticket-attach-ticket.cs) | Configure color settings on JobPrintTicket | `XpsDocument`, `PageOutputColor`, `JobPrintTicket`, `IJobPrintTicketItem` | Any OS |
| [configure-duplex-mode-job-level-print](./configure-duplex-mode-job-level-print.cs) | Configure duplex mode on its job-level print ticket | `XpsDocument`, `JobDuplexAllDocumentsContiguously`, `Duplex`, `JobPrintTicket` | Any OS |
| [configure-inputbin-bintype-feeddirection-configure-outputbin](./configure-inputbin-bintype-feeddirection-configure-outputbin.cs) | Configure InputBin with BinType | `XpsDocument`, `InputBin`, `JobInputBin`, `OutputBin` | Any OS |
| [construct-pageorientation-feature-pageorientation-pageorientationoption-add-jobprintticket](./construct-pageorientation-feature-pageorientation-pageorientationoption-add-jobprintticket.cs) | Construct a PageOrientation feature using PageOrientation | `XpsDocument`, `PageOrientation`, `JobPrintTicket`, `IJobPrintTicketItem` | Any OS |
| [construct-pageorientation-feature-pageorientation-pageorientationoption-add](./construct-pageorientation-feature-pageorientation-pageorientationoption-add.cs) | Construct a PageOrientation feature using PageOrientation | `XpsDocument`, `PageOrientation`, `JobPrintTicket`, `IJobPrintTicketItem` | Any OS |
| [copy-each-available-page-print-ticket](./copy-each-available-page-print-ticket.cs) | Copy each available page print ticket onto a new XPS page | `XpsDocument`, `AddPage`, `Save` | Any OS |
| [create-outputbin-feature-both-outputbin-bintype](./create-outputbin-feature-both-outputbin-bintype.cs) | Create OutputBin feature | `XpsDocument`, `OutputBin`, `JobOutputBin`, `JobPrintTicket` | Any OS |
| [create-outputbin-feature-outputbin-bintype-add](./create-outputbin-feature-outputbin-bintype-add.cs) | Create an OutputBin feature | `XpsDocument`, `OutputBin`, `JobOutputBin`, `JobPrintTicket` | Any OS |
| [create-outputbin-feature-outputbin-mediasheetcapacity-add](./create-outputbin-feature-outputbin-mediasheetcapacity-add.cs) | Create an OutputBin feature | `XpsDocument`, `OutputBin`, `JobOutputBin`, `JobPrintTicket` | Any OS |
| [duplex-mode-color-settings-jobprintticket](./duplex-mode-color-settings-jobprintticket.cs) | Set duplex mode | `XpsDocument`, `JobDuplexAllDocumentsContiguously`, `Duplex`, `PageOutputColor` | Any OS |
| [duplex-mode-jobprintticket-add-inputbin-feature](./duplex-mode-jobprintticket-add-inputbin-feature.cs) | Set duplex mode on JobPrintTicket | `XpsDocument`, `JobDuplexAllDocumentsContiguously`, `Duplex`, `JobPrintTicket` | Any OS |
| [duplex-mode-jobprintticket-attach-ticket](./duplex-mode-jobprintticket-attach-ticket.cs) | Set duplex mode on JobPrintTicket | `XpsDocument`, `Duplex`, `JobDuplexAllDocumentsContiguously`, `JobPrintTicket` | Any OS |
| [output-color-automatic-input-bin-selection](./output-color-automatic-input-bin-selection.cs) | Set output color | `XpsDocument`, `JobPrintTicket`, `JobInputBin`, `InputBin` | Any OS |
| [page-orientation-job-level-duplex-features](./page-orientation-job-level-duplex-features.cs) | Set page orientation | `XpsDocument`, `Duplex`, `JobDuplexAllDocumentsContiguously`, `JobPrintTicket` | Any OS |
| [retrieve-first-document-s-first-page](./retrieve-first-document-s-first-page.cs) | Retrieve the first document's first-page print ticket | `XpsDocument`, `PagePrintTicket`, `AddPage`, `Save` | Any OS |
| [retrieve-page-2-print-ticket-via](./retrieve-page-2-print-ticket-via.cs) | Retrieve page 2 print ticket via GetPagePrintTicket | `XpsDocument`, `PagePrintTicket`, `PageOrientation`, `IPagePrintTicketItem` | Any OS |
