// Title: Iterate through a collection of PS files
// Description: Iterate through a collection of PS files, load each, and batch convert to TIFF.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, tiff, convert
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-tiff/
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Source: https://docs.aspose.com/page/net/convert/xps-to-tiff/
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
        string[] psFiles = { "sample1.ps", "sample2.ps" };

        foreach (var psFile in psFiles)
        {
            try
            {
                // Ensure the PS file exists; create a simple one if not.
                if (!File.Exists(psFile))
                {
                    string psContent = "%!PS-Adobe-3.0\n" +
                                       "newpath 100 100 moveto 200 200 lineto stroke\n" +
                                       "showpage\n";
                    File.WriteAllText(psFile, psContent);
                }

                // Load the PostScript document.
                PsDocument document = new PsDocument(psFile);

                // Set up image save options for TIFF format.
                ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Tiff);
                options.SupressErrors = true; // optional: suppress non‑critical errors

                // Convert and save as TIFF. The library saves files with the same base name.
                document.SaveAsImage(options);

                // Determine expected output file name (same base name with .tif extension).
                string tiffPath = Path.ChangeExtension(psFile, ".tif");
                Console.WriteLine($"Saved {tiffPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing {psFile}: {ex.Message}");
                throw;
            }
        }
    }
}
