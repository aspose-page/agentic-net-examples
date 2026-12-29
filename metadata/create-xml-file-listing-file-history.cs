// Title: Create an XML file listing file history events in chronological order from extracted metad
// Description: Create an XML file listing file history events in chronological order from extracted metadata.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/working-with-xm--metadata-in-eps/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-namespace/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Collections.Generic;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;
using System.Xml.Linq;

class Program
{
    static void Main()
    {
        // Input EPS file
        string inputPath = Path.Combine("data", "sample.eps");
        // Output XML file
        string outputPath = "history.xml";

        // Load EPS document
        PsDocument psDoc = new PsDocument(inputPath);

        // Get XMP metadata
        XmpMetadata xmp = psDoc.GetXmpMetadata();

        // Collect history events
        var events = new List<(DateTime date, string xml)>();

        foreach (string key in xmp.Keys)
        {
            if (key.IndexOf("History", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                XmpValue val = xmp[key];
                // Single value
                if (val != null)
                {
                    AddEvent(val, events);
                }

                // If the value is an array, also process its items
                try
                {
                    XmpValue[] arr = val?.ToArray();
                    if (arr != null)
                    {
                        foreach (var item in arr)
                        {
                            AddEvent(item, events);
                        }
                    }
                }
                catch
                {
                    // Ignore if ToArray not supported for this value
                }
            }
        }

        // Sort events chronologically
        events.Sort((a, b) => a.date.CompareTo(b.date));

        // Build XML document
        XElement root = new XElement("History");
        foreach (var ev in events)
        {
            root.Add(XElement.Parse(ev.xml));
        }
        XDocument doc = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), root);
        doc.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }

    static void AddEvent(XmpValue value, List<(DateTime date, string xml)> list)
    {
        if (value == null) return;

        string text = "";
        try
        {
            text = value.ToStringValue();
        }
        catch
        {
            text = value.ToString();
        }

        // Attempt to extract a date from the text
        DateTime date = DateTime.MaxValue;
        if (DateTime.TryParse(text, out DateTime parsed))
        {
            date = parsed;
        }

        // Create simple XML representation
        string xml = $"<Event>{System.Security.SecurityElement.Escape(text)}</Event>";
        list.Add((date, xml));
    }
}
