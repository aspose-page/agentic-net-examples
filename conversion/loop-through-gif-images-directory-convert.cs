// Title: Loop through GIF images in a directory
// Description: Loop through GIF images in a directory, convert to EPS using a custom PsSaveOptions instance, and store results.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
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
        string inputDir = "data";
        string[] gifFiles = Directory.GetFiles(inputDir, "*.gif");
        foreach (string gifPath in gifFiles)
        {
            string fileName = Path.GetFileNameWithoutExtension(gifPath);
            string epsPath = $"{fileName}.eps";

            var options = new PsSaveOptions();
            options.PageSize = new Aspose.Page.Drawing.Size(595, 842);
            options.Transparent = true;

            PsDocument.SaveImageAsEps(gifPath, epsPath, options);
            Console.WriteLine($"Saved {epsPath}");
        }
    }
}
