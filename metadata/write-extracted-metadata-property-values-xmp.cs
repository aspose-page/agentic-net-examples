// Title: Write extracted metadata property values from XMP XML to a plain text file
// Description: Write extracted metadata property values from XMP XML to a plain text file.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, xmp, text
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Source: https://docs.aspose.com/page/net/working-with-xm--metadata-in-eps/
// Source: https://docs.aspose.com/page/net/xmp-metadata/get/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        // Ensure data directory exists
        string dataDir = "data";
        Directory.CreateDirectory(dataDir);

        // Create a minimal EPS file if it does not exist
        string epsPath = Path.Combine(dataDir, "input.eps");
        if (!File.Exists(epsPath))
        {
            File.WriteAllText(epsPath, "%!PS-Adobe-3.0 EPSF-3.0\n%%BoundingBox: 0 0 100 100\n%%EndComments\n");
        }

        // Load EPS document
        PsDocument document = new PsDocument(epsPath);

        // Get XMP metadata (creates new if none)
        XmpMetadata xmp = document.GetXmpMetadata();

        // Write metadata to plain text file
        string outputPath = "metadata.txt";
        using (StreamWriter writer = new StreamWriter(outputPath))
        {
            foreach (string key in xmp.Keys)
            {
                var value = xmp[key];
                string valueString;

                if (value.IsArray)
                {
                    var items = value.ToArray();
                    List<string> parts = new List<string>();
                    foreach (var item in items)
                    {
                        parts.Add(item.ToStringValue());
                    }
                    valueString = string.Join(", ", parts);
                }
                else
                {
                    valueString = value.ToStringValue();
                }

                writer.WriteLine($"{key}: {valueString}");
            }
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
