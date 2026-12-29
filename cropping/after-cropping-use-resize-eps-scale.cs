// Title: After cropping
// Description: After cropping, use Resize EPS to scale output down to 75% of its size and save EPS.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps, resize
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-jpg/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.eps";
        string croppedPath = "cropped.eps";
        string resizedPath = "resized.eps";

        // Load original EPS
        var doc = new PsDocument(inputPath);

        // Get bounding box and use it as crop box
        int[] bbox = doc.ExtractEpsBoundingBox(); // [llx, lly, urx, ury]
        float[] cropBox = new float[4];
        for (int i = 0; i < 4; i++) cropBox[i] = bbox[i];

        // Crop EPS
        doc.CropEps(croppedPath, cropBox);

        // Load cropped EPS
        var croppedDoc = new PsDocument(croppedPath);

        // Get size of cropped EPS
        var size = croppedDoc.ExtractEpsSize(); // Aspose.Page.Drawing.Size

        // Compute 75% of original size
        float newWidth = size.Width * 0.75f;
        float newHeight = size.Height * 0.75f;
        SizeF newSize = new SizeF(newWidth, newHeight);

        // Resize EPS to 75%
        croppedDoc.ResizeEps(resizedPath, newSize, Units.Points);

        Console.WriteLine($"Saved {resizedPath}");
    }
}
