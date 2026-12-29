// Title: Clone InputBin
// Description: Load an XPS document, clone InputBin.InputBinOption, add BinType and FeedDirection properties, add to JobPrintTicket, and save XPS.
// Category: Print Tickets
// Tags: aspose-page, dotnet, csharp, print-tickets, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/feature-list/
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

        // Clone the manual input bin option
        var inputOption = InputBin.InputBinOption.Manual.Clone();

        // Add BinType and FeedDirection items
        inputOption.Add(new InputBin.IInputBinOptionItem[]
        {
            InputBin.BinType.SheetFeed,
            InputBin.FeedDirection.LongEdgeFirst
        });

        // Create a JobInputBin feature with the modified option
        var jobInputBin = new JobInputBin(inputOption);

        // Build a JobPrintTicket containing the JobInputBin feature
        var jobPrintTicket = new JobPrintTicket(new IJobPrintTicketItem[] { jobInputBin });

        // Assign the JobPrintTicket to the document
        document.JobPrintTicket = jobPrintTicket;

        // Save the modified XPS document
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
