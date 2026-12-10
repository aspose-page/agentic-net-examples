// Title: With PsDocument
// Description: Load a PS file with PsDocument, configure the documented save options, and save JPG output using image save options.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, image, jpg
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-jpg/
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Create a simple PostScript file
        string psPath = "sample.ps";
        string psContent = "%!PS-Adobe-3.0\n" +
                           "newpath\n" +
                           "100 100 moveto\n" +
                           "200 200 lineto\n" +
                           "stroke\n" +
                           "showpage\n";
        File.WriteAllText(psPath, psContent);

        // Load the PS document
        using (FileStream psStream = new FileStream(psPath, FileMode.Open, FileAccess.Read))
        {
            var document = new PsDocument(psStream);

            // Configure image save options for JPEG
            var options = new ImageSaveOptions(ImageFormat.Jpeg);
            options.Resolution = 300f; // optional resolution setting

            // Convert each page to JPEG bytes
            byte[][] images = document.SaveAsImagesBytes(options);

            // Save each page as a separate JPEG file
            for (int i = 0; i < images.Length; i++)
            {
                string outPath = $"output_page{i}.jpg";
                File.WriteAllBytes(outPath, images[i]);
                Console.WriteLine($"Saved {outPath}");
            }
        }
    }
}
