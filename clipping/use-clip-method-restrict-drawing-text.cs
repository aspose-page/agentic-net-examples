// Title: Use Clip method to restrict drawing of text inside a circular region
// Description: Use Clip method to restrict drawing of text inside a circular region, then save the document.
// Category: Clipping
// Tags: aspose-page, dotnet, csharp, clipping, text
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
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

        // Create output stream for the PS document
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create save options (default)
            PsSaveOptions options = new PsSaveOptions();

            // Create a 1-page PS document
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Open a page (default size)
            document.OpenPage(0, 0);

            // Create a circular clipping path
            GraphicsPath clipPath = new GraphicsPath();
            // Circle centered at (200,200) with radius 100
            clipPath.AddEllipse(new RectangleF(100, 100, 200, 200));

            // Apply the clipping region
            document.Clip(clipPath);

            // Prepare a font
            using (Font font = new Font("Times New Roman", 48, FontStyle.Bold))
            {
                // Fill text; it will be clipped to the circular region
                document.FillText("Clipped Text Example", font, 120, 180, new SolidBrush(Color.Blue));
            }

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
