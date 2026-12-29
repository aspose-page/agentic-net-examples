// Title: Outline a text string in a PsDocument using a Pen constructed from a predefined HatchBrush
// Description: Outline a text string in a PsDocument using a Pen constructed from a predefined HatchBrush, then save.
// Category: Hatch Patterns
// Tags: aspose-page, dotnet, csharp, hatch-patterns, text
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outPath = "OutlineHatchText_outPS.ps";
        using (Stream outPsStream = new FileStream(outPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            Font font = new Font("Arial", 72, FontStyle.Bold);
            HatchBrush hatchBrush = new HatchBrush(HatchStyle.DiagonalCross, Color.Blue, Color.Yellow);
            Pen pen = new Pen(hatchBrush, 4);

            document.SetStroke(pen);
            document.OutlineText("Sample", font, 100, 300);

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath("OutlineHatchText_outPS.ps")}");
    }
}
