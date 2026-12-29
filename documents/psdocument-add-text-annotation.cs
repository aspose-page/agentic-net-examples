// Title: Using PsDocument
// Description: Create an EPS document using PsDocument, add a text annotation, and save the EPS file.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents, eps, text
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-properties/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.eps";

        // Create save options for EPS format
        PsSaveOptions saveOptions = new PsSaveOptions();
        saveOptions.SaveFormat = PsSaveFormat.EPS;

        // Initialize a new EPS document
        PsDocument document = new PsDocument(outputPath, saveOptions, false);

        // Open a page with desired size (points)
        document.OpenPage(400, 300);

        // Set paint (fill) to black
        document.SetPaint(new SolidBrush(Color.Black));

        // Add text annotation
        // Font: Arial, 24pt
        Font textFont = new Font("Arial", 24, FontStyle.Regular);
        // Position (x, y) in points
        float x = 50f;
        float y = 150f;
        document.FillText("Sample EPS Text", textFont, x, y);

        // Close the page and save the document
        document.ClosePage();
        document.Save();

        Console.WriteLine($"Saved {outputPath}");
    }
}
