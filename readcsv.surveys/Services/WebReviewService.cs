
using CsvHelper;
using readcsv.surveys.Class;
namespace readcsv.surveys.Services
{
    public class WebReviewService
    {
        private readonly string _pathFile;

        public WebReviewService(string pathFile)
        {
            _pathFile = pathFile;
        }
        public void ReadWebReview()
        {

            try
            {
                if (File.Exists(_pathFile))
                {
                    using (var reader = new StreamReader(_pathFile))
                   
                    using (var csv = new CsvReader(reader, System.Globalization.CultureInfo.InvariantCulture))
                    {
                        var records = csv.GetRecords<WebReview>().ToList();

                        var query = from review in records
                                    where review.Rating >= 4
                                    select review;

                        foreach (var record in query)
                        {
                            Console.WriteLine($"IdReview: {record.IdReview}, IdCliente: {record.IdCliente}, IdProducto: {record.IdProducto}, Fecha: {record.Fecha}, Comentario: {record.Comentario}, Rating: {record.Rating}");
                        }
                    }

                }
                else
                {
                    throw new FileNotFoundException("El archivo no existe.", _pathFile);
                }
            }
            catch (Exception)
            {

                throw;
            }


        }
    }
}
