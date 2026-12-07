using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.CUReponerLibros_UIT
{
    public class DetailsReposicion_PO : PageObject
    {
        public DetailsReposicion_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        // Comprueba los datos generales de la reposición y el precio total
        public bool CheckReposicionDetail(
            string nombre,
            string apellido,
            string telefono,
            string metodoPago,
            string fechaReposicion,
            string precioTotal)
        {
            WaitForBeingVisible(By.Id("NameSurname"));

            bool result = true;
            result = result && _driver.FindElement(By.Id("NameSurname")).Text.Contains($"{nombre} {apellido}");
            result = result && _driver.FindElement(By.Id("Telefono")).Text.Contains(telefono);
            result = result && _driver.FindElement(By.Id("MetodoPago")).Text.Contains(metodoPago);
            result = result && _driver.FindElement(By.Id("FechaReposicion")).Text.Contains(fechaReposicion);
            result = result && _driver.FindElement(By.Id("PrecioTotal")).Text.Contains(precioTotal);

            return result;
        }

        // Comprueba la tabla de libros repuestos (Título, Autor, Cantidad)
        public bool CheckListOfReposicionItems(List<string[]> expectedReposicionItems)
        {
            return CheckBodyTable(expectedReposicionItems, By.Id("LibrosRepuestos"));
        }

        // Comprueba el mensaje de error si el ID no existe o no está autorizado
        public bool CheckErrorReposicion(string expectedError)
        {
            try
            {
                var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
                wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException), typeof(NoSuchElementException));
                return wait.Until(d => d.FindElement(By.TagName("body")).Text.Contains(expectedError));
            }
            catch (WebDriverTimeoutException)
            {
                _output.WriteLine($"URL actual: {_driver.Url}");
                _output.WriteLine($"Texto en pantalla: {_driver.FindElement(By.TagName("body")).Text}");
                return false;
            }
        }
    }
}