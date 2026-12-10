// Title: Assign a new job-level print ticket to JobPrintTicket
// Description: Load an XPS file, assign a new job-level print ticket to JobPrintTicket, and save the XPS file.
// Category: Print Tickets
// Tags: aspose-page, dotnet, csharp, print-tickets, xps
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/net/feature-list/
// Source: https://docs.aspose.com/net/merge/xps/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsMetadata;

class Program
{
    static void Main()
    {
        string inputPath = "input.xps";
        string outputPath = "output.xps";

        // Create a simple XPS file if it does not exist
        if (!File.Exists(inputPath))
        {
            var doc = new XpsDocument();
            doc.AddPage(true);
            doc.Save(inputPath);
        }

        // Load the existing XPS document
        XpsDocument document = new XpsDocument(inputPath);

        // Create an empty job print ticket
        IJobPrintTicketItem[] items = new IJobPrintTicketItem[0];
        var jobTicket = new JobPrintTicket(items);

        // Assign the new job print ticket to the document
        document.JobPrintTicket = jobTicket;

        // Save the modified XPS document
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
