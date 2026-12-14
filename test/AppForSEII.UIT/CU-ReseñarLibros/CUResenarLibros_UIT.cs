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
        private const string libroPrecio1 = "20,50 €";
        private const int libroId1 = 1;

        // Datos del segundo libro
        private const string libroTitulo2 = "El juego del ángel";
        private const string libroTipo2 = "Bolsillo";
        private const string libroGenero2 = "Ficción";
        private const string libroEditorial2 = "Planeta";
        private const string libroAutor2 = "Carlos Ruiz Zafón";
        private const string libroFecha2 = "17/04/2008";
        private const string libroPrecio2 = "22,00 €";
        private const int libroId2 = 2;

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
             Thread.Sleep(2000); //esperar 2 segundos para que se cargue la página
            listlibros.WaitForBeingVisible(By.Id("CreateResena"));          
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

        //CPD10: comprobar que salen los libros seleccionados en el post
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU4_FB_VisualizarLibrosSeleccionados()
        {
            // Arrange
            var createResena = new CreateResena_PO(_driver, _output);
            var librosSeleccionados = new List<string>
            {
                libroTitulo1,
                libroTitulo2
            };

            var expectedResenaItems = new List<string[]>
            {
                new string[] { libroTipo1, libroTitulo1, libroEditorial1, libroPrecio1 },
                new string[] { libroTipo2, libroTitulo2, libroEditorial2, libroPrecio2 }
            };

            // Act
            InitialStepsForResenarLibros_UIT();
            listlibros.SelectLibros(librosSeleccionados);//viene del po del select
            listlibros.HacerResena(); //viene del PO del select
            createResena.WaitForBeingVisible(By.Id("TableOfResenaItems"));

            // Assert
            Assert.True(createResena.CheckListOfResenaItems(expectedResenaItems), "Los libros mostrados no coinciden con los seleccionados");
            // Comprobamos que las calificaciones medias son válidas
            foreach (string titulo in librosSeleccionados)
            {
                Assert.True(createResena.CheckCalificacionMedia(titulo), $"La calificación media de {titulo} no es válida");
            }
        }

        //CDP11 y CDP12: publicar una reseña y visualizar sus detalles
        [Theory]
        [InlineData("CDP11", "5", "Una historia entretenida y bien escrita")]
        [InlineData("CDP12", "4", "Una historia muy entretenida y bien escrita.")]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU4_FB_PublicarResena(string idCaso, string calificacion, string descripcion)
        {
            // Arrange
            var createResena = new CreateResena_PO(_driver, _output);
            var detailResena = new DetailResena_PO(_driver, _output); //porque tenemos que comprobar que se ha creado bien la reseña y tambien reutilizamos el metodo de comprobar descripcion vacia

            string nombre = "Manuel";
            string apellidos = "González";
            string direccion = "Calle Talavera de la Reina, Toledo";
            string telefono = "600000002";
            string tituloResena = "Resena: Buen libro";
            string fechaResena = DateTime.Today.ToString("dd/MM/yyyy");

            // Lista de libros que vamos a seleccionar
            var librosSeleccionados = new List<string> { libroTitulo1 };

            // Datos esperados en la vista Details
            var expectedResenaItems = new List<string[]>
            {
                new string[] { libroTitulo1, libroEditorial1, libroTipo1, calificacion, descripcion }
            };

            // Si estamos en CDP12, añadimos el segundo libro
            if (idCaso == "CDP12")
            {
                librosSeleccionados.Add(libroTitulo2);
                expectedResenaItems.Add(new string[]{ libroTitulo2, libroEditorial2, libroTipo2, "5"});
            }

            // Act
            InitialStepsForResenarLibros_UIT();
            //primero pasamos por el select y le damos al boton de hacer reseña
            listlibros.SelectLibros(librosSeleccionados);
            listlibros.HacerResena();

            // Rellenamos los datos generales
            createResena.FillInResenaInfo(nombre, apellidos,direccion, telefono, tituloResena);
            // Rellenamos la información del primer libro para ambos casos
            createResena.FillInResenaItem(libroId1, calificacion, descripcion);
            // En CDP12, rellenamos también el segundo libro
            if (idCaso == "CDP12")
            {
                createResena.FillInResenaItem(libroId2, "5", "");
            }

            createResena.PressPublicarResena();
            createResena.PressOkModalDialog();

            // Esperamos a que termine el POST y se cargue Details
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.Until(d => d.Url.Contains("/resenas/detailresena"));

            detailResena.WaitForBeingVisible(By.Id("FechaResena"));
            Thread.Sleep(2000);
            // Assert
            Assert.True(detailResena.CheckResenaDetail(nombre, apellidos, telefono, fechaResena),"Los datos generales de la reseña no coinciden");
            Assert.True(detailResena.CheckListOfResenaItems(expectedResenaItems),"Los libros reseñados no coinciden");

            // En CDP12 comprobamos que la segunda descripción está vacía
            if (idCaso == "CDP12")
            {
                Assert.True(detailResena.CheckDescripcionVacia(libroTitulo2),"La descripción del segundo libro debería estar vacía");
            }
        }

        // CDP13: eliminar un libro desde Create
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU4_FA2_EliminarLibroSeleccionado()
        {
            // Arrange
            var createResena = new CreateResena_PO(_driver, _output);
            var librosSeleccionados = new List<string>
            {
                libroTitulo1,
                libroTitulo2
            };

            //Esperamos que únicamente permanezca el primer libro
            var expectedResenaItems = new List<string[]>
            {
                new string[] { libroTipo1, libroTitulo1, libroEditorial1, libroPrecio1 }
            };

            // Act
            InitialStepsForResenarLibros_UIT();
            listlibros.SelectLibros(librosSeleccionados);
            listlibros.HacerResena();

            // Eliminamos El juego del ángel
            createResena.RemoveLibro(libroId2);

            // Assert
            Assert.True(createResena.CheckListOfResenaItems(expectedResenaItems),"Los libros mostrados no coinciden tras eliminar el segundo libro");
            Assert.True(createResena.CheckCalificacionMedia(libroTitulo1),"La calificación media del libro no es válida");
        } 

        // CDP14-CDP20: validar los datos generales de la reseña
        [Theory]
        [InlineData("CDP14", "", "González", "Calle Talavera de la Reina, Toledo", "600000002", "Resena: Buen libro", "El nombre es obligatorio.")]
        [InlineData("CDP15", "Manuel", "", "Calle Talavera de la Reina, Toledo", "600000002", "Resena: Buen libro", "Los apellidos son obligatorios.")]
        [InlineData("CDP16", "Manuel", "González", "", "600000002", "Resena: Buen libro", "La dirección es obligatoria.")]
        [InlineData("CDP17", "Manuel", "González", "Calle Talavera de la Reina, Toledo", "", "Resena: Buen libro", "El teléfono es obligatorio.")]
        [InlineData("CDP18", "Manuel", "González", "Calle Talavera de la Reina, Toledo", "600000002", "", "El título de la reseña es obligatorio.")]
        [InlineData("CDP19", "Manuel", "González", "Calle Talavera de la Reina, Toledo", "600000002", "Resena: A", "El título debe tener entre 10 y 20 caracteres.")]
        [InlineData("CDP20", "Manuel", "González", "Calle Talavera de la Reina, Toledo", "600000002", "Lectura recomendada", "¡Error! El titulo de la resena debe empezar por Resena:")]
        public void CU4_FA3_ValidarDatosGenerales(string idCaso, string nombre, string apellidos, string direccion, string telefono, string tituloResena, string expectedError)
        {
            // Arrange
            var createResena = new CreateResena_PO(_driver, _output);

            var librosSeleccionados = new List<string> { libroTitulo1 };

            // Act
            InitialStepsForResenarLibros_UIT();
            listlibros.SelectLibros(librosSeleccionados);
            listlibros.HacerResena();

            // Rellenamos los datos generales según el caso de prueba
            createResena.FillInResenaInfo(nombre, apellidos, direccion, telefono, tituloResena);

            // Introducimos datos válidos para el libro
            createResena.FillInResenaItem(libroId1, "5", "");

            // Intentamos publicar la reseña
            createResena.PressPublicarResena();

            // En CDP20 la validación se realiza en el controlador de la API.
            if (idCaso == "CDP20")
            {
                createResena.PressOkModalDialog();

                // Esperamos a que la API devuelva el mensaje de error.
                Thread.Sleep(2000);
            }

            // Assert
            Assert.True(createResena.CheckValidationError(expectedError), $"{idCaso} - Error esperado: {expectedError}");
        }

        // CDP21 y CDP22: validar los datos de los libros reseñados
        [Theory]
        [InlineData("CDP21", "Seleccionar", "", "Debes calificar el libro La sombra del viento.")]
        [InlineData("CDP22", "5", "Un libro muy ameno.", "La descripción de La sombra del viento debe tener entre 20 y 100 caracteres.")]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU4_FA3_ValidarDatosLibros(string idCaso, string calificacion, string descripcion, string expectedError)
        {
            // Arrange
            var createResena = new CreateResena_PO(_driver, _output);
            var librosSeleccionados = new List<string> { libroTitulo1 };

            // Act
            InitialStepsForResenarLibros_UIT();
            listlibros.SelectLibros(librosSeleccionados);
            listlibros.HacerResena();

            // Introducimos datos generales válidos
            createResena.FillInResenaInfo("Manuel", "González","Calle Talavera de la Reina, Toledo", "600000002", "Resena: Buen libro");

            // Introducimos los datos incorrectos del libro
            createResena.FillInResenaItem(libroId1, calificacion, descripcion);
            createResena.PressPublicarResena();

            // Assert
            Assert.True(createResena.CheckValidationError(expectedError), $"{idCaso} - Error esperado: {expectedError}");
        }
    

        // CDP23: modificar libros sin perder los datos introducidos
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void CU4_FA4_ModificarLibrosSeleccionados()
        {
            // Arrange
            var createResena = new CreateResena_PO(_driver, _output);

            string nombre = "Manuel";
            string apellidos = "González";
            string direccion = "Calle Talavera de la Reina, Toledo";
            string telefono = "600000002";
            string tituloResena = "Resena: Buen libro";
            string calificacion = "4";
            string descripcion = "Una historia entretenida y bien escrita";

            var librosSeleccionados = new List<string>
            {
                libroTitulo1, libroTitulo2
            };

            // Esperamos que únicamente permanezca el primer libro
            var expectedResenaItems = new List<string[]>
            {
                new string[] { libroTipo1, libroTitulo1, libroEditorial1, libroPrecio1 }
            };

            // Act
            InitialStepsForResenarLibros_UIT();
            listlibros.SelectLibros(librosSeleccionados);
            listlibros.HacerResena();

            //Rellenamos los datos generales
            createResena.FillInResenaInfo(nombre, apellidos, direccion, telefono, tituloResena);

            //Rellenamos los datos de ambos libros
            createResena.FillInResenaItem(libroId1, calificacion, descripcion);
            createResena.FillInResenaItem(libroId2, "5", "");

            //Volvemos a Select y eliminamos el segundo libro
            createResena.ModifyLibros();
            listlibros.RemoveLibro(libroTitulo2);

            // Regresamos a Create
            listlibros.HacerResena();

            // Assert
            createResena.WaitForBeingVisible(By.Id("TableOfResenaItems"));

            Assert.True(createResena.CheckListOfResenaItems(expectedResenaItems), "Los libros seleccionados no coinciden");

            Assert.True(createResena.CheckResenaInfo(nombre, apellidos, direccion, telefono, tituloResena), "No se han conservado los datos generales");

            Assert.True(createResena.CheckResenaItem(libroId1, calificacion, descripcion),"No se han conservado los datos del libro");
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void FlujoCompleto_EXAMEN()
        {
            //Arrange
            var listaLibros1 = new List<string> {libroTitulo1};
            var listaLibros2 = new List<string> {libroTitulo2};

            var createResena = new CreateResena_PO(_driver, _output);
            string nombre = "Manuel";
            string apellidos = "González";
            string direccion = "Calle Talavera de la Reina, Toledo";
            string telefono = "600000002";
            string tituloResena = "Resena: Buen libro";
            string calificacion = "4";
            string descripcion = "Una historia entretenida y bien escrita";
            string fechaResena = DateTime.Today.ToString("dd/MM/yyyy");

            var detailResena = new DetailResena_PO(_driver, _output);
             var expectedResenaItems = new List<string[]>
            {
                new string[] { libroTitulo2, libroEditorial2, libroTipo2,calificacion,descripcion},
            };

            //Act
            InitialStepsForResenarLibros_UIT();
            listlibros.FilterLibros(libroTipo1,"");
            listlibros.SelectLibros(listaLibros1);
            listlibros.FilterLibros("",libroGenero2);
            listlibros.SelectLibros(listaLibros2);
            listlibros.HacerResena();
            createResena.RemoveLibro(libroId1);
            createResena.FillInResenaInfo(nombre,apellidos,direccion,telefono,tituloResena);
            createResena.FillInResenaItem(libroId2,calificacion,descripcion);
            createResena.PressPublicarResena();
            createResena.PressOkModalDialog();
            Thread.Sleep(2000);

            //Assert
            Assert.True(detailResena.CheckResenaDetail(nombre,apellidos,telefono,fechaResena), "Los datos generales de la reseña no coinciden");
            Assert.True(detailResena.CheckListOfResenaItems(expectedResenaItems),"Los libros reseñados no coinciden");
            
        }
        
    }
    
}