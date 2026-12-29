// Title: On Linux
// Description: Create a PsDocument on Linux, replace System.Drawing.FontStyle with FontStyle, add text, and save PS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";

        // Create save options (default A4 size will be set when opening the page)
        PsSaveOptions options = new PsSaveOptions();

        // Create output stream for the PS file
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            // Initialize a new PS document with the stream and options
            PsDocument document = new PsDocument(outStream, options, false);

            // Open a page with A4 dimensions (595 x 842 points)
            document.OpenPage(595, 842);

            // Create a font (using FontStyle without namespace qualifier)
            Font font = new Font("Arial", 48, FontStyle.Bold);

            // Add text to the page
            document.FillText("Hello Aspose!", font, 100, 200);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
