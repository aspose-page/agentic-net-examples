// Title: Flip a transparent bitmap horizontally with the cross-platform drawing backend before addi
// Description: Create a PS document, flip a transparent bitmap horizontally with the cross-platform drawing backend before adding, close the page, and save the PS f…
// Prompt: Create a PS document, flip a transparent bitmap horizontally with the cross-platform drawing backend before adding, close the page, and save the PS file.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Verified: compiled and executed successfully (evaluation)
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
        string inputPath = Path.Combine("data", "sample.png");
        string outputPath = "flipped_output.ps";

        // Create output stream for PostScript document
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create save options (default A4 size)
            PsSaveOptions options = new PsSaveOptions();

            // Create a 1-page PS document
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Save current graphics state
            document.WriteGraphicsSave();

            // Optional translation to position the image
            document.Translate(100, 100);

            // Load the transparent bitmap
            using (Bitmap bitmap = new Bitmap(inputPath))
            {
                // Create a transformation matrix that flips the image horizontally
                Matrix transform = new Matrix();
                // Move origin to the left edge of the image
                transform.Translate(0, 0);
                // Flip horizontally
                transform.Scale(-1, 1);
                // Translate back by the image width to keep it visible
                transform.Translate(bitmap.Width, 0);

                // Add the flipped transparent image to the document
                document.DrawTransparentImage(bitmap, transform, 255);
            }

            // Restore previous graphics state
            document.WriteGraphicsRestore();

            // Close the page
            document.ClosePage();

            // Save the document
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
