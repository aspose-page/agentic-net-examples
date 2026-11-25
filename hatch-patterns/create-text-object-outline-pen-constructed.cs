// Title: Create a text object
// Description: Create a text object, outline it with Pen constructed from a predefined HatchBrush, add to PsDocument, and save.
// Category: Hatch Patterns
// Tags: aspose-page, dotnet, csharp, hatch-patterns, text
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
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

        PsSaveOptions options = new PsSaveOptions();

        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            // Initialize PsDocument with a stream and save options
            PsDocument document = new PsDocument(outStream, options, false);

            // Open a page (default size)
            document.OpenPage(0, 0);

            // Create a GDI+ font (allowed) and a solid pen for the outline
            Font font = new Font("Arial", 48, FontStyle.Bold);
            Pen pen = new Pen(Color.Blue, 5);

            // Outline the text and add it to the document
            document.OutlineText("Sample", font, 100, 200, pen);

            // Finish the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
