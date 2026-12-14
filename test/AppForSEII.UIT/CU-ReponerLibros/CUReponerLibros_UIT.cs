using AppForSEII.UIT.Shared;
using Xunit.Abstractions;
using Xunit.Sdk;

namespace AppForSEII.UIT.CUReponerLibros_UIT
{
    // Ordena la ejecución en 3 fases para que toda la suite pase de una sola vez:
    // 0 -> Tests que requieren Stock = 0 sin modificar la BD
    // 1 -> CU2_FB_CreateReposicion (repone L1, L2 y L3 y deja todos los libros con Stock > 0)
    // 2 -> CU2_FA0_NoHayLibrosDisponibles (comprueba el mensaje cuando todos tienen Stock > 0)
    public class ReponerLibrosTestOrderer : ITestCaseOrderer
    {
        public IEnumerable<TTestCase> OrderTestCases<TTestCase>(IEnumerable<TTestCase> testCases)
            where TTestCase : ITestCase
        {
            return testCases
                .OrderBy(tc => tc.TestMethod.Method.Name switch
                {
                    nameof(CUReponerLibros_UIT.CU2_FB_CreateReposicion) => 1,
                    nameof(CUReponerLibros_UIT.CU2_FA0_NoHayLibrosDisponibles) => 2,
                    _ => 0
                })
                .ThenBy(tc => tc.TestMethod.Method.Name);
        }
    }

    [TestCaseOrderer("AppForSEII.UIT.CUReponerLibros_UIT.ReponerLibrosTestOrderer", "AppForSEII.UIT")]
    public class CUReponerLibros_UIT : UC_UIT
    {
        private SelectLibrosParaReponer_PO selectReposiciones_PO;
        private CreateReposicion_PO createReposicion_PO;
        private DetailsReposicion_PO detailsReposicion_PO;

        public CUReponerLibros_UIT(ITestOutputHelper output) : base(output)
        {
            Initial_step_opening_the_web_page();
            selectReposiciones_PO = new SelectLibrosParaReponer_PO(_driver, _output);
            createReposicion_PO = new CreateReposicion_PO(_driver, _output);
            detailsReposicion_PO = new DetailsReposicion_PO(_driver, _output);
        }

        // Datos del usuario administrador en SeedData
        private const string usuarioNombre = "Samuel";
        private const string usuarioApellido = "Martínez";
        private const string usuarioTelefono = "+34 600000001";
        private const string usuarioTelefonoBD = "600000001";

        // Lista de Libros Disponibles (Stock = 0)
        private const string libroTitulo1 = "La sombra del viento";
        private const string libroAutor1 = "Carlos Ruiz Zafón";
        private const string libroGenero1 = "Misterio";
        private const string libroFecha1 = "01/04/2001";
        private const string libroPrecio1 = "15,00 €";

        private const string libroTitulo2 = "El juego del ángel";
        private const string libroAutor2 = "Carlos Ruiz Zafón";
        private const string libroGenero2 = "Ficción";
        private const string libroFecha2 = "17/04/2008";
        private const string libroPrecio2 = "16,50 €";

        private const string libroTitulo3 = "Los detectives salvajes";
        private const string libroAutor3 = "Roberto Bolaño";
        private const string libroGenero3 = "Ficción";
        private const string libroFecha3 = "01/01/1998";
        private const string libroPrecio3 = "18,00 €";

        private void Precondition_perform_login()
        {
            Perform_login("samuel@test.com", "Password1234%");
        }

        private void InitialStepsForReponerLibros_UIT()
        {
            Precondition_perform_login();
            Thread.Sleep(2000);
            selectReposiciones_PO.WaitForBeingClickable(By.Id("SelectReposiciones"));
            _driver.FindElement(By.Id("SelectReposiciones")).Click();
            Thread.Sleep(2000);
        }

        //Método para volver a poner los libros a stock = 0 para pruebas posteriores.
        private void RestaurarStockLibros()
        {
            var psi = new System.Diagnostics.ProcessStartInfo
            {
                FileName = "sqlcmd",
                // Pon aquí el Server y Database exactos de tu appsettings.json
                Arguments = "-S localhost\\SQLEXPRESS -d AppForSEII_Web-26-27 -E -C -Q \"UPDATE Libros SET Stock = 0 WHERE Id IN (1, 2, 3);\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = System.Diagnostics.Process.Start(psi);
            string output = process!.StandardOutput.ReadToEnd();
            string error = process.StandardError.ReadToEnd();
            process.WaitForExit();
        }

        // Mostrar todos los libros agotados (Lista de Libros Disponibles)
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU2_FB_MostrarTodosLosLibrosAgotados()
        {
            //Arrange
            var expectedLibros = new List<string[]>
            {
                new string[] { libroTitulo1, libroAutor1, libroGenero1, libroFecha1, libroPrecio1 },
                new string[] { libroTitulo2, libroAutor2, libroGenero2, libroFecha2, libroPrecio2 },
                new string[] { libroTitulo3, libroAutor3, libroGenero3, libroFecha3, libroPrecio3 }
            };

            //Act
            InitialStepsForReponerLibros_UIT();

            //Assert
            Assert.True(selectReposiciones_PO.CheckListOfLibros(expectedLibros));
        }

        // CU2_4, CU2_5 y CU2_6 (Esc-3 / FA1): Filtrado por autor, por género y por ambos
        [Theory]
        [InlineData("CU2_4", libroAutor1, "")]
        [InlineData("CU2_5", "", libroGenero2)]
        [InlineData("CU2_6", libroAutor2, libroGenero2)]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU2_FA1_FiltrarPorAutorYGenero(string idCaso, string autor, string genero)
        {
            //Arrange
            var libro1 = new string[] { libroTitulo1, libroAutor1, libroGenero1, libroFecha1, libroPrecio1 };
            var libro2 = new string[] { libroTitulo2, libroAutor2, libroGenero2, libroFecha2, libroPrecio2 };
            var libro3 = new string[] { libroTitulo3, libroAutor3, libroGenero3, libroFecha3, libroPrecio3 };

            var expectedLibros = new List<string[]>();
            if (idCaso == "CU2_4")
            {
                expectedLibros.Add(libro1);
                expectedLibros.Add(libro2);
            }
            else if (idCaso == "CU2_5")
            {
                expectedLibros.Add(libro2);
                expectedLibros.Add(libro3);
            }
            else
            {
                expectedLibros.Add(libro2);
            }

            //Act
            InitialStepsForReponerLibros_UIT();
            selectReposiciones_PO.FilterLibros(autor, genero);

            //Assert
            Assert.True(selectReposiciones_PO.CheckListOfLibros(expectedLibros));
        }

        // CU2_7 (Esc-3 / FA1): Filtrar sin coincidencias
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU2_FA1_NoLibrosEncontrados()
        {
            //Arrange
            var mensajeEsperado = "No hay libros disponibles para reponer con esos filtros.";

            //Act
            InitialStepsForReponerLibros_UIT();
            selectReposiciones_PO.FilterLibros("", "Ensayo");

            //Assert
            Assert.True(selectReposiciones_PO.CheckNoLibrosFound(mensajeEsperado));
        }

        // CU2_8 (Esc-5 / FA3): Eliminar un libro del carrito de reposición
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU2_FA3_EliminarLibroDelCarrito()
        {
            //Arrange
            var librosIniciales = new List<string> { libroTitulo1, libroTitulo2 };

            //Act
            InitialStepsForReponerLibros_UIT();
            selectReposiciones_PO.SelectLibros(librosIniciales);
            selectReposiciones_PO.RemoveLibro(libroTitulo2);

            //Assert
            Assert.True(selectReposiciones_PO.CheckLibroSeleccionado(libroTitulo1));
            Assert.False(selectReposiciones_PO.CheckLibroSeleccionado(libroTitulo2));
            Assert.False(selectReposiciones_PO.CheckReponerLibrosDisabled());
        }

        // CU2_9 (Esc-4 / FA2): Botón de reponer libros deshabilitado sin libros seleccionados
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU2_FA2_ReponerLibrosDeshabilitado()
        {
            InitialStepsForReponerLibros_UIT();

            Assert.True(selectReposiciones_PO.CheckReponerLibrosDisabled());

            selectReposiciones_PO.SelectLibros(new List<string> { libroTitulo1 });
            selectReposiciones_PO.RemoveLibro(libroTitulo1);

            Assert.True(selectReposiciones_PO.CheckReponerLibrosDisabled());
        }

        // CU2_10 a CU2_15 (Esc-6 / FA4): Errores de validación al introducir datos en Create
        [Theory]
        [InlineData("CU2_10", "", usuarioApellido, usuarioTelefono, "Visa", "2", "", "Nombre")]
        [InlineData("CU2_11", usuarioNombre, "", usuarioTelefono, "Visa", "2", "", "Apellido")]
        [InlineData("CU2_12", usuarioNombre, usuarioApellido, "", "Visa", "2", "", "Telefono")]
        [InlineData("CU2_13", usuarioNombre, usuarioApellido, usuarioTelefono, "", "2", "", "Debes seleccionar un método de pago.")]
        [InlineData("CU2_14", usuarioNombre, usuarioApellido, usuarioTelefono, "Visa", "0", "", "La cantidad de reposición de cada libro debe ser mayor que 1.")]
        [InlineData("CU2_15", usuarioNombre, usuarioApellido, usuarioTelefono, "Visa", "2", "Corto", "20")]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU2_FA4_ErroresValidacionCreate(
            string idCaso,
            string nombre,
            string apellido,
            string telefono,
            string metodoPago,
            string cantidad,
            string comentario,
            string errorEsperado)
        {
            //Act
            InitialStepsForReponerLibros_UIT();
            selectReposiciones_PO.SelectLibros(new List<string> { libroTitulo1 });
            selectReposiciones_PO.ReponerLibros();

            createReposicion_PO.FillInReposicionInfo(nombre, apellido, telefono, metodoPago, comentario);
            createReposicion_PO.FillInReposicionItem(libroTitulo1, cantidad);
            createReposicion_PO.PressReponerLibros();

            //Assert
            Assert.True(createReposicion_PO.CheckValidationError(errorEsperado),
                $"En {idCaso} no se mostró el error esperado: '{errorEsperado}'.");
        }

        // CU2_16 (Esc-7 / FA5): Eliminar un libro tras introducir datos en Create y verificar que se mantienen
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU2_FA5_ModificarLibrosManteniendoDatos()
        {
            //Arrange
            string comentarioPrueba = "Reposición urgente de libros agotados";
            var expectedItemsTrasModificar = new List<string[]>
            {
                new string[] { libroTitulo2, libroAutor2, libroPrecio2 }
            };

            //Act
            InitialStepsForReponerLibros_UIT();
            selectReposiciones_PO.SelectLibros(new List<string> { libroTitulo1, libroTitulo2 });
            selectReposiciones_PO.ReponerLibros();

            createReposicion_PO.FillInReposicionInfo(
                usuarioNombre, usuarioApellido, usuarioTelefono, "Visa", comentarioPrueba);

            createReposicion_PO.ModifyLibros();
            selectReposiciones_PO.RemoveLibro(libroTitulo1);
            selectReposiciones_PO.ReponerLibros();

            //Assert
            Assert.True(createReposicion_PO.CheckReposicionInfo(
                usuarioNombre, usuarioApellido, usuarioTelefono, "Visa", comentarioPrueba));
            Assert.True(createReposicion_PO.CheckListOfReposicionItems(expectedItemsTrasModificar));
        }

        // CU2_1, CU2_2 y CU2_3 (Esc-1 / FB): Flujo básico completo (Select -> Create -> Detail)
        [Theory]
        [InlineData("CU2_1", libroTitulo1, libroAutor1, "2", "Visa", "Reposición urgente de libros agotados", "30,00 €")]
        [InlineData("CU2_2", libroTitulo2, libroAutor2, "2", "GooglePay", "", "33,00 €")]
        [InlineData("CU2_3", libroTitulo3, libroAutor3, "2", "PayPal", "Reposición mensual de catálogo agotado", "36,00 €")]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU2_FB_CreateReposicion(
            string idCaso,
            string tituloLibro,
            string autorLibro,
            string cantidad,
            string metodoPago,
            string comentario,
            string precioTotalEsperado)
        {
            //Arrange
            var expectedItemsDetail = new List<string[]>
            {
                new string[] { tituloLibro, autorLibro, cantidad }
            };

            //Act
            InitialStepsForReponerLibros_UIT();
            selectReposiciones_PO.SelectLibros(new List<string> { tituloLibro });
            selectReposiciones_PO.ReponerLibros();

            createReposicion_PO.FillInReposicionInfo(
                usuarioNombre, usuarioApellido, usuarioTelefono, metodoPago, comentario);
            createReposicion_PO.FillInReposicionItem(tituloLibro, cantidad);
            createReposicion_PO.PressReponerLibros();
            createReposicion_PO.PressConfirmDialog();

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
            wait.Until(d => d.Url.Contains("/reposiciones/detailreposicion"));

            //Assert
            Assert.True(detailsReposicion_PO.CheckReposicionDetail(
                usuarioNombre,
                usuarioApellido,
                usuarioTelefonoBD,
                metodoPago,
                DateTime.Today.ToString("dd/MM/yyyy"),
                precioTotalEsperado),
                $"Los datos generales del recibo en {idCaso} no coinciden.");

            Assert.True(detailsReposicion_PO.CheckListOfReposicionItems(expectedItemsDetail),
                $"Los libros repuestos del recibo en {idCaso} no coinciden.");
        }

        // CU2_17 (Esc-2 / FA0): No hay libros disponibles para reponer (todos tienen Stock > 0 tras CU2_1..CU2_3)
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU2_FA0_NoHayLibrosDisponibles()
        {
            //Arrange
            var mensajeEsperado = "No hay libros disponibles para reponer con esos filtros.";

            //Act
            InitialStepsForReponerLibros_UIT();

            //Assert
            Assert.True(selectReposiciones_PO.CheckNoLibrosFound(mensajeEsperado));
            RestaurarStockLibros();
        }

        // CU2_18 (Esc-8 /FB (Paso 7 - Vista Detail)): Consulta de una reposición inexistente o no autorizada (ReposicionID no válido)
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU2_Detail_ReposicionNoEncontrada()
        {
            //Arrange
            Precondition_perform_login();
            Thread.Sleep(2000);

            //Act
            selectReposiciones_PO.WaitForBeingVisible(By.Id("SelectReposiciones"));
            _driver.Navigate().GoToUrl(_URI.TrimEnd('/') + "/reposiciones/detailreposicion?ReposicionID=0");

            //Assert
            Assert.True(detailsReposicion_PO.CheckErrorReposicion("no existe ninguna reposición con id=0"));
        }

        //Examen Sprint3
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void ExamenSprint3()
        {
            try
            {
                //Arrange
                string expectedComentario = "Una buena lectura durante el examen";
                var expectedLibros = new List<string[]>
                {
                    new string[] { libroTitulo2, libroAutor2, "2" }
                };

                //Act
                InitialStepsForReponerLibros_UIT();
                selectReposiciones_PO.FilterLibros(libroAutor1, "");
                selectReposiciones_PO.SelectLibros(new List<string>{libroTitulo1});
                selectReposiciones_PO.FilterLibros("",libroGenero2);
                selectReposiciones_PO.SelectLibros(new List<string>{libroTitulo2});
                selectReposiciones_PO.RemoveLibro(libroTitulo1);
                selectReposiciones_PO.ReponerLibros();

                createReposicion_PO.FillInReposicionInfo(usuarioNombre, usuarioApellido, usuarioTelefono, "Visa", expectedComentario);
                createReposicion_PO.FillInReposicionItem(libroTitulo2, "2");
                createReposicion_PO.PressReponerLibros();
                createReposicion_PO.PressConfirmDialog();

                //Assert
                Assert.True(detailsReposicion_PO.CheckReposicionDetail(
                    usuarioNombre,
                    usuarioApellido,
                    usuarioTelefonoBD,
                    "Visa",
                    DateTime.Today.ToString("dd/MM/yyyy"),
                    "33,00 €"),
                    $"Los datos generales del recibo no coinciden.");

                Assert.True(detailsReposicion_PO.CheckListOfReposicionItems(expectedLibros),
                    $"Los libros repuestos del recibo no coinciden.");
    
                }
            finally
            {
                RestaurarStockLibros();
            }
        }
    }
}