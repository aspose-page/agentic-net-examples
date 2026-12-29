// Title: Add system font text
// Description: Create a PsDocument, add system font text, apply bold font styling, and save PS file.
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

        // Initialize a new PostScript document
        PsDocument document = new PsDocument(outputPath, options);

        // Open a page at the origin
        document.OpenPage(0, 0);

        // Create a bold system font
        using (Font font = new Font("Times New Roman", 48, FontStyle.Bold))
        {
            string text = "Hello, Bold Text!";
            // Add the text to the document (filled with default black color)
            document.FillText(text, font, 50, 100);
        }

        // Close the page and save the document
        document.ClosePage();
        document.Save();

        Console.WriteLine($"Saved {outputPath}");
    }
}
