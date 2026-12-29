// Title: Scale EPS by factor 1
// Description: Scale EPS by factor 1.2, adjust both width and height proportionally, and save as scaled_1point2.eps.
// Category: Resizing
// Tags: aspose-page, dotnet, csharp, resizing, eps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/convert/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        try
        {
            // Input image path (sample image provided in data folder)
            string imagePath = "data/sample.png";

            // Create an initial EPS from the image
            string originalEps = "original.eps";
            PsSaveOptions saveOptions = new PsSaveOptions();
            PsDocument.SaveImageAsEps(imagePath, originalEps, saveOptions);

            // Load the EPS document
            var document = new PsDocument(originalEps);

            // Get original size
            Size originalSize = document.ExtractEpsSize();

            // Calculate new size (scale by 1.2)
            float scaleFactor = 1.2f;
            SizeF newSize = new SizeF(originalSize.Width * scaleFactor, originalSize.Height * scaleFactor);

            // Resize EPS and save to new file
            string scaledEps = "scaled_1point2.eps";
            document.ResizeEps(scaledEps, newSize, Units.Points);

            Console.WriteLine($"Saved {scaledEps}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
