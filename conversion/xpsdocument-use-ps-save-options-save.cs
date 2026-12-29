// Title: With XpsDocument
// Description: Load an XPS file with XpsDocument, use PS save options, and save a local PS document.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-png/
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/convert/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = "input.xps";
        string outputPath = "output.ps";

        // Create a simple XPS document and save it to a file
        var creator = new XpsDocument();
        creator.AddPage(); // add a default page
        creator.Save(inputPath);
        Console.WriteLine($"Created XPS file: {inputPath}");

        // Load the XPS document from the file
        var document = new XpsDocument(inputPath);

        // Save the loaded XPS document as PostScript using PS save options
        var psOptions = new PsSaveOptions();
        document.SaveAsPs(outputPath, psOptions);

        Console.WriteLine($"Saved {outputPath}");
    }
}
