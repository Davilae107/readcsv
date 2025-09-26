using CsvHelper;
using readcsv.surveys.Class;

namespace readcsv.surveys.Services
{
    public class ClientService
    {
        private readonly string _filePath;
        public ClientService(string filePath)
        {
            _filePath = filePath;
        }
        public List<Client> GetClients()
        {
            List<Client> clients = new List<Client>();

            if (string.IsNullOrEmpty(_filePath))
                throw new ArgumentNullException(nameof(_filePath), "File path cannot be null.");

            if (!File.Exists(_filePath))
                throw new FileNotFoundException($"The file at path {_filePath} was not found.");

            try
            {
                using var reader = new StreamReader(_filePath);
                using var csv = new CsvReader(reader, System.Globalization.CultureInfo.InvariantCulture);
                var records = csv.GetRecords<Client>().ToList();

                
            }
            catch (Exception)
            {
                Console.WriteLine("An error occurred while reading the CSV file.");
            }

            return clients;
        }
    }
}
