// Title: Demonstrate clipping by text by clipping a rectangle with the outline of the word Sample
// Description: Demonstrate clipping by text by clipping a rectangle with the outline of the word Sample, fill yellow, and save.
// Category: Clipping
// Tags: aspose-page, dotnet, csharp, clipping, text
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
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
        string outputPath = "ClippingByText.ps";

        PsSaveOptions options = new PsSaveOptions();

        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsDocument document = new PsDocument(outStream, options, false);

            // Create a rectangle path
            var rectPath = new System.Drawing.Drawing2D.GraphicsPath();
            rectPath.AddRectangle(new RectangleF(0, 0, 300, 200));

            // Save the current graphics state
            document.WriteGraphicsSave();

            // Clip by the outline of the text "Sample"
            using (var font = new Font("Arial", 72f, FontStyle.Bold))
            {
                document.ClipText("Sample", font, 0, 0);
            }

            // Set fill paint to yellow
            document.SetPaint(new SolidBrush(Color.Yellow));

            // Fill the rectangle (will be clipped to the text shape)
            document.Fill(rectPath);

            // Restore the previous graphics state
            document.WriteGraphicsRestore();

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
