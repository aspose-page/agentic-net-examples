// Title: With output stream
// Description: Create PsDocument with output stream, save graphics state, apply scaling transformation, fill rectangle, restore graphics state, save document.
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

            GraphicsPath path = new GraphicsPath();
            path.AddRectangle(new RectangleF(0, 0, 200, 100));

            document.WriteGraphicsSave();
            document.Scale(0.5f, 0.75f);
            document.SetPaint(new SolidBrush(Color.Red));
            document.Fill(path);
            document.WriteGraphicsRestore();

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
