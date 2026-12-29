// Title: Crop a region
// Description: Load an EPS file, crop a region, and save the cropped EPS document.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps, crop
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/supported-file-formats/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string originalPath = "original.eps";
        string croppedPath = "cropped.eps";

        // Create a simple EPS document
        var createOptions = new PsSaveOptions();
        createOptions.SaveFormat = PsSaveFormat.EPS;
        var creator = new PsDocument(originalPath, createOptions);
        creator.Save();

        // Load the EPS document and crop it
        var document = new PsDocument(originalPath);
        // Crop rectangle: left, bottom, right, top (example values)
        float[] cropRect = new float[] { 0f, 0f, 200f, 200f };
        document.CropEps(croppedPath, cropRect);

        Console.WriteLine($"Saved {croppedPath}");
    }
}
