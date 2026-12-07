using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.CUSubastarLibros_UIT
{
    public class DetailsSubasta_PO : PageObject
    {
        public DetailsSubasta_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        // Comprueba los datos generales de la subasta y el precio total
        public bool CheckSubastaDetail(
            string nombre,
            string apellido,
            string telefono,
            string precioSubasta,
            string fechaSubasta)
        {
            Thread.Sleep(500);

            for (int intento = 0; intento < 3; intento++)
            {
                try
                {
                    WaitForBeingVisible(By.Id("NombreApellidos"));

                    bool result = true;
                    result = result && _driver.FindElement(By.Id("NombreApellidos")).Text.Contains($"{nombre} {apellido}");
                    result = result && _driver.FindElement(By.Id("Teléfono")).Text.Contains(telefono);
                    result = result && _driver.FindElement(By.Id("PrecioSubasta")).Text.Contains(precioSubasta);
                    result = result && _driver.FindElement(By.Id("FechaSubasta")).Text.Contains(fechaSubasta);

                    return result;
                }
                catch (StaleElementReferenceException)
                {
                    Thread.Sleep(500);
                }
            }

            return false;
        }

        // Comprueba la tabla de libros subastados (Título, Autor, Descripción)
        public bool CheckListOfSubastaItems(List<string[]> expectedSubastaItems)
        {  
            for (int intento = 0; intento < 3; intento++)
            {
                try
                {
                    return CheckBodyTable(expectedSubastaItems, By.Id("LibrosSubastados"));
                }
                catch (StaleElementReferenceException)
                {
                    Thread.Sleep(500);
                }
            }

            return false;
        }

        // Comprueba el mensaje de error si el ID no existe o no está autorizado
        public bool CheckErrorSubasta(string expectedError)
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