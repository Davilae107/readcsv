using Microsoft.EntityFrameworkCore;
using readcsv.Context;
using readcsv.Models;

namespace readcsv.Services
{
    public class DataLoaderService
    {
        private readonly SalesAnalysisContext _context;

        public DataLoaderService(SalesAnalysisContext context)
        {
            _context = context;
        }

        public async Task<int> EnsureDataSourceExists(string nombre, string tipo, string? urlConexion = null)
        {
            try
            {
                var existingSource = await _context.DataSources
                    .FirstOrDefaultAsync(ds => ds.Nombre == nombre && ds.Tipo == tipo);

                if (existingSource != null)
                {
                    Console.WriteLine($"Fuente de datos '{nombre}' ya existe con ID {existingSource.ID_Fuente}");
                    return existingSource.ID_Fuente;
                }

                var dataSource = new DataSource
                {
                    Nombre = nombre,
                    Tipo = tipo,
                    URL_Conexion = urlConexion,
                    Fecha_Creacion = DateTime.Now,
                    Estado = true
                };

                _context.DataSources.Add(dataSource);
                await _context.SaveChangesAsync();

                Console.WriteLine($"Creada nueva fuente de datos '{nombre}' con ID {dataSource.ID_Fuente}");
                return dataSource.ID_Fuente;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creando fuente de datos: {ex.Message}");
                throw;
            }
        }

        public async Task<int> LoadCustomers(List<Customer> customers)
        {
            try
            {
                Console.WriteLine($"Iniciando carga de {customers.Count} clientes...");
                
                int loadedCount = 0;
                int batchSize = 1000;

                for (int i = 0; i < customers.Count; i += batchSize)
                {
                    var batch = customers.Skip(i).Take(batchSize).ToList();
                    
                    foreach (var customer in batch)
                    {
                        // Verificar si ya existe
                        var existingCustomer = await _context.Customers
                            .FirstOrDefaultAsync(c => c.Codigo_Cliente == customer.Codigo_Cliente);

                        if (existingCustomer == null)
                        {
                            _context.Customers.Add(customer);
                            loadedCount++;
                        }
                        else
                        {
                            Console.WriteLine($"Cliente con código {customer.Codigo_Cliente} ya existe, omitiendo...");
                        }
                    }

                    await _context.SaveChangesAsync();
                    Console.WriteLine($"Procesado lote {i / batchSize + 1}, clientes cargados hasta ahora: {loadedCount}");
                }

                Console.WriteLine($"Carga de clientes completada: {loadedCount} registros insertados");
                return loadedCount;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error cargando clientes: {ex.Message}");
                throw;
            }
        }

        public async Task<int> LoadProducts(List<Product> products)
        {
            try
            {
                Console.WriteLine($"Iniciando carga de {products.Count} productos...");
                
                int loadedCount = 0;
                int batchSize = 1000;

                for (int i = 0; i < products.Count; i += batchSize)
                {
                    var batch = products.Skip(i).Take(batchSize).ToList();
                    
                    foreach (var product in batch)
                    {
                        // Verificar si ya existe
                        var existingProduct = await _context.Products
                            .FirstOrDefaultAsync(p => p.Codigo_Producto == product.Codigo_Producto);

                        if (existingProduct == null)
                        {
                            _context.Products.Add(product);
                            loadedCount++;
                        }
                        else
                        {
                            Console.WriteLine($"Producto con código {product.Codigo_Producto} ya existe, omitiendo...");
                        }
                    }

                    await _context.SaveChangesAsync();
                    Console.WriteLine($"Procesado lote {i / batchSize + 1}, productos cargados hasta ahora: {loadedCount}");
                }

                Console.WriteLine($"Carga de productos completada: {loadedCount} registros insertados");
                return loadedCount;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error cargando productos: {ex.Message}");
                throw;
            }
        }

        public async Task<int> LoadInvoices(List<Invoice> invoices)
        {
            try
            {
                Console.WriteLine($"Iniciando carga de {invoices.Count} facturas...");
                
                int loadedCount = 0;
                int skippedCount = 0;
                int batchSize = 1000;

                for (int i = 0; i < invoices.Count; i += batchSize)
                {
                    var batch = invoices.Skip(i).Take(batchSize).ToList();
                    
                    foreach (var invoice in batch)
                    {
                        try
                        {
                            // Verificar si el cliente existe
                            var customerExists = await _context.Customers
                                .AnyAsync(c => c.Codigo_Cliente == invoice.ID_Cliente.ToString());

                            if (!customerExists)
                            {
                                Console.WriteLine($"Cliente {invoice.ID_Cliente} no existe para factura {invoice.Numero_Factura}, omitiendo...");
                                skippedCount++;
                                continue;
                            }

                            // Obtener el ID real del cliente
                            var customer = await _context.Customers
                                .FirstAsync(c => c.Codigo_Cliente == invoice.ID_Cliente.ToString());
                            
                            invoice.ID_Cliente = customer.ID_Cliente;

                            // Verificar si ya existe
                            var existingInvoice = await _context.Invoices
                                .FirstOrDefaultAsync(i => i.Numero_Factura == invoice.Numero_Factura);

                            if (existingInvoice == null)
                            {
                                _context.Invoices.Add(invoice);
                                loadedCount++;
                            }
                            else
                            {
                                Console.WriteLine($"Factura {invoice.Numero_Factura} ya existe, omitiendo...");
                                skippedCount++;
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error procesando factura {invoice.Numero_Factura}: {ex.Message}");
                            skippedCount++;
                        }
                    }

                    await _context.SaveChangesAsync();
                    Console.WriteLine($"Procesado lote {i / batchSize + 1}, facturas cargadas: {loadedCount}, omitidas: {skippedCount}");
                }

                Console.WriteLine($"Carga de facturas completada: {loadedCount} registros insertados, {skippedCount} omitidos");
                return loadedCount;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error cargando facturas: {ex.Message}");
                throw;
            }
        }

        public async Task<int> LoadSales(List<Sale> sales)
        {
            try
            {
                Console.WriteLine($"Iniciando carga de {sales.Count} ventas...");
                
                int loadedCount = 0;
                int skippedCount = 0;
                int batchSize = 1000;

                for (int i = 0; i < sales.Count; i += batchSize)
                {
                    var batch = sales.Skip(i).Take(batchSize).ToList();
                    
                    foreach (var sale in batch)
                    {
                        try
                        {
                            // Verificar si la factura existe
                            var invoice = await _context.Invoices
                                .FirstOrDefaultAsync(inv => inv.Numero_Factura == $"INV-{sale.ID_Factura:D8}");

                            if (invoice == null)
                            {
                                Console.WriteLine($"Factura INV-{sale.ID_Factura:D8} no existe para venta, omitiendo...");
                                skippedCount++;
                                continue;
                            }

                            // Verificar si el producto existe
                            var product = await _context.Products
                                .FirstOrDefaultAsync(p => p.Codigo_Producto == sale.ID_Producto.ToString());

                            if (product == null)
                            {
                                Console.WriteLine($"Producto {sale.ID_Producto} no existe para venta, omitiendo...");
                                skippedCount++;
                                continue;
                            }

                            // Actualizar IDs reales
                            sale.ID_Factura = invoice.ID_Factura;
                            sale.ID_Producto = product.ID_Producto;

                            _context.Sales.Add(sale);
                            loadedCount++;
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error procesando venta: {ex.Message}");
                            skippedCount++;
                        }
                    }

                    await _context.SaveChangesAsync();
                    Console.WriteLine($"Procesado lote {i / batchSize + 1}, ventas cargadas: {loadedCount}, omitidas: {skippedCount}");
                }

                // Actualizar totales de facturas
                await UpdateInvoiceTotals();

                Console.WriteLine($"Carga de ventas completada: {loadedCount} registros insertados, {skippedCount} omitidos");
                return loadedCount;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error cargando ventas: {ex.Message}");
                throw;
            }
        }

        private async Task UpdateInvoiceTotals()
        {
            try
            {
                Console.WriteLine("Actualizando totales de facturas...");

                var invoicesWithSales = await _context.Invoices
                    .Where(i => i.Sales.Any())
                    .Include(i => i.Sales)
                    .ToListAsync();

                foreach (var invoice in invoicesWithSales)
                {
                    var subtotal = invoice.Sales.Sum(s => s.Cantidad * s.Precio_Unitario);
                    var descuentos = invoice.Sales.Sum(s => s.Descuento_Linea);
                    
                    invoice.Subtotal = subtotal;
                    invoice.Descuentos = descuentos;
                    invoice.Impuestos = subtotal * 0.18m; // 18% ITBIS
                    invoice.Total_General = subtotal + invoice.Impuestos - descuentos;
                }

                await _context.SaveChangesAsync();
                Console.WriteLine($"Actualizados totales de {invoicesWithSales.Count} facturas");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error actualizando totales de facturas: {ex.Message}");
            }
        }

        public async Task<Dictionary<string, int>> GetLoadStatistics()
        {
            try
            {
                var stats = new Dictionary<string, int>
                {
                    ["DataSources"] = await _context.DataSources.CountAsync(),
                    ["Customers"] = await _context.Customers.CountAsync(),
                    ["Products"] = await _context.Products.CountAsync(),
                    ["Invoices"] = await _context.Invoices.CountAsync(),
                    ["Sales"] = await _context.Sales.CountAsync()
                };

                return stats;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error obteniendo estadísticas: {ex.Message}");
                return new Dictionary<string, int>();
            }
        }
    }
}