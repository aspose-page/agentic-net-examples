// Title: Using PsDocument
// Description: Create an EPS document using PsDocument, embed a bitmap image, and save the EPS file.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents, eps, image
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string imagePath = Path.Combine("data", "sample.bmp");
        string outputPath = "output.eps";

        try
        {
            // Create save options and set format to EPS
            PsSaveOptions options = new PsSaveOptions();
            options.SaveFormat = PsSaveFormat.EPS;

            using (FileStream imageStream = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
            using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                // Convert the bitmap image directly to EPS
                PsDocument.SaveImageAsEps(imageStream, outStream, options);
            }

            Console.WriteLine($"Saved {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
