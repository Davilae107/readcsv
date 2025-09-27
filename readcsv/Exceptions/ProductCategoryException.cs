

namespace readcsv.Exceptions
{
    public class ProductCategoryException : Exception
    {
        public ProductCategoryException(string message) : base(message)
        {
            //Registre el error y envie la notificacion a la de TI.
            RegistrarError(message);
            EnviarNotificacion(message);
        }
        void RegistrarError(string message)
        {
            Console.WriteLine(message);
        }
        void EnviarNotificacion(string message)
        {
            Console.WriteLine(message);
        }

    }
}
