using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit.Abstractions;

namespace AppForSEII.UIT.SubastarLibros
{
    public class SeleccionarSubastas_PO : PageObject
    {
        private readonly By _inputTitulo = By.Id("libroTitulo");
        private readonly By _inputEditorial = By.Id("libroEditorial");
        private readonly By _botonBuscar = By.Id("buscarLibros");
        private readonly By _tablaLibros = By.Id("TablaLibros");
        private readonly By _botonPujar = By.Id("Pujar");
        private readonly By _alertaSinLibros = By.CssSelector("div.alert.alert-warning");

        public SeleccionarSubastas_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public void FilterLibros(string titulo, string editorial)
        {
            WaitForBeingVisible(_inputTitulo);
            var tituloElement = _driver.FindElement(_inputTitulo);
            tituloElement.Clear();
            if (!string.IsNullOrEmpty(titulo))
                tituloElement.SendKeys(titulo);

            var editorialElement = _driver.FindElement(_inputEditorial);
            editorialElement.Clear();
            if (!string.IsNullOrEmpty(editorial))
                editorialElement.SendKeys(editorial);

            Thread.Sleep(1000);

            WaitForBeingClickable(_botonBuscar);
            _driver.FindElement(_botonBuscar).Click();

            // Esperamos dos segundos a que termine la llamada a la API
            // y se actualice la tabla, al igual que en el ejemplo de Movies.
            Thread.Sleep(2000);
        }

        public void SelectLibros(List<string> titulos)
        {
            foreach (var titulo in titulos)
            {
                var btnAdd = By.Id($"libroParaSubastar_{titulo}");
                WaitForBeingClickable(btnAdd);
                _driver.FindElement(btnAdd).Click();
            }
        }

        public void RemoveLibro(string titulo)
        {
            var btnRemove = By.Id($"LibroSelected_{titulo}");
            WaitForBeingClickable(btnRemove);
            _driver.FindElement(btnRemove).Click();

            // Esperamos a que Blazor actualice el contenido y el precio del carrito.
            Thread.Sleep(2000);
        }

        public void PujarLibros()
        {
            WaitForBeingClickable(_botonPujar);
            _driver.FindElement(_botonPujar).Click();
        }

        public bool CheckListOfLibros(List<string[]> expectedLibros)
        {
            return CheckBodyTable(expectedLibros, _tablaLibros);
        }

        public bool CheckSelectedLibros(List<string> expectedTitulos)
        {
            foreach (var titulo in expectedTitulos)
            {
                var elementos = _driver.FindElements(By.Id($"LibroSelected_{titulo}"));
                if (elementos.Count == 0)
                return false;
            }

            var contador = _driver.FindElements(
                By.XPath($"//*[contains(normalize-space(.), 'Libros seleccionados: {expectedTitulos.Count}')]"));
            return contador.Count > 0;
        }

        public bool CheckCarritoVacio()
        {
            var sinLibrosEnCarrito = _driver.FindElements(By.CssSelector("[id^='LibroSelected_']")).Count == 0;
            var contadorCero = _driver.FindElements(
                By.XPath("//*[contains(normalize-space(.), 'Libros seleccionados: 0')]")).Count > 0;
            return sinLibrosEnCarrito && contadorCero;
        }

        public bool CheckLibroAnadido(string titulo)
        {
            var boton = _driver.FindElement(By.Id($"libroParaSubastar_{titulo}"));
            return !boton.Enabled && boton.Text.Trim() == "Añadido";
        }

        public bool CheckLibroDisponibleParaAnadir(string titulo)
        {
            var boton = _driver.FindElement(By.Id($"libroParaSubastar_{titulo}"));
            return boton.Enabled && boton.Text.Trim() == "Añadir";
        }

        public bool CheckPujarLibrosEnabled()
        {
            return _driver.FindElement(_botonPujar).Enabled;
        }

        public bool CheckPujarLibrosDisabled()
        {
            return !_driver.FindElement(_botonPujar).Enabled;
        }

        public bool CheckMessageErrorNotAvailableLibros(string expectedMessage)
        {
            WaitForBeingVisible(_alertaSinLibros);
            var alerta = _driver.FindElement(_alertaSinLibros);
            return alerta.Text.Contains(expectedMessage);
        }

        public bool CheckNavegacionCreateSubasta()
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            return wait.Until(d => new Uri(d.Url).AbsolutePath.Equals("/subastas/createsubasta", StringComparison.OrdinalIgnoreCase));
        }
    }
}