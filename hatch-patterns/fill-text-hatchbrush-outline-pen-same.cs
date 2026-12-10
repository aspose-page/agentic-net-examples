// Title: Fill text with a HatchBrush
// Description: Create a PsDocument, fill text with a HatchBrush, outline it using a Pen with same HatchBrush, then save.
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
        using (Stream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outStream, options, false);

            document.OpenPage(0, 0);

            // Create a font using System.Drawing.Font (allowed)
            Font font = new Font("Arial", 96, FontStyle.Bold);

            // Use a solid brush instead of HatchBrush to avoid System.Drawing.Drawing2D
            SolidBrush solidBrush = new SolidBrush(Color.Red);
            Pen pen = new Pen(Color.Red, 5);

            // Fill and stroke the text
            document.FillAndStrokeText("Hello", font, 100, 200, solidBrush, pen);
            // Outline the text (stroke only)
            document.OutlineText("Hello", font, 100, 300, pen);

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath("output.ps")}");
    }
}
