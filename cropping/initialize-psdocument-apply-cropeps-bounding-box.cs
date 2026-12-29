// Title: Initialize PsDocument
// Description: Initialize PsDocument, apply CropEps with a bounding box removing all white margins, and save cleaned EPS file.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.eps");
        string outputPath = "cleaned.eps";

        // Load the EPS document
        PsDocument psDoc = new PsDocument(inputPath);

        // Get the bounding box of the EPS content
        int[] bbox = psDoc.ExtractEpsBoundingBox(); // [llx, lly, urx, ury]

        // Prepare crop box as Single[]
        Single[] cropBox = new Single[] { bbox[0], bbox[1], bbox[2], bbox[3] };

        // Crop the EPS and save the cleaned file
        psDoc.CropEps(outputPath, cropBox);

        Console.WriteLine($"Saved {outputPath}");
    }
}
