

using Microsoft.Data.SqlClient;
using readcsv.Context;
using readcsv.Entities;
using readcsv.Exceptions;

namespace readcsv.Services
{
    public class ProductCategoryDataService
    {
        private readonly string _connString;

        public ProductCategoryDataService(string connString)
        {
            _connString = connString;
        }

        public void LoadData(List<Class.Product> productsList)
        {
            if (productsList is null)
                throw new ProductCategoryException("La lista de los productos no puede ser nula.");

            // Validaciones 

            try
            {
                var categories = productsList.Select(cd => cd.Categoría).Distinct().ToList();


                using (ProductContext context = new ProductContext(_connString))
                {

                    Categoria newCategory = null;
                    Producto newProduct = null;


                    var categorias = categories.Select(ca => new Entities.Categoria() { Nombre = ca });
                    context.Categorias.AddRange(categorias);
                    context.SaveChanges();



                    foreach (var product in productsList)
                    {
                        if (!context.Productos.Any(prod => prod.Nombre == product.Nombre))
                        {

                            var categoria = context.Categorias.FirstOrDefault(ca => ca.Nombre == product.Categoría.Trim());

                            newProduct = new Producto()
                            {
                                Nombre = product.Nombre,
                                CategoriaId = categoria.CategoriaId
                            };

                            context.Productos.Add(newProduct);

                        }
                    }



                    context.SaveChanges();

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }


    }
}
