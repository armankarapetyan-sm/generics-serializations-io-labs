using System.Xml.Serialization;

namespace Serialization.XmlSerialization;

class Program
{
    private static void Main()
    {
        string xmlDir = Path.Combine(AppContext.BaseDirectory, "data", "xml");
        string xmlPath = Path.Combine(xmlDir, "catalog.xml");

        FileStream? writeStream = null;
        FileStream? readStream = null;

        try
        {
            Directory.CreateDirectory(xmlDir);

            Catalog catalog = new Catalog
            {
                Items = new List<ProductItem>
                {
                    new ProductItem { Id = 101, Name = "Keyboard", Price = 45.5m, InStock = true },
                    new ProductItem { Id = 102, Name = "Mouse", Price = 18.0m, InStock = true },
                    new ProductItem { Id = 103, Name = "Webcam", Price = 70.0m, InStock = false }
                }
            };

            XmlSerializer serializer = new XmlSerializer(typeof(Catalog));

            writeStream = new FileStream(xmlPath, FileMode.Create, FileAccess.Write, FileShare.None);
            serializer.Serialize(writeStream, catalog);
            writeStream.Flush();
            writeStream.Dispose();
            writeStream = null;

            readStream = new FileStream(xmlPath, FileMode.Open, FileAccess.Read, FileShare.Read);
            Catalog restored = (Catalog)serializer.Deserialize(readStream)!;

            foreach (ProductItem item in restored.Items)
            {
                Console.WriteLine($"{item.Id} | {item.Name} | {item.Price} | {item.InStock}");
            }

            bool pass = restored.Items.Count == catalog.Items.Count;
            Console.WriteLine(pass ? "PASS" : "FAIL");
        }
        catch (IOException ex)
        {
            Console.Error.WriteLine("I/O error: " + ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.Error.WriteLine("Access error: " + ex.Message);
        }
        finally
        {
            if (readStream != null)
                readStream.Dispose();
            if (writeStream != null)
                writeStream.Dispose();
        }
    }
}

[XmlRoot("catalog")]
public class Catalog
{
    [XmlElement("item")] public List<ProductItem> Items { get; set; } = new List<ProductItem>();
}

public class ProductItem
{
    [XmlAttribute("id")] public int Id { get; set; }

    [XmlElement("name")] public string Name { get; set; } = "";

    [XmlElement("price")] public decimal Price { get; set; }

    [XmlElement("inStock")] public bool InStock { get; set; }
}