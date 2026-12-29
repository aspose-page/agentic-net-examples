// Title: Generate a static PS file with multiple graphic elements
// Description: Generate a static PS file with multiple graphic elements and save it to disk.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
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
        string outputPath = "output.ps";
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outStream, options, false);

            // Draw a filled rectangle
            using (var rectPath = new System.Drawing.Drawing2D.GraphicsPath())
            {
                rectPath.AddRectangle(new RectangleF(100, 100, 200, 150));
                document.Fill(rectPath);
            }

            // Draw a filled ellipse
            using (var ellipsePath = new System.Drawing.Drawing2D.GraphicsPath())
            {
                ellipsePath.AddEllipse(new RectangleF(350, 100, 150, 150));
                document.Fill(ellipsePath);
            }

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
