// Title: Save the EPS document with updated XMP metadata to the output stream successfully
// Description: Save the EPS document with updated XMP metadata to the output stream successfully.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-properties/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        // Paths
        string imagePath = Path.Combine("data", "sample.jpg");
        string intermediateEps = "temp.eps";
        string outputEps = "output_with_xmp.eps";

        // Convert image to EPS
        var psOptions = new PsSaveOptions();
        PsDocument.SaveImageAsEps(imagePath, intermediateEps, psOptions);

        // Open the generated EPS, add XMP metadata, and save to new file
        using (FileStream inputStream = new FileStream(intermediateEps, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(inputStream);

            // Get or create XMP metadata
            XmpMetadata xmp = document.GetXmpMetadata();

            // Add a custom property
            xmp.Add("dc:description", new XmpValue("Added via Aspose.Page example"));

            // Save with updated metadata
            using (FileStream outputStream = new FileStream(outputEps, FileMode.Create, FileAccess.Write))
            {
                document.Save(outputStream);
            }
        }

        Console.WriteLine($"Saved {outputEps}");
    }
}
