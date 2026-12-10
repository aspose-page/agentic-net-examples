// Title: With XpsDocument
// Description: Load a XPS file with XpsDocument, configure the documented save options, and save PNG output using PngSaveOptions.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, png
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-png/
// Source: https://docs.aspose.com/page/net/convert/xps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/xps-to-jpg/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Image;

class Program
{
    static void Main()
    {
        // Create a simple XPS document and save it to a temporary file
        string tempXpsPath = "temp.xps";
        var doc = new XpsDocument();
        doc.Save(tempXpsPath);
        Console.WriteLine($"Created XPS file: {tempXpsPath}");

        // Load the XPS document from the file
        var loadedDoc = new XpsDocument(tempXpsPath);

        // Configure PNG save options
        var pngOptions = new PngSaveOptions();

        // Define output folder and file name prefix
        string outputFolder = ".";
        string outputPrefix = "output";

        // Ensure the output folder exists
        Directory.CreateDirectory(outputFolder);

        // Save the XPS document pages as PNG images
        loadedDoc.SaveAsImage(pngOptions, outputFolder, outputPrefix);

        Console.WriteLine($"Saved PNG image(s) to {Path.GetFullPath(outputFolder)} with prefix \"{outputPrefix}\"");
    }
}
