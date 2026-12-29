// Title: Clone InputBin
// Description: Load an XPS document, clone InputBin.InputBinOption, add FeedDirection property, add InputBin feature to JobPrintTicket, and save XPS.
// Category: Print Tickets
// Tags: aspose-page, dotnet, csharp, print-tickets, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
// Source: https://docs.aspose.com/page/net/xps/working-with-text/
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

        // Load the existing XPS document
        var document = new XpsDocument(inputPath);

        // Clone the predefined Manual InputBin option
        var inputBinOption = InputBin.InputBinOption.Manual.Clone();

        // Add BinType and FeedDirection items to the cloned option
        inputBinOption.Add(new InputBin.IInputBinOptionItem[]
        {
            InputBin.BinType.SheetFeed,
            InputBin.FeedDirection.LongEdgeFirst
        });

        // Create the JobInputBin feature with the modified option
        var jobInputBin = new JobInputBin(inputBinOption);

        // Build a JobPrintTicket containing the InputBin feature
        var jobPrintTicket = new JobPrintTicket(new IJobPrintTicketItem[] { jobInputBin });

        // Assign the JobPrintTicket to the document
        document.JobPrintTicket = jobPrintTicket;

        // Save the modified XPS document
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
