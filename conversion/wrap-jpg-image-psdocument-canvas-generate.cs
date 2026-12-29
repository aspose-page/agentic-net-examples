// Title: Wrap a JPG image in a PsDocument canvas
// Description: Wrap a JPG image in a PsDocument canvas and generate an EPS file preserving original size.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, jpg
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-jpg/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.jpg";
        string outputPath = "output.eps";

        Bitmap bitmap = new Bitmap(inputPath);
        var options = new PsSaveOptions();
        options.PageSize = new Aspose.Page.Drawing.Size(bitmap.Width, bitmap.Height);

        PsDocument.SaveImageAsEps(bitmap, outputPath, options);

        Console.WriteLine($"Saved {outputPath}");
    }
}
