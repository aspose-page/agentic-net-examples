// Title: Construct a PageOrientation feature using PageOrientation
// Description: Load an XPS document, construct a PageOrientation feature using PageOrientation.PageOrientationOption, add to JobPrintTicket, and save XPS.
// Category: Print Tickets
// Tags: aspose-page, dotnet, csharp, print-tickets, xps
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Verified: compiled and executed successfully (licensed)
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
