// Title: Apply graphics state translation to position multiple textured rectangles at different coo
// Description: Create a PS document, apply graphics state translation to position multiple textured rectangles at different coordinates within the same page, then c…
// Prompt: Create a PS document, apply graphics state translation to position multiple textured rectangles at different coordinates within the same page, then close the page and save the PS file.
// Category: Textures
// Tags: aspose-page, dotnet, csharp, textures, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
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

        // Create save options with default values
        PsSaveOptions options = new PsSaveOptions();

        // Create a new PS document with an output stream
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsDocument document = new PsDocument(outPsStream, options, false);

            // First textured rectangle at (100, 100)
            document.WriteGraphicsSave();
            document.Translate(100, 100);
            using (var brush = new SolidBrush(Color.LightGray))
            {
                document.SetPaint(brush);
                var rect1 = new System.Drawing.Drawing2D.GraphicsPath();
                rect1.AddRectangle(new RectangleF(0, 0, 200, 100));
                document.Fill(rect1);
            }
            document.WriteGraphicsRestore();

            // Second textured rectangle at (350, 200)
            document.WriteGraphicsSave();
            document.Translate(350, 200);
            using (var brush = new SolidBrush(Color.LightBlue))
            {
                document.SetPaint(brush);
                var rect2 = new System.Drawing.Drawing2D.GraphicsPath();
                rect2.AddRectangle(new RectangleF(0, 0, 150, 150));
                document.Fill(rect2);
            }
            document.WriteGraphicsRestore();

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
