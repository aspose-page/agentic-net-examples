// Title: Create an output stream
// Description: Create an output stream, invoke CropEps with a centered square bounding box, and save the resulting EPS file.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
// Source: https://docs.aspose.com/page/net/convert/eps-to-jpg/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.eps";
        string outputPath = "cropped.eps";

        // Load the EPS document
        var psDoc = new PsDocument(inputPath);

        // Get original size
        Size originalSize = psDoc.ExtractEpsSize();
        int width = originalSize.Width;
        int height = originalSize.Height;

        // Determine centered square crop box
        int side = Math.Min(width, height);
        float llx = (width - side) / 2f;
        float lly = (height - side) / 2f;
        float urx = llx + side;
        float ury = lly + side;
        Single[] cropBox = new Single[] { llx, lly, urx, ury };

        // Crop and save to output stream
        using (var outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            psDoc.CropEps(outStream, cropBox);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
