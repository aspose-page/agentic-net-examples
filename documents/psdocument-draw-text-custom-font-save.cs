// Title: Using PsDocument
// Description: Create an EPS document using PsDocument, draw text with a custom font, and save.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents, eps, text, font
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.eps";

        var options = new PsSaveOptions();
        options.SaveFormat = PsSaveFormat.EPS;
        // Optional: specify a folder that contains custom fonts
        options.AdditionalFontsFolders = new string[] { "fonts" };

        // Create EPS document
        var document = new PsDocument(outputPath, options);

        // Open a page (default size)
        document.OpenPage(0, 0);

        // Text to draw
        string text = "Hello Aspose!";
        // Use a font (could be a custom font placed in the fonts folder)
        var font = new Font("Arial", 48, FontStyle.Bold);

        // Draw the text at position (100, 200)
        document.FillText(text, font, 100, 200);

        // Finish page and save
        document.ClosePage();
        document.Save();

        Console.WriteLine($"Saved {outputPath}");
    }
}
