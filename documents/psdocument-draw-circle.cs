// Title: Using PsDocument
// Description: Create a new EPS document using PsDocument, draw a circle, and save the EPS file.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents, eps
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.eps";

        using (Stream outStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create save options and set format to EPS
            PsSaveOptions options = new PsSaveOptions();
            options.SaveFormat = PsSaveFormat.EPS;

            // Create a single‑page EPS document
            PsDocument document = new PsDocument(outStream, options, false);

            // Create a graphics path representing a circle
            var circle = new System.Drawing.Drawing2D.GraphicsPath();
            circle.AddEllipse(new System.Drawing.RectangleF(100, 100, 200, 200));

            // Set fill paint and fill the circle
            document.SetPaint(new System.Drawing.SolidBrush(System.Drawing.Color.Blue));
            document.Fill(circle);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
