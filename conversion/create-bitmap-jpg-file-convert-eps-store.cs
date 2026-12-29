// Title: Create a Bitmap from a JPG file
// Description: Create a Bitmap from a JPG file, convert to EPS, and store the EPS using a FileStream.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, jpg, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-jpg/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.jpg");
        using Bitmap bitmap = new Bitmap(inputPath);

        string outputPath = "output.eps";
        var options = new PsSaveOptions();

        using FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write);
        PsDocument.SaveImageAsEps(bitmap, outStream, options);

        Console.WriteLine($"Saved {outputPath}");
    }
}
