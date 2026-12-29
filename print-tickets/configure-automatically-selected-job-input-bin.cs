// Title: Configure an automatically selected job input bin
// Description: Load an XPS file, configure an automatically selected job input bin, and save the XPS document locally.
// Category: Print Tickets
// Tags: aspose-page, dotnet, csharp, print-tickets, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/convert/xps-to-jpg/
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Verified: compiled and executed successfully (evaluation)
using System;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsMetadata;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xps";
        string outputPath = "output.xps";

        // Load the existing XPS document
        XpsDocument document = new XpsDocument(inputPath);

        // Configure an automatically selected job input bin
        var autoSelectOption = InputBin.InputBinOption.AutoSelect.Clone();
        var jobInputBin = new JobInputBin(new InputBin.InputBinOption[] { autoSelectOption });
        var jobTicket = new JobPrintTicket(new IJobPrintTicketItem[] { jobInputBin });
        document.JobPrintTicket = jobTicket;

        // Save the modified XPS document
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
