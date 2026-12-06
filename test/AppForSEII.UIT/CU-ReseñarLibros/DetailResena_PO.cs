using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.CUResenarLibros_UIT
{
    public class DetailResena_PO : PageObject
    {
        public DetailResena_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }
        // Método para comprobar los datos generales de la reseña
      public bool CheckResenaDetail(string nombre, string apellidos, string telefono, string fechaResena)
        {
            WaitForBeingVisible(By.Id("Nombre"));
            //si algún atributo no coincide devuelve false
            if (!_driver.FindElement(By.Id("Nombre")).Text.Contains(nombre))
                return false;

            if (!_driver.FindElement(By.Id("Apellidos")).Text.Contains(apellidos))
                return false;

            if (!_driver.FindElement(By.Id("Telefono")).Text.Contains(telefono))
                return false;

            if (!_driver.FindElement(By.Id("FechaResena")).Text.Contains(fechaResena))
                return false;

            return true;
        }

        // Método para comprobar los libros reseñados
        public bool CheckListOfResenaItems(List<string[]> expectedResenaItems)
        {
            return CheckBodyTable(expectedResenaItems, By.Id("LibrosResenados"));
        }

      // Método para comprobar que la descripción de un libro está vacía.
      // Lo comprobamos por separado porque CheckBodyTable() añadía
      // un espacio adicional al concatenar una descripción vacía,
      // provocando que fallara la comparación con StartsWith().
        public bool CheckDescripcionVacia(string tituloLibro)
        {
            return _driver.FindElement(
                By.Id($"Descripcion_{tituloLibro}")).Text == "";
        }
    }
}