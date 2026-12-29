// Title: Add system font text
// Description: Create a PsDocument, add system font text, apply combined bold and italic font styling, and save PS file.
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

        // Create save options (default)
        PsSaveOptions options = new PsSaveOptions();

        // Create a new PostScript document
        PsDocument document = new PsDocument(outputPath, options);

        // Open a page with A4 size (595x842 points)
        document.OpenPage(595f, 842f);

        // Define text and font with combined bold and italic style
        string text = "Bold Italic Text";
        using (Font font = new Font("Times New Roman", 48f, FontStyle.Bold | FontStyle.Italic))
        {
            // Fill the text at position (100, 200)
            document.FillText(text, font, 100f, 200f);
        }

        // Close the page and save the document
        document.ClosePage();
        document.Save();

        Console.WriteLine($"Saved {outputPath}");
    }
}
