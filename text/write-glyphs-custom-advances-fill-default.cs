// Title: Write glyphs with custom advances
// Description: Create a PsDocument, write glyphs with custom advances, fill default color, and save PS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Verified: compiled and executed successfully (evaluation)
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

        // Create save options (default page size)
        var saveOptions = new PsSaveOptions();

        // Create a new PostScript document that writes to a file
        var document = new PsDocument(outputPath, saveOptions);

        // Open a page (A4 size in points)
        document.OpenPage(595f, 842f);

        // Prepare a font
        using (var font = new Font("Times New Roman", 48f, FontStyle.Bold))
        {
            // Text to render with custom advances
            string text = "Hello";
            float x = 50f;
            float y = 100f;
            float customAdvance = 30f; // custom spacing between glyphs

            foreach (char ch in text)
            {
                // Render each character individually
                document.FillText(ch.ToString(), font, x, y);
                x += customAdvance;
            }
        }

        // Close the page and save the document
        document.ClosePage();
        document.Save();

        Console.WriteLine($"Saved {outputPath}");
    }
}
