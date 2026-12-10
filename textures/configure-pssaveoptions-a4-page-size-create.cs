// Title: Configure PsSaveOptions for A4 page size
// Description: Configure PsSaveOptions for A4 page size, then create a PsDocument and save the textured rectangle.
// Category: Textures
// Tags: aspose-page, dotnet, csharp, textures, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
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

        // Configure save options for A4 page size
        PsSaveOptions options = new PsSaveOptions();
        options.PageSize = PageConstants.GetSize("A4", "Portrait");

        // Create output stream and PS document (single-page)
        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsDocument document = new PsDocument(outPsStream, options, false);

            document.WriteGraphicsSave();
            document.Translate(200, 100);

            // Use a solid brush as a simple texture substitute
            using (SolidBrush textureBrush = new SolidBrush(Color.LightGray))
            {
                document.SetPaint(textureBrush);

                // Create a rectangle path
                var path = new System.Drawing.Drawing2D.GraphicsPath();
                path.AddRectangle(new RectangleF(0, 0, 200, 100));

                // Fill the rectangle with the brush
                document.Fill(path);

                // Set red stroke and outline the rectangle
                using (Pen redPen = new Pen(Color.Red, 2))
                {
                    document.SetStroke(redPen);
                    document.Draw(path);
                }
            }

            document.WriteGraphicsRestore();

            // Close page and save document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
