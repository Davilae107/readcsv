using readcsv.DTOs;
using readcsv.Models;

namespace readcsv.Services
{
    public class DataTransformationService
    {
        public List<Customer> TransformCustomers(List<CustomerDto> customerDtos, int dataSourceId)
        {
            var customers = new List<Customer>();
            var seenCustomers = new HashSet<int>();

            foreach (var dto in customerDtos)
            {
                try
                {
                    // Eliminar duplicados
                    if (seenCustomers.Contains(dto.CustomerID))
                    {
                        Console.WriteLine($"Cliente duplicado encontrado: ID {dto.CustomerID}, omitiendo...");
                        continue;
                    }

                    // Validar datos obligatorios
                    if (string.IsNullOrWhiteSpace(dto.FirstName) || string.IsNullOrWhiteSpace(dto.LastName))
                    {
                        Console.WriteLine($"Cliente con ID {dto.CustomerID} tiene datos incompletos, omitiendo...");
                        continue;
                    }

                    var customer = new Customer
                    {
                        Codigo_Cliente = dto.CustomerID.ToString(),
                        Nombre = CleanString(dto.FirstName, 100),
                        Apellido = CleanString(dto.LastName, 100),
                        Email = ValidateEmail(dto.Email) ? CleanString(dto.Email, 150) : null,
                        Telefono = CleanString(dto.Phone, 20),
                        Ciudad = CleanString(dto.City, 100),
                        Pais = CleanString(dto.Country, 100),
                        Fecha_Registro = DateTime.Now,
                        ID_Fuente = dataSourceId
                    };

                    customers.Add(customer);
                    seenCustomers.Add(dto.CustomerID);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error procesando cliente ID {dto.CustomerID}: {ex.Message}");
                }
            }

            Console.WriteLine($"Transformados {customers.Count} clientes válidos de {customerDtos.Count} registros totales");
            return customers;
        }

        public List<Product> TransformProducts(List<ProductDto> productDtos, int dataSourceId)
        {
            var products = new List<Product>();
            var seenProducts = new HashSet<int>();

            foreach (var dto in productDtos)
            {
                try
                {
                    // Eliminar duplicados
                    if (seenProducts.Contains(dto.ProductID))
                    {
                        Console.WriteLine($"Producto duplicado encontrado: ID {dto.ProductID}, omitiendo...");
                        continue;
                    }

                    // Validar datos obligatorios
                    if (string.IsNullOrWhiteSpace(dto.ProductName) || dto.Price <= 0)
                    {
                        Console.WriteLine($"Producto con ID {dto.ProductID} tiene datos incompletos o precio inválido, omitiendo...");
                        continue;
                    }

                    var product = new Product
                    {
                        Codigo_Producto = dto.ProductID.ToString(),
                        Nombre = CleanString(dto.ProductName, 200),
                        Categoria = CleanString(dto.Category, 100),
                        Precio_Base = dto.Price,
                        Stock_Disponible = Math.Max(0, dto.Stock), // Asegurar que no sea negativo
                        Fecha_Creacion = DateTime.Now,
                        Estado = true,
                        ID_Fuente = dataSourceId
                    };

                    products.Add(product);
                    seenProducts.Add(dto.ProductID);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error procesando producto ID {dto.ProductID}: {ex.Message}");
                }
            }

            Console.WriteLine($"Transformados {products.Count} productos válidos de {productDtos.Count} registros totales");
            return products;
        }

        public List<Invoice> TransformOrders(List<OrderDto> orderDtos, int dataSourceId)
        {
            var invoices = new List<Invoice>();
            var seenOrders = new HashSet<int>();

            foreach (var dto in orderDtos)
            {
                try
                {
                    // Eliminar duplicados
                    if (seenOrders.Contains(dto.OrderID))
                    {
                        Console.WriteLine($"Orden duplicada encontrada: ID {dto.OrderID}, omitiendo...");
                        continue;
                    }

                    // Validar datos obligatorios
                    if (dto.CustomerID <= 0 || dto.OrderDate == default)
                    {
                        Console.WriteLine($"Orden con ID {dto.OrderID} tiene datos incompletos, omitiendo...");
                        continue;
                    }

                    // Validar que la fecha no sea futura
                    if (dto.OrderDate > DateTime.Now)
                    {
                        Console.WriteLine($"Orden con ID {dto.OrderID} tiene fecha futura, ajustando a fecha actual...");
                        dto.OrderDate = DateTime.Now;
                    }

                    var invoice = new Invoice
                    {
                        Numero_Factura = $"INV-{dto.OrderID:D8}",
                        ID_Cliente = dto.CustomerID,
                        Fecha_Factura = dto.OrderDate,
                        Estado_Factura = TranslateOrderStatus(dto.Status),
                        ID_Fuente = dataSourceId
                    };

                    invoices.Add(invoice);
                    seenOrders.Add(dto.OrderID);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error procesando orden ID {dto.OrderID}: {ex.Message}");
                }
            }

            Console.WriteLine($"Transformadas {invoices.Count} facturas válidas de {orderDtos.Count} registros totales");
            return invoices;
        }

        public List<Sale> TransformOrderDetails(List<OrderDetailDto> orderDetailDtos, int dataSourceId)
        {
            var sales = new List<Sale>();

            foreach (var dto in orderDetailDtos)
            {
                try
                {
                    // Validar datos obligatorios
                    if (dto.OrderID <= 0 || dto.ProductID <= 0 || dto.Quantity <= 0 || dto.TotalPrice <= 0)
                    {
                        Console.WriteLine($"Detalle de orden inválido: OrderID {dto.OrderID}, ProductID {dto.ProductID}, omitiendo...");
                        continue;
                    }

                    // Calcular precio unitario
                    var precioUnitario = dto.TotalPrice / dto.Quantity;

                    var sale = new Sale
                    {
                        ID_Factura = dto.OrderID,
                        ID_Producto = dto.ProductID,
                        Cantidad = dto.Quantity,
                        Precio_Unitario = precioUnitario,
                        Descuento_Linea = 0,
                        Fecha_Venta = DateTime.Now,
                        ID_Fuente = dataSourceId
                    };

                    sales.Add(sale);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error procesando detalle de orden: OrderID {dto.OrderID}, ProductID {dto.ProductID}: {ex.Message}");
                }
            }

            Console.WriteLine($"Transformadas {sales.Count} ventas válidas de {orderDetailDtos.Count} registros totales");
            return sales;
        }

        private string? CleanString(string? input, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(input))
                return null;

            var cleaned = input.Trim();
            if (cleaned.Length > maxLength)
                cleaned = cleaned.Substring(0, maxLength);

            return cleaned;
        }

        private bool ValidateEmail(string? email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private string TranslateOrderStatus(string status)
        {
            return status?.ToLower() switch
            {
                "shipped" => "Pagada",
                "delivered" => "Pagada",
                "cancelled" => "Anulada",
                "pending" => "Pendiente",
                _ => "Pendiente"
            };
        }
    }
}