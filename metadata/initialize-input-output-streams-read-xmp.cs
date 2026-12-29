// Title: Initialize input
// Description: Initialize input and output streams, read XMP metadata, add array items, write updated EPS.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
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
        string tempEpsPath = "temp_image.eps";
        string outputEpsPath = "output_with_xmp.eps";

        // Convert image to EPS to ensure proper structure for XMP injection
        PsDocument.SaveImageAsEps(imagePath, tempEpsPath, new PsSaveOptions());

        // Open the generated EPS for reading
        FileStream inputStream = new FileStream(tempEpsPath, FileMode.Open, FileAccess.Read);
        PsDocument document = new PsDocument(inputStream);
        try
        {
            // Get (or create) XMP metadata
            XmpMetadata xmp = document.GetXmpMetadata();

            // Add array items
            xmp.AddArrayItem("dc:title", new XmpValue("AddedTitle"));
            xmp.AddArrayItem("dc:creator", 0, new XmpValue("AddedCreator"));

            // Save updated EPS
            using (FileStream outputStream = new FileStream(outputEpsPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outputStream);
            }
        }
        finally
        {
            inputStream.Close();
        }

        Console.WriteLine($"Saved {outputEpsPath}");
    }
}
