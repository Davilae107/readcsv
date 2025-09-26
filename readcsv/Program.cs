using CsvHelper;
using readcsv.Class;
using System.Globalization;

namespace readcsv
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            string rutaArchivo = @"D:\\ITLA\\Materias\\Big Data\\data proyecto de opinones\\products.csv";

            var products = LeerProductos(rutaArchivo); 
        }
        // Leer productos
        static IEnumerable<Product> LeerProductos(string rutaArchivo)
        {
            using var reader = new StreamReader(rutaArchivo);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

            var datos = csv.GetRecords<Product>().ToList();

            //foreach (var producto in csv.GetRecords<Product>())
            //{
            //    yield return producto;
            //}

            return datos;
        }

        static void LoadCategory()
        { 
        }

    }
}
