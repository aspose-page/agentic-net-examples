// Title: Use default PsSaveOptions to save a PS document that contains a rectangle with a custom fi
// Description: Use default PsSaveOptions to save a PS document that contains a rectangle with a custom fill.
// Category: Shapes
// Tags: aspose-page, dotnet, csharp, shapes
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using System.Drawing;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";
        try
        {
            using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
            {
                PsSaveOptions options = new PsSaveOptions();
                PsDocument document = new PsDocument(outPsStream, options, false);

                var path = new System.Drawing.Drawing2D.GraphicsPath();
                path.AddRectangle(new System.Drawing.RectangleF(100, 100, 200, 150));

                var brush = new SolidBrush(Color.FromArgb(255, 100, 150, 200));
                document.SetPaint(brush);
                document.Fill(path);

                document.ClosePage();
                document.Save();
            }

            Console.WriteLine($"Saved {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
