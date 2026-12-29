// Title: Stream for the EPS file
// Description: Open a FileStream for the EPS file, create PsDocument, and generate a formatted XML report of extracted metadata.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Source: https://docs.aspose.com/page/net/xmp-metadata/get/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-namespace/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Xml;
using System.Collections.Generic;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xmp.eps";
        string outputPath = "metadata_report.xml";

        FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read);
        try
        {
            PsDocument document = new PsDocument(inputStream);
            XmpMetadata xmp = document.GetXmpMetadata();

            XmlWriterSettings settings = new XmlWriterSettings { Indent = true };
            using (XmlWriter writer = XmlWriter.Create(outputPath, settings))
            {
                writer.WriteStartDocument();
                writer.WriteStartElement("Metadata");

                foreach (string key in xmp.Keys)
                {
                    writer.WriteStartElement("Entry");
                    writer.WriteAttributeString("key", key);

                    XmpValue value = xmp[key];

                    if (value.IsArray)
                    {
                        writer.WriteStartElement("Array");
                        foreach (XmpValue item in value.ToArray())
                        {
                            writer.WriteElementString("Item", item.ToStringValue());
                        }
                        writer.WriteEndElement(); // Array
                    }
                    else if (value.IsNamedValues)
                    {
                        writer.WriteStartElement("Structure");
                        foreach (KeyValuePair<string, XmpValue> kvp in value.ToDictionary())
                        {
                            writer.WriteStartElement("Field");
                            writer.WriteAttributeString("name", kvp.Key);
                            writer.WriteString(kvp.Value.ToStringValue());
                            writer.WriteEndElement(); // Field
                        }
                        writer.WriteEndElement(); // Structure
                    }
                    else
                    {
                        writer.WriteString(value.ToStringValue());
                    }

                    writer.WriteEndElement(); // Entry
                }

                writer.WriteEndElement(); // Metadata
                writer.WriteEndDocument();
            }

            Console.WriteLine($"Saved {outputPath}");
        }
        finally
        {
            inputStream.Close();
        }
    }
}
