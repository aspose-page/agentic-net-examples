// Title: Create an output stream
// Description: Create an output stream, initialize PsDocument, add an ellipse with stroke, close page, and save file.
// Category: Shapes
// Tags: aspose-page, dotnet, csharp, shapes, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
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
        string outputPath = "ellipse_outPS.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(new RectangleF(250, 100, 150, 100));

            document.SetStroke(new Pen(new SolidBrush(Color.Red), 3));
            document.Draw(path);

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFileName(outputPath)}");
    }
}
