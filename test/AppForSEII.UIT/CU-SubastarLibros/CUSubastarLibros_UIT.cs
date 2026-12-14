using AppForSEII.UIT.CUSubastarLibros_UIT;
using AppForSEII.UIT.Shared;
using System.Diagnostics;   //para el método de actualizar stock
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit;
using Xunit.Abstractions;

namespace AppForSEII.UIT.SubastarLibros
{
    // xUnit instancia esta clase UNA sola vez antes de ejecutar los tests de CUSubastarLibros_UIT
    public class SubastaStockFixture
    {
        public SubastaStockFixture()
        {
            CUSubastarLibros_UIT.ActualizarStockLibros(10);
        }
    }
    public class CUSubastarLibros_UIT : UC_UIT, IClassFixture<SubastaStockFixture>
    {
        public CUSubastarLibros_UIT(ITestOutputHelper output) : base(output)
        {
            //ActualizarStockLibros(10);
            Initial_step_opening_the_web_page();
            listlibros = new SeleccionarSubastas_PO(_driver, _output);
            detailsubasta = new DetailsSubasta_PO(_driver, _output);
            createsubasta = new CreateSubasta_PO(_driver, _output);
        }

        internal static void ActualizarStockLibros(int stock)
        {
            var psi = new ProcessStartInfo
            {
                FileName = "sqlcmd",
                Arguments = $"-S localhost\\SQLEXPRESS -E -C -d AppForSEII_Web-26-27 -Q \"UPDATE dbo.Libros SET Stock = {stock};\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = Process.Start(psi);
            process?.WaitForExit();
        }

        private SeleccionarSubastas_PO listlibros;
        private DetailsSubasta_PO detailsubasta;
        private CreateSubasta_PO createsubasta;

        // Datos de usuario para pruebas
        private const string nombreUsuario = "Gabriel";
        private const string apellidosUsuario = "Esparcia";
        private const string telefonoUsuario = "600000004";
        private const string descripcionValida = "Soy una descripcion muy valida";
        private const string descripcionNOValidaLarga = "Soy una descripcion MUY larga, tengo aproximadamente más de 100 caracteres. Con esta frase llego a los 100.";
        private const string descripcionNOValidaCorta = "Desc MUY corta";
        



        // Datos de los libros utilizados en las pruebas funcionales.
        private const string libroTitulo1 = "La sombra del viento";
        private const string libroEditorial1 = "Planeta";
        private const string libroAutor1 = "Carlos Ruiz Zafón";
        private const string libroTipo1 = "Tapa Dura";

        private const string libroTitulo2 = "El juego del ángel";
        private const string libroEditorial2 = "Planeta";
        private const string libroAutor2 = "Carlos Ruiz Zafón";
        private const string libroTipo2 = "Bolsillo";

        private const string libroTitulo3 = "Los detectives salvajes";
        private const string libroEditorial3 = "Anagrama";
        private const string libroAutor3 = "Roberto Bolaño";
        private const string libroTipo3 = "Tapa Dura";

        private const string libroTitulo4 = "Harry Potter y la piedra filosofal";
        private const string libroEditorial4 = "Salamandra";
        private const string libroAutor4 = "J.K. Rowling";
        private const string libroTipo4 = "Tapa Dura";

        private const string libroTitulo5 = "Patria";
        private const string libroEditorial5 = "Tusquets Editores";
        private const string libroAutor5 = "Fernando Aramburu";
        private const string libroTipo5 = "Bolsillo";

        private const string libroTitulo6 = "En el blanco";
        private const string libroEditorial6 = "Tusquets Editores";
        private const string libroAutor6 = "Ken Follet";
        private const string libroTipo6 = "Bolsillo";

        private const string libroTitulo7 = "Berserk";
        private const string libroEditorial7 = "Tusquets Editores";
        private const string libroAutor7 = "Kentaro Miura";
        private const string libroTipo7 = "Bolsillo";

        private const string libroTitulo8 = "Cinco semanas en globo";
        private const string libroEditorial8 = "Tusquets Editores";
        private const string libroAutor8 = "Julio Verne";
        private const string libroTipo8 = "Bolsillo";

        private const string mensajeNoLibros = "No hay libros disponibles para subastar con los criterios seleccionados.";


        // Precondición de las pruebas de SelectSubastas.
        private void Precondition_perform_login()
        {
            Perform_login("gabriel@test.com", "Password1234%");
        }

        // Pasos iniciales para acceder a la vista de selección de libros.
        private void InitialStepsForSubastarLibros_UIT()
        {
            Precondition_perform_login();

            Thread.Sleep(1500);

            for (int intento = 0; intento < 3; intento++)
            {
                try
                {
                    listlibros.WaitForBeingClickable(By.Id("SeleccionarSubastas"));
                    _driver.FindElement(By.Id("SeleccionarSubastas")).Click();
                    break;
                }
                catch (StaleElementReferenceException)
                {
                    Thread.Sleep(500);
                }
            }

            Thread.Sleep(1000);

            for (int intento = 0; intento < 3; intento++)
            {
                try
                {
                    listlibros.WaitForBeingVisible(By.Id("libroTitulo"));
                    listlibros.WaitForBeingClickable(By.Id("buscarLibros"));
                    break;
                }
                catch (StaleElementReferenceException)
                {
                    Thread.Sleep(500);
                }
            }
        }



        // PRUEBAS FUNCIONALES DE SELECTSUBASTAS
        //CDP1: visualizar la lista de libros
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU3_FB_MostrarLibrosDisponibles()
        {
            // Arrange
            var expectedLibros = new List<string[]>
            {
                new string[] { libroTitulo1, libroEditorial1, libroAutor1, libroTipo1 },
                new string[] { libroTitulo2, libroEditorial2, libroAutor2, libroTipo2 },
                new string[] { libroTitulo3, libroEditorial3, libroAutor3, libroTipo3 },
                new string[] { libroTitulo5, libroEditorial5, libroAutor5, libroTipo5 },
                new string[] { libroTitulo6, libroEditorial6, libroAutor6, libroTipo6 },
                new string[] { libroTitulo7, libroEditorial7, libroAutor7, libroTipo7 },
                new string[] { libroTitulo8, libroEditorial8, libroAutor8, libroTipo8 },
                new string[] { libroTitulo4, libroEditorial4, libroAutor4, libroTipo4 }
            };

            // Act
            InitialStepsForSubastarLibros_UIT();

            // Assert
            Assert.True(listlibros.CheckListOfLibros(expectedLibros));
            Assert.True(listlibros.CheckCarritoVacio());
            Assert.True(listlibros.CheckPujarLibrosDisabled());
        }   


        //CDP2 y CDP3: Seleccionar libros y continuar
        [Theory]
        [InlineData("CP_UnLibro", libroTitulo1, "")]
        [InlineData("CP_VariosLibros", libroTitulo1, libroTitulo2)]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU3_FB_SeleccionarLibros(string idCaso, string titulo1, string titulo2)
        {
            // Arrange
            var librosSeleccionados = new List<string> { titulo1 };
            if (idCaso == "CP_VariosLibros")
                librosSeleccionados.Add(titulo2);

            // Act
            InitialStepsForSubastarLibros_UIT();
            listlibros.SelectLibros(librosSeleccionados);

            // Assert
            Assert.True(listlibros.CheckSelectedLibros(librosSeleccionados));
            foreach (var titulo in librosSeleccionados)
                Assert.True(listlibros.CheckLibroAnadido(titulo));

            Assert.True(listlibros.CheckPujarLibrosEnabled());

            // Comprobamos que al pulsar Pujar redirige a la vista de creación de subasta
            if (idCaso == "CP_VariosLibros")
            {
                listlibros.PujarLibros();
                Assert.True(listlibros.CheckNavegacionCreateSubasta());
            }
        }


        //CDP4: Notificar al usuario de que no hay libros disponibles
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU3_FA0_CP03_NoLibrosDisponibles()
        {
            try
            {
                // Arrange: dejamos todos los libros sin stock solo para este caso
                ActualizarStockLibros(0);

                // Act
                InitialStepsForSubastarLibros_UIT();

                // Assert
                Assert.True(listlibros.CheckMessageErrorNotAvailableLibros(mensajeNoLibros));
                Assert.Empty(_driver.FindElements(By.Id("TablaLibros")));
                Assert.True(listlibros.CheckCarritoVacio());
                Assert.True(listlibros.CheckPujarLibrosDisabled());
            }
            finally
            {
                // Restauramos el stock al terminar, tanto si pasa como si falla
                ActualizarStockLibros(10);
            }
        }


        //CDP5, CDP6 y CDP7: filtrar libros por título y editorial
        [Theory]
        [InlineData("CP_Titulo", "La sombra del viento", "")]
        [InlineData("CP_Editorial", "", "Tusquets Editores")]
        [InlineData("CP_Ambos", "Los detectives salvajes", "Anagrama")]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU3_FA1_FiltrarPorTituloYEditorial(string idCaso, string titulo, string editorial)
        {
            // Arrange
            var expectedLibros = new List<string[]>();

            switch (idCaso)
            {
                case "CP_Titulo":
                    expectedLibros.Add(new string[] { libroTitulo1, libroEditorial1, libroAutor1, libroTipo1 });
                    break;

                case "CP_Editorial":
                    expectedLibros.Add(new string[] { libroTitulo5, libroEditorial5, libroAutor5, libroTipo5 });
                    expectedLibros.Add(new string[] { libroTitulo6, libroEditorial6, libroAutor6, libroTipo6 });
                    expectedLibros.Add(new string[] { libroTitulo7, libroEditorial7, libroAutor7, libroTipo7 });
                    expectedLibros.Add(new string[] { libroTitulo8, libroEditorial8, libroAutor8, libroTipo8 });
                    break;

                case "CP_Ambos":
                    expectedLibros.Add(new string[] { libroTitulo3, libroEditorial3, libroAutor3, libroTipo3 });
                    break;
            }

            // Act
            InitialStepsForSubastarLibros_UIT();
            listlibros.FilterLibros(titulo, editorial);

            // Assert
            Assert.True(listlibros.CheckListOfLibros(expectedLibros));
        }


        //CDP8: no se encuentran libros que coincidan
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU3_FA1_FiltroSinResultados()
        {
            // Act
            InitialStepsForSubastarLibros_UIT();
            listlibros.FilterLibros("LibroIrreal", "EditorialInexistente");

            // Assert
            Assert.True(listlibros.CheckMessageErrorNotAvailableLibros(mensajeNoLibros));
            Assert.Empty(_driver.FindElements(By.Id("TablaLibros")));
            Assert.True(listlibros.CheckCarritoVacio());
            Assert.True(listlibros.CheckPujarLibrosDisabled());
        }


        //CDP9: Eliminar libros de la puja en su selección
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU3_FA3_EliminarLibrosSubasta()
        {
            // Arrange
            var seleccionados = new List<string> { libroTitulo1, libroTitulo2 };

            // Act
            InitialStepsForSubastarLibros_UIT();
            listlibros.SelectLibros(seleccionados);
            listlibros.RemoveLibro(libroTitulo1);

            // Assert: queda solo libroTitulo2 y libroTitulo1 vuelve a estar disponible
            Assert.True(listlibros.CheckSelectedLibros(new List<string> { libroTitulo2 }));
            Assert.True(listlibros.CheckLibroDisponibleParaAnadir(libroTitulo1));
            Assert.True(listlibros.CheckLibroAnadido(libroTitulo2));
            Assert.True(listlibros.CheckPujarLibrosEnabled());

            // Eliminamos el último libro y comprobamos que el carrito queda vacío y Pujar deshabilitado
            listlibros.RemoveLibro(libroTitulo2);
            Assert.True(listlibros.CheckCarritoVacio());
            Assert.True(listlibros.CheckPujarLibrosDisabled());
        }


        //CDP 10: No se deja continuar sin libros añadidos
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU3_FA4_PujarLibrosDeshabilitadoSinSeleccion()
        {
            // Act
            InitialStepsForSubastarLibros_UIT();

            // Assert
            Assert.True(listlibros.CheckCarritoVacio());
            Assert.True(listlibros.CheckPujarLibrosDisabled());
        }
        

        //CDP11: Se accede sin autenticación
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU3_FB_AccesoSinAutenticacion()
        {
            // Act
            _driver.Navigate().GoToUrl(_URI + "subastas/seleccionarlibrosparasubastar");

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.Until(d => new Uri(d.Url).AbsolutePath.Equals("/Account/Login", StringComparison.OrdinalIgnoreCase));

            // Assert
            Assert.True(new Uri(_driver.Url).AbsolutePath.Equals("/Account/Login", StringComparison.OrdinalIgnoreCase));
            Assert.Empty(_driver.FindElements(By.Id("TablaLibros")));
            Assert.Empty(_driver.FindElements(By.Id("Pujar")));
        }



        // PRUEBAS FUNCIONALES DE DETAILSSUBASTAS
        //CDP12: Mostrar detalles de una subasta
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU3_FB_MostrarDetallesSubasta()
        {
            //Arrange
            var detallesEsperados = new List<string[]> { 
                new string[] { libroTitulo3, libroAutor3, "Se ha vendido 1 detective salvaje" },
                new string[] { libroTitulo5, libroAutor5, "Se han vendido 2 patrias"}
                };

            //Act
            Precondition_perform_login();
            Thread.Sleep(2000);
            _driver.Navigate().GoToUrl(_URI.TrimEnd('/') + "/subastas/detailssubasta?SubastaID=2");

            //Assert
            Assert.True(detailsubasta.CheckSubastaDetail(
                "Gabriel", "Esparcia", "600000004",
                        "51,2", "13/11/2026 12:00:00"));
            Assert.True(detailsubasta.CheckListOfSubastaItems(detallesEsperados));
        }


        //CDP13 y CDP14: Acceso a una subasta inaccesible
        //esta prueba se refiere a cuando una subasta pertenece a otro usuario o no existe directamente
        [Theory]
        [InlineData(999, "API Error 404 para SubastaID=999")]
        [InlineData(1, "La subasta es nula o pertenece a otro usuario")]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU3_FB_AccesoDenegadoSubasta(int SubastaID, string expectedError)
        {
            //Act
            Precondition_perform_login();
            Thread.Sleep(2000);
            _driver.Navigate().GoToUrl(_URI.TrimEnd('/') + $"/subastas/detailssubasta?SubastaID={SubastaID}");

            //Assert
            Assert.True(detailsubasta.CheckErrorSubasta(expectedError));
            Assert.Empty(_driver.FindElements(By.Id("LibrosSubastados")));
        }



        // PRUEBAS FUNCIONALES DE CREATESUBASTAS
        //CDP15: Vista de libros seleccionados en create
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU3_FB_VistaInicialCreateSubasta()
        {
            // Arrange
            var librosSeleccionados = new List<string> { libroTitulo1, libroTitulo2 };
            var expectedItems = new List<string[]>
            {
                new string[] { libroTitulo1, libroAutor1, libroEditorial1 },
                new string[] { libroTitulo2, libroAutor2, libroEditorial2 }
            };

            // Act
            InitialStepsForSubastarLibros_UIT();
            listlibros.SelectLibros(librosSeleccionados);
            listlibros.PujarLibros();

            // Assert
            Assert.True(createsubasta.CheckListOfSubastaItems(expectedItems), "No se muestran los libros seleccionados con título, autor y editorial.");
            Assert.False(createsubasta.CheckSubmitDisabled(), "El botón Subastar libros debería estar habilitado.");
        }
        

        //CDP 16, 17 y 18: Flujos completos de la creacción de una subasta
        [Theory]
        [InlineData("CU3_1", libroTitulo1, libroAutor1, "13", "Visa", "Libro muy recomendado para todos", "13")]
        [InlineData("CU3_2", libroTitulo2, libroAutor2, "14", "GooglePay", "", "14")]
        [InlineData("CU3_3", libroTitulo3, libroAutor3, "7", "PayPal", "", "7")]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU3_FB_CrearSubastaFlujoCompleto(
            string idCaso,
            string tituloLibro,
            string autorLibro,
            string precioPuja,
            string metodoPago,
            string? descripcion,
            string precioEsperado)
        {
            //Arrange
            //aquí preparamos la estructura de filas por orden que se espera encontrar
            var detallesItemsEsperados = string.IsNullOrEmpty(descripcion)
                ? new List<string[]> { new string[] { tituloLibro, autorLibro } }
                : new List<string[]> { new string[] { tituloLibro, autorLibro, descripcion } };

            //Act
            InitialStepsForSubastarLibros_UIT(); //inicia sesión, subasta y espera el details
            listlibros.SelectLibros(new List<string> {tituloLibro}); //localiza fila del libro
            listlibros.PujarLibros();  //pulsa pujar

            createsubasta.FillSubastaForm(nombreUsuario, apellidosUsuario, telefonoUsuario, metodoPago, descripcion);
            createsubasta.SetPrecioPuja(tituloLibro, precioPuja);
            createsubasta.PressSubastarLibros();
            createsubasta.ConfirmarDialogo();

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15)); //pausar ejecución esperando API
            wait.Until(d => d.Url.Contains("/subastas/detailssubasta"));

            //Assert
            Assert.True(detailsubasta.CheckSubastaDetail(nombreUsuario, apellidosUsuario, telefonoUsuario,
            precioPuja, DateTime.Today.ToString("dd/MM/yyyy")), "Los datos no coinciden");

            Assert.True(detailsubasta.CheckListOfSubastaItems(detallesItemsEsperados), "Los libros subastados no coinciden");
        }


        //CDP19: Modificación de libros para pujar desde create 
        //modificar libros sin perder los datos introducidos
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU3_FA3_ModificarLibrosDesdeCreate()
        {
            //Arange
            var libros = new List<string> {libroTitulo1};

            //esperamos que hayan 3 libros
            var expectedItems = new List<String[]> {
                new string[] { libroTitulo1, libroAutor1, libroEditorial1 },
                new string[] { libroTitulo2, libroAutor2, libroEditorial2 }};

            //Act
            InitialStepsForSubastarLibros_UIT();
            listlibros.SelectLibros(libros);
            listlibros.PujarLibros();

            createsubasta.ModificarLibros();
            listlibros.SelectLibros(new List<string>{libroTitulo2});
            listlibros.PujarLibros();

            //Assert
            Assert.True(createsubasta.CheckListOfSubastaItems(expectedItems), "No se muestran los 2 libros esperados");
        }


        //CDP20-25: Avisos por campos obligatorios sin rellenar
        [Theory]
        [InlineData("CP_SinNombre", "", apellidosUsuario, telefonoUsuario, "GooglePay", descripcionValida, "15", "Nombre")]
        [InlineData("CP_SinApellidos", nombreUsuario, "", telefonoUsuario, "GooglePay", descripcionValida, "15", "Apellidos")]
        [InlineData("CP_SinTelefono", nombreUsuario, apellidosUsuario, "", "GooglePay", descripcionValida, "15", "Telefono")]
        [InlineData("CP_SinMetodoPago", nombreUsuario, apellidosUsuario, telefonoUsuario, "", descripcionValida, "15", "Debes seleccionar un método de pago.")]
        [InlineData("CP_DescripcionCorta", nombreUsuario, apellidosUsuario, telefonoUsuario, "GooglePay", descripcionNOValidaCorta, "15", "20")]
        [InlineData("CP_DescripcionLarga", nombreUsuario, apellidosUsuario, telefonoUsuario, "GooglePay", descripcionNOValidaLarga, "15", "100")]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU3_FA5_CamposObligatoriosVacios(string idCaso, string nombre, string apellido, string telefono,
        string metodoPago, string? descripcion, string precioPuja, string expectedError)
        {
            //Arrange
            var libros = new List<string> {libroTitulo2};

            //Act
            InitialStepsForSubastarLibros_UIT();
            listlibros.SelectLibros(libros);
            listlibros.PujarLibros();

            createsubasta.FillSubastaForm(nombre, apellido, telefono, metodoPago, descripcion);
            createsubasta.SetPrecioPuja(libroTitulo2, precioPuja);
            createsubasta.PressSubastarLibros();

            //Assert
            Assert.True(createsubasta.CheckValidationError(expectedError), "Los errores no coinciden");
            //Assert.Contains("/subastas/crearsubasta", _driver.Url, StringComparison.OrdinalIgnoreCase);
        }


        //CDP26 Y CDP27: Precio de puja incorrecto
        [Theory]
        [InlineData("CP_PrecioCero", "0", "mayor que 0")]
        [InlineData("CP_PrecioNegativo", "-8", "mayor que 0")]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU3_FA2_PrecioPujaIncorrecto(string idCaso, string precioPuja, string expectedError)
        {
            //Arrange
            // Arrange
            var libros = new List<string> { libroTitulo1 };

            //Act
            InitialStepsForSubastarLibros_UIT();
            listlibros.SelectLibros(libros);
            listlibros.PujarLibros();

            createsubasta.FillSubastaForm(nombreUsuario, apellidosUsuario, telefonoUsuario, "GooglePay", descripcionValida);
            createsubasta.SetPrecioPuja(libroTitulo1, precioPuja);
            createsubasta.PressSubastarLibros();

            //Assert
            Assert.True(createsubasta.CheckValidationError(expectedError), "Los errores no coinciden");
        }


        //CDP28: Cancelar pop-up de confirmación de subasta
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU3_FA6_CancelarModal()
        {
            //Act
            InitialStepsForSubastarLibros_UIT();
            listlibros.SelectLibros(new List<string>{libroTitulo1});
            listlibros.PujarLibros();

            createsubasta.FillSubastaForm(nombreUsuario, apellidosUsuario, telefonoUsuario, "GooglePay", descripcionValida);
            createsubasta.SetPrecioPuja(libroTitulo1, "8");
            createsubasta.PressSubastarLibros();
            createsubasta.CancelarDialogo();

            //Assert
            Assert.Empty(_driver.FindElements(By.Id("Button_DialogCancel")));
            Assert.False(createsubasta.CheckSubmitDisabled());
        }



        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU3_ExamenSprint3()
        {
            //Arrange
            var expectedLibros = new List<string[]>
            {
                new string[] {libroTitulo2, libroAutor2, descripcionValida}
            };

            //Act
            InitialStepsForSubastarLibros_UIT();

            //filtrado por título y agregación de un libro devuelto
            listlibros.FilterLibros("La sombra del viento", "");
            listlibros.SelectLibros(new List<string>{libroTitulo1});

            //filtrado por editorial y agregación de un libro devuelto
            listlibros.FilterLibros("", "Planeta");
            listlibros.SelectLibros(new List<string>{libroTitulo2});

            //elimino el primer libro añadido
            listlibros.RemoveLibro(libroTitulo1);

            //continuar flujo básico hasta el final
            listlibros.PujarLibros();
            createsubasta.FillSubastaForm(nombreUsuario, apellidosUsuario, telefonoUsuario, "Visa", descripcionValida);
            createsubasta.SetPrecioPuja(libroTitulo2, "7");
            createsubasta.PressSubastarLibros();
            createsubasta.ConfirmarDialogo();

            //Assert
            Assert.True(detailsubasta.CheckSubastaDetail(nombreUsuario, apellidosUsuario, telefonoUsuario,
            "7", DateTime.Today.ToString("dd/MM/yyyy")), "Los datos no coinciden");

            Assert.True(detailsubasta.CheckListOfSubastaItems(expectedLibros), "Los libros subastados no coinciden");
        }
    }
}