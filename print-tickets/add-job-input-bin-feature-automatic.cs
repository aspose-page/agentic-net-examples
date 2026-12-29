// Title: Add a job input-bin feature with automatic bin selection
// Description: Load an XPS file, add a job input-bin feature with automatic bin selection, and save updated XPS output.
// Category: Print Tickets
// Tags: aspose-page, dotnet, csharp, print-tickets, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/feature-list/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsMetadata;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xps";
        string outputPath = "updated.xps";

        // Load existing XPS document
        XpsDocument document = new XpsDocument(inputPath);

        // Create a job print ticket with automatic input-bin selection
        JobPrintTicket jobTicket = new JobPrintTicket(
            new JobInputBin(InputBin.InputBinOption.AutoSelect.Clone())
        );

        // Assign the job print ticket to the document
        document.JobPrintTicket = jobTicket;

        // Save the updated XPS document
        document.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
