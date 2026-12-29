// Title: Add system font text
// Description: Create a PsDocument, add system font text, apply underline font styling, and save PS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, font
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";

        // Create save options (default A4 page size)
        PsSaveOptions options = new PsSaveOptions();

        // Initialize a PostScript document with the output path and options
        PsDocument document = new PsDocument(outputPath, options);

        // Open a new page (default size)
        document.OpenPage(0, 0);

        // Create a system font with underline styling
        using (Font font = new Font("Times New Roman", 48, FontStyle.Underline))
        {
            // Add the text to the document
            document.FillText("Underlined Text", font, 100, 200);
        }

        // Close the page and save the document
        document.ClosePage();
        document.Save();

        Console.WriteLine($"Saved {outputPath}");
    }
}
