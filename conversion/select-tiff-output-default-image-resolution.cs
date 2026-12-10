// Title: Select TIFF output with default image resolution
// Description: Load a PS file, select TIFF output with default image resolution, and save the rendered TIFF files.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, image, tiff
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/xps-to-tiff/
// Source: https://docs.aspose.com/page/net/supported-file-formats/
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
        try
        {
            string psPath = "sample.ps";

            if (!File.Exists(psPath))
            {
                string psContent = "%!PS-Adobe-3.0\n" +
                                   "%%BoundingBox: 0 0 200 200\n" +
                                   "newpath\n" +
                                   "0 0 moveto\n" +
                                   "200 0 lineto\n" +
                                   "200 200 lineto\n" +
                                   "0 200 lineto\n" +
                                   "closepath\n" +
                                   "0.5 setgray fill\n" +
                                   "showpage\n";
                File.WriteAllText(psPath, psContent);
            }

            using (FileStream psStream = new FileStream(psPath, FileMode.Open, FileAccess.Read))
            {
                PsDocument document = new PsDocument(psStream);

                // Use Aspose.Page's ImageFormat enum; default resolution is applied.
                ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Tiff);

                byte[][] imagesBytes = document.SaveAsImagesBytes(options);

                for (int i = 0; i < imagesBytes.Length; i++)
                {
                    string outPath = $"output_page_{i}.tiff";
                    File.WriteAllBytes(outPath, imagesBytes[i]);
                    Console.WriteLine($"Saved {outPath}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
