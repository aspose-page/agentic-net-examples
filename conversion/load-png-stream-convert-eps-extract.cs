// Title: Load a PNG stream
// Description: Load a PNG stream, convert to EPS, extract XMP metadata, and save the metadata as an XML file.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, png, convert, metadata
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/get/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-namespace/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Xml;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        string pngPath = Path.Combine("data", "sample.png");
        string epsPath = "output.eps";
        string xmlPath = "metadata.xml";

        // Convert PNG to EPS
        PsDocument.SaveImageAsEps(pngPath, epsPath, new PsSaveOptions());

        // Load EPS and extract XMP metadata
        var epsDoc = new PsDocument(epsPath);
        var xmp = epsDoc.GetXmpMetadata();

        // Save metadata to XML
        using (var writer = XmlWriter.Create(xmlPath, new XmlWriterSettings { Indent = true }))
        {
            writer.WriteStartDocument();
            writer.WriteStartElement("metadata");
            foreach (var key in xmp.Keys)
            {
                var value = xmp[key];
                string stringValue = value.ToStringValue();
                writer.WriteElementString(key.Replace(':', '_'), stringValue);
            }
            writer.WriteEndElement();
            writer.WriteEndDocument();
        }

        Console.WriteLine($"Saved {xmlPath}");
    }
}
