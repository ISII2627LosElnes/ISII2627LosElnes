using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.ComprarLibros
{
    public class DetailCompra_PO : PageObject
    {
        public DetailCompra_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        private By _nombreApellidosBy = By.Id("NombreApellidos");
        private By _direccionBy = By.Id("Direccion");
        private By _telefonoBy = By.Id("Telefono");
        private By _metodoPagoBy = By.Id("MetodoPago");
        private By _fechaCompraBy = By.Id("FechaCompra");
        private By _codigoDescuentoBy = By.Id("CodigoDescuento");
        private By _librosCompradosBy = By.Id("LibrosComprados");
        private By _precioTotalBy = By.Id("PrecioTotal");
        private By _errorDetalleCompraBy = By.Id("ErrorDetalleCompra");

        // Comprobamos los datos personales del cliente que ha realizado la compra.
        public bool CheckCustomerData(string nombreApellidos, string direccion, string telefono)
        {
            WaitForBeingVisible(_nombreApellidosBy);

            return _driver.FindElement(_nombreApellidosBy).Text == nombreApellidos
                && _driver.FindElement(_direccionBy).Text == direccion
                && _driver.FindElement(_telefonoBy).Text == telefono;
        }

        // Comprobamos los datos generales de la compra.
        public bool CheckCompraDetails(string metodoPago, string fechaCompra, string codigoDescuento, string precioTotal)
        {
            WaitForBeingVisible(_metodoPagoBy);

            return _driver.FindElement(_metodoPagoBy).Text == metodoPago
                && _driver.FindElement(_fechaCompraBy).Text == fechaCompra
                && _driver.FindElement(_codigoDescuentoBy).Text == codigoDescuento
                && _driver.FindElement(_precioTotalBy).Text == precioTotal;
        }

        // Comprobamos que los libros comprados coinciden con los esperados.
        public bool CheckListOfLibrosComprados(List<string[]> expectedLibros)
        {
            return CheckBodyTable(expectedLibros, _librosCompradosBy);
        }

        // Comprobamos que se muestra el mensaje de error esperado.
        public bool CheckMessageError(string expectedError)
        {
            WaitForBeingVisible(_errorDetalleCompraBy);

            return _driver.FindElement(_errorDetalleCompraBy).Text == expectedError;
        }

        // Comprobamos que no se muestra la tabla de libros cuando la compra no existe.
        public bool CheckCompraNotDisplayed()
        {
            return !_driver.FindElements(_librosCompradosBy).Any(e => e.Displayed)
                && !_driver.FindElements(_nombreApellidosBy).Any(e => e.Displayed)
                && !_driver.FindElements(_precioTotalBy).Any(e => e.Displayed);
        }
    }
}