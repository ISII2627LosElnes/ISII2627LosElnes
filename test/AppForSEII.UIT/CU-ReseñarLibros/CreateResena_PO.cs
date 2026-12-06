using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.CUResenarLibros_UIT
{
    public class CreateResena_PO : PageObject
    {
        private By _nombreBy = By.Id("NameSurname");
        public CreateResena_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        //Método para comprobar que la tabla de items de la reseña contiene los elementos esperados
        public bool CheckListOfResenaItems(List<string[]> expectedResenaItems)
        {
            return CheckBodyTable(expectedResenaItems, By.Id("TableOfResenaItems"));
        }   

        // Método para comprobar que la calificación media del libro está comprendida entre 0 y 5,
        //añadida por el mismo motivo que en el select
        public bool CheckCalificacionMedia(string titulo)
        {
            WaitForBeingVisible(By.Id($"CalificacionMedia_{titulo}"));

            string calificacionMedia = _driver.FindElement(
                By.Id($"CalificacionMedia_{titulo}")).Text;

            bool esNumero = decimal.TryParse(
                calificacionMedia.Replace(',', '.'),
                System.Globalization.NumberStyles.AllowDecimalPoint,
                System.Globalization.CultureInfo.InvariantCulture,
                out decimal calificacion);

            return esNumero && calificacion >= 0 && calificacion <= 5;
        }

        //Método para rellenar la información de la reseña
        public void FillInResenaInfo(string nombre, string apellidos, string direccion, string telefono, string tituloResena)
        {
            WaitForBeingVisible(By.Id("Nombre"));

            _driver.FindElement(By.Id("Nombre")).SendKeys(nombre);
            _driver.FindElement(By.Id("Apellidos")).SendKeys(apellidos);
            _driver.FindElement(By.Id("Direccion")).SendKeys(direccion);
            _driver.FindElement(By.Id("Telefono")).SendKeys(telefono);
            _driver.FindElement(By.Id("TituloResena")).SendKeys(tituloResena);
        }

        //Método para rellenar la informacion de la reseñaitem (calificacion y descripcion)
        public void FillInResenaItem(int libroId, string calificacion, string descripcion)
        {
            WaitForBeingVisible(By.Id($"Calificacion_{libroId}"));

            //porque es desplegable, hay que hacer un selectelement
            SelectElement selectElement = new SelectElement(_driver.FindElement(By.Id($"Calificacion_{libroId}")));
            selectElement.SelectByText(calificacion);
            _driver.FindElement(By.Id($"Descripcion_{libroId}")).SendKeys(descripcion);
        }

        //Método para pulsar el boton de publicar reseña
        public void PressPublicarResena()
        {
            _driver.FindElement(By.Id("Submit")).Click();
        }

        //Método para eliminar libro
        public void RemoveLibro(int libroId)
        {
            WaitForBeingClickable(By.Id($"Eliminar_{libroId}"));
            _driver.FindElement(By.Id($"Eliminar_{libroId}")).Click();
        }

        //Método para comprobar si el error es el esperado
        public bool CheckValidationError(string expectedError)
        {
            return _driver.PageSource.Contains(expectedError);
        }

        //Método para darle al boton de modificar libros
        public void ModifyLibros()
        {
             WaitForBeingClickable(By.Id("ModifyLibros"));
            _driver.FindElement(By.Id("ModifyLibros")).Click();
        }

        //Métodos para comprobar que los datos del formulario mantienen los valores después del create, (uno para los datos generales y otro para cada libro)
        public bool CheckResenaInfo(string nombre, string apellidos, string direccion, string telefono, string tituloResena)
        {
            WaitForBeingVisible(By.Id("Nombre"));

            return _driver.FindElement(By.Id("Nombre")).GetAttribute("value") == nombre
                && _driver.FindElement(By.Id("Apellidos")).GetAttribute("value") == apellidos
                && _driver.FindElement(By.Id("Direccion")).GetAttribute("value") == direccion
                && _driver.FindElement(By.Id("Telefono")).GetAttribute("value") == telefono
                && _driver.FindElement(By.Id("TituloResena")).GetAttribute("value") == tituloResena;
        }

        public bool CheckResenaItem(int libroId, string calificacion, string descripcion)
        {
            WaitForBeingVisible(By.Id($"Calificacion_{libroId}"));
            SelectElement selectElement = new SelectElement(_driver.FindElement(By.Id($"Calificacion_{libroId}")));

            return _driver.FindElement(By.Id($"Descripcion_{libroId}")).GetAttribute("value") == descripcion
            && selectElement.SelectedOption.Text == calificacion;

        }

    }
}