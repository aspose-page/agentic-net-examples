// Title: Set output color
// Description: Load an XPS file, set output color and automatic input-bin selection in appropriate print tickets, and save XPS output.
// Category: Print Tickets
// Tags: aspose-page, dotnet, csharp, print-tickets, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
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
        // Load the source XPS document
        var doc = new XpsDocument("data/sample.xps");

        // Create a job print ticket with automatic input-bin selection and grayscale output color
        var jobTicket = new JobPrintTicket(
            new JobInputBin(InputBin.InputBinOption.AutoSelect),
            new PageOutputColor(PageOutputColor.PageOutputColorOption.Grayscale(8, 8))
        );

        // Assign the job print ticket to the document
        doc.JobPrintTicket = jobTicket;

        // Save the modified XPS document
        string outputPath = "output.xps";
        doc.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
