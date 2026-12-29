// Title: Read a GIF file using an absolute path
// Description: Read a GIF file using an absolute path, transform to EPS, and store output in a relative directory.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Create a minimal 1x1 GIF file at an absolute path
        string tempDir = Path.GetTempPath();
        string inputGifPath = Path.Combine(tempDir, "input.gif");
        byte[] gifData = new byte[]
        {
            71,73,70,56,57,97,1,0,1,0,128,0,0,0,0,0,255,255,255,33,249,4,1,0,0,1,0,44,0,0,0,0,
            1,0,1,0,0,2,2,68,1,0,59
        };
        File.WriteAllBytes(inputGifPath, gifData);

        // Prepare output directory and path (relative)
        string outputDir = "output";
        Directory.CreateDirectory(outputDir);
        string outputEpsPath = Path.Combine(outputDir, "output.eps");

        try
        {
            // Convert GIF to EPS
            PsSaveOptions saveOptions = new PsSaveOptions();
            PsDocument.SaveImageAsEps(inputGifPath, outputEpsPath, saveOptions);

            Console.WriteLine($"Saved {outputEpsPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
        finally
        {
            // Clean up the temporary GIF file
            if (File.Exists(inputGifPath))
            {
                File.Delete(inputGifPath);
            }
        }
    }
}
