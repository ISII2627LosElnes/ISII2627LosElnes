using AppForSEII.UIT.Shared;
using Microsoft.VisualStudio.TestPlatform.ObjectModel;

namespace AppForSEII.UIT.CUResenarLibros_UIT
{
    public class CUResenarLibros_UIT : UC_UIT
    {
        public CUResenarLibros_UIT(ITestOutputHelper output) : base(output)
        {
            //abrir la aplicacion
            Initial_step_opening_the_web_page();
            //instanciar el pageobject del select
            listlibros = new SelectLibrosParaResenar_PO(_driver,_output);
        }

        private SelectLibrosParaResenar_PO listlibros;

        // Datos del primer libro
        private const string libroTitulo1 = "La sombra del viento";
        private const string libroTipo1 = "Tapa Dura";
        private const string libroGenero1 = "Misterio";
        private const string libroEditorial1 = "Planeta";
        private const string libroAutor1 = "Carlos Ruiz Zafón";
        private const string libroFecha1 = "01/04/2001";

        // Datos del segundo libro
        private const string libroTitulo2 = "El juego del ángel";
        private const string libroTipo2 = "Bolsillo";
        private const string libroGenero2 = "Ficción";
        private const string libroEditorial2 = "Planeta";
        private const string libroAutor2 = "Carlos Ruiz Zafón";
        private const string libroFecha2 = "17/04/2008";

        // Datos del tercer libro
        private const string libroTitulo3 = "Los detectives salvajes";
        private const string libroTipo3 = "Tapa Dura";
        private const string libroGenero3 = "Ficción";
        private const string libroEditorial3 = "Anagrama";
        private const string libroAutor3 = "Roberto Bolaño";
        private const string libroFecha3 = "01/01/1998";

        // Datos del cuarto libro
        private const string libroTitulo4 = "Harry Potter y la piedra filosofal";
        private const string libroTipo4 = "Tapa Dura";
        private const string libroGenero4 = "Fantasía";
        private const string libroEditorial4 = "Salamandra";
        private const string libroAutor4 = "J.K. Rowling";
        private const string libroFecha4 = "26/06/1997";

        // Datos del quinto libro
        private const string libroTitulo5 = "Berserk";
        private const string libroTipo5 = "Bolsillo";
        private const string libroGenero5 = "Ficción";
        private const string libroEditorial5 = "Tusquets Editores";
        private const string libroAutor5 = "Kentaro Miura";
        private const string libroFecha5 = "01/09/2016";
        // Datos del sexto libro
        private const string libroTitulo6 = "Patria";
        private const string libroTipo6 = "Bolsillo";
        private const string libroGenero6 = "Novela";
        private const string libroEditorial6 = "Tusquets Editores";
        private const string libroAutor6 = "Fernando Aramburu";
        private const string libroFecha6 = "01/09/2016";

        // Datos del séptimo libro
        private const string libroTitulo7 = "En el blanco";
        private const string libroTipo7 = "Bolsillo";
        private const string libroGenero7 = "Misterio";
        private const string libroEditorial7 = "Tusquets Editores";
        private const string libroAutor7 = "Ken Follet";
        private const string libroFecha7 = "01/09/2016";

        // Datos del octavo libro
        private const string libroTitulo8 = "Cinco semanas en globo";
        private const string libroTipo8 = "Bolsillo";
        private const string libroGenero8 = "Novela";
        private const string libroEditorial8 = "Tusquets Editores";
        private const string libroAutor8 = "Julio Verne";
        private const string libroFecha8 = "01/09/2016";

        //precondición: el cliente debe estar autenticado
        private void Precondition_perform_login()
        {
            Perform_login("manuel@test.com", "Password1234%");
        }


        //primeros pasos: se comprueba la precondicion, se espera a que salga el apartado de crear reseña y se pulsa
         private void InitialStepsForResenarLibros_UIT() {
            Precondition_perform_login();
            listlibros.WaitForBeingVisible(By.Id("CreateResena"));
            Thread.Sleep(2000); //esperar 2 segundos para que se cargue la página
            _driver.FindElement(By.Id("CreateResena")).Click();
        }

        //CDP01: mostrar todos los libros
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU4_FB_MostrarTodosLosLibros()
        {
            // Arrange
            var expectedLibros = new List<string[]>
            {
               new string[]{libroTitulo1, libroTipo1, libroGenero1, libroEditorial1, libroAutor1, libroFecha1},
               new string[]{libroTitulo2, libroTipo2, libroGenero2, libroEditorial2, libroAutor2, libroFecha2},
               new string[]{libroTitulo3, libroTipo3, libroGenero3, libroEditorial3, libroAutor3, libroFecha3},
               new string[]{libroTitulo6, libroTipo6, libroGenero6, libroEditorial6, libroAutor6, libroFecha6},
               new string[]{libroTitulo7, libroTipo7, libroGenero7, libroEditorial7, libroAutor7, libroFecha7},
               new string[]{libroTitulo5, libroTipo5, libroGenero5, libroEditorial5, libroAutor5, libroFecha5},
               new string[]{libroTitulo8, libroTipo8, libroGenero8, libroEditorial8, libroAutor8, libroFecha8},
               new string[]{libroTitulo4, libroTipo4, libroGenero4, libroEditorial4, libroAutor4, libroFecha4}
            };
            // Act
             InitialStepsForResenarLibros_UIT();
            // Assert
             Assert.True(listlibros.CheckListOfLibros(expectedLibros));
            // Comprobamos que las calificaciones medias son válidas
            foreach (var libro in expectedLibros)
            {
                Assert.True(listlibros.CheckCalificacionMedia(libro[0]));
            }
        }
        //CDP02 y CDP03: seleccionar libros
        [Theory]
        [InlineData("CDP02", libroTitulo1, "")]
        [InlineData("CDP03", libroTitulo1, libroTitulo2)]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU4_FB_SeleccionarLibros(string idCaso, string titulo1, string titulo2)
        {
            // Arrange
            var listaLibrosSeleccionados = new List<string> { titulo1 };

            if (idCaso=="CDP03")
            {
                listaLibrosSeleccionados.Add(titulo2);
            }
            //Act
            InitialStepsForResenarLibros_UIT();
            listlibros.SelectLibros(listaLibrosSeleccionados);
            //Assert
            foreach (string titulo in listaLibrosSeleccionados){
                 Assert.True(listlibros.CheckLibroSeleccionado(titulo));
            }
            Assert.False(listlibros.CheckHacerResenaDisabled());//comprobar que podemos continuar al post
            listlibros.HacerResena();
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));//esperar para que se sincronice
            wait.Until(d => d.Url.Contains("/resenas/createresena"));//esperar hasta que la url contenga eso, para saber que ha pasado al post
            Assert.Contains("/resenas/createresena",_driver.Url);  
        }
        
        //CDP04, CDP05 y CDP06: filtrado con resultados
        [Theory]
        [InlineData("CDP04", libroTipo1, "")]
        [InlineData("CDP05", "", libroGenero2)]
        [InlineData("CDP06", libroTipo3, libroGenero3)]
        [Trait("LevelTesting","Functional Testing")]
        public void CU4_FA0_FiltrarPorTipoYGenero(string idCaso, string tipoLibro, string genero)
        {
            //Arrange
            var libro1 = new string[] { libroTitulo1, libroTipo1, libroGenero1, libroEditorial1, libroAutor1, libroFecha1 };
            var libro2 = new string[] { libroTitulo2, libroTipo2, libroGenero2, libroEditorial2, libroAutor2, libroFecha2  };
            var libro3 = new string[] { libroTitulo3, libroTipo3, libroGenero3, libroEditorial3, libroAutor3, libroFecha3  };
            var libro4 = new string[] { libroTitulo4, libroTipo4, libroGenero4, libroEditorial4, libroAutor4, libroFecha4  };
            var libro5 = new string[] { libroTitulo5, libroTipo5, libroGenero5, libroEditorial5, libroAutor5, libroFecha5 };
            var expectedLibros = new List<string[]>();
            //construir la lista de resultados esperados en función del caso de prueba.
            if (idCaso == "CDP04")
            {
                expectedLibros.Add(libro1);
                expectedLibros.Add(libro3);
                expectedLibros.Add(libro4);
            }
            else if (idCaso == "CDP05")
            {
                expectedLibros.Add(libro2);
                expectedLibros.Add(libro3);
                expectedLibros.Add(libro5);
            }
            else if (idCaso == "CDP06")
            {
                expectedLibros.Add(libro3);
            }
            //Act
            InitialStepsForResenarLibros_UIT();
            listlibros.FilterLibros(tipoLibro, genero);
            //Assert: pongo un mensaje de error para que me diga que ocurre
            Assert.True(listlibros.CheckListOfLibros(expectedLibros), "Los libros mostrados no coinciden con los filtros aplicados");
        }

        //CDP07: filtrar sin coincidencias
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU4_FA0_NoLibrosEncontrados()
        {
            // Arrange
              var mensajeEsperado = "No se han encontrado libros.";
            // Act
            InitialStepsForResenarLibros_UIT();
            listlibros.FilterLibros("", "Ensayo");
            // Assert
            Assert.True(listlibros.CheckNoLibrosFound(mensajeEsperado));
        }

        //CDP08: boton de hacer reseña deshabilitado
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU4_FA1_HacerResenaDeshabilitado()
        {
            // Arrange: no es necesario preparar datos

            // Act
            InitialStepsForResenarLibros_UIT();
            // Assert
            Assert.True(listlibros.CheckHacerResenaDisabled());
        }  

        //CDP09: visualizar detalle de la reseña
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU4_FB_VisualizarDetallesResena()
        {
            // Arrange
            //Instanciamos el Page Object de Details
            var detailResena = new DetailResena_PO(_driver, _output);

            // Identificador de la reseña que vamos a comprobar
            int resenaId = 5;

            // Datos esperados del cliente y de la reseña
            string nombre = "Manuel";
            string apellidos = "González";
            string telefono = "600000002";
            string fechaResena = "14/10/2026";

            // Lista de libros reseñados esperados
            var expectedResenaItems = new List<string[]>
            {
                new string[] { libroTitulo1, libroEditorial1, libroTipo1,"3" },
                new string[] { libroTitulo2, libroEditorial2, libroTipo2, "4", "Una historia interesante que mantiene la intriga." },
                new string[] { libroTitulo4, libroEditorial4, libroTipo4, "5", "Una lectura muy entretenida con grandes personajes." }
            };

            // Act
            Precondition_perform_login();
            listlibros.WaitForBeingVisible(By.Id("CreateResena"));
            //esperar a que se complete la autenticación
            Thread.Sleep(2000);
            //acceder directamente al detalle de la reseña
            _driver.Navigate().GoToUrl(
                 _URI + $"resenas/detailresena?ResenaID={resenaId}");
            //esperar a que termine de renderizarse la vista
            Thread.Sleep(2000);

            // Assert
            Assert.True(detailResena.CheckResenaDetail(nombre,apellidos,telefono,fechaResena), "Los datos generales de la reseña no coinciden");
            Assert.True(detailResena.CheckListOfResenaItems(expectedResenaItems),"Los libros reseñados no coinciden");
            Assert.True(detailResena.CheckDescripcionVacia(libroTitulo1), "La descripción del libro debería estar vacía");
        }

       
    }

    
}