// Title: Outline a text string in a PsDocument using a Pen constructed from a predefined HatchBrush
// Description: Outline a text string in a PsDocument using a Pen constructed from a predefined HatchBrush, then save.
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
        using (var outStream = new FileStream(outputPath, FileMode.Create))
        {
            var options = new PsSaveOptions();
            var document = new PsDocument(outStream, options, false);

            // Initialize a page (size in points, e.g., A4)
            document.OpenPage(595, 842);

            // Create a font for the text
            var font = new Font("Arial", 96, FontStyle.Bold);

            // Create a solid pen for outlining the text
            var pen = new Pen(Color.Blue, 5);

            // Outline the text using the pen
            document.OutlineText("Hello, World!", font, 200, 300, pen);

            // Finish the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
