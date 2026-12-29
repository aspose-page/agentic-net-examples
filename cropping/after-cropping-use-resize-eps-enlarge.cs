// Title: After cropping
// Description: After cropping, use Resize EPS to enlarge the output to 150% of original size and save the EPS.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps, resize
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/eps-to-jpg/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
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
        string inputPath = "data/sample.eps";
        string croppedPath = "cropped.eps";
        string resizedPath = "resized.eps";

        // Open the original EPS document
        PsDocument originalDoc = new PsDocument(inputPath);

        // Get original size
        Size originalSize = originalDoc.ExtractEpsSize();

        // Crop the EPS (using the full original bounding box for simplicity)
        float[] cropBox = new float[] { 0f, 0f, originalSize.Width, originalSize.Height };
        originalDoc.CropEps(croppedPath, cropBox);

        // Compute new size (150% of original)
        float newWidth = originalSize.Width * 1.5f;
        float newHeight = originalSize.Height * 1.5f;

        // Open the cropped EPS and resize it
        PsDocument croppedDoc = new PsDocument(croppedPath);
        croppedDoc.ResizeEps(resizedPath, new SizeF(newWidth, newHeight), Units.Points);

        Console.WriteLine($"Saved {resizedPath}");
    }
}
