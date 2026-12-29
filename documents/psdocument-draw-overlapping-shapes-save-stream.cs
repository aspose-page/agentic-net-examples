// Title: Using PsDocument
// Description: Create a PS document using PsDocument, draw overlapping shapes, and save to a stream.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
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
        // Output file name
        string outputPath = "output.ps";

        // Create a memory stream to hold the PS document
        using (MemoryStream ms = new MemoryStream())
        {
            // Create save options (default A4 size)
            PsSaveOptions options = new PsSaveOptions();

            // Create a PS document that writes to the memory stream
            PsDocument document = new PsDocument(ms, options);

            // Open a page (default size)
            document.OpenPage();

            // First shape: filled rectangle
            using (GraphicsPath rectPath = new GraphicsPath())
            {
                rectPath.AddRectangle(new RectangleF(100, 100, 200, 150));
                document.SetPaint(new SolidBrush(Color.Red));
                document.Fill(rectPath);
            }

            // Second shape: stroked ellipse overlapping the rectangle
            using (GraphicsPath ellipsePath = new GraphicsPath())
            {
                ellipsePath.AddEllipse(new RectangleF(150, 130, 200, 150));
                document.SetStroke(new Pen(Color.Blue, 3));
                document.Draw(ellipsePath);
            }

            // Close the page and save the document into the stream
            document.ClosePage();
            document.Save();

            // Write the memory stream contents to a file
            File.WriteAllBytes(outputPath, ms.ToArray());
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
