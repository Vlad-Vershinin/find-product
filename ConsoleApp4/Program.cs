using System.Diagnostics;

namespace ConsoleApp4;

public class Program
{
    static void Main(string[] args)
    {
        LoadProduts loadProduts = new LoadProduts();

        List<Product> products = new List<Product>();
        Stopwatch stopwatch = new Stopwatch();
        string productName = string.Empty;
        
        products = loadProduts.ReadProductsFromFile("products.txt");

        while (true)
        {
            stopwatch.Reset();
            while (true)
            {
                Console.WriteLine("Введите название товара: ");
                productName = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(productName))
                {
                    break;
                }
            }

            Console.Write("Выберите тип поиска\n1. Линейный\n2. Бинарный\n>>> ");
            int searchType = Convert.ToInt32(Console.ReadLine());

            if (searchType == 1)
            {
                stopwatch.Start();

                var result = products.Find(p => p.Name == productName);

                stopwatch.Stop();
                Console.WriteLine($"{result.Name}: {result.Price}");
                Console.WriteLine($"Поиск отработал за: {stopwatch.ElapsedMilliseconds} мс");
            }
            else if(searchType == 2)
            {
                var sortedList = products.OrderBy(p => p.Name).ToList();
                stopwatch.Start();

                int index = sortedList.BinarySearch(new Product { Name = productName },
                    Comparer<Product>.Create((p1, p2) => p1.Name.CompareTo(p2.Name)));

                stopwatch.Stop();

                if (index >= 0)
                {
                    Console.WriteLine($"{sortedList[index].Name}: {sortedList[index].Price}");
                }
                Console.WriteLine($"Поиск отработал за: {stopwatch.ElapsedMilliseconds} мс");
            }
            else
            {
                Console.WriteLine("Error");
            }
        }
    }
}
