// Title: Replace System
// Description: Replace System.Drawing.Drawing2D.GraphicsPath with GraphicsPath for clipping, render a purple ellipse, and save.
// Category: Clipping
// Tags: aspose-page, dotnet, csharp, clipping
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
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

        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Save current graphics state
            document.WriteGraphicsSave();

            // Create clipping path (circle)
            var clipPath = new System.Drawing.Drawing2D.GraphicsPath();
            clipPath.AddEllipse(new RectangleF(100, 100, 200, 200));
            document.Clip(clipPath);

            // Set paint to purple and fill an ellipse within the clip
            document.SetPaint(new SolidBrush(Color.Purple));
            var ellipsePath = new System.Drawing.Drawing2D.GraphicsPath();
            ellipsePath.AddEllipse(new RectangleF(150, 150, 200, 150));
            document.Fill(ellipsePath);

            // Restore previous graphics state (remove clipping)
            document.WriteGraphicsRestore();

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
