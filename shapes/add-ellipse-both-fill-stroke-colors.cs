// Title: Add an ellipse
// Description: Create a PsDocument, add an ellipse, set both fill and stroke colors, then close and save.
// Category: Shapes
// Tags: aspose-page, dotnet, csharp, shapes
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Verified: compiled and executed successfully (licensed)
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
        string outputPath = "ellipse.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Filled ellipse
            GraphicsPath fillPath = new GraphicsPath();
            fillPath.AddEllipse(new RectangleF(250, 100, 150, 100));
            document.SetPaint(new SolidBrush(Color.Orange));
            document.Fill(fillPath);

            // Stroked ellipse
            GraphicsPath strokePath = new GraphicsPath();
            strokePath.AddEllipse(new RectangleF(250, 300, 150, 100));
            document.SetStroke(new Pen(new SolidBrush(Color.Red), 3));
            document.Draw(strokePath);

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
