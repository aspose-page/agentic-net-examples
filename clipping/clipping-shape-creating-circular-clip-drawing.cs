// Title: Demonstrate clipping by shape by creating a circular clip
// Description: Demonstrate clipping by shape by creating a circular clip, drawing concentric circles inside, and saving the document.
// Category: Clipping
// Tags: aspose-page, dotnet, csharp, clipping, shape
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "ClippingByShape.ps";

        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Save the current graphics state
            document.WriteGraphicsSave();

            // Translate to have some margin
            document.Translate(100, 100);

            // Create a circular clipping path
            var circleClip = new System.Drawing.Drawing2D.GraphicsPath();
            circleClip.AddEllipse(new RectangleF(0, 0, 200, 200));
            document.Clip(circleClip);

            // Set paint for filling (optional, we will just stroke circles)
            document.SetPaint(new SolidBrush(Color.LightBlue));

            // Prepare a pen for stroking
            Pen pen = new Pen(Color.DarkBlue, 2);

            // Draw concentric circles inside the clip
            for (int radius = 20; radius <= 100; radius += 20)
            {
                var circle = new System.Drawing.Drawing2D.GraphicsPath();
                circle.AddEllipse(new RectangleF(100 - radius, 100 - radius, radius * 2, radius * 2));
                document.SetStroke(pen);
                document.Draw(circle);
            }

            // Restore the previous graphics state (remove clipping)
            document.WriteGraphicsRestore();

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
