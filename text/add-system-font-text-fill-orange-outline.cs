// Title: Add system font text
// Description: Create a PsDocument, add system font text, fill orange and outline using custom DrFont, and save PS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, font
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Verified: compiled and executed successfully (evaluation)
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
        string text = "Sample Text";
        int fontSize = 48;

        var options = new PsSaveOptions();

        try
        {
            using (var outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                var document = new PsDocument(outStream, options);
                document.OpenPage(0, 0);

                // System font text
                var sysFont = new Font("Times New Roman", fontSize, FontStyle.Bold);
                document.FillText(text, sysFont, 50, 100);

                // Custom font text with orange fill and blue outline
                var drFont = ExternalFontCache.FetchDrFont("Palatino Linotype", fontSize, FontStyle.Regular);
                document.FillAndStrokeText(
                    text,
                    drFont,
                    50,
                    200,
                    new SolidBrush(Color.Orange),
                    new Pen(new SolidBrush(Color.Blue), 2));

                document.ClosePage();
                document.Save();
            }

            Console.WriteLine($"Saved {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
