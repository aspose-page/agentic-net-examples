// Title: After cropping
// Description: After cropping, resize the EPS content to double its original dimensions and write the resized EPS to disk.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps, resize
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/convert/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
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

        // Load the original EPS document
        var originalDoc = new PsDocument(inputPath);

        // Get original EPS size
        Size originalSize = originalDoc.ExtractEpsSize();

        // Define a crop box (left, bottom, right, top)
        float[] cropBox = new float[]
        {
            0f,
            0f,
            originalSize.Width / 2f,
            originalSize.Height / 2f
        };

        // Crop the EPS and save
        originalDoc.CropEps(croppedPath, cropBox);

        // Open the cropped EPS
        var croppedDoc = new PsDocument(croppedPath);

        // Resize to double the original dimensions
        SizeF newSize = new SizeF(originalSize.Width * 2f, originalSize.Height * 2f);
        croppedDoc.ResizeEps(resizedPath, newSize, Units.Points);

        Console.WriteLine($"Saved {resizedPath}");
    }
}
