using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.ComprarLibros
{
    public class CUComprarLibros_UIT : UC_UIT, IClassFixture<PrepararDatosCompras>
    {
        public CUComprarLibros_UIT(ITestOutputHelper output, PrepararDatosCompras datos) : base(output)
        {
            // Preparamos los datos antes de cada prueba funcional.
            datos.PrepararPrueba();

            /*
            En appsettings.Development.json se ha configurado la URL de la API para que apunte a localhost.
            {
                "Logging": {
                    "LogLevel": {
                        "Default": "Information",
                        "Microsoft.AspNetCore": "Warning"
                    }
                },
                "AppForSEIIAPIClient_URL": "https://localhost:7206"
            }
            */

            Initial_step_opening_the_web_page();
            listlibros = new SelectCompras_PO(_driver, _output);
            detailcompra = new DetailCompra_PO(_driver, _output);
            createcompra = new CreateCompra_PO(_driver, _output);
        }

        private SelectCompras_PO listlibros;
        private DetailCompra_PO detailcompra;
        private CreateCompra_PO createcompra;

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

        // Datos del cliente utilizados en las pruebas de CreateCompra.

        private const string nombreCliente = "Ismael";
        private const string apellidosCliente = "Isvoranu";
        private const string direccionCliente = "Calle Prueba, 12";
        private const string telefonoCliente = "600000000";
        private const string codigoDescuento = "DESC10";

        private const string visa = "4";
        private const string paypal = "2";
        private const string googlePay = "1";
        private const string sinMetodoPago = "0";

        private void Precondition_perform_login()
        {
            Perform_login("ismael@test.com", "Password1234%");
        }

     // Pasos iniciales para acceder a la vista de selección de libros.
        private void InitialStepsForComprarLibros_UIT()
        {
            Precondition_perform_login();

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));

            wait.IgnoreExceptionTypes(
                typeof(OpenQA.Selenium.NoSuchElementException),
                typeof(OpenQA.Selenium.StaleElementReferenceException),
                typeof(OpenQA.Selenium.ElementClickInterceptedException));

            // Esperamos hasta que se complete la navegación a Comprar libros.
            wait.Until(d =>
            {
                if (new Uri(d.Url).AbsolutePath.Equals(
                    "/compras/selectcompras",
                    StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }

                var elemento = d.FindElement(By.Id("SelectCompras"));

                if (elemento.Displayed && elemento.Enabled)
                    elemento.Click();

                return false;
            });

            // Esperamos a que los filtros estén disponibles.
            wait.Until(d =>
                d.FindElement(By.Id("inputGenero")).Displayed &&
                d.FindElement(By.Id("searchLibros")).Displayed &&
                d.FindElement(By.Id("searchLibros")).Enabled);
        }

        // Pasos iniciales para acceder al formulario de compra con los libros seleccionados.
        private void InitialStepsForCreateCompra_UIT(List<string> titulos)
        {
            InitialStepsForComprarLibros_UIT();

            var librosIds = new List<int>();

            foreach (var titulo in titulos)
                librosIds.Add(listlibros.GetLibroId(titulo));

            listlibros.SelectLibros(librosIds);
            listlibros.ComprarLibros();

            createcompra.WaitForCreateCompra();

            // Establecemos la cantidad mínima válida para cada libro.
            foreach (var titulo in titulos)
            {
                int libroId = createcompra.GetLibroId(titulo);
                createcompra.ModifyCantidad(libroId, 2);
            }
        }

        // Introducimos los datos válidos utilizados por defecto en el formulario.
        private void FillValidCompraForm()
        {
            createcompra.FillCompraForm(direccionCliente, telefonoCliente, "", visa);
        }

        // Comprobamos los mensajes de validación generados en el formulario.
        // Los DTO generados de la Web pueden utilizar mensajes en inglés.
        private bool CheckValidationMessages(params string[] expectedMessages)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));

            var mensaje = wait.Until(d =>
            {
                var elemento = d.FindElement(By.Id("ResumenValidacionesCompra"));

                return !string.IsNullOrWhiteSpace(elemento.Text)
                    ? elemento.Text
                    : null;
            });

            _output.WriteLine($"Mensaje de validación obtenido: {mensaje}");

            return expectedMessages.Any(expected =>
                mensaje.Contains(expected, StringComparison.OrdinalIgnoreCase));
        }


        // ==========================================================
        // PRUEBAS FUNCIONALES DE SELECTCOMPRAS
        // ==========================================================

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU1_FB_CP01_MostrarLibrosDisponibles()
        {
            // Arrange
            var expectedLibros = new List<string[]>
            {
                new string[] { libroTitulo1, libroGenero1, libroEditorial1, libroFecha1, libroPrecio1 },
                new string[] { libroTitulo2, libroGenero2, libroEditorial2, libroFecha2, libroPrecio2 },
                new string[] { libroTitulo3, libroGenero3, libroEditorial3, libroFecha3, libroPrecio3 },
                new string[] { libroTitulo5, libroGenero5, libroEditorial5, libroFecha5, libroPrecio5 },
                new string[] { libroTitulo6, libroGenero6, libroEditorial6, libroFecha6, libroPrecio6 },
                new string[] { libroTitulo7, libroGenero7, libroEditorial7, libroFecha7, libroPrecio7 },
                new string[] { libroTitulo8, libroGenero8, libroEditorial8, libroFecha8, libroPrecio8 },
                new string[] { libroTitulo4, libroGenero4, libroEditorial4, libroFecha4, libroPrecio4 }
            };

            // Act
            InitialStepsForComprarLibros_UIT();

            // Esperamos a que se cargue la tabla antes de comprobar los libros.
            listlibros.WaitForBeingVisible(By.Id("TableOfLibros"));

            // Assert
            Assert.True(listlibros.CheckListOfLibros(expectedLibros));
            Assert.True(listlibros.CheckCarritoVacio());
            Assert.True(listlibros.CheckShoppingCart("0,00 €"));
        }


        [Theory]
        [InlineData("CP02", libroTitulo1, "", "20,50 €")]
        [InlineData("CP03", libroTitulo1, libroTitulo3, "44,50 €")]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU1_FB_SeleccionarLibros(string idCaso, string titulo1, string titulo2, string precioEsperado)
        {
            // Arrange
            var librosSeleccionados = new List<string> { titulo1 };

            if (idCaso == "CP03")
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
            if (idCaso == "CP03")
            {
                listlibros.ComprarLibros();

                Assert.True(listlibros.CheckNavegacionCreateCompra());
                Assert.True(listlibros.CheckLibrosEnCreateCompra(librosSeleccionados));
            }
        }


        [Fact(Skip = "Requiere preparar la base de datos de pruebas con todos los libros sin stock.")]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU1_FA0_CP04_NoLibrosDisponibles()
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
        [InlineData("CP05", "Ficción", "")]
        [InlineData("CP06", "", "20.50")]
        [InlineData("CP07", "Ficción", "22.00")]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU1_FA1_FiltrarPorGeneroYPrecio(string idCaso, string genero, string precio)
        {
            // Arrange
            var expectedLibros = new List<string[]>();

            switch (idCaso)
            {
                case "CP05":
                    expectedLibros.Add(new string[] { libroTitulo2, libroGenero2, libroEditorial2, libroFecha2, libroPrecio2 });
                    expectedLibros.Add(new string[] { libroTitulo3, libroGenero3, libroEditorial3, libroFecha3, libroPrecio3 });
                    expectedLibros.Add(new string[] { libroTitulo7, libroGenero7, libroEditorial7, libroFecha7, libroPrecio7 });
                    break;

                case "CP06":
                    expectedLibros.Add(new string[] { libroTitulo1, libroGenero1, libroEditorial1, libroFecha1, libroPrecio1 });
                    expectedLibros.Add(new string[] { libroTitulo4, libroGenero4, libroEditorial4, libroFecha4, libroPrecio4 });
                    break;

                case "CP07":
                    expectedLibros.Add(new string[] { libroTitulo2, libroGenero2, libroEditorial2, libroFecha2, libroPrecio2 });
                    expectedLibros.Add(new string[] { libroTitulo7, libroGenero7, libroEditorial7, libroFecha7, libroPrecio7 });
                    break;
            }

            // Act
            InitialStepsForComprarLibros_UIT();

            listlibros.WaitForBeingVisible(By.Id("TableOfLibros"));

            listlibros.FilterLibros(genero, precio);

            // Esperamos a que se muestre la tabla de resultados.
            listlibros.WaitForBeingVisible(By.Id("TableOfLibros"));

            // Assert
            Assert.True(listlibros.CheckListOfLibros(expectedLibros));
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU1_FA1_CP08_FiltroSinResultados()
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
        public void CU1_FA2_CP09_ComprarLibrosDeshabilitado()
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
        public void CU1_CP10_AccesoSinAutenticacion()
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
        [InlineData("CP11", 1, "Samuel Martínez", "Calle Hellín, Albacete, España", "600000001", "Visa", "15/10/2026 00:00:00", "DESC10", "45,50 €")]
        [InlineData("CP12", 2, "Manuel González", "Calle Talavera de la Reina, Toledo, España", "600000002", "PayPal", "16/10/2026 00:00:00", "Sin descuento", "30,00 €")]
        [InlineData("CP13", 3, "Ismael Isvoranu", "Calle post", "60000001", "Google Pay", "17/10/2026 00:00:00", "DESC10", "25,00 €")]
        [InlineData("CP14", 4, "Gabriel Esparcia", "Calle Isso, Isso ,España", "600000004", "Visa", "18/10/2026 00:00:00", "Sin descuento", "40,00 €")]
        [InlineData("CP15", 5, "Ismael Isvoranu", "Calle post", "60000001", "Visa", "30/11/2026 19:50:56", "DESC10", "85,00 €")]
        [Trait("LevelTesting", "Functional Testing")]        
        public void CU1_FB_MostrarDetalleCompra(string idCaso, int compraId, string nombreApellidos, string direccion, string telefono, string metodoPago, string fechaCompra, string codigoDescuento, string precioTotal)
        {
            // Arrange
            var expectedLibros = new List<string[]>();

            switch (idCaso)
            {
                case "CP11":
                    expectedLibros.Add(new string[] { libroTitulo1, libroGenero1, libroEditorial1, "4" });
                    break;

                case "CP12":
                    expectedLibros.Add(new string[] { libroTitulo2, libroGenero2, libroEditorial2, "3" });
                    break;

                case "CP13":
                    expectedLibros.Add(new string[] { libroTitulo4, libroGenero4, libroEditorial4, "5" });
                    break;

                case "CP14":
                    expectedLibros.Add(new string[] { libroTitulo3, libroGenero3, libroEditorial3, "4" });
                    break;

                case "CP15":
                    expectedLibros.Add(new string[] { libroTitulo1, libroGenero1, libroEditorial1, "2" });
                    expectedLibros.Add(new string[] { libroTitulo2, libroGenero2, libroEditorial2, "2" });
                    break;
            }

            // Act
            _driver.Navigate().GoToUrl(_URI + $"compras/detailcompra?CompraID={compraId}");

            Thread.Sleep(2000);

            // Assert
            Assert.True(detailcompra.CheckCustomerData(nombreApellidos, direccion, telefono));
            Assert.True(detailcompra.CheckCompraDetails(metodoPago, fechaCompra, codigoDescuento, precioTotal));
            Assert.True(detailcompra.CheckListOfLibrosComprados(expectedLibros));
        }


        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU1_CP16_CompraNoExistente()
        {
            // Arrange
            int compraId = 999999;
            string expectedError = $"No existe ninguna compra con id={compraId}.";

            // Act
            _driver.Navigate().GoToUrl(_URI + $"compras/detailcompra?CompraID={compraId}");

            Thread.Sleep(2000);

            // Assert
            Assert.True(detailcompra.CheckMessageError(expectedError));
            Assert.True(detailcompra.CheckCompraNotDisplayed());
        }


        // ==========================================================
        // PRUEBAS FUNCIONALES DE CREATECOMPRA
        // ==========================================================

        // CP17 y CP18: realizar correctamente una compra de uno o varios libros.
        // Se ejecutan en local porque modifican el stock y registran una compra.
        [Theory]
        [InlineData("CP17", visa, "Visa", "", "Sin descuento", "41,00 €")]
        [InlineData("CP18", paypal, "PayPal", codigoDescuento, codigoDescuento, "85,00 €")]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU1_FB_RealizarCompra(string idCaso, string metodoPago, string nombreMetodoPago, string descuento, string descuentoEsperado, string precioEsperado)
        {
            // Arrange
            var titulos = new List<string> { libroTitulo1 };

            var expectedLibros = new List<string[]>
            {
                new string[] { libroTitulo1, libroGenero1, libroEditorial1, libroPrecio1, "2" }
            };

            var expectedDetalle = new List<string[]>
            {
                new string[] { libroTitulo1, libroGenero1, libroEditorial1, "2" }
            };

            if (idCaso == "CP18")
            {
                titulos.Add(libroTitulo2);
                expectedLibros.Add(new string[] { libroTitulo2, libroGenero2, libroEditorial2, libroPrecio2, "2" });
                expectedDetalle.Add(new string[] { libroTitulo2, libroGenero2, libroEditorial2, "2" });
            }

            // Act
            InitialStepsForCreateCompra_UIT(titulos);

            createcompra.FillCompraForm(direccionCliente, telefonoCliente, descuento, metodoPago);

            // Comprobamos los datos antes de realizar la compra.
            Assert.True(createcompra.CheckCustomerData(nombreCliente, apellidosCliente));
            Assert.True(createcompra.CheckFormData(direccionCliente, telefonoCliente, descuento, metodoPago));
            Assert.True(createcompra.CheckListOfLibrosComprados(expectedLibros));
            Assert.True(createcompra.CheckPrecioTotal(precioEsperado));

            createcompra.ComprarLibros();

            Assert.True(createcompra.CheckConfirmacionCompra());

            DateTime inicioCompra = DateTime.Now;

            createcompra.ConfirmarCompra();

            // Assert
            Assert.True(createcompra.CheckNavegacionDetailCompra());

            DateTime finCompra = DateTime.Now;

            // Comprobamos que la compra tiene un identificador válido.
            var uri = new Uri(_driver.Url);

            string parametroCompra = uri.Query.TrimStart('?')
                .Split('&')
                .First(p => p.StartsWith("CompraID="));

            Assert.True(int.TryParse(parametroCompra.Split('=')[1], out int compraId));
            Assert.True(compraId > 0);

            _output.WriteLine($"Compra registrada con ID: {compraId}");

           // Comprobamos que la fecha corresponde a la ejecución de la prueba.
         // Utilizamos la hora local porque la API se ejecuta en nuestro ordenador.
            string fechaCompra = _driver.FindElement(By.Id("FechaCompra")).Text;

            Assert.True(DateTime.TryParseExact(
                fechaCompra,
                "dd/MM/yyyy HH:mm:ss",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out DateTime fechaRegistrada));

            Assert.InRange(fechaRegistrada, inicioCompra.AddSeconds(-1), finCompra.AddSeconds(1));
            // Reutilizamos el PageObject de DetailCompra para comprobar la compra registrada.
            Assert.True(detailcompra.CheckCustomerData(
                nombreCliente + " " + apellidosCliente,
                direccionCliente,
                telefonoCliente));

            Assert.True(detailcompra.CheckCompraDetails(
                nombreMetodoPago,
                fechaCompra,
                descuentoEsperado,
                precioEsperado));

            Assert.True(detailcompra.CheckListOfLibrosComprados(expectedDetalle));
        }


        // CP19 y CP20: eliminar un libro o todos los libros de la compra.
        [Theory]
        [InlineData("CP19", libroTitulo3, "41,00 €")]
        [InlineData("CP20", libroTitulo1, "0,00 €")]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU1_FA3_EliminarLibros(string idCaso, string tituloEliminar, string precioEsperado)
        {
            // Arrange
            var titulos = new List<string> { libroTitulo1 };

            if (idCaso == "CP19")
                titulos.Add(libroTitulo3);

            // Act
            InitialStepsForCreateCompra_UIT(titulos);

            FillValidCompraForm();

            int libroId = createcompra.GetLibroId(tituloEliminar);

            createcompra.RemoveLibro(libroId);

            // Assert
            Assert.True(createcompra.CheckLibroEliminado(tituloEliminar));
            Assert.True(createcompra.CheckPrecioTotal(precioEsperado));

            if (idCaso == "CP19")
            {
                var expectedLibros = new List<string[]>
                {
                    new string[] { libroTitulo1, libroGenero1, libroEditorial1, libroPrecio1, "2" }
                };

                Assert.True(createcompra.CheckListOfLibrosComprados(expectedLibros));
                Assert.True(createcompra.CheckComprarLibrosEnabled());
            }
            else
            {
                Assert.True(createcompra.CheckCompraVacia());
                Assert.True(createcompra.CheckComprarLibrosDisabled());
            }

            Assert.True(createcompra.CheckNavegacionCreateCompra());
        }


        // CP21: modificar la cantidad y comprobar el nuevo precio total.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU1_FA3_CP21_ModificarCantidad()
        {
            // Arrange
            InitialStepsForCreateCompra_UIT(new List<string> { libroTitulo1 });

            int libroId = createcompra.GetLibroId(libroTitulo1);

            Assert.True(createcompra.CheckCantidad(libroId, 2));
            Assert.True(createcompra.CheckPrecioTotal("41,00 €"));

            // Act
            createcompra.ModifyCantidad(libroId, 3);

            // Assert
            Assert.True(createcompra.CheckCantidad(libroId, 3));
            Assert.True(createcompra.CheckPrecioTotal("61,50 €"));
            Assert.True(createcompra.CheckComprarLibrosEnabled());
            Assert.True(createcompra.CheckNavegacionCreateCompra());
        }


        // CP22, CP23, CP24 y CP25: validar los campos del formulario.
        [Theory]
        [InlineData("CP22", "", telefonoCliente, "")]
        [InlineData("CP23", direccionCliente, "", "")]
        [InlineData("CP24", direccionCliente, telefonoCliente, "ABCD")]
        [InlineData("CP25", direccionCliente, telefonoCliente, "ABCDEFGHIJK")]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU1_FA4_DatosFormularioIncorrectos(string idCaso, string direccion, string telefono, string descuento)
        {
            // Arrange
            InitialStepsForCreateCompra_UIT(new List<string> { libroTitulo1 });

            createcompra.FillCompraForm(direccion, telefono, descuento, visa);

            // Act
            createcompra.ComprarLibros();

            // Assert
            switch (idCaso)
            {
                case "CP22":
                    Assert.True(CheckValidationMessages(
                        "The Direccion field is required",
                        "La dirección es obligatoria",
                        "El campo Direccion es obligatorio"));
                    break;

                case "CP23":
                    Assert.True(CheckValidationMessages(
                        "The Telefono field is required",
                        "El teléfono es obligatorio",
                        "El campo Telefono es obligatorio"));
                    break;

                case "CP24":
                case "CP25":
                    Assert.True(CheckValidationMessages(
                        "The field CodigoDescuento must be a string with a minimum length of 5 and a maximum length of 10",
                        "El código de descuento debe tener entre 5 y 10 caracteres",
                        "El campo CodigoDescuento debe ser una cadena con una longitud mínima de 5 y una longitud máxima de 10"));
                    break;
            }

            Assert.True(createcompra.CheckNavegacionCreateCompra());
            Assert.True(createcompra.CheckDialogClosed());
        }


        // CP26: comprobar que no se puede comprar con un teléfono incorrecto.
        // Se ejecuta en local porque la validación del formato se realiza en la API.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU1_FA4_CP26_TelefonoIncorrecto()
        {
            // Arrange
            InitialStepsForCreateCompra_UIT(new List<string> { libroTitulo1 });

            createcompra.FillCompraForm(direccionCliente, "abc", "", visa);

            // Act
            createcompra.ComprarLibros();

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));

            // Esperamos a que aparezca una validación o un diálogo.
            wait.Until(d =>
                d.FindElements(By.Id("DialogOKSaveDelete")).Any(e => e.Displayed)
                || d.FindElements(By.Id("ResumenValidacionesCompra"))
                    .Any(e => !string.IsNullOrWhiteSpace(e.Text)));

            // El DTO de la Web puede no incluir la validación del formato del teléfono.
            if (_driver.FindElements(By.Id("Button_DialogCancel")).Any(e => e.Displayed))
            {
                Assert.True(createcompra.CheckConfirmacionCompra());

                createcompra.ConfirmarCompra();

                Assert.True(createcompra.CheckMessageError("Formato de teléfono inválido"));
            }
            else if (_driver.FindElements(By.Id("DialogOKSaveDelete")).Any(e => e.Displayed))
            {
                Assert.True(createcompra.CheckMessageError("Formato de teléfono inválido"));
            }
            else
            {
                Assert.True(CheckValidationMessages(
                    "Formato de teléfono inválido",
                    "The Telefono field is not a valid phone number",
                    "El campo Telefono no es un número de teléfono válido"));
            }

            // Assert
            Assert.True(createcompra.CheckNavegacionCreateCompra());
        }


        // CP27: intentar comprar sin seleccionar un método de pago.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU1_FA4_CP27_SinMetodoPago()
        {
            // Arrange
            InitialStepsForCreateCompra_UIT(new List<string> { libroTitulo1 });

            createcompra.FillCompraForm(direccionCliente, telefonoCliente, "", sinMetodoPago);

            // Act
            createcompra.ComprarLibros();

            // Assert
            Assert.True(createcompra.CheckMessageError("Debe seleccionar un método de pago."));
            Assert.True(createcompra.CheckNavegacionCreateCompra());
            Assert.Empty(_driver.FindElements(By.Id("Button_DialogCancel")));
        }


        // CP28: comprobar la cantidad mínima de dos unidades.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU1_FA4_CP28_CantidadIncorrecta()
        {
            // Arrange
            InitialStepsForCreateCompra_UIT(new List<string> { libroTitulo1 });

            FillValidCompraForm();

            int libroId = createcompra.GetLibroId(libroTitulo1);

            // Act
            createcompra.ModifyCantidad(libroId, 1);

            createcompra.ComprarLibros();

            // Assert
            Assert.True(createcompra.CheckCantidad(libroId, 1));
            Assert.True(createcompra.CheckCantidadInvalida(libroId));
            Assert.True(createcompra.CheckNavegacionCreateCompra());

            // No debe aparecer un diálogo que permita confirmar la compra.
            Assert.Empty(_driver.FindElements(By.Id("Button_DialogCancel")));
        }


        // CP29 y CP30: comprobar los errores devueltos por el controlador.
        // Se ejecutan en local para evitar modificar el perfil del cliente en Azure.
        [Theory]
        [InlineData("CP29", direccionCliente, 11, "No hay stock suficiente para 'La sombra del viento'.")]
        [InlineData("CP30", "Mayor, 12", 2, "¡Error! La dirección de envío debe contener la palabra Calle")]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU1_FA4_ErrorCreateCompra(string idCaso, string direccion, int cantidad, string errorEsperado)
        {
            // Arrange
            InitialStepsForCreateCompra_UIT(new List<string> { libroTitulo1 });

            int libroId = createcompra.GetLibroId(libroTitulo1);

            createcompra.ModifyCantidad(libroId, cantidad);

            createcompra.FillCompraForm(direccion, telefonoCliente, "", visa);

            // Act
            createcompra.ComprarLibros();

            Assert.True(createcompra.CheckConfirmacionCompra());

            createcompra.ConfirmarCompra();

            // Assert
            Assert.True(createcompra.CheckMessageError(errorEsperado));
            Assert.True(createcompra.CheckNavegacionCreateCompra());
            Assert.True(createcompra.CheckCantidad(libroId, cantidad));
        }


        // CP31: modificar los libros manteniendo la información introducida.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU1_FA5_CP31_ModificarLibrosConservarDatos()
        {
            // Arrange
            InitialStepsForCreateCompra_UIT(new List<string> { libroTitulo1 });

            createcompra.FillCompraForm(direccionCliente, telefonoCliente, codigoDescuento, googlePay);

            // Act
            createcompra.ModifyLibros();

            Assert.True(createcompra.CheckNavegacionSelectCompras());
            Assert.True(listlibros.CheckSelectedLibros(new List<string> { libroTitulo1 }));

            // Añadimos otro libro sin eliminar el seleccionado anteriormente.
            int libroId3 = listlibros.GetLibroId(libroTitulo3);

            listlibros.SelectLibros(new List<int> { libroId3 });

            Assert.True(listlibros.CheckSelectedLibros(new List<string> { libroTitulo1, libroTitulo3 }));

            listlibros.ComprarLibros();

            createcompra.WaitForCreateCompra();

            // Assert
            Assert.True(createcompra.CheckCustomerData(nombreCliente, apellidosCliente));

            Assert.True(createcompra.CheckFormData(
                direccionCliente,
                telefonoCliente,
                codigoDescuento,
                googlePay));

            int libroId1 = createcompra.GetLibroId(libroTitulo1);

            Assert.True(createcompra.CheckCantidad(libroId1, 2));
            Assert.True(createcompra.CheckCantidad(libroId3, 1));
            Assert.True(createcompra.CheckPrecioTotal("65,00 €"));

            // Establecemos una cantidad válida para el libro añadido.
            createcompra.ModifyCantidad(libroId3, 2);

            var expectedLibros = new List<string[]>
            {
                new string[] { libroTitulo1, libroGenero1, libroEditorial1, libroPrecio1, "2" },
                new string[] { libroTitulo3, libroGenero3, libroEditorial3, libroPrecio3, "2" }
            };

            Assert.True(createcompra.CheckListOfLibrosComprados(expectedLibros));
            Assert.True(createcompra.CheckPrecioTotal("89,00 €"));

            Assert.True(createcompra.CheckFormData(
                direccionCliente,
                telefonoCliente,
                codigoDescuento,
                googlePay));
        }


        // CP32, CP33, CP34 y CP35: comprobar los campos específicos de los métodos de pago.
        [Theory]
        [InlineData("CP32", sinMetodoPago, visa)]
        [InlineData("CP33", visa, googlePay)]
        [InlineData("CP34", googlePay, paypal)]
        [InlineData("CP35", visa, sinMetodoPago)]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU1_CamposMetodoPago(string idCaso, string metodoInicial, string metodoFinal)
        {
            // Arrange
            InitialStepsForCreateCompra_UIT(new List<string> { libroTitulo1 });

            createcompra.SelectMetodoPago(metodoInicial);

            // Act
            createcompra.SelectMetodoPago(metodoFinal);

            // Assert
            switch (idCaso)
            {
                case "CP32":
                    Assert.True(createcompra.CheckCamposVisa());
                    Assert.True(_driver.FindElement(By.Id("NumeroTarjeta")).Enabled);
                    Assert.True(_driver.FindElement(By.Id("FechaCaducidad")).Enabled);
                    break;

                case "CP33":
                    Assert.True(createcompra.CheckCamposGooglePay());
                    Assert.True(_driver.FindElement(By.Id("CorreoGooglePay")).Enabled);
                    break;

                case "CP34":
                    Assert.True(createcompra.CheckCamposPayPal());
                    Assert.True(_driver.FindElement(By.Id("TelefonoPayPal")).Enabled);
                    break;

                case "CP35":
                    Assert.True(createcompra.CheckSinCamposPago());
                    break;
            }

            Assert.True(createcompra.CheckNavegacionCreateCompra());
        }


        // CP36: comprobar el formato automático de la fecha de caducidad.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU1_CP36_FormatoFechaCaducidad()
        {
            // Arrange
            InitialStepsForCreateCompra_UIT(new List<string> { libroTitulo1 });

            createcompra.SelectMetodoPago(visa);

            Assert.True(createcompra.CheckCamposVisa());

            // Act
            createcompra.InputFechaCaducidad("0429");

            // Assert
            Assert.True(createcompra.CheckFechaCaducidad("04/29"));
            Assert.True(createcompra.CheckNavegacionCreateCompra());
        }


        // CP37: cancelar el diálogo de confirmación de la compra.
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU1_CP37_CancelarCompra()
        {
            // Arrange
            InitialStepsForCreateCompra_UIT(new List<string> { libroTitulo1 });

            FillValidCompraForm();

            var expectedLibros = new List<string[]>
            {
                new string[] { libroTitulo1, libroGenero1, libroEditorial1, libroPrecio1, "2" }
            };

            // Act
            createcompra.ComprarLibros();

            Assert.True(createcompra.CheckConfirmacionCompra());

            createcompra.CancelarCompra();

            // Assert
            Assert.True(createcompra.CheckDialogClosed());
            Assert.True(createcompra.CheckNavegacionCreateCompra());
            Assert.True(createcompra.CheckListOfLibrosComprados(expectedLibros));
            Assert.True(createcompra.CheckPrecioTotal("41,00 €"));

            Assert.True(createcompra.CheckFormData(
                direccionCliente,
                telefonoCliente,
                "",
                visa));

            Assert.True(createcompra.CheckComprarLibrosEnabled());
        }

        //CP38 EXAMEN
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU1_CP38_Examen()
        {
        //Arrange
        InitialStepsForComprarLibros_UIT();

                listlibros.WaitForBeingVisible(By.Id("TableOfLibros"));

                //Act
                
                //Filtramos por género y seleccionamos el primer libro.
                listlibros.FilterLibros("Misterio", "");

                listlibros.WaitForBeingVisible(By.Id("TableOfLibros"));
                
                int libroId1 = listlibros.GetLibroId(libroTitulo1);

                listlibros.SelectLibros(new List<int> {libroId1});

                Assert.True(listlibros.CheckSelectedLibros(new List<string>{libroTitulo1}));

                Assert.True(listlibros.CheckShoppingCart("20,50 €"));


                //Filtramos por precio y seleccionamos el primer libro.
                listlibros.FilterLibros("", "22.00");
                
                listlibros.WaitForBeingVisible(By.Id("TableOfLibros"));
                
                int libroId2 = listlibros.GetLibroId(libroTitulo2);

                listlibros.SelectLibros(new List<int> {libroId2});

                Assert.True(listlibros.CheckSelectedLibros(new List<string>{libroTitulo1,libroTitulo2}));

                Assert.True(listlibros.CheckShoppingCart("42,50 €"));


                //Accedemos al formulario de compra
                listlibros.ComprarLibros();

                createcompra.WaitForCreateCompra();


                //Eliminamos el primer libro.
                int idEliminar=createcompra.GetLibroId(libroTitulo1);

                createcompra.RemoveLibro(idEliminar);

                Assert.True(createcompra.CheckLibroEliminado(libroTitulo1));


                //Establecemos cantidad válida para el libro restante
                int idRestante=createcompra.GetLibroId(libroTitulo2);

                createcompra.ModifyCantidad(idRestante,2);

                //Rellenamos el formulario
                FillValidCompraForm();

                var expectedLibros = new List<string[]>
                {
                    new string[] { libroTitulo2, libroGenero2, libroEditorial2, libroPrecio2, "2" }
                };

                Assert.True(createcompra.CheckListOfLibrosComprados(expectedLibros));
                Assert.True(createcompra.CheckCantidad(idRestante, 2));
                Assert.True(createcompra.CheckPrecioTotal("44,00 €"));

                Assert.True(createcompra.CheckCustomerData(nombreCliente, apellidosCliente));

                Assert.True(createcompra.CheckFormData(
                    direccionCliente, telefonoCliente, "", visa));

                //Confirmamos la compra.
                createcompra.ComprarLibros();

                Assert.True(createcompra.CheckConfirmacionCompra());

                DateTime inicioCompra = DateTime.Now;

                createcompra.ConfirmarCompra();

                // Assert

                //Comprobamos la navegación al detalle.
                Assert.True(createcompra.CheckNavegacionDetailCompra());

                DateTime finCompra = DateTime.Now;

                // Comprobamos que se ha generado un ID de compra válido.
                var uri = new Uri(_driver.Url);

                string parametroCompra = uri.Query.TrimStart('?')
                    .Split('&')
                    .First(p => p.StartsWith("CompraID="));

                Assert.True(int.TryParse(
                    parametroCompra.Split('=')[1], out int compraId));

                Assert.True(compraId > 0);

                // Comprobamos la fecha de la compra.
                string fechaCompra = _driver.FindElement(By.Id("FechaCompra")).Text;

                Assert.True(DateTime.TryParseExact(
                    fechaCompra,
                    "dd/MM/yyyy HH:mm:ss",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out DateTime fechaRegistrada));

                Assert.InRange(fechaRegistrada,
                    inicioCompra.AddSeconds(-1),
                    finCompra.AddSeconds(1));

                // Comprobamos los datos del cliente.
                Assert.True(detailcompra.CheckCustomerData(
                    nombreCliente + " " + apellidosCliente,
                    direccionCliente,
                    telefonoCliente));

                // Comprobamos los datos de la compra.
                Assert.True(detailcompra.CheckCompraDetails(
                    "Visa", fechaCompra, "Sin descuento", "44,00 €"));

                // Comprobamos que solo se ha comprado el segundo libro.
                var expectedDetalle = new List<string[]>
                {
                    new string[] { libroTitulo2, libroGenero2, libroEditorial2, "2" }
                };

                Assert.True(detailcompra.CheckListOfLibrosComprados(expectedDetalle));
            }

    }

    
}