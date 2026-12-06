
using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.ComprarLibros
{
    public class CUComprarLibros_UIT : UC_UIT
    {
        // 1. CONSTRUCTOR

        public CUComprarLibros_UIT(ITestOutputHelper output) : base(output)
        {
            // Abrimos la aplicación antes de comenzar cada prueba.
            Initial_step_opening_the_web_page();

            // Creamos el PageObject para interactuar con la vista de selección.
            listlibros = new SelectCompras_PO(_driver, _output);
        }

        private SelectCompras_PO listlibros;


        // 2. DATOS NECESARIOS PARA LAS PRUEBAS

        // Utilizamos los datos de los libros definidos en SeedData.
        // La disponibilidad depende del estado de stock acordado
        // para realizar las pruebas funcionales en Azure.

        // Datos del primer libro.
        private const string libroTitulo1 = "La sombra del viento";
        private const string libroGenero1 = "Misterio";
        private const string libroEditorial1 = "Planeta";
        private const string libroFecha1 = "01/04/2001";
        private const string libroPrecio1 = "20,50 €";

        // Datos del segundo libro.
        // Actualmente no está disponible en el catálogo de compra.
        private const string libroTitulo2 = "El juego del ángel";
        private const string libroGenero2 = "Ficción";
        private const string libroEditorial2 = "Planeta";
        private const string libroFecha2 = "17/04/2008";
        private const string libroPrecio2 = "22,00 €";

        // Datos del tercer libro.
        private const string libroTitulo3 = "Los detectives salvajes";
        private const string libroGenero3 = "Ficción";
        private const string libroEditorial3 = "Anagrama";
        private const string libroFecha3 = "01/01/1998";
        private const string libroPrecio3 = "24,00 €";

        // Datos del cuarto libro.
        private const string libroTitulo4 = "Harry Potter y la piedra filosofal";
        private const string libroGenero4 = "Fantasía";
        private const string libroEditorial4 = "Salamandra";
        private const string libroFecha4 = "26/06/1997";
        private const string libroPrecio4 = "19,99 €";

        // Datos del quinto libro.
        private const string libroTitulo5 = "Patria";
        private const string libroGenero5 = "Novela";
        private const string libroEditorial5 = "Tusquets Editores";
        private const string libroFecha5 = "01/09/2016";
        private const string libroPrecio5 = "21,00 €";

        // Datos del sexto libro.
        private const string libroTitulo6 = "En el blanco";
        private const string libroGenero6 = "Misterio";
        private const string libroEditorial6 = "Tusquets Editores";
        private const string libroFecha6 = "01/09/2016";
        private const string libroPrecio6 = "21,00 €";

        // Datos del séptimo libro.
        private const string libroTitulo7 = "Berserk";
        private const string libroGenero7 = "Ficción";
        private const string libroEditorial7 = "Tusquets Editores";
        private const string libroFecha7 = "01/09/2016";
        private const string libroPrecio7 = "21,00 €";

        // Datos del octavo libro.
        private const string libroTitulo8 = "Cinco semanas en globo";
        private const string libroGenero8 = "Novela";
        private const string libroEditorial8 = "Tusquets Editores";
        private const string libroFecha8 = "01/09/2016";
        private const string libroPrecio8 = "21,00 €";

        // Mensaje que aparece cuando no existen libros disponibles.
        private const string mensajeNoLibros = "No hay libros disponibles para comprar con esos filtros.";


        // 3. PRECONDICIONES Y PASOS INICIALES

        // Para realizar una compra el cliente debe haber iniciado sesión.
        // Utilizamos el usuario de prueba definido en SeedData.
        private void Precondition_perform_login()
        {
            Perform_login("ismael@test.com", "Password1234%");
        }


        // Estos pasos son comunes a las pruebas que necesitan acceder
        // a la vista de selección de libros con el cliente autenticado.
        private void InitialStepsForComprarLibros_UIT()
        {
            Precondition_perform_login();

            // Esperamos a que esté disponible la opción Comprar Libros del menú.
            listlibros.WaitForBeingVisible(By.Id("SelectCompras"));

            // Esperamos dos segundos a que termine de cargar la página tras el login.
            Thread.Sleep(2000);

            // Accedemos a la vista de selección desde el menú principal.
            _driver.FindElement(By.Id("SelectCompras")).Click();

            // Esperamos a que se cargue la vista y termine la búsqueda inicial.
            listlibros.WaitForBeingVisible(By.Id("inputGenero"));
            listlibros.WaitForBeingClickable(By.Id("searchLibros"));
        }


        // 4. PRUEBAS DEL FLUJO BÁSICO

        // CP28: mostrar todos los libros disponibles para comprar.
        // Solo deben aparecer aquellos cuyo stock sea mayor que cero.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU1_FB_CP28_MostrarLibrosDisponibles()
        {
            // Arrange
            // Preparamos los datos de los siete libros disponibles
            // según el estado de referencia del catálogo.
            var expectedLibros = new List<string[]>
            {
                new string[] { libroTitulo1, libroGenero1, libroEditorial1, libroFecha1, libroPrecio1 },
                new string[] { libroTitulo3, libroGenero3, libroEditorial3, libroFecha3, libroPrecio3 },
                new string[] { libroTitulo5, libroGenero5, libroEditorial5, libroFecha5, libroPrecio5 },
                new string[] { libroTitulo6, libroGenero6, libroEditorial6, libroFecha6, libroPrecio6 },
                new string[] { libroTitulo7, libroGenero7, libroEditorial7, libroFecha7, libroPrecio7 },
                new string[] { libroTitulo8, libroGenero8, libroEditorial8, libroFecha8, libroPrecio8 },
                new string[] { libroTitulo4, libroGenero4, libroEditorial4, libroFecha4, libroPrecio4 }
            };

            // Act
            InitialStepsForComprarLibros_UIT();

            // Assert
            // Comprobamos que aparecen todos los libros disponibles
            // y que sus datos coinciden con los esperados.
            Assert.True(listlibros.CheckListOfLibros(expectedLibros),
                "Los libros mostrados no coinciden con los disponibles para comprar.");

            // Al acceder por primera vez, el carrito debe estar vacío.
            Assert.True(listlibros.CheckCarritoVacio());
            Assert.True(listlibros.CheckShoppingCart("0,00 €"));
        }


        // CP29 y CP30: seleccionar uno o varios libros.
        // Comprobamos que se añaden al carrito y se actualiza su precio.
        [Theory]
        [InlineData("CP29", libroTitulo1, "", "20,50 €")]
        [InlineData("CP30", libroTitulo1, libroTitulo3, "44,50 €")]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU1_FB_SeleccionarLibros(string idCaso, string titulo1, string titulo2, string precioEsperado)
        {
            // Arrange
            var librosSeleccionados = new List<string> { titulo1 };

            // En el CP30 seleccionamos también un segundo libro.
            if (idCaso == "CP30")
            {
                librosSeleccionados.Add(titulo2);
            }

            // Act
            InitialStepsForComprarLibros_UIT();

            // Obtenemos los IDs de los libros a partir de sus títulos.
            // Así no dependemos de los identificadores que haya generado la BD.
            var librosIds = new List<int>();

            foreach (var titulo in librosSeleccionados)
            {
                librosIds.Add(listlibros.GetLibroId(titulo));
            }

            // Añadimos al carrito los libros seleccionados.
            listlibros.SelectLibros(librosIds);

            // Assert
            // Comprobamos que el contenido del carrito es el esperado.
            Assert.True(listlibros.CheckSelectedLibros(librosSeleccionados),
                "Los libros del carrito no coinciden con los seleccionados.");

            // Comprobamos que el precio total se ha actualizado correctamente.
            Assert.True(listlibros.CheckShoppingCart(precioEsperado),
                "El precio total del carrito no es correcto.");

            // Los libros que ya están en el carrito no deben poder añadirse otra vez.
            foreach (var libroId in librosIds)
            {
                Assert.True(listlibros.CheckLibroAnadido(libroId));
            }

            // Con al menos un libro seleccionado podemos continuar con la compra.
            Assert.True(listlibros.CheckComprarLibrosEnabled());

            // En el CP30 comprobamos también el paso a la siguiente vista.
            if (idCaso == "CP30")
            {
                listlibros.ComprarLibros();

                // Comprobamos que hemos navegado correctamente a CreateCompra.
                Assert.True(listlibros.CheckNavegacionCreateCompra(),
                    "No se ha navegado correctamente a CreateCompra.");

                // Los libros seleccionados deben conservarse al cambiar de vista.
                Assert.True(listlibros.CheckLibrosEnCreateCompra(librosSeleccionados),
                    "Los libros seleccionados no aparecen correctamente en CreateCompra.");
            }
        }


        // 5. FLUJO ALTERNATIVO 0: NO HAY LIBROS DISPONIBLES

        // CP03: comprobar que aparece un aviso cuando ningún libro tiene stock.
        // Al igual que en Movies, dejamos esta prueba deshabilitada hasta
        // preparar un entorno de pruebas con todos los libros sin stock.
        [Fact(Skip = "Requiere preparar la base de datos de pruebas con todos los libros sin stock.")]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU1_FA0_CP03_NoLibrosDisponibles()
        {
            // Arrange
            // La base de datos de pruebas debe tener todos los stocks a cero.

            // Act
            InitialStepsForComprarLibros_UIT();

            // Assert
            // Debe aparecer el mensaje correspondiente.
            Assert.True(listlibros.CheckMessageErrorNotAvailableLibros(mensajeNoLibros));

            // No debe mostrarse la tabla de libros disponibles.
            Assert.Empty(_driver.FindElements(By.Id("TableOfLibros")));

            // El carrito debe permanecer vacío y no podemos continuar.
            Assert.True(listlibros.CheckCarritoVacio());
            Assert.True(listlibros.CheckComprarLibrosDisabled());
        }


        // 6. FLUJO ALTERNATIVO 1: FILTRADO DE LIBROS

        // CP04: filtrar únicamente por género.
        // CP05: filtrar únicamente por precio.
        // CP06: aplicar los dos filtros simultáneamente.
        [Theory]
        [InlineData("CP04", "Ficción", "")]
        [InlineData("CP05", "", "20.50")]
        [InlineData("CP06", "Ficción", "22.00")]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU1_FA1_FiltrarPorGeneroYPrecio(string idCaso, string genero, string precio)
        {
            // Arrange
            // Preparamos los datos de los libros que pueden aparecer
            // como resultado de los distintos filtros.
            var libro1 = new string[] { libroTitulo1, libroGenero1, libroEditorial1, libroFecha1, libroPrecio1 };
            var libro3 = new string[] { libroTitulo3, libroGenero3, libroEditorial3, libroFecha3, libroPrecio3 };
            var libro4 = new string[] { libroTitulo4, libroGenero4, libroEditorial4, libroFecha4, libroPrecio4 };
            var libro7 = new string[] { libroTitulo7, libroGenero7, libroEditorial7, libroFecha7, libroPrecio7 };

            var expectedLibros = new List<string[]>();

            // Construimos los resultados esperados dependiendo de los filtros
            // que se utilizan en cada caso de prueba.
            if (idCaso == "CP04")
            {
                // Libros disponibles cuyo género es Ficción.
                // Los detectives salvajes y Berserk.
                expectedLibros.Add(libro3);
                expectedLibros.Add(libro7);
            }
            else if (idCaso == "CP05")
            {
                // Libros cuyo precio es menor o igual a 20,50 euros.
                // La sombra del viento y Harry Potter.
                expectedLibros.Add(libro1);
                expectedLibros.Add(libro4);
            }
            else if (idCaso == "CP06")
            {
                // Libros de Ficción cuyo precio no supera los 22 euros.
                // El único libro disponible que cumple ambos filtros es Berserk.
                expectedLibros.Add(libro7);
            }

            // Act
            InitialStepsForComprarLibros_UIT();

            // Realizamos la búsqueda aplicando los filtros correspondientes.
            listlibros.FilterLibros(genero, precio);

            // Assert
            // Comprobamos que la tabla contiene exactamente los libros esperados.
            Assert.True(listlibros.CheckListOfLibros(expectedLibros),
                $"Los libros obtenidos no coinciden con los esperados en el caso {idCaso}.");
        }


        // CP07: comprobar el comportamiento de la vista cuando
        // ningún libro cumple los filtros introducidos por el cliente.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU1_FA1_CP07_FiltroSinResultados()
        {
            // Arrange
            // No existen libros de Ficción con un precio máximo de 10 euros.
            string genero = "Ficción";
            string precio = "10.00";

            // Act
            InitialStepsForComprarLibros_UIT();

            listlibros.FilterLibros(genero, precio);

            // Assert
            // Comprobamos que aparece el mensaje de libros no disponibles.
            Assert.True(listlibros.CheckMessageErrorNotAvailableLibros(mensajeNoLibros));

            // No debe aparecer la tabla de resultados.
            Assert.Empty(_driver.FindElements(By.Id("TableOfLibros")));

            // Como no hemos seleccionado libros, no podemos continuar.
            Assert.True(listlibros.CheckCarritoVacio());
            Assert.True(listlibros.CheckComprarLibrosDisabled());
        }


        // 7. FLUJO ALTERNATIVO 2: NO HAY LIBROS SELECCIONADOS

        // CP08: comprobar que el botón Comprar libro está deshabilitado
        // cuando el cliente todavía no ha seleccionado ningún libro.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU1_FA2_CP08_ComprarLibrosDeshabilitado()
        {
            // Arrange
            // No necesitamos preparar datos porque no seleccionamos ningún libro.

            // Act
            InitialStepsForComprarLibros_UIT();

            // Assert
            // Comprobamos que el carrito está vacío y su precio es cero.
            Assert.True(listlibros.CheckCarritoVacio());
            Assert.True(listlibros.CheckShoppingCart("0,00 €"));

            // El cliente no debe poder acceder al formulario de compra.
            Assert.True(listlibros.CheckComprarLibrosDisabled(),
                "El botón Comprar libro debería estar deshabilitado.");
        }


        // 8. COMPROBACIÓN DE LA PRECONDICIÓN

        // CP31: comprobar que un usuario que no ha iniciado sesión
        // no puede acceder directamente a la vista de selección de libros.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU1_CP31_AccesoSinAutenticacion()
        {
            // Arrange
            // No realizamos el login para comprobar el acceso sin autenticación.

            // Act
            _driver.Navigate().GoToUrl(_URI + "compras/selectcompras");

            // Esperamos a que la aplicación redirija al usuario al inicio de sesión.
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));

            wait.Until(d => new Uri(d.Url).AbsolutePath
                .Equals("/Account/Login", StringComparison.OrdinalIgnoreCase));

            // Assert
            // Comprobamos que el usuario ha sido redirigido al login.
            Assert.True(new Uri(_driver.Url).AbsolutePath
                .Equals("/Account/Login", StringComparison.OrdinalIgnoreCase),
                "El usuario debería ser redirigido al inicio de sesión.");

            // La interfaz de selección no debe estar disponible.
            Assert.Empty(_driver.FindElements(By.Id("TableOfLibros")));
            Assert.Empty(_driver.FindElements(By.Id("comprarLibros")));
        }
    }
}
