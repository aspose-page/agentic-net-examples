// Title: Register an XMP namespace
// Description: Load an EPS file, register an XMP namespace and add a named structure value, then save EPS output.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-named-value/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-named-value/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-namespace/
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
        string inputPath = "data/sample.xmp.eps";
        string outputPath = "output.eps";

        // Open input EPS stream
        var inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read);
        var document = new PsDocument(inputStream);

        try
        {
            // Get XMP metadata (creates one if missing)
            XmpMetadata xmp = document.GetXmpMetadata();

            // Register a custom namespace
            xmp.RegisterNamespaceUri("ex", "http://example.com/ns/");

            // Add a named value to an existing structure (xmpTPg:MaxPageSize)
            xmp.AddNamedValue("xmpTPg:MaxPageSize", "ex:newKey", new XmpValue("NewValue"));

            // Save to a new EPS file while input stream remains open
            using (var outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outputStream);
            }
        }
        finally
        {
            inputStream.Close();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
