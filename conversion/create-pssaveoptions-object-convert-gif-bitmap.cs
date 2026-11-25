// Title: Create a PsSaveOptions object
// Description: Create a PsSaveOptions object, then convert a GIF Bitmap to EPS and store file in a reports directory.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, convert
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string reportsDir = "reports";
        Directory.CreateDirectory(reportsDir);

        string gifPath = Path.Combine(reportsDir, "input.gif");
        string epsPath = Path.Combine(reportsDir, "output.eps");

        // Minimal 1x1 pixel GIF (transparent)
        string base64Gif = "R0lGODdhAQABAPAAAP///wAAACH5BAAAAAAALAAAAAABAAEAAAICRAEAOw==";
        byte[] gifBytes = Convert.FromBase64String(base64Gif);
        File.WriteAllBytes(gifPath, gifBytes);

        PsSaveOptions options = new PsSaveOptions();

        PsDocument.SaveImageAsEps(gifPath, epsPath, options);

        Console.WriteLine($"Saved {epsPath}");
    }
}
