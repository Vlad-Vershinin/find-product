namespace ConsoleApp4;

public class LoadProduts
{
    public List<Product> ReadProductsFromFile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Файл {filePath} не найден");
        }

        var products = new List<Product>();

        foreach (string line in File.ReadLines(filePath))
        {
            string[] parts = line.Split(';');

            if (parts.Length != 2)
            {
                Console.WriteLine($"Некорректный формат строки: {line}");
                continue;
            }

            string name = parts[0].Trim();

            if (int.TryParse(parts[1].Trim(), out int price))
            {
                products.Add(new Product { Name = name, Price = price });
            }
        }

        return products;
    }
}
