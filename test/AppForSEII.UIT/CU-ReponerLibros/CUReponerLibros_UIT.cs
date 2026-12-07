using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.CUReponerLibros_UIT
{
    public class CUReponerLibros_UIT : UC_UIT
    {
        private SelectLibrosParaReponer_PO selectReposiciones_PO;
        private DetailsReposicion_PO detailsReposicion_PO;

        public CUReponerLibros_UIT(ITestOutputHelper output) : base(output)
        {
            Initial_step_opening_the_web_page();
            selectReposiciones_PO = new SelectLibrosParaReponer_PO(_driver, _output);
            detailsReposicion_PO = new DetailsReposicion_PO(_driver, _output);
        }

        // Datos de los libros del SeedData con Stock = 0
        // Orden de columnas en la tabla: Título, Autor, Género, Fecha de lanzamiento, Precio de reposición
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

        // Precondición: iniciar sesión en la aplicación
        private void Precondition_perform_login()
        {
            Perform_login("samuel@test.com", "Password1234%");
        }

        // Pasos iniciales: login y clic en el enlace de Reponer Libros del menú lateral
        private void InitialStepsForReponerLibros_UIT()
        {
            Precondition_perform_login();
            selectReposiciones_PO.WaitForBeingVisible(By.Id("SelectReposiciones"));
            Thread.Sleep(2000);
            _driver.FindElement(By.Id("SelectReposiciones")).Click();
            Thread.Sleep(2000);
        }

        // CDP01: Mostrar todos los libros agotados (Stock = 0)
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU2_FB_MostrarTodosLosLibrosAgotados()
        {
            // Arrange
            var expectedLibros = new List<string[]>
            {
                new string[] { libroTitulo1, libroAutor1, libroGenero1, libroFecha1, libroPrecio1 },
                new string[] { libroTitulo2, libroAutor2, libroGenero2, libroFecha2, libroPrecio2 },
                new string[] { libroTitulo3, libroAutor3, libroGenero3, libroFecha3, libroPrecio3 }
            };

            // Act
            InitialStepsForReponerLibros_UIT();

            // Assert
            Assert.True(selectReposiciones_PO.CheckListOfLibros(expectedLibros),
                "Los libros agotados mostrados en la tabla no coinciden con los esperados.");
        }

        // CDP02 y CDP03: Seleccionar 1 o varios libros y navegar a PostReposiciones
        [Theory]
        [InlineData("CDP02", libroTitulo1, "")]
        [InlineData("CDP03", libroTitulo1, libroTitulo2)]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU2_FB_SeleccionarLibros(string idCaso, string titulo1, string titulo2)
        {
            // Arrange
            var listaLibrosSeleccionados = new List<string> { titulo1 };
            if (idCaso == "CDP03")
            {
                listaLibrosSeleccionados.Add(titulo2);
            }

            // Act
            InitialStepsForReponerLibros_UIT();
            selectReposiciones_PO.SelectLibros(listaLibrosSeleccionados);

            // Assert
            foreach (string titulo in listaLibrosSeleccionados)
            {
                Assert.True(selectReposiciones_PO.CheckLibroSeleccionado(titulo));
            }
            Assert.False(selectReposiciones_PO.CheckReponerLibrosDisabled());

            selectReposiciones_PO.ReponerLibros();

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.Until(d => d.Url.Contains("/reposiciones/createreposicion"));
            Assert.Contains("/reposiciones/createreposicion", _driver.Url);
        }

        // CDP05, CDP06 y CDP07: Filtrado por autor, por género y por ambos
        [Theory]
        [InlineData("CDP05", libroAutor1, "")]
        [InlineData("CDP06", "", libroGenero2)]
        [InlineData("CDP07", libroAutor2, libroGenero2)]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU2_FA1_FiltrarPorAutorYGenero(string idCaso, string autor, string genero)
        {
            // Arrange
            var libro1 = new string[] { libroTitulo1, libroAutor1, libroGenero1, libroFecha1, libroPrecio1 };
            var libro2 = new string[] { libroTitulo2, libroAutor2, libroGenero2, libroFecha2, libroPrecio2 };
            var libro3 = new string[] { libroTitulo3, libroAutor3, libroGenero3, libroFecha3, libroPrecio3 };

            var expectedLibros = new List<string[]>();
            if (idCaso == "CDP05")
            {
                expectedLibros.Add(libro1);
                expectedLibros.Add(libro2);
            }
            else if (idCaso == "CDP06")
            {
                expectedLibros.Add(libro2);
                expectedLibros.Add(libro3);
            }
            else if (idCaso == "CDP07")
            {
                expectedLibros.Add(libro2);
            }

            // Act
            InitialStepsForReponerLibros_UIT();
            selectReposiciones_PO.FilterLibros(autor, genero);

            // Assert
            Assert.True(selectReposiciones_PO.CheckListOfLibros(expectedLibros),
                "Los libros mostrados no coinciden con los filtros aplicados.");
        }

        // CDP08: Filtrar sin coincidencias
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU2_FA1_NoLibrosEncontrados()
        {
            // Arrange
            var mensajeEsperado = "No hay libros disponibles para reponer con esos filtros.";

            // Act
            InitialStepsForReponerLibros_UIT();
            selectReposiciones_PO.FilterLibros("", "Ensayo");

            // Assert
            Assert.True(selectReposiciones_PO.CheckNoLibrosFound(mensajeEsperado));
        }

        // CDP09: Botón de reponer libros deshabilitado sin libros seleccionados
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU2_FA2_ReponerLibrosDeshabilitado()
        {
            // Act
            InitialStepsForReponerLibros_UIT();

            // Assert
            Assert.True(selectReposiciones_PO.CheckReponerLibrosDisabled());
        }

        // CDP10: Eliminar un libro del carrito de reposición
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU2_FA3_EliminarLibroDelCarrito()
        {
            // Arrange
            var librosIniciales = new List<string> { libroTitulo1, libroTitulo2 };

            // Act
            InitialStepsForReponerLibros_UIT();
            selectReposiciones_PO.SelectLibros(librosIniciales);
            selectReposiciones_PO.RemoveLibro(libroTitulo2);

            // Assert
            Assert.True(selectReposiciones_PO.CheckLibroSeleccionado(libroTitulo1));
            Assert.False(selectReposiciones_PO.CheckLibroSeleccionado(libroTitulo2));
            Assert.False(selectReposiciones_PO.CheckReponerLibrosDisabled());
        }

        // Provisional hasta que haga el post
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU2_PruebaRapida_DetailReposicionError()
        {
            // Act
            Precondition_perform_login();
            selectReposiciones_PO.WaitForBeingVisible(By.Id("SelectReposiciones"));
            Thread.Sleep(2000);
            _driver.Navigate().GoToUrl(_URI.TrimEnd('/') + "/reposiciones/detailreposicion?ReposicionID=0");

            // Assert
            Assert.True(detailsReposicion_PO.CheckErrorReposicion("no existe ninguna reposición con id=0"));
        }
    }
}