// Title: Add system font text
// Description: Create a PsDocument, add system font text, specify System.Drawing.FontStyle for style, and save PS file.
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

        // Create a new PostScript document with the specified output path and options
        PsDocument document = new PsDocument(outputPath, options);

        // Define a system font with bold and italic style
        Font systemFont = new Font("Arial", 36, FontStyle.Bold | FontStyle.Italic);

        // Add text to the document at position (100, 200)
        document.FillText("Hello Aspose!", systemFont, 100, 200);

        // Close the current page
        document.ClosePage();

        // Save the document (the file is already associated with the path)
        document.Save();

        Console.WriteLine($"Saved {outputPath}");
    }
}
