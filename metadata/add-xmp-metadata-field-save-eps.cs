// Title: Add a new XMP metadata field
// Description: Open an EPS document, add a new XMP metadata field, and save the EPS to a specified path.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-properties/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-named-value/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.eps");
        string outputPath = "output.eps";

        using (FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(inputStream);
            try
            {
                XmpMetadata xmp = document.GetXmpMetadata();

                string newKey = "xmp:CustomField";
                if (!xmp.Contains(newKey))
                {
                    xmp.Add(newKey, new XmpValue("MyValue"));
                }

                using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    document.Save(outputStream);
                }

                Console.WriteLine($"Saved {outputPath}");
            }
            finally
            {
                // inputStream disposed by using
            }
        }
    }
}
