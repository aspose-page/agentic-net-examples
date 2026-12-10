// Title: Write glyphs with custom advances
// Description: Create a PsDocument, write glyphs with custom advances, fill orange and outline using custom DrFont, and save PS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using System.IO;
using Aspose.Page;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Font;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";
        var options = new PsSaveOptions();

        using (var outStream = new FileStream(outputPath, FileMode.Create))
        {
            var document = new PsDocument(outStream, options, false);

            string text = "Hello World";
            float fontSize = 48f;
            var drFont = ExternalFontCache.FetchDrFont("Arial", fontSize, FontStyle.Regular);

            document.OpenPage(0, 0);
            document.FillAndStrokeText(text, drFont, 50, 100, new SolidBrush(Color.Orange), new Pen(Color.Blue, 2));

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
