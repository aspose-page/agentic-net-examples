// Title: Load EPS
// Description: Load EPS, add multiple XML namespaces to its XMP metadata, then save EPS for extended schema support.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-namespace/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-named-value/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-properties/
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
        // Paths
        string imagePath = "data/sample.jpg";
        string tempEpsPath = "temp.eps";
        string outputEpsPath = "output_with_namespaces.eps";

        // Create a temporary EPS from an image to ensure proper EPS structure
        PsDocument.SaveImageAsEps(imagePath, tempEpsPath, new PsSaveOptions());

        // Open the temporary EPS for reading
        FileStream inputStream = new FileStream(tempEpsPath, FileMode.Open, FileAccess.Read);
        PsDocument document = new PsDocument(inputStream);

        try
        {
            // Get XMP metadata (creates one if missing)
            XmpMetadata xmp = document.GetXmpMetadata();

            // Register multiple XML namespaces
            xmp.RegisterNamespaceUri("tmp1", "http://example.com/tmp1#");
            xmp.RegisterNamespaceUri("tmp2", "http://example.com/tmp2#");
            xmp.RegisterNamespaceUri("tmp3", "http://example.com/tmp3#");

            // Add sample properties in the new namespaces
            xmp.Add("tmp1:key1", new XmpValue("Value1"));
            xmp.Add("tmp2:key2", new XmpValue("Value2"));
            xmp.Add("tmp3:key3", new XmpValue("Value3"));

            // Save the EPS with updated XMP metadata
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
