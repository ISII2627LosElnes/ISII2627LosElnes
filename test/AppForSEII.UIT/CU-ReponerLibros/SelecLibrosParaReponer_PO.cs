using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.CUReponerLibros_UIT
{
    public class SelectLibrosParaReponer_PO : PageObject
    {
        private By _autorBy = By.Id("inputAutor");
        private By _generoBy = By.Id("inputGenero");
        private By _searchLibrosBy = By.Id("searchLibros");
        private By _tableOfLibrosBy = By.Id("TableOfLibros");
        private By _hacerReposicionBy = By.Id("reponerLibrosButton");
        private By _noLibrosFoundBy = By.Id("NoLibrosFound");

        private IWebElement _autor() => _driver.FindElement(_autorBy);
        private IWebElement _genero() => _driver.FindElement(_generoBy);
        private IWebElement _searchLibrosButton() => _driver.FindElement(_searchLibrosBy);
        private IWebElement _reponerLibrosButton() => _driver.FindElement(_hacerReposicionBy);

        public SelectLibrosParaReponer_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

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

        public bool CheckListOfLibros(List<string[]> librosEsperados)
        {
            return CheckBodyTable(librosEsperados, _tableOfLibrosBy);
        }

        public void SelectLibros(List<string> titulosLibros)
        {
            WaitForBeingVisible(_tableOfLibrosBy);
            foreach (var tituloLibro in titulosLibros)
            {
                var locator = By.Id($"libroToReponer_{tituloLibro}");
                WaitForBeingClickable(locator);
                _driver.FindElement(locator).Click();
                Thread.Sleep(800);
            }
        }

        public void RemoveLibro(string tituloLibro)
        {
            var locator = By.Id($"removeLibro_{tituloLibro}");
            WaitForBeingClickable(locator);
            _driver.FindElement(locator).Click();
            Thread.Sleep(800);
        }

        public bool CheckLibroSeleccionado(string tituloLibro)
        {
            return _driver.FindElements(By.Id($"LibroSelected_{tituloLibro}")).Count > 0;
        }

        public bool CheckReponerLibrosDisabled()
        {
            WaitForBeingVisible(_hacerReposicionBy);
            return !_reponerLibrosButton().Enabled;
        }

        public bool CheckNoLibrosFound(string mensajeEsperado)
        {
            WaitForBeingVisible(_noLibrosFoundBy);
            return _driver.FindElement(_noLibrosFoundBy).Text.Contains(mensajeEsperado);
        }

        public void ReponerLibros()
        {
            WaitForBeingClickable(_hacerReposicionBy);
            _reponerLibrosButton().Click();
        }
    }
}