// Title: Add a transparent PNG image via the transparent-image drawing operation
// Description: Create a PS document, add a transparent PNG image via the transparent-image drawing operation, close the page, and save the PS file.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, image, png, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;
using AsposeColor = Aspose.Page.Drawing.Color;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";
        string imagePath = Path.Combine("data", "sample.png");

        // Create save options (optional background to highlight transparency)
        PsSaveOptions options = new PsSaveOptions();
        options.BackgroundColor = AsposeColor.FromArgb(200, 200, 200);

        // Create output stream for the PS document
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            // Initialize PS document with one page
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Save current graphics state
            document.WriteGraphicsSave();

            // Optional translation
            document.Translate(20, 100);

            // Load the transparent PNG image
            using (Bitmap image = new Bitmap(imagePath))
            {
                // Add the image as a transparent image
                Matrix transform = new Matrix(1, 0, 0, 1, 100, 0);
                document.DrawTransparentImage(image, transform, 255);
            }

            // Restore graphics state
            document.WriteGraphicsRestore();

            // Close the page
            document.ClosePage();

            // Save the document
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
