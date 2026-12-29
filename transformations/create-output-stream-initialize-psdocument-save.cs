// Title: Create output stream
// Description: Create output stream, initialize PsDocument, save graphics state, apply translation, fill rectangle, restore state, save document.
// Category: Transformations
// Tags: aspose-page, dotnet, csharp, transformations
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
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
        string outputPath = "Transformations_outPS.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Create a rectangle path
            var rectPath = new System.Drawing.Drawing2D.GraphicsPath();
            rectPath.AddRectangle(new RectangleF(0, 0, 200, 100));

            // Save graphics state
            document.WriteGraphicsSave();

            // Apply translation
            document.Translate(100, 100);

            // Set paint and fill rectangle
            document.SetPaint(new SolidBrush(Color.Red));
            document.Fill(rectPath);

            // Restore graphics state
            document.WriteGraphicsRestore();

            // Close page and save document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFileName("Transformations_outPS.ps")}");
    }
}
