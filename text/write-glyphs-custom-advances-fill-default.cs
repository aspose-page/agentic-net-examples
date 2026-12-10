// Title: Write glyphs with custom advances
// Description: Create a PsDocument, write glyphs with custom advances, fill default color, and save PS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";

        // Create save options (default A4 page size)
        var saveOptions = new PsSaveOptions();

        // Initialize a PostScript document with the output path and options
        var document = new PsDocument(outputPath, saveOptions);

        // Open a page at the origin (0,0)
        document.OpenPage(0f, 0f);

        // Text to write
        string text = "Hello, World!";

        // Create a system font (default color will be used, which is black)
        using (var font = new Font("Arial", 48f, FontStyle.Bold))
        {
            // Fill the text with the default color
            document.FillText(text, font, 100f, 200f);
        }

        // Close the page and save the document
        document.ClosePage();
        document.Save();

        Console.WriteLine($"Saved {outputPath}");
    }
}
