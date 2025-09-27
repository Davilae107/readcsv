using readcsv.Pipeline;

namespace readcsv
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            try
            {
                Console.WriteLine("SISTEMA ETL - ANÁLISIS DE VENTAS");
                Console.WriteLine("Desarrollado para ITLA - Big Data");
                Console.WriteLine();

                // Configuración
                string csvFolderPath = @"C:\Users\Emilio\Desktop\itla\7mo cuatri\Big data\csv ventas";
                
                // Usar connection string con el servidor DAVILA
                string connectionString = "Server=DAVILA;Database=SalesAnalysisDB;Integrated Security=true;TrustServerCertificate=true";

                // Crear e ejecutar pipeline
                var pipeline = new SalesETLPipeline(connectionString);
                
                bool success = await pipeline.ExecuteETLProcess(csvFolderPath);

                if (success)
                {
                    // Generar reporte final
                    await pipeline.GenerateDataReport();
                    
                    Console.WriteLine();
                    Console.WriteLine("Proceso ETL completado exitosamente!");
                    Console.WriteLine("Puede revisar los datos en SQL Server Management Studio");
                    Console.WriteLine("Base de datos: SalesAnalysisDB");
                }
                else
                {
                    Console.WriteLine("El proceso ETL falló. Revise los errores anteriores.");
                }

                Console.WriteLine();
                Console.WriteLine("Presione cualquier tecla para salir...");
                Console.ReadKey();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fatal en la aplicación: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                Console.WriteLine();
                Console.WriteLine("Presione cualquier tecla para salir...");
                Console.ReadKey();
            }
        }
    }
}
