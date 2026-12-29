// Title: Initialize input stream
// Description: Initialize input stream, read XMP metadata, add array items, and write to output EPS.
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
        // Prepare a temporary EPS file from an existing image to ensure proper XMP injection points
        string imagePath = "data/sample.png";
        string tempEpsPath = "temp_input.eps";
        PsDocument.SaveImageAsEps(imagePath, tempEpsPath, new PsSaveOptions());

        // Open the temporary EPS for reading
        using (FileStream inputStream = new FileStream(tempEpsPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(inputStream);

            // Retrieve (or create) XMP metadata
            XmpMetadata xmp = document.GetXmpMetadata();

            // Add array items
            xmp.AddArrayItem("dc:title", new XmpValue("NewTitle"));
            xmp.AddArrayItem("dc:creator", 0, new XmpValue("NewCreator"));

            // Save the modified EPS
            string outputPath = "output.eps";
            using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outputStream);
            }

            Console.WriteLine($"Saved {outputPath}");
        }

        // Clean up temporary file
        if (File.Exists(tempEpsPath))
        {
            File.Delete(tempEpsPath);
        }
    }
}
