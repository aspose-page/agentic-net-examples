// Title: Use WriteGraphicsSave
// Description: Use WriteGraphicsSave and WriteGraphicsRestore to isolate rotation transformation on a rectangle, then save document.
// Category: Transformations
// Tags: aspose-page, dotnet, csharp, transformations
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "rotated_rectangle.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            var options = new PsSaveOptions();
            var document = new PsDocument(outPsStream, options, false);

            // Position the rectangle on the page
            document.Translate(100, 100);

            // Define a rectangle path
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddRectangle(new System.Drawing.RectangleF(0, 0, 200, 100));

            // Isolate rotation using graphics state save/restore
            document.WriteGraphicsSave();
            document.Rotate(45);
            document.SetPaint(new System.Drawing.SolidBrush(System.Drawing.Color.Green));
            document.Fill(path);
            document.WriteGraphicsRestore();

            // Finish the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
