// Title: Use GraphicsPath to define a star-shaped clipping path
// Description: Use GraphicsPath to define a star-shaped clipping path, render a filled circle inside, and save.
// Category: Clipping
// Tags: aspose-page, dotnet, csharp, clipping
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "StarClip_outPS.ps";

        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            var options = new PsSaveOptions();
            var document = new PsDocument(outPsStream, options, false);

            // Create star-shaped clipping path
            var starPath = new System.Drawing.Drawing2D.GraphicsPath();
            var starPoints = new System.Drawing.PointF[10];
            float centerX = 150f;
            float centerY = 150f;
            float outerRadius = 100f;
            float innerRadius = 50f;
            for (int i = 0; i < 10; i++)
            {
                double angle = Math.PI / 5 * i - Math.PI / 2;
                float radius = (i % 2 == 0) ? outerRadius : innerRadius;
                starPoints[i] = new System.Drawing.PointF(
                    centerX + (float)(radius * Math.Cos(angle)),
                    centerY + (float)(radius * Math.Sin(angle))
                );
            }
            starPath.AddPolygon(starPoints);

            // Create circle path to be filled
            var circlePath = new System.Drawing.Drawing2D.GraphicsPath();
            circlePath.AddEllipse(new System.Drawing.RectangleF(100f, 100f, 200f, 200f));

            // Save graphics state, apply clipping, fill circle, restore state
            document.WriteGraphicsSave();
            document.Clip(starPath);
            document.SetPaint(new System.Drawing.SolidBrush(System.Drawing.Color.Red));
            document.Fill(circlePath);
            document.WriteGraphicsRestore();

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
