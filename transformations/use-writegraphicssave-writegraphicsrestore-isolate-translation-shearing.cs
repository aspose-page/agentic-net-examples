// Title: Use WriteGraphicsSave
// Description: Use WriteGraphicsSave and WriteGraphicsRestore to isolate translation and shearing transformations on a rectangle, then save document.
// Category: Transformations
// Tags: aspose-page, dotnet, csharp, transformations
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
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

        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            // Create a new 1-page PS document
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Create a rectangle path
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddRectangle(new RectangleF(0, 0, 100, 50));

            // Fill rectangle without any transformation (baseline)
            document.SetPaint(new SolidBrush(Color.Orange));
            document.Fill(path);

            // Isolate translation transformation
            document.WriteGraphicsSave();
            document.Translate(150, 0);
            document.SetPaint(new SolidBrush(Color.Blue));
            document.Fill(path);
            document.WriteGraphicsRestore();

            // Isolate shearing transformation
            document.WriteGraphicsSave();
            document.Shear(0.2f, 0.0f);
            document.SetPaint(new SolidBrush(Color.Pink));
            document.Fill(path);
            document.WriteGraphicsRestore();

            // Close page and save document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
