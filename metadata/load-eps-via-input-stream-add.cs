// Title: Load EPS via input stream
// Description: Load EPS via input stream, add simple XMP properties, change array items, and write result to output stream.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Input image to create a temporary EPS that supports XMP injection
        string imagePath = "data/sample.jpg";
        string tempEpsPath = "temp.eps";
        string outputEpsPath = "output.eps";

        // Convert image to EPS
        PsDocument.SaveImageAsEps(imagePath, tempEpsPath, new PsSaveOptions());

        // Open the generated EPS, modify XMP metadata, and save the result
        using (FileStream inputStream = new FileStream(tempEpsPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument psDoc = new PsDocument(inputStream);
            XmpMetadata xmp = psDoc.GetXmpMetadata();

            // Add a simple custom property
            xmp.Add("xmp:CustomProp", new XmpValue("CustomValue"));

            // Ensure title array exists and modify its first item
            xmp.AddArrayItem("dc:title", new XmpValue("FirstTitle"));
            xmp.AddArrayItem("dc:title", new XmpValue("SecondTitle"));
            xmp.SetArrayItem("dc:title", 0, new XmpValue("NewTitle"));

            // Ensure creator array exists and modify its first item
            xmp.AddArrayItem("dc:creator", new XmpValue("CreatorOne"));
            xmp.SetArrayItem("dc:creator", 0, new XmpValue("NewCreator"));

            // Save the EPS with updated metadata
            using (FileStream outputStream = new FileStream(outputEpsPath, FileMode.Create, FileAccess.Write))
            {
                psDoc.Save(outputStream);
            }
        }

        Console.WriteLine($"Saved {outputEpsPath}");
    }
}
