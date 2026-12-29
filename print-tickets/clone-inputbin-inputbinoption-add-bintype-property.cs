// Title: Clone InputBin
// Description: Load an XPS file, clone InputBin.InputBinOption, add BinType property, add InputBin feature to JobPrintTicket, and save XPS.
// Category: Print Tickets
// Tags: aspose-page, dotnet, csharp, print-tickets, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-7-release-notes/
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
        string outputPath = "output.xps";

        var document = new XpsDocument(inputPath);

        // Clone the predefined Manual input bin option
        var clonedOption = InputBin.InputBinOption.Manual.Clone();

        // Add BinType property (SheetFeed) and FeedDirection (LongEdgeFirst)
        clonedOption.Add(InputBin.BinType.SheetFeed, InputBin.FeedDirection.LongEdgeFirst);

        // Create a JobInputBin feature with the modified option
        var jobInputBin = new JobInputBin(clonedOption);

        // Build a JobPrintTicket containing the JobInputBin feature
        var jobPrintTicket = new JobPrintTicket(new IJobPrintTicketItem[] { jobInputBin });

        // Assign the job print ticket to the document
        document.JobPrintTicket = jobPrintTicket;

        // Save the modified XPS document
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
