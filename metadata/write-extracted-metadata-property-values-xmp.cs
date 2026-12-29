// Title: Write extracted metadata property values from XMP XML to a plain text file
// Description: Write extracted metadata property values from XMP XML to a plain text file.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, xmp, text
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Source: https://docs.aspose.com/page/net/working-with-xm--metadata-in-eps/
// Source: https://docs.aspose.com/page/net/xmp-metadata/get/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xmp.eps";
        string outputPath = "metadata.txt";

        using (var input = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            var eps = new PsDocument(input);
            var xmp = eps.GetXmpMetadata();

            using (var writer = new StreamWriter(outputPath))
            {
                foreach (string key in xmp.Keys)
                {
                    var value = xmp[key];
                    string valueStr;

                    if (value.IsArray)
                    {
                        var items = value.ToArray();
                        var parts = new System.Collections.Generic.List<string>();
                        foreach (var item in items)
                        {
                            parts.Add(item.ToStringValue());
                        }
                        valueStr = string.Join(", ", parts);
                    }
                    else if (value.IsNamedValues)
                    {
                        var dict = value.ToDictionary();
                        var parts = new System.Collections.Generic.List<string>();
                        foreach (var kv in dict)
                        {
                            parts.Add($"{kv.Key}={kv.Value.ToStringValue()}");
                        }
                        valueStr = string.Join("; ", parts);
                    }
                    else
                    {
                        valueStr = value.ToStringValue();
                    }

                    writer.WriteLine($"{key}: {valueStr}");
                }
            }
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
