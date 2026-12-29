// Title: Load a bitmap using Bitmap
// Description: Load a bitmap using Bitmap, add as an opaque image to a PS document, then close the page before saving.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, image, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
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
        string imagePath = Path.Combine("data", "sample.bmp");

        try
        {
            using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
            {
                PsSaveOptions options = new PsSaveOptions(); // default A4 size
                // create a 1-page PS document (multipaged = false)
                PsDocument document = new PsDocument(outPsStream, options, false);

                document.WriteGraphicsSave();
                document.Translate(100, 100);

                using (Bitmap image = new Bitmap(imagePath))
                {
                    // simple transform: translate and scale
                    Matrix transform = new Matrix();
                    transform.Translate(50, 200);
                    transform.Scale(2, 2);
                    document.DrawImage(image, transform, Color.Empty);
                }

                document.WriteGraphicsRestore();

                // close the current page before saving
                document.ClosePage();

                // save the document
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
