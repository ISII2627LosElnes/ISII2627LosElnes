using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit.Abstractions;

namespace AppForSEII.UIT.SubastarLibros
{
    public class CreateSubasta_PO : PageObject
    {
        private readonly By _inputNombre = By.Id("Nombre");
        private readonly By _inputApellidos = By.Id("Apellidos");
        private readonly By _inputTelefono = By.Id("Telefono");
        private readonly By _selectMetodoPago = By.Id("MetodoPago");
        private readonly By _inputDescripcion = By.Id("Descripcion");
        private readonly By _botonSubmit = By.Id("Submit");
        private readonly By _botonModificarLibros = By.Id("ModificarLibros");
        private readonly By _tablaItems = By.Id("TableOfSubastaItems");
        private readonly By _validationError = By.Id("ValidationError");
        private readonly By _messageError = By.Id("MessageError");

        public CreateSubasta_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public void FillSubastaForm(string nombre, string apellidos, string telefono, string metodoPago, string descripcion = "")
        {
            WaitForBeingVisible(_inputNombre);

            var nombreEl = _driver.FindElement(_inputNombre);
            nombreEl.Clear();
            if (!string.IsNullOrEmpty(nombre))
                nombreEl.SendKeys(nombre);

            var apellidosEl = _driver.FindElement(_inputApellidos);
            apellidosEl.Clear();
            if (!string.IsNullOrEmpty(apellidos))
                apellidosEl.SendKeys(apellidos);

            var telefonoEl = _driver.FindElement(_inputTelefono);
            telefonoEl.Clear();
            if (!string.IsNullOrEmpty(telefono))
                telefonoEl.SendKeys(telefono);

            if (!string.IsNullOrEmpty(metodoPago))
            {
                var selectElement = new SelectElement(_driver.FindElement(_selectMetodoPago));
                selectElement.SelectByText(metodoPago);

                RellenarCamposMetodoPago(metodoPago);
            }

            var descripcionEl = _driver.FindElement(_inputDescripcion);
            descripcionEl.Clear();
            if (!string.IsNullOrEmpty(descripcion))
                descripcionEl.SendKeys(descripcion);
        }

        public void SetPrecioPuja(string tituloLibro, string precioPuja)
        {
            By inputPrecio = By.Id($"precio_{tituloLibro}");
            WaitForBeingVisible(inputPrecio);

            var precioEl = _driver.FindElement(inputPrecio);
            precioEl.Clear();
            if (!string.IsNullOrEmpty(precioPuja))
                precioEl.SendKeys(precioPuja);
        }

        public void RemoveSubastaItem(string tituloLibro)
        {
            By btnRemove = By.Id($"remove_{tituloLibro}");
            WaitForBeingClickable(btnRemove);
            _driver.FindElement(btnRemove).Click();
        }

        public void PressSubastarLibros()
        {
            WaitForBeingClickable(_botonSubmit);
            _driver.FindElement(_botonSubmit).Click();
        }

        public void ConfirmarDialogo()
        {
            PressOkModalDialog();
        }

        public void CancelarDialogo()
        {
            By btnCancel = By.Id("Button_DialogCancel");
            WaitForBeingClickable(btnCancel);
            _driver.FindElement(btnCancel).Click();

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(5));
            wait.Until(d => d.FindElements(btnCancel).Count == 0);
        }

        public void ModificarLibros()
        {
            WaitForBeingClickable(_botonModificarLibros);
            _driver.FindElement(_botonModificarLibros).Click();
        }

        public bool CheckListOfSubastaItems(List<string[]> expectedItems)
        {
            return CheckBodyTable(expectedItems, _tablaItems);
        }

        public bool CheckSubmitDisabled()
        {
            WaitForBeingVisible(_botonSubmit);
            return !_driver.FindElement(_botonSubmit).Enabled;
        }

        public bool CheckValidationError(string expectedError)
        {
            //WaitForBeingVisible(_validationError);
            //return _driver.FindElement(_validationError).Text.Contains(expectedError);
            WaitForBeingVisible(_validationError);
            var actualText = _driver.FindElement(_validationError).Text;
            _output.WriteLine($"ValidationError actual: '{actualText}' | Esperado: '{expectedError}'");
            return actualText.Contains(expectedError);
        }

        public bool CheckMessageError(string expectedError)
        {
            WaitForBeingVisible(_messageError);
            return _driver.FindElement(_messageError).Text.Contains(expectedError);
        }

        private void RellenarCamposMetodoPago(string metodoPago)
        {
            switch (metodoPago)
            {
                case "Visa":
                    WaitForBeingVisible(By.Id("NumeroTarjeta"));
                    _driver.FindElement(By.Id("NumeroTarjeta")).SendKeys("1234567890123456");
                    _driver.FindElement(By.Id("FechaCaducidad")).SendKeys("12" + Keys.ArrowRight + "2028");
                    break;

                case "GooglePay":
                    WaitForBeingVisible(By.Id("EmailGooglePay"));
                    _driver.FindElement(By.Id("EmailGooglePay")).SendKeys("gabriel@test.com");
                    break;

                case "PayPal":
                    WaitForBeingVisible(By.Id("TelefonoPayPal"));
                    _driver.FindElement(By.Id("TelefonoPayPal")).SendKeys("600000004");
                    break;
            }
        }
    }
}