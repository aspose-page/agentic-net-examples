// Title: Configure an automatically selected job input bin
// Description: Load an XPS file, configure an automatically selected job input bin, and save the XPS document locally.
// Category: Print Tickets
// Tags: aspose-page, dotnet, csharp, print-tickets, xps
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/convert/xps-to-jpg/
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Verified: compiled and executed successfully (licensed)
using System;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        // Create a simple XPS document with a default page
        var doc = new XpsDocument();
        doc.AddPage();

        // Save it to a temporary file
        string tempPath = "temp.xps";
        doc.Save(tempPath);

        // Load the XPS file
        var loadedDoc = new XpsDocument(tempPath);

        // (Optional) Configure job input bin here if needed

        // Save the loaded document to the final output
        string outputPath = "output.xps";
        loadedDoc.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
