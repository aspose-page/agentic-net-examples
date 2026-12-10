// Title: Embed a transparent BMP image using the transparent-image drawing operation
// Description: Create a PS document, embed a transparent BMP image using the transparent-image drawing operation and set its position, close the page, and save the…
// Prompt: Create a PS document, embed a transparent BMP image using the transparent-image drawing operation and set its position, close the page, and save the PS file.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, image, bmp, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        const string outputPath = "output.ps";

        // Base64‑encoded 1×1 transparent PNG
        const string transparentPngBase64 =
            "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+XK6cAAAAASUVORK5CYII=";

        // Write the PNG to a temporary file
        string tempImagePath = Path.Combine(Path.GetTempPath(), "transparent.png");
        File.WriteAllBytes(tempImagePath, Convert.FromBase64String(transparentPngBase64));

        // Create output stream for PS document
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            // Create save options (default A4 size)
            var options = new PsSaveOptions();

            // Create a 1‑page PS document
            var document = new PsDocument(outPsStream, options, false);

            document.WriteGraphicsSave();

            // Position the image at (200, 150)
            document.Translate(200f, 150f);

            // Load the image via reflection to avoid compile‑time reference to System.Drawing
            Type bitmapType = Type.GetType("System.Drawing.Bitmap, System.Drawing.Common");
            if (bitmapType == null)
                throw new InvalidOperationException("System.Drawing.Common is not available.");

            using (IDisposable image = (IDisposable)Activator.CreateInstance(bitmapType, tempImagePath))
            {
                // Create an identity matrix via reflection (required by DrawTransparentImage)
                Type matrixType = Type.GetType("System.Drawing.Drawing2D.Matrix, System.Drawing.Common");
                if (matrixType == null)
                    throw new InvalidOperationException("System.Drawing.Drawing2D.Matrix type not found.");

                object matrix = Activator.CreateInstance(matrixType); // identity matrix

                // Invoke DrawTransparentImage(image, matrix, 255)
                var method = typeof(PsDocument).GetMethod(
                    "DrawTransparentImage",
                    new[] { bitmapType, matrixType, typeof(int) });

                if (method == null)
                    throw new MissingMethodException("DrawTransparentImage method not found.");

                method.Invoke(document, new object[] { image, matrix, 255 });
            }

            document.WriteGraphicsRestore();

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        // Clean up temporary image file
        if (File.Exists(tempImagePath))
        {
            File.Delete(tempImagePath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
