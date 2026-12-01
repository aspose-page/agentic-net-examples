// Title: Replace System
// Description: Replace System.Drawing.Rectangle with Rectangle to set clipping bounds, draw a cyan shape, and save.
// Category: Clipping
// Tags: aspose-page, dotnet, csharp, clipping, shape
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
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
        string outputPath = "output.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Save the current graphics state
            document.WriteGraphicsSave();

            // Define clipping bounds using System.Drawing.Rectangle
            Rectangle clipRect = new Rectangle(0, 0, 300, 200);
            GraphicsPath clipPath = new GraphicsPath();
            clipPath.AddRectangle(clipRect);

            // Apply clipping
            document.Clip(clipPath);

            // Set cyan paint
            document.SetPaint(new SolidBrush(Color.Cyan));

            // Fill the same rectangle (clipped)
            document.Fill(clipPath);

            // Restore the previous graphics state (remove clipping)
            document.WriteGraphicsRestore();

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
