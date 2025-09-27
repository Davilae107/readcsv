using Microsoft.EntityFrameworkCore;
using readcsv.Context;
using readcsv.Services;

namespace readcsv.Pipeline
{
    public class SalesETLPipeline
    {
        private readonly CsvReaderService _csvReader;
        private readonly DataTransformationService _transformer;
        private readonly DataLoaderService _dataLoader;
        private readonly SalesAnalysisContext _context;

        public SalesETLPipeline(string connectionString)
        {
            _context = new SalesAnalysisContext(connectionString);
            _csvReader = new CsvReaderService();
            _transformer = new DataTransformationService();
            _dataLoader = new DataLoaderService(_context);
        }

        public async Task<bool> ExecuteETLProcess(string csvFolderPath)
        {
            try
            {
                Console.WriteLine("=".PadRight(60, '='));
                Console.WriteLine("INICIANDO PIPELINE ETL - SISTEMA DE ANÁLISIS DE VENTAS");
                Console.WriteLine("=".PadRight(60, '='));
                Console.WriteLine();

                // Verificar conexión a la base de datos
                if (!await TestDatabaseConnection())
                {
                    Console.WriteLine("Error: No se pudo conectar a la base de datos SalesAnalysisDB");
                    return false;
                }

                // Definir rutas de archivos
                var customersCsvPath = Path.Combine(csvFolderPath, "customers.csv");
                var productsCsvPath = Path.Combine(csvFolderPath, "products.csv");
                var ordersCsvPath = Path.Combine(csvFolderPath, "orders.csv");
                var orderDetailsCsvPath = Path.Combine(csvFolderPath, "order_details.csv");

                // Verificar que existan los archivos
                if (!ValidateFiles(customersCsvPath, productsCsvPath, ordersCsvPath, orderDetailsCsvPath))
                {
                    return false;
                }

                // FASE 1: EXTRACCIÓN
                Console.WriteLine("FASE 1: EXTRACCIÓN DE DATOS");
                Console.WriteLine("-".PadRight(40, '-'));

                var customersDto = _csvReader.ReadCustomers(customersCsvPath);
                var productsDto = _csvReader.ReadProducts(productsCsvPath);
                var ordersDto = _csvReader.ReadOrders(ordersCsvPath);
                var orderDetailsDto = _csvReader.ReadOrderDetails(orderDetailsCsvPath);

                Console.WriteLine($"✓ Extracción completada:");
                Console.WriteLine($"  - Clientes: {customersDto.Count}");
                Console.WriteLine($"  - Productos: {productsDto.Count}");
                Console.WriteLine($"  - Órdenes: {ordersDto.Count}");
                Console.WriteLine($"  - Detalles de órdenes: {orderDetailsDto.Count}");
                Console.WriteLine();

                // Crear fuente de datos
                var dataSourceId = await _dataLoader.EnsureDataSourceExists("CSV_Sales_Import", "CSV", csvFolderPath);

                // FASE 2: TRANSFORMACIÓN
                Console.WriteLine("FASE 2: TRANSFORMACIÓN Y LIMPIEZA DE DATOS");
                Console.WriteLine("-".PadRight(40, '-'));

                var customers = _transformer.TransformCustomers(customersDto, dataSourceId);
                var products = _transformer.TransformProducts(productsDto, dataSourceId);
                var invoices = _transformer.TransformOrders(ordersDto, dataSourceId);
                var sales = _transformer.TransformOrderDetails(orderDetailsDto, dataSourceId);

                Console.WriteLine($"✓ Transformación completada:");
                Console.WriteLine($"  - Clientes válidos: {customers.Count}");
                Console.WriteLine($"  - Productos válidos: {products.Count}");
                Console.WriteLine($"  - Facturas válidas: {invoices.Count}");
                Console.WriteLine($"  - Ventas válidas: {sales.Count}");
                Console.WriteLine();

                // FASE 3: CARGA
                Console.WriteLine("FASE 3: CARGA A BASE DE DATOS");
                Console.WriteLine("-".PadRight(40, '-'));

                // Cargar en orden de dependencias
                var customersLoaded = await _dataLoader.LoadCustomers(customers);
                Console.WriteLine($"✓ Clientes cargados: {customersLoaded}");

                var productsLoaded = await _dataLoader.LoadProducts(products);
                Console.WriteLine($"✓ Productos cargados: {productsLoaded}");

                var invoicesLoaded = await _dataLoader.LoadInvoices(invoices);
                Console.WriteLine($"✓ Facturas cargadas: {invoicesLoaded}");

                var salesLoaded = await _dataLoader.LoadSales(sales);
                Console.WriteLine($"✓ Ventas cargadas: {salesLoaded}");

                Console.WriteLine();

                // FASE 4: VALIDACIÓN Y ESTADÍSTICAS
                Console.WriteLine("FASE 4: VALIDACIÓN Y ESTADÍSTICAS FINALES");
                Console.WriteLine("-".PadRight(40, '-'));

                var statistics = await _dataLoader.GetLoadStatistics();
                
                Console.WriteLine("Registros totales en base de datos:");
                foreach (var stat in statistics)
                {
                    Console.WriteLine($"  - {stat.Key}: {stat.Value:N0}");
                }

                Console.WriteLine();
                Console.WriteLine("=".PadRight(60, '='));
                Console.WriteLine("PIPELINE ETL COMPLETADO EXITOSAMENTE");
                Console.WriteLine("=".PadRight(60, '='));

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR EN PIPELINE ETL: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                return false;
            }
            finally
            {
                await _context.DisposeAsync();
            }
        }

        private async Task<bool> TestDatabaseConnection()
        {
            try
            {
                Console.WriteLine("Verificando conexión a base de datos...");
                await _context.Database.CanConnectAsync();
                Console.WriteLine("✓ Conexión a SalesAnalysisDB exitosa");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Error de conexión: {ex.Message}");
                return false;
            }
        }

        private bool ValidateFiles(params string[] filePaths)
        {
            Console.WriteLine("Validando archivos CSV...");
            
            foreach (var filePath in filePaths)
            {
                if (!File.Exists(filePath))
                {
                    Console.WriteLine($"✗ Archivo no encontrado: {filePath}");
                    return false;
                }
                Console.WriteLine($"✓ Encontrado: {Path.GetFileName(filePath)}");
            }
            
            Console.WriteLine();
            return true;
        }

        public async Task GenerateDataReport()
        {
            try
            {
                Console.WriteLine();
                Console.WriteLine("REPORTE DE DATOS CARGADOS");
                Console.WriteLine("=".PadRight(50, '='));

                // Obtener estadísticas detalladas
                var statistics = await _dataLoader.GetLoadStatistics();

                foreach (var stat in statistics)
                {
                    Console.WriteLine($"{stat.Key.PadRight(15)}: {stat.Value:N0} registros");
                }

                Console.WriteLine();
                Console.WriteLine("CONSULTAS DE VERIFICACIÓN:");
                Console.WriteLine("-".PadRight(30, '-'));

                // Mostrar algunos registros de muestra
                await ShowSampleData();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error generando reporte: {ex.Message}");
            }
        }

        private async Task ShowSampleData()
        {
            try
            {
                // Clientes
                var sampleCustomers = await _context.Customers.Take(5).ToListAsync();
                Console.WriteLine($"Muestra de Clientes (primeros 5):");
                foreach (var customer in sampleCustomers)
                {
                    Console.WriteLine($"  ID: {customer.ID_Cliente}, Código: {customer.Codigo_Cliente}, Nombre: {customer.Nombre} {customer.Apellido}");
                }

                Console.WriteLine();

                // Productos
                var sampleProducts = await _context.Products.Take(5).ToListAsync();
                Console.WriteLine($"Muestra de Productos (primeros 5):");
                foreach (var product in sampleProducts)
                {
                    Console.WriteLine($"  ID: {product.ID_Producto}, Código: {product.Codigo_Producto}, Nombre: {product.Nombre}, Precio: ${product.Precio_Base:F2}");
                }

                Console.WriteLine();

                // Facturas con mayor total
                var topInvoices = await _context.Invoices
                    .OrderByDescending(i => i.Total_General)
                    .Take(5)
                    .ToListAsync();

                Console.WriteLine($"Top 5 Facturas por Monto:");
                foreach (var invoice in topInvoices)
                {
                    Console.WriteLine($"  {invoice.Numero_Factura}: ${invoice.Total_General:F2} - Estado: {invoice.Estado_Factura}");
                }

                Console.WriteLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error mostrando datos de muestra: {ex.Message}");
            }
        }
    }
}