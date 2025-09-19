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
                WebReviewService webReviewService = new WebReviewService(@"D:\\ITLA\\Materias\\Big Data\\data proyecto de opinones\\web_reviews.csv");
                webReviewService.ReadWebReview();
            }
            catch (FileNotFoundException fex)
            {

               Console.WriteLine($"Error: {fex.Message}");
            }
        }
    }
}
