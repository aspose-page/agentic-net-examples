// Title: Set ImageSaveOptions with default settings
// Description: Load an EPS file, set ImageSaveOptions with default settings, and save as JPG.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, jpg
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-jpg/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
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
        string epsPath = "sample.eps";
        string jpgPath = "output.jpg";

        if (!File.Exists(epsPath))
        {
            string epsContent = "%!PS-Adobe-3.0 EPSF-3.0\n%%BoundingBox: 0 0 200 200\nnewpath\n0 0 moveto\n200 0 lineto\n200 200 lineto\n0 200 lineto\nclosepath\n0.5 setgray\nfill\nshowpage\n";
            File.WriteAllText(epsPath, epsContent);
        }

        // Load the EPS document
        PsDocument document = new PsDocument(epsPath);

        // Create image save options with JPEG format
        ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Jpeg);

        // Convert EPS to image bytes
        byte[][] imagesBytes = document.SaveAsImagesBytes(options);

        if (imagesBytes != null && imagesBytes.Length > 0)
        {
            File.WriteAllBytes(jpgPath, imagesBytes[0]);
            Console.WriteLine($"Saved {jpgPath}");
        }
        else
        {
            Console.WriteLine("No image data generated.");
        }
    }
}
