
using CsvHelper;
using readcsv.surveys.Class;
namespace readcsv.surveys.Services
{
    public class SuveryService
    {
        public void readSurvey(string filePath)
        {
            // Lógica para leer el archivo CSV y procesar las encuestas

            using var reader = new StreamReader(filePath);

            using var csv = new CsvReader(reader, System.Globalization.CultureInfo.InvariantCulture);

            var surveys = csv.GetRecords<Survey>().ToList();

            var query = from survey in surveys
                        where survey.PuntajeSatisfacción >= 4 && survey.Clasificación == "Positiva"
                        select survey;


            foreach (var survey in query)
            {
                Console.WriteLine($"ID: {survey.IdOpinion}, Cliente: {survey.IdCliente}, Producto: {survey.IdProducto}, Fecha: {survey.Fecha}, Comentario: {survey.Comentario}, Clasificación: {survey.Clasificación}, Puntaje: {survey.PuntajeSatisfacción}, Fuente: {survey.Fuente}");
            }
        }
    }
}
