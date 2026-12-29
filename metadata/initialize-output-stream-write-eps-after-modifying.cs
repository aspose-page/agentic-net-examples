// Title: Initialize output stream
// Description: Initialize output stream, write EPS after modifying XMP metadata with added array items and changed values.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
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
        string imagePath = "data/sample.jpg";
        string tempEpsPath = "temp.eps";
        string outputEpsPath = "output.eps";

        // Convert image to EPS (creates a file with proper EPS structure)
        PsDocument.SaveImageAsEps(imagePath, tempEpsPath, new PsSaveOptions());

        // Open the generated EPS for reading
        FileStream inputStream = new FileStream(tempEpsPath, FileMode.Open, FileAccess.Read);
        PsDocument document = new PsDocument(inputStream);

        // Get XMP metadata (creates one if missing)
        XmpMetadata xmp = document.GetXmpMetadata();

        // Add array items
        xmp.AddArrayItem("dc:title", new XmpValue("AddedTitle"));
        xmp.AddArrayItem("dc:creator", 0, new XmpValue("AddedCreator"));

        // Change existing array items
        xmp.SetArrayItem("dc:title", 0, new XmpValue("NewTitle"));

        // Change a simple value
        xmp["xmp:ModifyDate"] = DateTime.UtcNow;

        // Save the EPS with modified metadata
        using (FileStream outputStream = new FileStream(outputEpsPath, FileMode.Create, FileAccess.Write))
        {
            document.Save(outputStream);
        }

        // Clean up input stream
        inputStream.Close();

        Console.WriteLine($"Saved {outputEpsPath}");
    }
}
