using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.ComprarLibros
{
    public class CUComprarLibros_UIT : UC_UIT
    {
        public CUComprarLibros_UIT(ITestOutputHelper output) : base(output)
        {
            Initial_step_opening_the_web_page();
            listlibros = new SelectCompras_PO(_driver, _output);
            detailcompra = new DetailCompra_PO(_driver, _output);
        }

        private SelectCompras_PO listlibros;
        private DetailCompra_PO detailcompra;

        // Datos de los libros utilizados en las pruebas funcionales.

        private const string libroTitulo1 = "La sombra del viento";
        private const string libroGenero1 = "Misterio";
        private const string libroEditorial1 = "Planeta";
        private const string libroFecha1 = "01/04/2001";
        private const string libroPrecio1 = "20,50 €";

        private const string libroTitulo2 = "El juego del ángel";
        private const string libroGenero2 = "Ficción";
        private const string libroEditorial2 = "Planeta";
        private const string libroFecha2 = "17/04/2008";
        private const string libroPrecio2 = "22,00 €";

        private const string libroTitulo3 = "Los detectives salvajes";
        private const string libroGenero3 = "Ficción";
        private const string libroEditorial3 = "Anagrama";
        private const string libroFecha3 = "01/01/1998";
        private const string libroPrecio3 = "24,00 €";

        private const string libroTitulo4 = "Harry Potter y la piedra filosofal";
        private const string libroGenero4 = "Fantasía";
        private const string libroEditorial4 = "Salamandra";
        private const string libroFecha4 = "26/06/1997";
        private const string libroPrecio4 = "19,99 €";

        private const string libroTitulo5 = "Patria";
        private const string libroGenero5 = "Novela";
        private const string libroEditorial5 = "Tusquets Editores";
        private const string libroFecha5 = "01/09/2016";
        private const string libroPrecio5 = "21,00 €";

        private const string libroTitulo6 = "En el blanco";
        private const string libroGenero6 = "Misterio";
        private const string libroEditorial6 = "Tusquets Editores";
        private const string libroFecha6 = "01/09/2016";
        private const string libroPrecio6 = "21,00 €";

        private const string libroTitulo7 = "Berserk";
        private const string libroGenero7 = "Ficción";
        private const string libroEditorial7 = "Tusquets Editores";
        private const string libroFecha7 = "01/09/2016";
        private const string libroPrecio7 = "21,00 €";

        private const string libroTitulo8 = "Cinco semanas en globo";
        private const string libroGenero8 = "Novela";
        private const string libroEditorial8 = "Tusquets Editores";
        private const string libroFecha8 = "01/09/2016";
        private const string libroPrecio8 = "21,00 €";

        private const string mensajeNoLibros = "No hay libros disponibles para comprar con esos filtros.";

        // Precondición de las pruebas de SelectCompras.
        private void Precondition_perform_login()
        {
            Perform_login("ismael@test.com", "Password1234%");
        }

        // Pasos iniciales para acceder a la vista de selección de libros.
        private void InitialStepsForComprarLibros_UIT()
        {
            Precondition_perform_login();

            listlibros.WaitForBeingVisible(By.Id("SelectCompras"));

            Thread.Sleep(2000);

            _driver.FindElement(By.Id("SelectCompras")).Click();

            listlibros.WaitForBeingVisible(By.Id("inputGenero"));
            listlibros.WaitForBeingClickable(By.Id("searchLibros"));
        }


        // ==========================================================
        // PRUEBAS FUNCIONALES DE SELECTCOMPRAS
        // ==========================================================

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU1_FB_CP28_MostrarLibrosDisponibles()
        {
            // Arrange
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
            Assert.True(listlibros.CheckListOfLibros(expectedLibros));
            Assert.True(listlibros.CheckCarritoVacio());
            Assert.True(listlibros.CheckShoppingCart("0,00 €"));
        }


        [Theory]
        [InlineData("CP29", libroTitulo1, "", "20,50 €")]
        [InlineData("CP30", libroTitulo1, libroTitulo3, "44,50 €")]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU1_FB_SeleccionarLibros(string idCaso, string titulo1, string titulo2, string precioEsperado)
        {
            // Arrange
            var librosSeleccionados = new List<string> { titulo1 };

            if (idCaso == "CP30")
                librosSeleccionados.Add(titulo2);

            // Act
            InitialStepsForComprarLibros_UIT();

            var librosIds = new List<int>();

            foreach (var titulo in librosSeleccionados)
                librosIds.Add(listlibros.GetLibroId(titulo));

            listlibros.SelectLibros(librosIds);

            // Assert
            Assert.True(listlibros.CheckSelectedLibros(librosSeleccionados));
            Assert.True(listlibros.CheckShoppingCart(precioEsperado));

            foreach (var libroId in librosIds)
                Assert.True(listlibros.CheckLibroAnadido(libroId));

            Assert.True(listlibros.CheckComprarLibrosEnabled());

            // Comprobamos que se mantienen los libros seleccionados
            // al continuar con la compra.
            if (idCaso == "CP30")
            {
                listlibros.ComprarLibros();

                Assert.True(listlibros.CheckNavegacionCreateCompra());
                Assert.True(listlibros.CheckLibrosEnCreateCompra(librosSeleccionados));
            }
        }


        [Fact(Skip = "Requiere preparar la base de datos de pruebas con todos los libros sin stock.")]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU1_FA0_CP03_NoLibrosDisponibles()
        {
            // Act
            InitialStepsForComprarLibros_UIT();

            // Assert
            Assert.True(listlibros.CheckMessageErrorNotAvailableLibros(mensajeNoLibros));
            Assert.Empty(_driver.FindElements(By.Id("TableOfLibros")));
            Assert.True(listlibros.CheckCarritoVacio());
            Assert.True(listlibros.CheckComprarLibrosDisabled());
        }


        [Theory]
        [InlineData("CP04", "Ficción", "")]
        [InlineData("CP05", "", "20.50")]
        [InlineData("CP06", "Ficción", "22.00")]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU1_FA1_FiltrarPorGeneroYPrecio(string idCaso, string genero, string precio)
        {
            // Arrange
            var expectedLibros = new List<string[]>();

            switch (idCaso)
            {
                case "CP04":
                    expectedLibros.Add(new string[] { libroTitulo3, libroGenero3, libroEditorial3, libroFecha3, libroPrecio3 });
                    expectedLibros.Add(new string[] { libroTitulo7, libroGenero7, libroEditorial7, libroFecha7, libroPrecio7 });
                    break;

                case "CP05":
                    expectedLibros.Add(new string[] { libroTitulo1, libroGenero1, libroEditorial1, libroFecha1, libroPrecio1 });
                    expectedLibros.Add(new string[] { libroTitulo4, libroGenero4, libroEditorial4, libroFecha4, libroPrecio4 });
                    break;

                case "CP06":
                    expectedLibros.Add(new string[] { libroTitulo7, libroGenero7, libroEditorial7, libroFecha7, libroPrecio7 });
                    break;
            }

            // Act
            InitialStepsForComprarLibros_UIT();

            listlibros.FilterLibros(genero, precio);

            // Assert
            Assert.True(listlibros.CheckListOfLibros(expectedLibros));
        }


        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU1_FA1_CP07_FiltroSinResultados()
        {
            // Act
            InitialStepsForComprarLibros_UIT();

            listlibros.FilterLibros("Ficción", "10.00");

            // Assert
            Assert.True(listlibros.CheckMessageErrorNotAvailableLibros(mensajeNoLibros));
            Assert.Empty(_driver.FindElements(By.Id("TableOfLibros")));
            Assert.True(listlibros.CheckCarritoVacio());
            Assert.True(listlibros.CheckComprarLibrosDisabled());
        }


        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU1_FA2_CP08_ComprarLibrosDeshabilitado()
        {
            // Act
            InitialStepsForComprarLibros_UIT();

            // Assert
            Assert.True(listlibros.CheckCarritoVacio());
            Assert.True(listlibros.CheckShoppingCart("0,00 €"));
            Assert.True(listlibros.CheckComprarLibrosDisabled());
        }


        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU1_CP31_AccesoSinAutenticacion()
        {
            // Act
            _driver.Navigate().GoToUrl(_URI + "compras/selectcompras");

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));

            wait.Until(d => new Uri(d.Url).AbsolutePath.Equals("/Account/Login", StringComparison.OrdinalIgnoreCase));

            // Assert
            Assert.True(new Uri(_driver.Url).AbsolutePath.Equals("/Account/Login", StringComparison.OrdinalIgnoreCase));
            Assert.Empty(_driver.FindElements(By.Id("TableOfLibros")));
            Assert.Empty(_driver.FindElements(By.Id("comprarLibros")));
        }


        // ==========================================================
        // PRUEBAS FUNCIONALES DE DETAILCOMPRA
        // ==========================================================

        [Theory]
        [InlineData("CP32", 1, "Samuel Martínez", "Calle Hellín, Albacete, España", "+34 45734739457", "Visa", "15/10/2026 00:00:00", "DESC10", "45,50 €")]
        [InlineData("CP33", 2, "Manuel González", "Calle Talavera de la Reina, Toledo", "600000002", "PayPal", "16/10/2026 00:00:00", "Sin descuento", "30,00 €")]
        [InlineData("CP34", 3, "Ismael Isvoranu", "Calle post", "60000001", "Google Pay", "17/10/2026 00:00:00", "DESC10", "25,00 €")]
        [InlineData("CP35", 4, "Gabriel Esparcia", "Calle mi casa", "600000004", "Visa", "18/10/2026 00:00:00", "Sin descuento", "40,00 €")]
        [InlineData("CP36", 5, "Ismael Isvoranu", "Calle post", "60000001", "Visa", "30/11/2026 18:35:49", "DESC10", "85,00 €")]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU1_FB_MostrarDetalleCompra(string idCaso, int compraId, string nombreApellidos, string direccion, string telefono, string metodoPago, string fechaCompra, string codigoDescuento, string precioTotal)
        {
            // Arrange: preparamos los libros esperados según la compra consultada.
            var expectedLibros = new List<string[]>();

            switch (idCaso)
            {
                case "CP32":
                    expectedLibros.Add(new string[] { libroTitulo1, libroGenero1, libroEditorial1, "4" });
                    break;

                case "CP33":
                    expectedLibros.Add(new string[] { libroTitulo2, libroGenero2, libroEditorial2, "3" });
                    break;

                case "CP34":
                    expectedLibros.Add(new string[] { libroTitulo4, libroGenero4, libroEditorial4, "5" });
                    break;

                case "CP35":
                    expectedLibros.Add(new string[] { libroTitulo3, libroGenero3, libroEditorial3, "4" });
                    break;

                case "CP36":
                    expectedLibros.Add(new string[] { libroTitulo1, libroGenero1, libroEditorial1, "2" });
                    expectedLibros.Add(new string[] { libroTitulo2, libroGenero2, libroEditorial2, "2" });
                    break;
            }

            // Act: accedemos directamente al detalle de una compra existente.
            _driver.Navigate().GoToUrl(_URI + $"compras/detailcompra?CompraID={compraId}");

            Thread.Sleep(2000);

            // Assert: comprobamos los datos del cliente.
            Assert.True(detailcompra.CheckCustomerData(nombreApellidos, direccion, telefono));

            // Comprobamos los datos generales de la compra.
            Assert.True(detailcompra.CheckCompraDetails(metodoPago, fechaCompra, codigoDescuento, precioTotal));

            // Comprobamos los libros comprados y sus cantidades.
            Assert.True(detailcompra.CheckListOfLibrosComprados(expectedLibros));
        }


        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU1_CP37_CompraNoExistente()
        {
            // Arrange
            int compraId = 999999;
            string expectedError = $"No existe ninguna compra con id={compraId}.";

            // Act: intentamos acceder al detalle de una compra inexistente.
            _driver.Navigate().GoToUrl(_URI + $"compras/detailcompra?CompraID={compraId}");

            Thread.Sleep(2000);

            // Assert: comprobamos que aparece el mensaje de error
            // y que no se muestra la información de la compra.
            Assert.True(detailcompra.CheckMessageError(expectedError));
            Assert.True(detailcompra.CheckCompraNotDisplayed());
        }
    }
}