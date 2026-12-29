// Title: Using PsDocument
// Description: Create an EPS document using PsDocument, draw text with a custom font, and save.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents, eps, text, font
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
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

        // Create save options and set format to EPS
        var saveOptions = new PsSaveOptions();
        saveOptions.SaveFormat = PsSaveFormat.EPS;

        // Create a new EPS document (single page)
        var document = new PsDocument(outputPath, saveOptions, false);

        // Open a page with A4 size (595 x 842 points)
        document.OpenPage(595f, 842f);

        // Create a custom font (system-installed font used as example)
        using (var font = new Font("Courier New", 48f, FontStyle.Bold))
        {
            // Draw text at position (100, 200)
            document.FillText("Hello, custom font!", font, 100f, 200f);
        }

        // Close the page and save the document
        document.ClosePage();
        document.Save();

        Console.WriteLine($"Saved {outputPath}");
    }
}
