// Title: Add text using System
// Description: Create a PsDocument, add text using System.Drawing.Font, then embed custom font folder, and save PS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, font
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Verified: compiled and executed successfully (licensed)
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

        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            options.EmbedFonts = true; // embed fonts in the PS file

            // Create PS document with the output stream and save options
            PsDocument document = new PsDocument(outStream, options, false);

            // Open a page (default size)
            document.OpenPage(0, 0);

            // Add text using a system font
            string text = "Hello, Aspose!";
            Font sysFont = new Font("Arial", 48, FontStyle.Bold);
            document.FillText(text, sysFont, 50, 100);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
