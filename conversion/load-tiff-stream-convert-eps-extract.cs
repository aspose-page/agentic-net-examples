// Title: Load a TIFF stream
// Description: Load a TIFF stream, convert to EPS, extract XMP metadata, and save the metadata as an XML file.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, tiff, convert, metadata
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/get/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-namespace/
// Verified: compiled and executed successfully (evaluation)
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
        string tiffPath = Path.Combine("data", "sample.tif");
        string epsPath = "output.eps";
        string xmlPath = "metadata.xml";

        // Convert TIFF to EPS using streams
        using (FileStream tiffStream = new FileStream(tiffPath, FileMode.Open, FileAccess.Read))
        using (FileStream epsOutStream = new FileStream(epsPath, FileMode.Create, FileAccess.Write))
        {
            PsDocument.SaveImageAsEps(tiffStream, epsOutStream, new PsSaveOptions());
        }

        // Load the generated EPS and extract XMP metadata
        XmpMetadata xmp;
        using (FileStream epsInStream = new FileStream(epsPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument epsDoc = new PsDocument(epsInStream);
            xmp = epsDoc.GetXmpMetadata();
        }

        // Save metadata as simple XML
        XmlDocument xmlDoc = new XmlDocument();
        XmlElement root = xmlDoc.CreateElement("XmpMetadata");
        xmlDoc.AppendChild(root);

        foreach (string key in xmp.Keys)
        {
            XmpValue value = xmp[key];
            XmlElement entry = xmlDoc.CreateElement("Entry");
            entry.SetAttribute("Key", key);
            entry.InnerText = value?.ToString() ?? string.Empty;
            root.AppendChild(entry);
        }

        xmlDoc.Save(xmlPath);

        Console.WriteLine($"Saved EPS to {epsPath}");
        Console.WriteLine($"Saved metadata XML to {xmlPath}");
    }
}
