using CsvHelper;
using readcsv.Class;
using readcsv.Services;
using System.Globalization;

namespace readcsv
{
    internal class Program
    {
        static void Main(string[] args)
        {
         
            string rutaArchivo = @"D:\\ITLA\\Materias\\Big Data\\data proyecto de opinones\\products.csv";
            string connstring = System.Configuration.ConfigurationManager.ConnectionStrings["productConnString"].ConnectionString;

            var products = LeerProductos(rutaArchivo);

            ProductCategoryDataService productCategoryDataService = new ProductCategoryDataService(connstring);
           
            productCategoryDataService.LoadData(products);
        }
        // Leer productos
        static List<Product> LeerProductos(string rutaArchivo)
        {
            using var reader = new StreamReader(rutaArchivo);

            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

            var datos = csv.GetRecords<Product>().ToList();

            return datos;
        }

     

    }
}
