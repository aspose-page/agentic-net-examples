// Title: Create an OutputBin feature
// Description: Load an XPS file, create an OutputBin feature, set OutputBin.BinType, add it to JobPrintTicket, and save XPS.
// Category: Print Tickets
// Tags: aspose-page, dotnet, csharp, print-tickets, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsMetadata;

class Program
{
    static void Main()
    {
        // Load existing XPS file
        string inputPath = Path.Combine("data", "sample.xps");
        using (var document = new XpsDocument(inputPath))
        {
            // Create OutputBin option and set BinType to Sorter
            var outputBinOption = new OutputBin.OutputBinOption(OutputBin.BinType.Sorter);

            // Create the JobOutputBin feature
            var jobOutputBin = new JobOutputBin(outputBinOption);

            // Add the feature to the job print ticket
            document.JobPrintTicket.Add(new IJobPrintTicketItem[] { jobOutputBin });

            // Save the modified XPS document
            string outputPath = "output.xps";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
