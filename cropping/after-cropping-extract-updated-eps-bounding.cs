// Title: After cropping
// Description: After cropping, extract the updated EPS bounding box and save the EPS file containing the new bounding box.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-array-items/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Paths
        string dataDir = Path.Combine("data");
        string inputImagePath = Path.Combine(dataDir, "sample.png");
        string originalEpsPath = "original.eps";
        string croppedEpsPath = "cropped.eps";

        // Convert image to EPS
        PsDocument.SaveImageAsEps(inputImagePath, originalEpsPath, new PsSaveOptions());

        // Load original EPS and get its bounding box
        var originalDoc = new PsDocument(originalEpsPath);
        int[] originalBox = originalDoc.ExtractEpsBoundingBox(); // [llx, lly, urx, ury]

        // Define new bounding box (shrink by 10 units on each side)
        float[] newBox = new float[]
        {
            originalBox[0] + 10f,
            originalBox[1] + 10f,
            originalBox[2] - 10f,
            originalBox[3] - 10f
        };

        // Crop EPS and save to new file
        originalDoc.CropEps(croppedEpsPath, newBox);

        // Load cropped EPS and extract its bounding box
        var croppedDoc = new PsDocument(croppedEpsPath);
        int[] croppedBox = croppedDoc.ExtractEpsBoundingBox();

        // Confirmation output
        Console.WriteLine($"Saved {croppedEpsPath} with bounding box [{string.Join(", ", croppedBox)}]");
    }
}
