// Title: Batch process EMF files by creating a single PsSaveOptions object
// Description: Batch process EMF files by creating a single PsSaveOptions object and reusing it for each SaveImageToEps call.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-emf/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string dataDir = Path.Combine("data");
        if (!Directory.Exists(dataDir))
            throw new DirectoryNotFoundException($"Data directory not found: {dataDir}");

        string[] emfFiles = Directory.GetFiles(dataDir, "*.emf");
        if (emfFiles.Length == 0)
            throw new FileNotFoundException("No EMF files found in data directory.");

        // Create a single PsSaveOptions instance to reuse
        PsSaveOptions options = new PsSaveOptions();

        foreach (string emfPath in emfFiles)
        {
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(emfPath);
            string outputEpsPath = $"{fileNameWithoutExt}.eps";

            // Convert EMF to EPS using the shared options
            PsDocument.SaveImageAsEps(emfPath, outputEpsPath, options);

            Console.WriteLine($"Saved {outputEpsPath}");
        }
    }
}
