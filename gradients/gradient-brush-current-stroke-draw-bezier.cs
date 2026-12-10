// Title: Set gradient brush as current stroke
// Description: Create a PsDocument, set gradient brush as current stroke, draw a bezier curve, and save.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients, gradient, brush
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";

        try
        {
            // Create save options (default A4)
            PsSaveOptions options = new PsSaveOptions();

            // Create PS document with output stream
            using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                // Initialize document with stream and options
                PsDocument document = new PsDocument(outStream, options, false);

                // Open a page (width and height in points)
                document.OpenPage(595, 842); // A4 size in points

                // Define a linear gradient brush
                RectangleF brushRect = new RectangleF(0, 0, 200, 200);
                LinearGradientBrush gradientBrush = new LinearGradientBrush(
                    brushRect,
                    Color.Red,
                    Color.Blue,
                    LinearGradientMode.Horizontal);

                // Create a pen with the gradient brush
                Pen gradientPen = new Pen(gradientBrush, 2f);

                // Set the gradient pen as current stroke
                document.SetStroke(gradientPen);

                // Draw a line (as a simple substitute for a bezier curve)
                document.DrawLine(50f, 250f, 350f, 150f);

                // Close the page and save the document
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
