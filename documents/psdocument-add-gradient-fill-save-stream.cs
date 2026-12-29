// Title: Using PsDocument
// Description: Create a PS document using PsDocument, add a gradient fill, and save to a stream.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents, gradient
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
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

        // Create a memory stream to hold the PS document
        using (MemoryStream ms = new MemoryStream())
        {
            // Save options (default A4 size)
            PsSaveOptions options = new PsSaveOptions();

            // Create PS document writing to the memory stream
            PsDocument document = new PsDocument(ms, options, false);

            // Define a rectangle path
            GraphicsPath path = new GraphicsPath();
            path.AddRectangle(new RectangleF(50, 100, 200, 100));

            // Create a linear gradient brush
            LinearGradientBrush brush = new LinearGradientBrush(
                new RectangleF(0, 0, 200, 100),
                Color.FromArgb(255, 0, 0, 255),   // start color (blue)
                Color.FromArgb(255, 0, 255, 0),   // end color (green)
                0f);

            // Transform the brush to match the rectangle position
            Matrix brushTransform = new Matrix(200, 0, 0, 100, 50, 100);
            brush.Transform = brushTransform;

            // Apply the gradient brush as paint and fill the rectangle
            document.SetPaint(brush);
            document.Fill(path);

            // Close the page and save the document into the stream
            document.ClosePage();
            document.Save();

            // Write the stream contents to a file
            File.WriteAllBytes(outputPath, ms.ToArray());
        }

        Console.WriteLine($"Saved {Path.GetFullPath("output.ps")}");
    }
}
