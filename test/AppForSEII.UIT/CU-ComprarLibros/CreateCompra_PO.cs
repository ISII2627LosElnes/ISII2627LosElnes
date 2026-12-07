using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.ComprarLibros
{
    public class CreateCompra_PO : PageObject
    {
        public CreateCompra_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        private By _nombreBy = By.Id("Nombre");
        private By _apellidosBy = By.Id("Apellidos");
        private By _direccionBy = By.Id("Direccion");
        private By _telefonoBy = By.Id("Telefono");
        private By _codigoDescuentoBy = By.Id("CodigoDescuento");
        private By _metodoPagoBy = By.Id("MetodoPago");
        private By _precioTotalBy = By.Id("PrecioTotal");
        private By _tablaCompraBy = By.Id("TableOfCompraItems");
        private By _modifyLibrosBy = By.Id("ModifyLibros");
        private By _submitBy = By.Id("Submit");
        private By _compraSinLibrosBy = By.Id("CompraSinLibros");
        private By _resumenValidacionesBy = By.Id("ResumenValidacionesCompra");

        private By _numeroTarjetaBy = By.Id("NumeroTarjeta");
        private By _fechaCaducidadBy = By.Id("FechaCaducidad");
        private By _correoGooglePayBy = By.Id("CorreoGooglePay");
        private By _telefonoPayPalBy = By.Id("TelefonoPayPal");

        private By _modalBy = By.Id("DialogOKSaveDelete");
        private By _cancelarModalBy = By.Id("Button_DialogCancel");

        private By CantidadBy(int libroId) => By.Id($"cantidad_{libroId}");
        private By EliminarLibroBy(int libroId) => By.Id($"Eliminar_{libroId}");
        private By LibroDataBy(string titulo) => By.Id($"LibroData_{titulo}");


        // Esperamos a que se cargue la vista y los datos del cliente.
        public void WaitForCreateCompra()
        {
            WaitForBeingVisible(_tablaCompraBy);
            WaitForBeingVisible(_nombreBy);
            WaitForBeingClickable(_submitBy);
        }


        // Introducimos un valor en un campo del formulario.
        private void InputText(By locator, string value)
        {
            WaitForBeingVisible(locator);

            var element = _driver.FindElement(locator);

            element.Click();
            element.SendKeys(Keys.Control + "a");
            element.SendKeys(Keys.Backspace);

            if (!string.IsNullOrEmpty(value))
                element.SendKeys(value);

            element.SendKeys(Keys.Tab);
        }


        // Recuperamos el identificador de un libro a partir de su título.
        public int GetLibroId(string titulo)
        {
            WaitForBeingVisible(LibroDataBy(titulo));

            var fila = _driver.FindElement(LibroDataBy(titulo));

            var botonEliminar = fila.FindElement(By.CssSelector("button[id^='Eliminar_']"));

            return int.Parse(botonEliminar.GetAttribute("id").Replace("Eliminar_", ""));
        }


        // Modificamos la cantidad de un libro seleccionado.
        public void ModifyCantidad(int libroId, int cantidad)
        {
            InputText(CantidadBy(libroId), cantidad.ToString());

            Thread.Sleep(1000);
        }


        // Eliminamos un libro de la compra.
        public void RemoveLibro(int libroId)
        {
            WaitForBeingClickable(EliminarLibroBy(libroId));

            _driver.FindElement(EliminarLibroBy(libroId)).Click();

            Thread.Sleep(1000);
        }


        // Introducimos los datos necesarios para realizar la compra.
        public void FillCompraForm(string direccion, string telefono, string codigoDescuento, string metodoPago)
        {
            InputText(_direccionBy, direccion);
            InputText(_telefonoBy, telefono);
            InputText(_codigoDescuentoBy, codigoDescuento);

            SelectMetodoPago(metodoPago);
        }


        // Seleccionamos el método de pago por su valor.
        public void SelectMetodoPago(string metodoPago)
        {
            WaitForBeingClickable(_metodoPagoBy);

            var select = new SelectElement(_driver.FindElement(_metodoPagoBy));

            select.SelectByValue(metodoPago);

            Thread.Sleep(1000);
        }


        // Comprobamos los datos del cliente recuperados automáticamente.
        public bool CheckCustomerData(string nombre, string apellidos)
        {
            WaitForBeingVisible(_nombreBy);

            return _driver.FindElement(_nombreBy).GetAttribute("value") == nombre
                && _driver.FindElement(_apellidosBy).GetAttribute("value") == apellidos;
        }


        // Comprobamos que se mantienen los datos introducidos en el formulario.
        public bool CheckFormData(string direccion, string telefono, string codigoDescuento, string metodoPago)
        {
            WaitForBeingVisible(_direccionBy);

            return _driver.FindElement(_direccionBy).GetAttribute("value") == direccion
                && _driver.FindElement(_telefonoBy).GetAttribute("value") == telefono
                && _driver.FindElement(_codigoDescuentoBy).GetAttribute("value") == codigoDescuento
                && _driver.FindElement(_metodoPagoBy).GetAttribute("value") == metodoPago;
        }


        // Comprobamos la cantidad seleccionada para un libro.
        public bool CheckCantidad(int libroId, int cantidadEsperada)
        {
            WaitForBeingVisible(CantidadBy(libroId));

            return _driver.FindElement(CantidadBy(libroId)).GetAttribute("value") == cantidadEsperada.ToString();
        }


        // Comprobamos que los libros seleccionados coinciden con los esperados.
        // La cantidad se obtiene del valor del InputNumber y no del texto de la fila.
        public bool CheckListOfLibrosComprados(List<string[]> expectedLibros)
        {
            WaitForBeingVisible(_tablaCompraBy);

            var actualRows = _driver.FindElement(_tablaCompraBy)
                .FindElement(By.TagName("tbody"))
                .FindElements(By.TagName("tr"));

            if (actualRows.Count != expectedLibros.Count)
            {
                _output.WriteLine($"Número de libros esperado: {expectedLibros.Count}");
                _output.WriteLine($"Número de libros obtenido: {actualRows.Count}");

                return false;
            }

            bool result = true;

            for (int i = 0; i < expectedLibros.Count; i++)
            {
                var cells = actualRows[i].FindElements(By.TagName("td"));

                var actualLibro = new string[]
                {
                    cells[0].Text,
                    cells[1].Text,
                    cells[2].Text,
                    cells[3].Text,
                    cells[4].FindElement(By.TagName("input")).GetAttribute("value")
                };

                if (!actualLibro.SequenceEqual(expectedLibros[i]))
                {
                    _output.WriteLine($"Libro esperado: {string.Join(" | ", expectedLibros[i])}");
                    _output.WriteLine($"Libro obtenido: {string.Join(" | ", actualLibro)}");

                    result = false;
                }
            }

            return result;
        }


        // Comprobamos el precio total de la compra.
        public bool CheckPrecioTotal(string precioEsperado)
        {
            WaitForBeingVisible(_precioTotalBy);

            return _driver.FindElement(_precioTotalBy).Text.Trim() == precioEsperado;
        }


        // Comprobamos que un libro ha sido eliminado de la compra.
        public bool CheckLibroEliminado(string titulo)
        {
            return !_driver.FindElements(LibroDataBy(titulo)).Any(e => e.Displayed);
        }


        // Comprobamos que no quedan libros seleccionados.
        public bool CheckCompraVacia()
        {
            WaitForBeingVisible(_compraSinLibrosBy);

            var filas = _driver.FindElement(_tablaCompraBy)
                .FindElement(By.TagName("tbody"))
                .FindElements(By.TagName("tr"));

            return filas.Count == 0
                && _driver.FindElement(_compraSinLibrosBy).Text.Contains("No hay libros seleccionados para comprar.");
        }


        // Comprobamos si el botón de comprar libros está deshabilitado.
        public bool CheckComprarLibrosDisabled()
        {
            WaitForBeingVisible(_submitBy);

            return !_driver.FindElement(_submitBy).Enabled;
        }


        // Comprobamos si el botón de comprar libros está habilitado.
        public bool CheckComprarLibrosEnabled()
        {
            WaitForBeingVisible(_submitBy);

            return _driver.FindElement(_submitBy).Enabled;
        }


        // Volvemos a la vista de selección para modificar los libros.
        public void ModifyLibros()
        {
            WaitForBeingClickable(_modifyLibrosBy);

            _driver.FindElement(_modifyLibrosBy).Click();

            Thread.Sleep(2000);
        }


        // Pulsamos el botón para realizar la compra.
        public void ComprarLibros()
        {
            WaitForBeingClickable(_submitBy);

            _driver.FindElement(_submitBy).Click();

            Thread.Sleep(1000);
        }


        // Comprobamos el diálogo de confirmación de la compra.
        public bool CheckConfirmacionCompra()
        {
            return CheckModalTitleText("Comprar libros", _modalBy)
                && CheckModalBodyText("¿Deseas continuar con la compra de los libros seleccionados?", _modalBy)
                && _driver.FindElements(_cancelarModalBy).Any(e => e.Displayed);
        }


        // Confirmamos la compra utilizando el método del PageObject compartido.
        public void ConfirmarCompra()
        {
            PressOkModalDialog();

            Thread.Sleep(2000);
        }


        // Cancelamos la compra desde el diálogo de confirmación.
        public void CancelarCompra()
        {
            WaitForBeingClickable(_cancelarModalBy);

            _driver.FindElement(_cancelarModalBy).Click();

            Thread.Sleep(1000);
        }


        // Comprobamos que el diálogo se ha cerrado.
        public bool CheckDialogClosed()
        {
            return !_driver.FindElements(_modalBy).Any(e => e.Displayed);
        }


        // Comprobamos el mensaje de error mostrado mediante un diálogo.
        public bool CheckMessageError(string expectedError)
        {
            return CheckModalTitleText("¡Error!", _modalBy)
                && CheckModalBodyText(expectedError, _modalBy);
        }


        // Comprobamos los mensajes de validación mostrados en el formulario.
        public bool CheckValidationError(string expectedError)
        {
            WaitForBeingVisible(_resumenValidacionesBy);

            var actualError = _driver.FindElement(_resumenValidacionesBy).Text;

            if (!actualError.Contains(expectedError))
            {
                _output.WriteLine($"Error esperado: {expectedError}");
                _output.WriteLine($"Error obtenido: {actualError}");

                return false;
            }

            return true;
        }


        // Comprobamos la validación del navegador para cantidades inferiores al mínimo.
        public bool CheckCantidadInvalida(int libroId)
        {
            WaitForBeingVisible(CantidadBy(libroId));

            var cantidad = _driver.FindElement(CantidadBy(libroId));

            var javascript = (IJavaScriptExecutor)_driver;

            return (bool)javascript.ExecuteScript(
                "return arguments[0].validity.rangeUnderflow;", cantidad);
        }


        // Comprobamos si un campo del formulario está visible.
        private bool CheckElementVisible(By locator)
        {
            return _driver.FindElements(locator).Any(e => e.Displayed);
        }


        // Comprobamos que Visa muestra exclusivamente los campos de tarjeta.
        public bool CheckCamposVisa()
        {
            WaitForBeingVisible(_numeroTarjetaBy);
            WaitForBeingVisible(_fechaCaducidadBy);

            return CheckElementVisible(_numeroTarjetaBy)
                && CheckElementVisible(_fechaCaducidadBy)
                && !CheckElementVisible(_correoGooglePayBy)
                && !CheckElementVisible(_telefonoPayPalBy);
        }


        // Comprobamos que Google Pay muestra exclusivamente el campo del correo.
        public bool CheckCamposGooglePay()
        {
            WaitForBeingVisible(_correoGooglePayBy);

            return CheckElementVisible(_correoGooglePayBy)
                && !CheckElementVisible(_numeroTarjetaBy)
                && !CheckElementVisible(_fechaCaducidadBy)
                && !CheckElementVisible(_telefonoPayPalBy);
        }


        // Comprobamos que PayPal muestra exclusivamente el campo del teléfono.
        public bool CheckCamposPayPal()
        {
            WaitForBeingVisible(_telefonoPayPalBy);

            return CheckElementVisible(_telefonoPayPalBy)
                && !CheckElementVisible(_numeroTarjetaBy)
                && !CheckElementVisible(_fechaCaducidadBy)
                && !CheckElementVisible(_correoGooglePayBy);
        }


        // Comprobamos que no se muestran campos de pago si no se selecciona un método.
        public bool CheckSinCamposPago()
        {
            return !CheckElementVisible(_numeroTarjetaBy)
                && !CheckElementVisible(_fechaCaducidadBy)
                && !CheckElementVisible(_correoGooglePayBy)
                && !CheckElementVisible(_telefonoPayPalBy);
        }


        // Introducimos una fecha de caducidad ficticia para comprobar su formato.
        public void InputFechaCaducidad(string fecha)
        {
            InputText(_fechaCaducidadBy, fecha);

            Thread.Sleep(1000);
        }


        // Comprobamos que la fecha de caducidad tiene el formato esperado.
        public bool CheckFechaCaducidad(string fechaEsperada)
        {
            WaitForBeingVisible(_fechaCaducidadBy);

            return _driver.FindElement(_fechaCaducidadBy).GetAttribute("value") == fechaEsperada;
        }


        // Comprobamos que seguimos en la vista de creación de la compra.
        public bool CheckNavegacionCreateCompra()
        {
            return new Uri(_driver.Url).AbsolutePath.Equals(
                "/compras/createcompra", StringComparison.OrdinalIgnoreCase);
        }


        // Comprobamos que hemos vuelto a la vista de selección.
        public bool CheckNavegacionSelectCompras()
        {
            WaitForBeingVisible(By.Id("inputGenero"));

            return new Uri(_driver.Url).AbsolutePath.Equals(
                "/compras/selectcompras", StringComparison.OrdinalIgnoreCase);
        }


        // Comprobamos que una compra correcta nos lleva a su vista de detalle.
        public bool CheckNavegacionDetailCompra()
        {
            WaitForBeingVisible(By.Id("LibrosComprados"));

            var uri = new Uri(_driver.Url);

            return uri.AbsolutePath.Equals("/compras/detailcompra", StringComparison.OrdinalIgnoreCase)
                && uri.Query.Contains("CompraID=");
        }
    }
}