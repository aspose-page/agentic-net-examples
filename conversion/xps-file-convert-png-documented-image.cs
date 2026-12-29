// Title: From an XPS file
// Description: Create a XpsDocument from an XPS file and convert to PNG using documented image save options.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, image, png, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-png/
// Source: https://docs.aspose.com/page/net/convert/xps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/xps-to-jpg/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Image;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.xps");
        using (Stream xpsStream = File.Open(inputPath, FileMode.Open, FileAccess.Read))
        {
            var document = new XpsDocument(xpsStream, new XpsLoadOptions());

            var options = new PngSaveOptions
            {
                SmoothingMode = SmoothingMode.HighQuality,
                Resolution = 300
            };

            document.SaveAsImage(options, ".", "sample_page_{0}_{1}.png");
            Console.WriteLine("Saved PNG files to current directory.");
        }
    }
}
