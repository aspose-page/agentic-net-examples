// Title: Add an ellipse
// Description: Create a PsDocument, add an ellipse, set both fill and stroke colors, then close and save.
// Category: Shapes
// Tags: aspose-page, dotnet, csharp, shapes
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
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
        string outputPath = "ellipse_output.ps";
        PsSaveOptions options = new PsSaveOptions();

        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsDocument document = new PsDocument(outStream, options, false);

            GraphicsPath ellipsePath = new GraphicsPath();
            ellipsePath.AddEllipse(new RectangleF(100, 100, 200, 150));

            // Fill the ellipse
            document.SetPaint(new SolidBrush(Color.Orange));
            document.Fill(ellipsePath);

            // Stroke the ellipse
            document.SetStroke(new Pen(new SolidBrush(Color.Red), 3));
            document.Draw(ellipsePath);

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
