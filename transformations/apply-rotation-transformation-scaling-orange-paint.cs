// Title: Apply rotation transformation
// Description: Apply rotation transformation, then scaling, set orange paint, fill rectangle, restore graphics state, close page, and save document.
// Category: Transformations
// Tags: aspose-page, dotnet, csharp, transformations, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";
        PsSaveOptions saveOptions = new PsSaveOptions();

        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsDocument document = new PsDocument(outStream, saveOptions, false);
            document.OpenPage(500, 500);

            document.WriteGraphicsSave();

            document.Rotate(45);
            document.Scale(0.5f, 0.75f);

            document.SetPaint(new SolidBrush(Color.Orange));
            document.FillRect(100, 100, 200, 150);

            document.WriteGraphicsRestore();

            document.ClosePage();

            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
