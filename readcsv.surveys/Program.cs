using readcsv.surveys.Services;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace readcsv.surveys
{
    internal class Program
    {
        static void Main(string[] args)
        {


            try
            {
                //WebReviewService webReviewService = new WebReviewService(@"D:\\ITLA\\Materias\\Big Data\\data proyecto de opinones\\web_reviews.csv");
                //webReviewService.ReadWebReview();

                ClientService clientService = new ClientService(@"D:\\ITLA\\Materias\\Big Data\\data proyecto de opinones\\clients.csv");
                var clientes = clientService.GetClients();

                foreach (var cliente in clientes)
                {
                    Console.WriteLine($"ID: {cliente.IdCliente}, Name: {cliente.Nombre}, Email: {cliente.Email}");
                }
            }
            catch (ArgumentNullException aex)
            {
                Console.WriteLine($"Error: {aex.Message}");
            }
            catch (FileNotFoundException fex)
            {
                //Loggear el error y envirar un correo al admin
                Console.WriteLine($"Error: {fex.Message}");
            }
        }
    }
}
