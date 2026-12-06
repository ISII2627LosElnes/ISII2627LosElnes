
using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.ComprarLibros
{
    public class SelectCompras_PO : PageObject
    {
        // 1. LOCALIZADORES DE LOS ELEMENTOS DE LA VISTA

        // Campos que utilizamos para filtrar los libros disponibles.
        private By _generoBy = By.Id("inputGenero");
        private By _precioBy = By.Id("inputPrecio");

        // Botones para buscar libros y continuar con la compra.
        private By _searchLibrosBy = By.Id("searchLibros");
        private By _comprarButtonBy = By.Id("comprarLibros");

        // Elementos que necesitamos para comprobar el listado de libros
        // y el contenido del carrito de compra.
        private By _tableOfLibrosBy = By.Id("TableOfLibros");
        private By _carritoBy = By.Id("CarritoCompra");
        private By _precioTotalBy = By.Id("PrecioTotalCarrito");

        // Mensajes que aparecen cuando no hay libros disponibles
        // o cuando el cliente todavía no ha seleccionado ninguno.
        private By _carritoVacioBy = By.Id("CarritoVacio");
        private By _noLibrosDisponiblesBy = By.Id("NoLibrosDisponibles");

        // Tabla de libros seleccionados que aparece en la vista CreateCompra.
        private By _tablaCompraBy = By.Id("TableOfCompraItems");


        // 2. OBTENCIÓN DE LOS ELEMENTOS HTML

        // Estos métodos nos permiten acceder a los elementos de la vista
        // sin tener que repetir constantemente las llamadas a FindElement.
        private IWebElement _genero() => _driver.FindElement(_generoBy);
        private IWebElement _precio() => _driver.FindElement(_precioBy);
        private IWebElement _searchLibrosButton() => _driver.FindElement(_searchLibrosBy);
        private IWebElement _comprarButton() => _driver.FindElement(_comprarButtonBy);


        // 3. CONSTRUCTOR

        // Recibimos el navegador y la salida de las pruebas, utilizando
        // el constructor de la clase PageObject de la que heredamos.
        public SelectCompras_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }


        // 4. MÉTODOS PARA INTERACTUAR CON LA VISTA

        // Introducimos el género y el precio máximo por los que queremos filtrar.
        // Si alguno de los campos está vacío, buscamos sin aplicar ese filtro.
        public void FilterLibros(string genero, string precio)
        {
            WaitForBeingVisible(_generoBy);

            // Limpiamos los campos por si se ha realizado una búsqueda anterior.
            _genero().Clear();

            if (!string.IsNullOrEmpty(genero))
                _genero().SendKeys(genero);

            _precio().Clear();

            if (!string.IsNullOrEmpty(precio))
                _precio().SendKeys(precio);

            // Pulsamos el botón Buscar para aplicar los filtros introducidos.
            WaitForBeingClickable(_searchLibrosBy);
            _searchLibrosButton().Click();

            // Esperamos dos segundos a que termine la llamada a la API
            // y se actualice la tabla, al igual que en el ejemplo de Movies.
            Thread.Sleep(2000);
        }


        // Obtenemos el identificador de un libro a partir de su título.
        // De esta forma no dependemos de los IDs generados por la base de datos.
        public int GetLibroId(string titulo)
        {
            WaitForBeingVisible(_tableOfLibrosBy);

            // Recuperamos todas las filas de la tabla de libros disponibles.
            var filas = _driver.FindElement(_tableOfLibrosBy)
                .FindElement(By.TagName("tbody"))
                .FindElements(By.TagName("tr"));

            foreach (var fila in filas)
            {
                var celdas = fila.FindElements(By.TagName("td"));

                // La primera columna de cada fila contiene el título del libro.
                if (celdas[0].Text.Trim() == titulo)
                {
                    // Localizamos el botón Añadir y recuperamos su ID dinámico.
                    var boton = fila.FindElement(By.CssSelector("button[id^='libroToComprar_']"));
                    var id = boton.GetAttribute("id");

                    // Eliminamos la parte fija del identificador para obtener el ID del libro.
                    return int.Parse(id!.Replace("libroToComprar_", ""));
                }
            }

            // Si el libro no aparece en la tabla, mostramos un error indicando su título.
            throw new NoSuchElementException($"No se ha encontrado el libro {titulo}");
        }


        // Añadimos al carrito los libros que recibe el método como parámetro.
        // Utilizamos el identificador de cada libro para localizar su botón Añadir.
        public void SelectLibros(List<int> librosIds)
        {
            foreach (var libroId in librosIds)
            {
                WaitForBeingClickable(By.Id($"libroToComprar_{libroId}"));
                _driver.FindElement(By.Id($"libroToComprar_{libroId}")).Click();

                // Esperamos a que el libro aparezca en el carrito antes de continuar.
                WaitForBeingVisible(By.Id($"libroSeleccionado_{libroId}"));
            }
        }


        // Eliminamos del carrito el libro que corresponde al identificador recibido.
        // Este método también nos servirá para probar la modificación de los libros
        // seleccionados en los siguientes flujos alternativos.
        public void ModifyShoppingCart(int libroId)
        {
            WaitForBeingClickable(By.Id($"libroSeleccionado_{libroId}"));
            _driver.FindElement(By.Id($"libroSeleccionado_{libroId}")).Click();

            // Esperamos a que Blazor actualice el contenido y el precio del carrito.
            Thread.Sleep(2000);
        }


        // Pulsamos el botón Comprar libro para pasar a la vista CreateCompra.
        public void ComprarLibros()
        {
            WaitForBeingClickable(_comprarButtonBy);
            _comprarButton().Click();
        }


        // 5. MÉTODOS PARA COMPROBAR EL RESULTADO DE LAS PRUEBAS

        // Comprobamos que la tabla contiene los libros esperados después
        // de realizar una búsqueda, reutilizando el método de PageObject.
        public bool CheckListOfLibros(List<string[]> expectedLibros)
        {
            return CheckBodyTable(expectedLibros, _tableOfLibrosBy);
        }


        // Comprobamos que el botón Comprar libro está deshabilitado cuando
        // el cliente no tiene ningún libro seleccionado.
        public bool CheckComprarLibrosDisabled()
        {
            WaitForBeingVisible(_comprarButtonBy);

            return !_comprarButton().Enabled;
        }


        // Comprobamos que podemos continuar con la compra cuando
        // tenemos al menos un libro seleccionado.
        public bool CheckComprarLibrosEnabled()
        {
            WaitForBeingVisible(_comprarButtonBy);

            return _comprarButton().Enabled;
        }


        // Comprobamos que el precio total mostrado en el carrito coincide
        // con la suma esperada de los libros seleccionados.
        public bool CheckShoppingCart(string precio)
        {
            WaitForBeingVisible(_precioTotalBy);

            return _driver.FindElement(_precioTotalBy).Text.Trim() == precio;
        }


        // Recuperamos los títulos de los libros que aparecen en el carrito
        // y los comparamos con los que esperamos haber seleccionado.
        public bool CheckSelectedLibros(List<string> expectedLibros)
        {
            WaitForBeingVisible(_carritoBy);

            // Localizamos los títulos dentro de los elementos del carrito.
            var actualLibros = _driver.FindElement(_carritoBy)
                .FindElements(By.CssSelector(".list-group-item strong"))
                .Select(libro => libro.Text.Trim())
                .ToList();

            return expectedLibros.SequenceEqual(actualLibros);
        }


        // Comprobamos que se muestra el mensaje correspondiente cuando
        // no hay libros disponibles o los filtros no devuelven resultados.
        public bool CheckMessageErrorNotAvailableLibros(string expectedError)
        {
            WaitForBeingVisible(_noLibrosDisponiblesBy);

            return _driver.FindElement(_noLibrosDisponiblesBy)
                .Text.Contains(expectedError);
        }


        // Comprobamos que aparece el mensaje que indica que el carrito está vacío.
        public bool CheckCarritoVacio()
        {
            WaitForBeingVisible(_carritoVacioBy);

            return _driver.FindElement(_carritoVacioBy)
                .Text.Contains("No hay libros seleccionados.");
        }


        // Comprobamos que un libro que ya está en el carrito no puede
        // volver a añadirse y que su botón muestra el texto Añadido.
        public bool CheckLibroAnadido(int libroId)
        {
            By libroBy = By.Id($"libroToComprar_{libroId}");

            WaitForBeingVisible(libroBy);

            var libro = _driver.FindElement(libroBy);

            return !libro.Enabled && libro.Text == "Añadido";
        }


        // Comprobamos que al pulsar Comprar libro hemos navegado
        // correctamente a la siguiente vista del caso de uso.
        public bool CheckNavegacionCreateCompra()
        {
            // Esperamos a que aparezca la tabla de la siguiente vista.
            WaitForBeingVisible(_tablaCompraBy);

            return new Uri(_driver.Url).AbsolutePath == "/compras/createcompra";
        }


        // Comprobamos que los libros seleccionados en el carrito
        // aparecen correctamente al pasar a la vista CreateCompra.
        public bool CheckLibrosEnCreateCompra(List<string> librosEsperados)
        {
            WaitForBeingVisible(_tablaCompraBy);

            // Recuperamos los títulos de los libros de la tabla de compra.
            var librosActuales = _driver.FindElement(_tablaCompraBy)
                .FindElement(By.TagName("tbody"))
                .FindElements(By.TagName("tr"))
                .Select(fila => fila.FindElements(By.TagName("td"))[0].Text.Trim())
                .ToList();

            // Comprobamos que no se ha perdido ningún libro durante la navegación.
            return librosEsperados.SequenceEqual(librosActuales);
        }
    }
}
