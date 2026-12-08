using AppForSEII.UIT.Shared;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.CUReponerLibros_UIT
{
    public class CreateReposicion_PO : PageObject
    {
        private By _nombreBy = By.Id("Nombre");
        private By _apellidoBy = By.Id("Apellido");
        private By _telefonoBy = By.Id("Telefono");
        private By _metodoPagoBy = By.Id("MetodoPago");
        private By _comentarioBy = By.Id("Comentario");
        private By _submitBy = By.Id("Submit");
        private By _modifyLibrosBy = By.Id("ModifyLibros");
        private By _tableOfItemsBy = By.Id("TableOfReposicionItems");
        private By _dialogOkBy = By.Id("Button_DialogOK");

        public CreateReposicion_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public bool CheckListOfReposicionItems(List<string[]> expectedReposicionItems)
        {
            return CheckBodyTable(expectedReposicionItems, _tableOfItemsBy);
        }

        public void FillInReposicionInfo(
            string nombre,
            string apellido,
            string telefono,
            string metodoPago,
            string comentario)
        {
            WaitForBeingVisible(_nombreBy);

            var inputNombre = _driver.FindElement(_nombreBy);
            inputNombre.Clear();
            inputNombre.SendKeys(nombre);

            var inputApellido = _driver.FindElement(_apellidoBy);
            inputApellido.Clear();
            inputApellido.SendKeys(apellido);

            var inputTelefono = _driver.FindElement(_telefonoBy);
            inputTelefono.Clear();
            inputTelefono.SendKeys(telefono);

            SelectElement selectMetodoPago = new SelectElement(_driver.FindElement(_metodoPagoBy));
            if (string.IsNullOrEmpty(metodoPago))
            {
                selectMetodoPago.SelectByValue("0");
            }
            else
            {
                selectMetodoPago.SelectByText(metodoPago);
            }
            Thread.Sleep(200);

            var inputComentario = _driver.FindElement(_comentarioBy);
            inputComentario.Clear();
            inputComentario.SendKeys(comentario);
        }

        public void FillInReposicionItem(string tituloLibro, string cantidad)
        {
            var locator = By.Id($"cantidad_{tituloLibro}");
            WaitForBeingVisible(locator);

            var inputCantidad = _driver.FindElement(locator);
            inputCantidad.SendKeys(Keys.Control + "a");
            inputCantidad.SendKeys(Keys.Backspace);
            inputCantidad.SendKeys(cantidad);
            inputCantidad.SendKeys(Keys.Tab);
            Thread.Sleep(300);
        }

        public void PressReponerLibros()
        {
            WaitForBeingClickable(_submitBy);
            _driver.FindElement(_submitBy).Click();
            Thread.Sleep(500);
        }

        public void PressConfirmDialog()
        {
            WaitForBeingClickable(_dialogOkBy);
            _driver.FindElement(_dialogOkBy).Click();
            Thread.Sleep(1500);
        }

        public void ModifyLibros()
        {
            WaitForBeingClickable(_modifyLibrosBy);
            _driver.FindElement(_modifyLibrosBy).Click();
            Thread.Sleep(1000);
        }

        public bool CheckValidationError(string expectedError)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException), typeof(NoSuchElementException));
            return wait.Until(d => d.FindElement(By.TagName("body")).Text.Contains(expectedError));
        }

        public bool CheckReposicionInfo(
            string nombre,
            string apellido,
            string telefono,
            string metodoPago,
            string comentario)
        {
            WaitForBeingVisible(_nombreBy);
            SelectElement selectMetodoPago = new SelectElement(_driver.FindElement(_metodoPagoBy));

            return _driver.FindElement(_nombreBy).GetAttribute("value") == nombre
                && _driver.FindElement(_apellidoBy).GetAttribute("value") == apellido
                && _driver.FindElement(_telefonoBy).GetAttribute("value") == telefono
                && selectMetodoPago.SelectedOption.Text == metodoPago
                && _driver.FindElement(_comentarioBy).GetAttribute("value") == comentario;
        }
    }
}