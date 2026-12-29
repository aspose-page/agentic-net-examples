// Title: With an italic font
// Description: Create a PS document with an italic font, add text, and save the PS file locally.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, font
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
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
        string outputPath = "italic_text.ps";

        // Create save options (default A4 size)
        PsSaveOptions options = new PsSaveOptions();

        // Create output stream for the PS file
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create a new single-page PS document
            PsDocument document = new PsDocument(outStream, options, false);

            // Define an italic system font
            Font italicFont = new Font("Times New Roman", 48, FontStyle.Italic);

            // Add text using the italic font
            document.FillText("Hello, Italic!", italicFont, 50, 100);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
