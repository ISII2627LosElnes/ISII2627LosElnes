using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.CUReponerLibros_UIT
{
    public class SelectLibrosParaReponer_PO : PageObject
    {
        // LOCATORS: coinciden letra por letra con los id="..." de SelectReposiciones.razor
        private By _autorBy = By.Id("inputAutor");
        private By _generoBy = By.Id("inputGenero");
        private By _searchLibrosBy = By.Id("searchLibros");
        private By _tableOfLibrosBy = By.Id("TableOfLibros");
        private By _hacerReposicionBy = By.Id("reponerLibrosButton");
        private By _noLibrosFoundBy = By.Id("NoLibrosFound");

        // Obtención de los elementos HTML
        private IWebElement _autor() => _driver.FindElement(_autorBy);
        private IWebElement _genero() => _driver.FindElement(_generoBy);
        private IWebElement _searchLibrosButton() => _driver.FindElement(_searchLibrosBy);
        private IWebElement _reponerLibrosButton() => _driver.FindElement(_hacerReposicionBy);

        public SelectLibrosParaReponer_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        // Método para filtrar libros por autor y género
        public void FilterLibros(string autor, string genero)
        {
            WaitForBeingClickable(_autorBy);

            _autor().Clear();
            _autor().SendKeys(autor);

            _genero().Clear();
            _genero().SendKeys(genero);

            _searchLibrosButton().Click();

            Thread.Sleep(2000);
        }

        // Comprobar las filas de la tabla de libros agotados
        public bool CheckListOfLibros(List<string[]> librosEsperados)
        {
            return CheckBodyTable(librosEsperados, _tableOfLibrosBy);
        }

        // Seleccionar uno o varios libros pulsando su botón de añadir al carrito
public void SelectLibros(List<string> titulosLibros)
{
    WaitForBeingVisible(_tableOfLibrosBy);
    foreach (var tituloLibro in titulosLibros)
    {
        var locator = By.Id($"libroToReponer_{tituloLibro}");
        ClickWithRetry(locator);
        Thread.Sleep(500);
    }
}

// Eliminar un libro del carrito de reposición
public void RemoveLibro(string tituloLibro)
{
    var locator = By.Id($"removeLibro_{tituloLibro}");
    ClickWithRetry(locator);
    Thread.Sleep(500);
}

private void ClickWithRetry(By locator)
{
    for (int i = 0; i < 3; i++)
    {
        try
        {
            WaitForBeingClickable(locator);
            _driver.FindElement(locator).Click();
            return;
        }
        catch (StaleElementReferenceException)
        {
            Thread.Sleep(500);
        }
    }
    _driver.FindElement(locator).Click();
}

        // Comprobar que un libro aparece dentro del carrito de reposición
        public bool CheckLibroSeleccionado(string tituloLibro)
        {
            return _driver.FindElements(By.Id($"LibroSelected_{tituloLibro}")).Count > 0;
        }

        // Comprobar si el botón de continuar a la reposición está deshabilitado
        public bool CheckReponerLibrosDisabled()
        {
            WaitForBeingVisible(_hacerReposicionBy);
            return !_reponerLibrosButton().Enabled;
        }

        // Comprobar que se muestra el mensaje cuando no hay libros disponibles o sin coincidencias
        public bool CheckNoLibrosFound(string mensajeEsperado)
        {
            WaitForBeingVisible(_noLibrosFoundBy);
            return _driver.PageSource.Contains(mensajeEsperado);
        }

        // Pulsar el botón para ir a la vista de crear reposición (Post)
        public void ReponerLibros()
        {
            WaitForBeingClickable(_hacerReposicionBy);
            _reponerLibrosButton().Click();
        }
    }
}