// Title: From a PS file
// Description: Create a PsDocument from a PS file, configure ImageSaveOptions, and export to BMP.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, bmp
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/ps-to-png/
// Source: https://docs.aspose.com/page/net/convert/ps-to-jpg/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Prepare a simple PostScript file
        string psPath = "input.ps";
        string psContent = "%!PS-Adobe-3.0\n/Helvetica findfont 24 scalefont setfont\n100 700 moveto (Hello, BMP!) show\nshowpage";
        File.WriteAllText(psPath, psContent);

        // Open the PS file as a stream
        using (FileStream psStream = new FileStream(psPath, FileMode.Open, FileAccess.Read))
        {
            // Create PsDocument from the stream
            PsDocument document = new PsDocument(psStream);

            // Configure ImageSaveOptions for BMP output
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Bmp);
            // Suppress non‑critical errors (default is true, set explicitly)
            options.TryJoinImageFragments = false; // optional, just an example

            // Save each page as BMP files in the current directory
            // The overload with two string parameters specifies output folder and file name prefix
            document.SaveAsImage(options, Directory.GetCurrentDirectory(), "output_page");

            Console.WriteLine("Saved BMP images to current directory.");
        }
    }
}
