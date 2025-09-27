using CsvHelper;
using readcsv.DTOs;
using System.Globalization;

namespace readcsv.Services
{
    public class CsvReaderService
    {
        public List<CustomerDto> ReadCustomers(string filePath)
        {
            try
            {
                using var reader = new StreamReader(filePath);
                using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
                
                var customers = csv.GetRecords<CustomerDto>().ToList();
                Console.WriteLine($"Leídos {customers.Count} clientes desde {filePath}");
                
                return customers;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al leer clientes: {ex.Message}");
                throw;
            }
        }

        public List<ProductDto> ReadProducts(string filePath)
        {
            try
            {
                using var reader = new StreamReader(filePath);
                using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
                
                var products = csv.GetRecords<ProductDto>().ToList();
                Console.WriteLine($"Leídos {products.Count} productos desde {filePath}");
                
                return products;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al leer productos: {ex.Message}");
                throw;
            }
        }

        public List<OrderDto> ReadOrders(string filePath)
        {
            try
            {
                using var reader = new StreamReader(filePath);
                using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
                
                var orders = csv.GetRecords<OrderDto>().ToList();
                Console.WriteLine($"Leídas {orders.Count} órdenes desde {filePath}");
                
                return orders;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al leer órdenes: {ex.Message}");
                throw;
            }
        }

        public List<OrderDetailDto> ReadOrderDetails(string filePath)
        {
            try
            {
                using var reader = new StreamReader(filePath);
                using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
                
                var orderDetails = csv.GetRecords<OrderDetailDto>().ToList();
                Console.WriteLine($"Leídos {orderDetails.Count} detalles de órdenes desde {filePath}");
                
                return orderDetails;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al leer detalles de órdenes: {ex.Message}");
                throw;
            }
        }
    }
}