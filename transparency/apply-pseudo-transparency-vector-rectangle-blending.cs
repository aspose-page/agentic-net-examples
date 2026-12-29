// Title: Apply pseudo‑transparency to a vector rectangle by blending RGB with Alpha
// Description: Create a PS document, apply pseudo‑transparency to a vector rectangle by blending RGB with Alpha, close the page, and save the PS file.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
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
        string outputPath = "output.ps";

        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            document.WriteGraphicsSave();

            // Define rectangle geometry
            var rect = new RectangleF(50, 100, 200, 100);
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddRectangle(rect);

            // Create a semi‑transparent solid brush (pseudo‑transparency)
            using (var brush = new SolidBrush(Color.FromArgb(150, 0, 0, 0)))
            {
                document.SetPaint(brush);
                document.Fill(path);
            }

            document.WriteGraphicsRestore();

            // Close page and save document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
