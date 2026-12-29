// Title: Create PsSaveOptions with default values
// Description: Create PsSaveOptions with default values, apply rotation, set current paint to red, fill rectangle, close page, and save document.
// Category: Transformations
// Tags: aspose-page, dotnet, csharp, transformations, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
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
        using (var outStream = new FileStream(outputPath, FileMode.Create))
        {
            var options = new PsSaveOptions();
            var document = new PsDocument(outStream, options);
            document.Rotate(45);
            document.SetPaint(new SolidBrush(Color.Red));
            document.FillRect(100, 100, 200, 150);
            document.ClosePage();
            document.Save();
        }
        Console.WriteLine($"Saved {outputPath}");
    }
}
