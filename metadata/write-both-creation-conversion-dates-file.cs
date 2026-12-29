// Title: Write both creation
// Description: Write both creation and conversion dates from file history to separate XML elements.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-oxps-file/
// Source: https://docs.aspose.com/page/net/working-with-xm--metadata-in-eps/
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Xml.Linq;
using Aspose.Page.EPS;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        // Input file from the provided samples
        string inputPath = Path.Combine("data", "sample.tif");
        if (!File.Exists(inputPath))
            throw new FileNotFoundException($"Input file not found: {inputPath}");

        // Get file history dates
        FileInfo info = new FileInfo(inputPath);
        DateTime creationDate = info.CreationTimeUtc;
        DateTime conversionDate = info.LastWriteTimeUtc;

        // Build XML with separate elements
        XDocument doc = new XDocument(
            new XElement("FileHistory",
                new XElement("CreationDate", creationDate.ToString("o")),
                new XElement("ConversionDate", conversionDate.ToString("o"))
            )
        );

        // Save XML to current directory
        string outputPath = "filehistory.xml";
        doc.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
