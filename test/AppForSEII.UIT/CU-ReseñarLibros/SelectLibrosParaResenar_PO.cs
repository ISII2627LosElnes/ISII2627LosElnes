using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.CUResenarLibros_UIT
{
    public class SelectLibrosParaResenar_PO : PageObject
    {

        //LOCATORS, para que selenium encuentre los elementos
        private By _tipoLibroBy = By.Id("inputTipoLibro");
        private By _generoBy = By.Id("inputGenero");
        private By _searchLibrosBy = By.Id("buttonSearchLibros");
        private By _tableOfLibrosBy = By.Id("TableOfLibros");
        private By _hacerResenaBy = By.Id("HacerResena");
        private By _noLibrosFoundBy = By.Id("NoLibrosFound"); //lo añado para que en el método de que no salgan libros poder esperar a que se carge el mensaje

        // Obtención de los elementos HTML
        private IWebElement _tipoLibro() => _driver.FindElement(_tipoLibroBy);
        private IWebElement _genero() => _driver.FindElement(_generoBy);
        private IWebElement _searchLibrosButton() => _driver.FindElement(_searchLibrosBy);
        private IWebElement _hacerResenaButton() => _driver.FindElement(_hacerResenaBy);
        

        public SelectLibrosParaResenar_PO(IWebDriver driver, ITestOutputHelper output) :
         base(driver, output){
        
        }

        //METODOS

        //Método para filtrar libros por tipo y género
        public void FilterLibros(string tipoLibro, string genero)
        {   
            //Esperamos a que el campo tipo de libro esté disponible
            WaitForBeingClickable(_tipoLibroBy);

            _tipoLibro().Clear();
            _genero().Clear();
            //Introducimos el tipo de libro y el genero 
            _tipoLibro().SendKeys(tipoLibro);
            _genero().SendKeys(genero);

            //pulsamos el botón Buscar
            _searchLibrosButton().Click();

            Thread.Sleep(4000); //esperar 2 segundos para que se carguen los resultados de la búsqueda
        }

        //Método para comprobar la tabla de libros
        public bool CheckListOfLibros(List<string[]> librosEsperados)
        {
            return CheckBodyTable(librosEsperados, _tableOfLibrosBy); 
        }

        //Método para comprobar que se seleccionan los libros
        public void SelectLibros(List<string> titulosLibros)
        {
            foreach (var tituloLibro in titulosLibros)
            {
                WaitForBeingVisible(By.Id($"AddLibro_{tituloLibro}"));
                _driver.FindElement(By.Id($"AddLibro_{tituloLibro}")).Click();//aqui usamos el id dinamico de la pagina razor
            }
        }

        //Método para comprobar que el botón de hacer reseña está deshabilitado si no hay libros seleccionados
        public bool CheckHacerResenaDisabled()
        {
            return !_hacerResenaButton().Enabled;
        }

        //Método para eliminar libro seleccionado
        public void RemoveLibro(string tituloLibro)
        {
            WaitForBeingVisible(By.Id($"RemoveLibro_{tituloLibro}"));
            _driver.FindElement(By.Id($"RemoveLibro_{tituloLibro}")).Click();
        }

        // Método para comprobar que un libro está seleccionado
        public bool CheckLibroSeleccionado(string tituloLibro)
        {   
            //construimos el locator dinamico y buscamos todos los elementos que coincidan con el id
            //comprobamos con el count si hemos recibido algún elemento
            return _driver.FindElements(By.Id($"LibroSelected_{tituloLibro}")).Count > 0;
        }

        //Método para comprobar que no se encuentran libros
        public bool CheckNoLibrosFound(string mensajeEsperado)
        {
            WaitForBeingVisible(_noLibrosFoundBy);
            return _driver.PageSource.Contains(mensajeEsperado);
        }

        // Método para pulsar el botón Hacer reseña
        public void HacerResena()
        {
            WaitForBeingClickable(_hacerResenaBy);
            _hacerResenaButton().Click();
        }
        
        
        // Método para comprobar que la calificación media es válida
        //Como puede cambiar, la comprobamos por separado
        public bool CheckCalificacionMedia(string tituloLibro)
        {
            // Esperamos a que la fila sea visible
            WaitForBeingVisible(By.Id($"LibroData_{tituloLibro}"));

            // Localizamos la fila del libro
            var fila = _driver.FindElement(By.Id($"LibroData_{tituloLibro}"));

            // Obtenemos las celdas de la fila
            var celdas = fila.FindElements(By.TagName("td"));

            // Convertimos el texto de la calificación a un número decimal
            bool esNumero = decimal.TryParse(
                celdas[6].Text.Replace(',', '.'),
                System.Globalization.NumberStyles.AllowDecimalPoint,
                System.Globalization.CultureInfo.InvariantCulture,
                out decimal calificacion);

            // Comprobamos que la calificación está dentro del rango válido
            return esNumero && calificacion >= 0 && calificacion <= 5;
        }

    
    }
}