// Title: Add custom DrFont text
// Description: Create a PsDocument, add custom DrFont text, fill orange and outline using custom DrFont, and save PS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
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

        using (var outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            var document = new PsDocument(outStream, options);
            document.OpenPage(595, 842); // A4 size in points

            DrFont drFont = ExternalFontCache.FetchDrFont("Palatino Linotype", 48, FontStyle.Regular);

            string text = "Custom Font Text";
            document.FillAndStrokeText(text, drFont, 50, 400, new SolidBrush(Color.Orange), new Pen(new SolidBrush(Color.Blue), 2));

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
