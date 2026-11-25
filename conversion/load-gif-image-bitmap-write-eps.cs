// Title: Load a GIF image into a Bitmap
// Description: Load a GIF image into a Bitmap and write the EPS result to a specified file path.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/supported-file-formats/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Create a simple 1x1 GIF image file
        string gifPath = "input.gif";
        byte[] gifBytes = Convert.FromBase64String(
            "R0lGODdhAQABAPAAAP///wAAACH5BAAAAAAALAAAAAABAAEAAAICRAEAOw==");
        File.WriteAllBytes(gifPath, gifBytes);

        // Define output EPS file path
        string epsPath = "output.eps";

        // Convert the GIF image to EPS
        var options = new PsSaveOptions();
        PsDocument.SaveImageAsEps(gifPath, epsPath, options);

        Console.WriteLine($"Saved {epsPath}");
    }
}
