// Title: Add an ellipse
// Description: Create a PS document, add an ellipse, set its fill to a solid color, and export.
// Category: Shapes
// Tags: aspose-page, dotnet, csharp, shapes
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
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
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            using (GraphicsPath path = new GraphicsPath())
            {
                // Define ellipse bounds
                RectangleF bounds = new RectangleF(250f, 100f, 150f, 100f);
                path.AddEllipse(bounds);

                // Set fill color
                document.SetPaint(new SolidBrush(Color.Orange));

                // Fill the ellipse
                document.Fill(path);
            }

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath("ellipse_output.ps")}");
    }
}
