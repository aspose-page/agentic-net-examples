// Title: Add a rectangle to a GraphicsPath
// Description: Create a PS document, add a rectangle to a GraphicsPath, fill the path, and save the PS file.
// Category: Shapes
// Tags: aspose-page, dotnet, csharp, shapes
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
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
            path.AddRectangle(new RectangleF(250, 100, 150, 100));

            document.SetPaint(new SolidBrush(Color.Orange));
            document.Fill(path);

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
