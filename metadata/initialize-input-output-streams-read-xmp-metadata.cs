// Title: Initialize input
// Description: Initialize input and output streams, read XMP metadata, modify named values, and write EPS file.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-named-value/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-named-value/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.xmp.eps");
        string outputPath = "output_modified.eps";

        FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read);
        PsDocument document = new PsDocument(inputStream);
        try
        {
            XmpMetadata xmp = document.GetXmpMetadata();

            // Change an existing named value
            if (xmp.Contains("xmpTPg:MaxPageSize"))
                xmp.SetNamedValue("xmpTPg:MaxPageSize", "stDim:unit", new XmpValue("Inches"));
            else
                xmp.Add("xmpTPg:MaxPageSize", new XmpValue(""));

            // Add a new named value to the structure
            xmp.AddNamedValue("xmpTPg:MaxPageSize", "stDim:newKey", new XmpValue("NewValue"));

            using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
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
