namespace AppForSEII.API.Data {
    public class SeedData {
        public static void Initialize(ApplicationDbContext dbContext, IServiceProvider serviceProvider, ILogger logger) {
            List<string> rolesNames = new List<string> { "Administrator", "Employee", "Customer" };

            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            try {
                SeedRoles(roleManager, rolesNames);
            }
            catch (Exception ex) {
                logger.LogError(ex, "An error occurred seeding the roles in the Database.");
            }

            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            try {
                SeedUsers(userManager, rolesNames);
            }
            catch (Exception ex) {
                logger.LogError(ex, "An error occurred seeding the Users in the Database.");    
            }


           
            try
                {
            SeedEditoriales(dbContext);
            }
             catch (Exception ex)
             {
                logger.LogError(ex, "An error occurred seeding the Editoriales in the Database.");
            }

            try
            {
                SeedGeneros(dbContext);
            }
            catch (Exception ex)
            {
            logger.LogError(ex, "An error occurred seeding the Generos in the Database.");
            }

            try
            {
                SeedLibros(dbContext);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred seeding the Libros in the Database.");
            }

            try
            {
                 SeedResenas(dbContext);
            }
                catch (Exception ex)
            {
                 logger.LogError(ex, "An error occurred seeding the Resenas in the Database.");
            }

            try
            {
                SeedResenaItems(dbContext);
            }
            catch (Exception ex)
            {
             logger.LogError(ex, "An error occurred seeding the ResenaItems in the Database.");
            }

            try
            {
                SeedReposiciones(dbContext);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred seeding the Reposiciones in the Database.");
            }

            try
            {
                SeedReposicionItems(dbContext);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred seeding the ReposicionItems in the Database.");
            }

            try
            {
                SeedCompras(dbContext);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred seeding the Compras in the Database.");
            }

            try
            {
                SeedCompraItems(dbContext);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred seeding the CompraItems in the Database.");
            }

            try
            {
                SeedSubastas(dbContext);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred seeding the Subastas in the Database.");
            }

            try
            {
                SeedSubastaItems(dbContext);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred seeding the SubastaItems in the Database.");
            }

        }

        public static void SeedRoles(RoleManager<IdentityRole> roleManager, List<string> roles) {

            foreach (string roleName in roles) {
                //it checks such role does not exist in the database 
                if (!roleManager.RoleExistsAsync(roleName).Result) {
                    IdentityRole role = new IdentityRole();
                    role.Name = roleName;
                    role.NormalizedName = roleName;
                    IdentityResult roleResult = roleManager.CreateAsync(role).Result;
                }
            }

        }

        public static void SeedUsers(UserManager<ApplicationUser> userManager, List<string> roles) {
            //first, it checks the user does not already exist in the DB
            if (userManager.FindByNameAsync("elena@uclm.es").Result == null) {
                ApplicationUser user = new ApplicationUser("1", "Elena", "Navarro Martínez", "elena@uclm.es","Calle 123, ALbacete, España");
                user.EmailConfirmed = true;

                var result = userManager.CreateAsync(user, "Password1234%");
                result.Wait();

                if (result.IsCompletedSuccessfully) {
                    //administrator role
                    userManager.AddToRoleAsync(user, roles[0]).Wait();
                }
            }


            if (userManager.FindByNameAsync("peter@uclm.es").Result == null) {
                //A customer class has been defined because it has different attributes (purchase, rental, etc.)
                ApplicationUser user = new ApplicationUser("3", "Peter", "Jackson", "peter@uclm.es", "Calle 456, Ciudad Real, España");
                user.EmailConfirmed = true;

                var result = userManager.CreateAsync(user, "OtherPass12$");

                result.Wait();

                if (result.IsCompletedSuccessfully) {
                    //customer role
                    userManager.AddToRoleAsync(user, roles[2]).Wait();

                }
            }

                if (userManager.FindByNameAsync("samuel@test.com").Result == null)
            {
                ApplicationUser user = new ApplicationUser("4", "Samuel", "Martínez", "samuel@test.com","Calle Hellín, Albacete, España","600000001");
                user.EmailConfirmed = true;
             

                var result = userManager.CreateAsync(user, "Password1234%");
                result.Wait();

                if (result.IsCompletedSuccessfully)
                {
                    userManager.AddToRoleAsync(user, roles[2]).Wait();
                }
            }

            if (userManager.FindByNameAsync("manuel@test.com").Result == null)
            {
                ApplicationUser user = new ApplicationUser("5", "Manuel", "González", "manuel@test.com","Calle Talavera de la Reina, Toledo, España", "600000002");
                user.EmailConfirmed = true;

                var result = userManager.CreateAsync(user, "Password1234%");
                result.Wait();

                if (result.IsCompletedSuccessfully)
                {
                    userManager.AddToRoleAsync(user, roles[2]).Wait();
                }
            }

            if (userManager.FindByNameAsync("ismael@test.com").Result == null)
            {
                ApplicationUser user = new ApplicationUser("6", "Ismael", "Isvoranu", "ismael@test.com","Calle Calea Victoriei, Bucarest ,Rumanía", "600000003");
                user.EmailConfirmed = true;

                var result = userManager.CreateAsync(user, "Password1234%");
                result.Wait();

                if (result.IsCompletedSuccessfully)
                {
                    userManager.AddToRoleAsync(user, roles[2]).Wait();
                }
            }

            if (userManager.FindByNameAsync("gabriel@test.com").Result == null)
            {
                ApplicationUser user = new ApplicationUser("7", "Gabriel", "Esparcia", "gabriel@test.com","Calle Isso, Isso ,España","600000004");
                user.EmailConfirmed = true;
              
                var result = userManager.CreateAsync(user, "Password1234%");
                result.Wait();

                if (result.IsCompletedSuccessfully)
                {
                    userManager.AddToRoleAsync(user, roles[2]).Wait();
                }
            }

        }

        public static void SeedEditoriales(ApplicationDbContext dbContext) {
             if (!dbContext.Editoriales.Any(e => e.Nombre == "Planeta"))
    {
        dbContext.Database.ExecuteSqlRaw(
            "INSERT INTO [Editoriales] ([Nombre]) VALUES (N'Planeta')");
    }
    
    if (!dbContext.Editoriales.Any(e => e.Nombre == "Anagrama"))
    {
        dbContext.Database.ExecuteSqlRaw(
            "INSERT INTO [Editoriales] ([Nombre]) VALUES (N'Anagrama')");
    }

    if (!dbContext.Editoriales.Any(e => e.Nombre == "Tusquets Editores"))
    {
        dbContext.Database.ExecuteSqlRaw(
            "INSERT INTO [Editoriales] ([Nombre]) VALUES (N'Tusquets Editores')");
    }

    if (!dbContext.Editoriales.Any(e => e.Nombre == "Salamandra"))
    {
        dbContext.Database.ExecuteSqlRaw(
            "INSERT INTO [Editoriales] ([Nombre]) VALUES (N'Salamandra')");
    }

    if (!dbContext.Editoriales.Any(e => e.Nombre == "Penguin Random House"))
    {
        dbContext.Database.ExecuteSqlRaw(
            "INSERT INTO [Editoriales] ([Nombre]) VALUES (N'Penguin Random House')");
    }
        }


    public static void SeedGeneros(ApplicationDbContext dbContext) {
        var generos = new List<string> { 
            "Misterio", 
            "Ficción", 
            "Novela", 
            "Fantasía", 
            "Ciencia Ficción", 
            "Ensayo" 
        };

        bool guardarCambios = false;

        foreach (var genero in generos) {
            // Comprueba si el género ya existe
            if (!dbContext.Generos.Any(g => g.Nombre == genero)) {
                // Usa el método nativo .Add() en lugar de SQL directo
                dbContext.Generos.Add(new Genero(0, genero));
                guardarCambios = true;
            }
        }

        // Si se ha añadido algún género nuevo, guarda los cambios en la BD
        if (guardarCambios) {
            dbContext.SaveChanges();
        }
    }

   public static void SeedLibros(ApplicationDbContext dbContext) {
    // Comprobamos si ya hay libros para no duplicarlos
    if (dbContext.Libros.Any()) {
        return; 
    }

    // Buscamos las entidades relacionadas en la base de datos para obtener sus IDs
    var planeta = dbContext.Editoriales.FirstOrDefault(e => e.Nombre == "Planeta");
    var anagrama = dbContext.Editoriales.FirstOrDefault(e => e.Nombre == "Anagrama");
    var tusquets = dbContext.Editoriales.FirstOrDefault(e => e.Nombre == "Tusquets Editores");
    var salamandra = dbContext.Editoriales.FirstOrDefault(e => e.Nombre == "Salamandra");

    var misterio = dbContext.Generos.FirstOrDefault(g => g.Nombre == "Misterio");
    var ficcion = dbContext.Generos.FirstOrDefault(g => g.Nombre == "Ficción");
    var novela = dbContext.Generos.FirstOrDefault(g => g.Nombre == "Novela");
    var fantasia = dbContext.Generos.FirstOrDefault(g => g.Nombre == "Fantasía");

    // Si por algún motivo faltan las editoriales o géneros, evitamos que la aplicación falle
    if (planeta == null || misterio == null) return;

    // Creamos la lista de libros asignando los IDs de las referencias encontradas
    var libros = new List<Libro> {
        new Libro(0, "La sombra del viento", "Tapa Dura", "Carlos Ruiz Zafón", 20.50m, 15.00m, 10, 4.8m, new DateTime(2001, 4, 1), misterio, planeta),
        new Libro(0, "El juego del ángel", "Bolsillo", "Carlos Ruiz Zafón", 22.00m, 16.50m, 8, 4.5m, new DateTime(2008, 4, 17), ficcion, planeta),
        new Libro(0, "Los detectives salvajes", "Tapa Dura", "Roberto Bolaño", 24.00m, 18.00m, 5, 4.6m, new DateTime(1998, 1, 1), ficcion, anagrama),
        new Libro(0, "Patria", "Bolsillo", "Fernando Aramburu", 21.00m, 14.50m, 0, 4.7m, new DateTime(2016, 9, 1), novela, tusquets),
        new Libro(0, "En el blanco", "Bolsillo", "Ken Follet", 21.00m, 14.50m, 0, 4.7m, new DateTime(2016, 9, 1), misterio, tusquets),
        new Libro(0, "Berserk", "Bolsillo", "Kentaro Miura", 21.00m, 14.50m, 0, 4.7m, new DateTime(2016, 9, 1), ficcion, tusquets),
        new Libro(0, "Cinco semanas en globo", "Bolsillo", "Julio Verne", 21.00m, 14.50m, 0, 4.7m, new DateTime(2016, 9, 1), novela, tusquets),
        new Libro(0, "Harry Potter y la piedra filosofal", "Tapa Dura", "J.K. Rowling", 19.99m, 10.00m, 20, 4.9m, new DateTime(1997, 6, 26), fantasia, salamandra)
    };

    // Añadimos todos de golpe y guardamos los cambios en la BD
    dbContext.Libros.AddRange(libros);
    dbContext.SaveChanges();
}
public static void SeedResenas(ApplicationDbContext dbContext)
{
    var samuel = dbContext.Users.FirstOrDefault(u => u.Email == "samuel@test.com");
    var manuel = dbContext.Users.FirstOrDefault(u => u.Email == "manuel@test.com");
    var ismael = dbContext.Users.FirstOrDefault(u => u.Email == "ismael@test.com");
    var gabriel = dbContext.Users.FirstOrDefault(u => u.Email == "gabriel@test.com");

    if (samuel == null || manuel == null || ismael == null || gabriel == null)
    {
        return;
    }

    if (!dbContext.Resenas.Any(r => r.Titulo == "Reseña excelente"))
    {
        dbContext.Resenas.Add(new Resena(0, new DateTime(2026, 10, 10), "Reseña excelente", samuel));
    }

    if (!dbContext.Resenas.Any(r => r.Titulo == "Muy recomendable"))
    {
        dbContext.Resenas.Add(new Resena(0, new DateTime(2026, 10, 11), "Muy recomendable", manuel));
    }

    if (!dbContext.Resenas.Any(r => r.Titulo == "Lectura interesante"))
    {
        dbContext.Resenas.Add(new Resena(0, new DateTime(2026, 10, 12), "Lectura interesante", ismael));
    }

    if (!dbContext.Resenas.Any(r => r.Titulo == "Una gran lectura"))
    {
        dbContext.Resenas.Add(new Resena(0, new DateTime(2026, 10, 13), "Una gran lectura", gabriel));
    }

    if (!dbContext.Resenas.Any(r => r.Titulo == "Opinión del libro"))
    {
       dbContext.Resenas.Add(new Resena(0, new DateTime(2026, 10, 14), "Opinión del libro", manuel));
    }

    dbContext.SaveChanges();
}

public static void SeedResenaItems(ApplicationDbContext dbContext)
{
    var sombraDelViento = dbContext.Libros.FirstOrDefault(l => l.Titulo == "La sombra del viento");
    var juegoDelAngel = dbContext.Libros.FirstOrDefault(l => l.Titulo == "El juego del ángel");
    var detectivesSalvajes = dbContext.Libros.FirstOrDefault(l => l.Titulo == "Los detectives salvajes");
    var harryPotter = dbContext.Libros.FirstOrDefault(l => l.Titulo == "Harry Potter y la piedra filosofal");

    var resenaExcelente = dbContext.Resenas.FirstOrDefault(r => r.Titulo == "Reseña excelente");
    var muyRecomendable = dbContext.Resenas.FirstOrDefault(r => r.Titulo == "Muy recomendable");
    var lecturaInteresante = dbContext.Resenas.FirstOrDefault(r => r.Titulo == "Lectura interesante");
    var granLectura = dbContext.Resenas.FirstOrDefault(r => r.Titulo == "Una gran lectura");
    var opinionLibro = dbContext.Resenas.FirstOrDefault(r => r.Titulo == "Opinión del libro");

    if (sombraDelViento == null || juegoDelAngel == null || detectivesSalvajes == null || harryPotter == null ||
        resenaExcelente == null || muyRecomendable == null || lecturaInteresante == null ||
        granLectura == null || opinionLibro == null)
    {
        return;
    }

    if (!dbContext.ResenaItems.Any(ri => ri.LibroId == sombraDelViento.Id && ri.ResenaId == resenaExcelente.Id))
    {
        dbContext.ResenaItems.Add(new ResenaItem(sombraDelViento, "Una historia muy entretenida y bien escrita.", 5, resenaExcelente));
    }

    if (!dbContext.ResenaItems.Any(ri => ri.LibroId == harryPotter.Id && ri.ResenaId == muyRecomendable.Id))
    {
        dbContext.ResenaItems.Add(new ResenaItem(harryPotter, "Me ha gustado mucho el desarrollo de la historia.", 5, muyRecomendable));
    }

    if (!dbContext.ResenaItems.Any(ri => ri.LibroId == juegoDelAngel.Id && ri.ResenaId == lecturaInteresante.Id))
    {
        dbContext.ResenaItems.Add(new ResenaItem(juegoDelAngel, "El ritmo es bueno y mantiene el interés hasta el final.", 4, lecturaInteresante));
    }

    if (!dbContext.ResenaItems.Any(ri => ri.LibroId == detectivesSalvajes.Id && ri.ResenaId == granLectura.Id))
    {
        dbContext.ResenaItems.Add(new ResenaItem(detectivesSalvajes, "Una lectura sencilla pero muy disfrutable y recomendable.", 4, granLectura));
    }

    if (!dbContext.ResenaItems.Any(ri => ri.LibroId == sombraDelViento.Id && ri.ResenaId == opinionLibro.Id))
    {
        dbContext.ResenaItems.Add(new ResenaItem(sombraDelViento, null, 3, opinionLibro));
    }

        // Añadimos más libros a una misma reseña
    if (!dbContext.ResenaItems.Any(ri => ri.LibroId == juegoDelAngel.Id && ri.ResenaId == opinionLibro.Id))
    {
        dbContext.ResenaItems.Add(new ResenaItem(juegoDelAngel, "Una historia interesante que mantiene la intriga.", 4, opinionLibro));
    }

    if (!dbContext.ResenaItems.Any(ri => ri.LibroId == harryPotter.Id && ri.ResenaId == opinionLibro.Id))
    {
        dbContext.ResenaItems.Add(new ResenaItem(harryPotter, "Una lectura muy entretenida con grandes personajes.", 5, opinionLibro));
    }

    dbContext.SaveChanges();
}

public static void SeedReposiciones(ApplicationDbContext dbContext)
{
    var samuel = dbContext.Users.FirstOrDefault(u => u.Email == "samuel@test.com");
    var manuel = dbContext.Users.FirstOrDefault(u => u.Email == "manuel@test.com");
    var ismael = dbContext.Users.FirstOrDefault(u => u.Email == "ismael@test.com");
    var gabriel = dbContext.Users.FirstOrDefault(u => u.Email == "gabriel@test.com");

    if (samuel == null || manuel == null || ismael == null || gabriel == null)
    {
        return;
    }

    var visaSamuel = new Visa(0, "1234567890123456", new DateTime(2028, 12, 31));
    var paypalManuel = new PayPal(0, "600000002");
    var googlePayIsmael = new GooglePay(0, "ismael@test.com");
    var visaGabriel = new Visa(0, "9876543210987654", new DateTime(2027, 10, 31));
    var paypalSamuel2 = new PayPal(0, "600000001");
    
    // Reposición 1
    if (!dbContext.Reposiciones.Any(r => r.FechaReposicion == new DateTime(2026, 10, 15)))
    {
        dbContext.Reposiciones.Add(
            // Uso del constructor: id, fecha, precio, comentario, lista vacía, método de pago, usuario
            new Reposicion(0, new DateTime(2026, 10, 15), 31.50, "Reposición inicial de stock de Zafón", new List<ReposicionItem>(), visaSamuel, samuel)
        );
    }

    // Reposición 2
    if (!dbContext.Reposiciones.Any(r => r.FechaReposicion == new DateTime(2026, 10, 16)))
    {
        dbContext.Reposiciones.Add(
            new Reposicion(0, new DateTime(2026, 10, 16), 36.00, "Urgente: Reposición de libros de ficción", new List<ReposicionItem>(), paypalManuel, manuel)
        );
    }

    // Reposición 3
    if (!dbContext.Reposiciones.Any(r => r.FechaReposicion == new DateTime(2026, 10, 17)))
    {
        dbContext.Reposiciones.Add(
            new Reposicion(0, new DateTime(2026, 10, 17), 29.00, "Reposición de novela histórica", new List<ReposicionItem>(), googlePayIsmael, ismael)
        );
    }

    // Reposición 4
    if (!dbContext.Reposiciones.Any(r => r.FechaReposicion == new DateTime(2026, 10, 18)))
    {
        dbContext.Reposiciones.Add(
            new Reposicion(0, new DateTime(2026, 10, 18), 45.00, "Reposición de fantasía y misterio", new List<ReposicionItem>(), visaGabriel, gabriel)
        );
    }

    // Reposición 5
    if (!dbContext.Reposiciones.Any(r => r.FechaReposicion == new DateTime(2026, 10, 19)))
    {
        dbContext.Reposiciones.Add(
            new Reposicion(0, new DateTime(2026, 10, 19), 49.00, "Reposición variada semanal", new List<ReposicionItem>(), paypalSamuel2, samuel)
        );
    }

    dbContext.SaveChanges();
}

public static void SeedReposicionItems(ApplicationDbContext dbContext)
{
    // Buscamos todos los libros que vamos a reponer
    var sombraDelViento = dbContext.Libros.FirstOrDefault(l => l.Titulo == "La sombra del viento");
    var juegoDelAngel = dbContext.Libros.FirstOrDefault(l => l.Titulo == "El juego del ángel");
    var detectivesSalvajes = dbContext.Libros.FirstOrDefault(l => l.Titulo == "Los detectives salvajes");
    var patria = dbContext.Libros.FirstOrDefault(l => l.Titulo == "Patria");
    var harryPotter = dbContext.Libros.FirstOrDefault(l => l.Titulo == "Harry Potter y la piedra filosofal");

    // Buscamos las reposiciones base que acabamos de crear
    var rep1 = dbContext.Reposiciones.FirstOrDefault(r => r.Id == 1);
    var rep2 = dbContext.Reposiciones.FirstOrDefault(r => r.Id == 2);
    var rep3 = dbContext.Reposiciones.FirstOrDefault(r => r.Id == 3);
    var rep4 = dbContext.Reposiciones.FirstOrDefault(r => r.Id == 4);
    var rep5 = dbContext.Reposiciones.FirstOrDefault(r => r.Id == 5);

    if (sombraDelViento == null || juegoDelAngel == null || detectivesSalvajes == null || 
        patria == null || harryPotter == null || 
        rep1 == null || rep2 == null || rep3 == null || rep4 == null || rep5 == null)
    {
        return;
    }

    // Items para la Reposición 1
    if (!dbContext.ReposicionItems.Any(ri => ri.LibroId == sombraDelViento.Id && ri.ReposicionId == rep1.Id))
        dbContext.ReposicionItems.Add(new ReposicionItem(1, sombraDelViento, rep1));
    
    if (!dbContext.ReposicionItems.Any(ri => ri.LibroId == juegoDelAngel.Id && ri.ReposicionId == rep1.Id))
        dbContext.ReposicionItems.Add(new ReposicionItem(1, juegoDelAngel, rep1));

    // Items para la Reposición 2
    if (!dbContext.ReposicionItems.Any(ri => ri.LibroId == detectivesSalvajes.Id && ri.ReposicionId == rep2.Id))
        dbContext.ReposicionItems.Add(new ReposicionItem(2, detectivesSalvajes, rep2));

    // Items para la Reposición 3
    if (!dbContext.ReposicionItems.Any(ri => ri.LibroId == patria.Id && ri.ReposicionId == rep3.Id))
        dbContext.ReposicionItems.Add(new ReposicionItem(2, patria, rep3));

    // Items para la Reposición 4
    if (!dbContext.ReposicionItems.Any(ri => ri.LibroId == harryPotter.Id && ri.ReposicionId == rep4.Id))
        dbContext.ReposicionItems.Add(new ReposicionItem(3, harryPotter, rep4));
        
    if (!dbContext.ReposicionItems.Any(ri => ri.LibroId == sombraDelViento.Id && ri.ReposicionId == rep4.Id))
        dbContext.ReposicionItems.Add(new ReposicionItem(1, sombraDelViento, rep4));

    // Items para la Reposición 5
    if (!dbContext.ReposicionItems.Any(ri => ri.LibroId == juegoDelAngel.Id && ri.ReposicionId == rep5.Id))
        dbContext.ReposicionItems.Add(new ReposicionItem(1, juegoDelAngel, rep5));
        
    if (!dbContext.ReposicionItems.Any(ri => ri.LibroId == detectivesSalvajes.Id && ri.ReposicionId == rep5.Id))
        dbContext.ReposicionItems.Add(new ReposicionItem(1, detectivesSalvajes, rep5));
        
    if (!dbContext.ReposicionItems.Any(ri => ri.LibroId == patria.Id && ri.ReposicionId == rep5.Id))
        dbContext.ReposicionItems.Add(new ReposicionItem(1, patria, rep5));

    dbContext.SaveChanges();
}

public static void SeedCompras(ApplicationDbContext dbContext)
{
    var samuel = dbContext.Users.FirstOrDefault(u => u.Email == "samuel@test.com");
    var manuel = dbContext.Users.FirstOrDefault(u => u.Email == "manuel@test.com");
    var ismael = dbContext.Users.FirstOrDefault(u => u.Email == "ismael@test.com");
    var gabriel = dbContext.Users.FirstOrDefault(u => u.Email == "gabriel@test.com");

    var visas = dbContext.MetodoPagos.OfType<Visa>().OrderBy(v => v.Id).ToList();
    var visaSamuel = visas.ElementAtOrDefault(0)
    ?? new Visa(0, "1234567890123456", new DateTime(2028, 12, 31));
    var visaGabriel = visas.ElementAtOrDefault(1)
    ?? new Visa(0, "9876543210987654", new DateTime(2027, 10, 31));
    var paypalManuel = dbContext.MetodoPagos.OfType<PayPal>().OrderBy(p => p.Id).FirstOrDefault()
    ?? new PayPal(0, "600000002");
    var googlePayIsmael = dbContext.MetodoPagos.OfType<GooglePay>().OrderBy(g => g.Id).FirstOrDefault()
    ?? new GooglePay(0, "ismael@test.com");  

    if (samuel == null || manuel == null || ismael == null || gabriel == null)
    {
        return;
    }

    //Copra 1 
    if (!dbContext.Compras.Any(c => c.CodigoDescuento == "DESC10"))
    {
        dbContext.Compras.Add(new Compra(0,new DateTime(2026, 10, 15), 45.50m, "DESC10", samuel, visaSamuel));
    }

    //Compra 2
    if (!dbContext.Compras.Any(c => c.PrecioTotal == 30.00m && c.CodigoDescuento == null))
    {
        dbContext.Compras.Add(new Compra (0,new DateTime(2026, 10, 16), 30.00m, null, manuel, paypalManuel));
        
    }
    
    //Compra 3
    if (!dbContext.Compras.Any(c => c.PrecioTotal == 25.00m && c.CodigoDescuento == "DESC10"))
    {
        dbContext.Compras.Add(new Compra(0,new DateTime(2026, 10, 17), 25.00m, "DESC10", ismael, googlePayIsmael));
    }

    //Compra 4
    if (!dbContext.Compras.Any(c => c.PrecioTotal == 40.00m && c.CodigoDescuento == null))
    {
        dbContext.Compras.Add(new Compra (0,new DateTime(2026, 10, 18), 40.00m, null, gabriel, visaGabriel));
    }

    dbContext.SaveChanges();
    
    //Compra 5
    if (!dbContext.Compras.Any(c => c.FechaCompra == new DateTime(2026, 11, 30, 19, 50, 56) && c.Usuario.Email == "ismael@test.com"))
    {
        dbContext.Compras.Add(new Compra(0, new DateTime(2026, 11, 30, 19, 50, 56), 85.00m, "DESC10", ismael, visaSamuel));
    }
}



public static void SeedCompraItems(ApplicationDbContext dbContext)
{
    // Buscamos los libros que vamos a asociar a las compras
    var sombraDelViento = dbContext.Libros.FirstOrDefault(l => l.Titulo == "La sombra del viento");
    var juegoDelAngel = dbContext.Libros.FirstOrDefault(l => l.Titulo == "El juego del ángel");
    var harryPotter = dbContext.Libros.FirstOrDefault(l => l.Titulo == "Harry Potter y la piedra filosofal");
    var detectivesSalvajes = dbContext.Libros.FirstOrDefault(l => l.Titulo == "Los detectives salvajes");

    // Buscamos cada compra por su fecha y su cliente
    var compra1 = dbContext.Compras.FirstOrDefault(c =>
        c.FechaCompra == new DateTime(2026, 10, 15) &&
        c.Usuario.Email == "samuel@test.com");

    var compra2 = dbContext.Compras.FirstOrDefault(c =>
        c.FechaCompra == new DateTime(2026, 10, 16) &&
        c.Usuario.Email == "manuel@test.com");

    var compra3 = dbContext.Compras.FirstOrDefault(c =>
        c.FechaCompra == new DateTime(2026, 10, 17) &&
        c.Usuario.Email == "ismael@test.com");

    var compra4 = dbContext.Compras.FirstOrDefault(c =>
        c.FechaCompra == new DateTime(2026, 10, 18) &&
        c.Usuario.Email == "gabriel@test.com");


    var compra5 = dbContext.Compras.FirstOrDefault(c =>
        c.FechaCompra == new DateTime(2026, 11, 30, 19, 50, 56) &&
        c.Usuario.Email == "ismael@test.com");

    if (compra5 != null)
    {
        if (!dbContext.CompraItems.Any(ci => ci.LibroId == sombraDelViento.Id && ci.CompraId == compra5.Id))
            dbContext.CompraItems.Add(new CompraItem(0, 2, sombraDelViento, compra5));

        if (!dbContext.CompraItems.Any(ci => ci.LibroId == juegoDelAngel.Id && ci.CompraId == compra5.Id))
            dbContext.CompraItems.Add(new CompraItem(0, 2, juegoDelAngel, compra5));
    }


    if (sombraDelViento == null || juegoDelAngel == null ||
        harryPotter == null || detectivesSalvajes == null ||
        compra1 == null || compra2 == null ||
        compra3 == null || compra4 == null)
    {
        return;
    }

    // Relacionamos cada libro con la compra que le corresponde
    var asignaciones = new[]
    {
        new { Libro = sombraDelViento, Compra = compra1, CompraAnterior = compra1, Cantidad = 4 },
        new { Libro = juegoDelAngel, Compra = compra2, CompraAnterior = compra1, Cantidad = 3 },
        new { Libro = harryPotter, Compra = compra3, CompraAnterior = compra2, Cantidad = 5 },
        new { Libro = detectivesSalvajes, Compra = compra4, CompraAnterior = compra2, Cantidad = 4 }
    };

    // Utilizamos una transacción para guardar todos los cambios juntos
    using var transaction = dbContext.Database.BeginTransaction();

    foreach (var asignacion in asignaciones)
    {
        // Comprobamos si el libro ya pertenece a su compra correcta
        var item = dbContext.CompraItems.FirstOrDefault(ci =>
            ci.LibroId == asignacion.Libro.Id &&
            ci.CompraId == asignacion.Compra.Id);

        if (item != null)
        {
            continue;
        }

        // Buscamos si el libro estaba asociado a la compra incorrecta
        item = dbContext.CompraItems.FirstOrDefault(ci =>
            ci.LibroId == asignacion.Libro.Id &&
            ci.CompraId == asignacion.CompraAnterior.Id);

        if (item != null)
        {
            // Conservamos la cantidad del libro
            int cantidad = item.Cantidad;

            // Eliminamos la asociación incorrecta
            dbContext.CompraItems.Remove(item);
            dbContext.SaveChanges();

            // Creamos una nueva asociación con la compra correcta
            dbContext.CompraItems.Add(
                new CompraItem(0, cantidad, asignacion.Libro, asignacion.Compra)
            );
        }
        else
        {
            // Si no existe el item, lo creamos directamente
            dbContext.CompraItems.Add(
                new CompraItem(0, asignacion.Cantidad, asignacion.Libro, asignacion.Compra)
            );
        }
    }

    // Guardamos los cambios y confirmamos la transacción
    dbContext.SaveChanges();
    transaction.Commit();
}



public static void SeedSubastas(ApplicationDbContext dbContext)
{
    var samuel = dbContext.Users.FirstOrDefault(u => u.Email == "samuel@test.com");
    var manuel = dbContext.Users.FirstOrDefault(u => u.Email == "manuel@test.com");
    var ismael = dbContext.Users.FirstOrDefault(u => u.Email == "ismael@test.com");
    var gabriel = dbContext.Users.FirstOrDefault(u => u.Email == "gabriel@test.com");

    if (samuel == null || manuel == null || ismael == null || gabriel == null)
    {
        return;
    }

    var visas = dbContext.MetodoPagos.OfType<Visa>().OrderBy(v => v.Id).ToList();
    var visaSamuel = visas.ElementAtOrDefault(0)
    ?? new Visa(0, "1234567890123456", new DateTime(2028, 12, 31));
    var visaGabriel = visas.ElementAtOrDefault(1)
    ?? new Visa(0, "9876543210987654", new DateTime(2027, 10, 31));
    var paypalManuel = dbContext.MetodoPagos.OfType<PayPal>().OrderBy(p => p.Id).FirstOrDefault()
    ?? new PayPal(0, "600000002");
    var googlePayIsmael = dbContext.MetodoPagos.OfType<GooglePay>().OrderBy(g => g.Id).FirstOrDefault()
    ?? new GooglePay(0, "ismael@test.com");  


    //AL PONER ID=0, EL SISTEMA ENTIENDE QUE ES UN OBJETO NUEVO, Y ASIGNA DINÁMICAMENTE EL ID

    // Subasta 1: Precio 20.8, (2x Harry Potter y la Piedra Filosofal a 10.40)
    if (!dbContext.Subastas.Any(s => s.FechaSubasta == new DateTime(2026, 10, 28) && s.Usuario.Email == samuel.Email))
    {
        dbContext.Subastas.Add(new Subasta (
            0,
            20.80m,
            new DateTime(2026, 10, 28),
            visaSamuel,
            samuel
        ));
    }

    // Subasta 2: Precio 51.2, (2x Patria a 15.60 + 1x Los detectives salvajes a 20.00)
    if (!dbContext.Subastas.Any(s => s.FechaSubasta == new DateTime(2026, 11,13) && s.Usuario.Email == gabriel.Email))
    {
        dbContext.Subastas.Add(new Subasta (
            0,
            51.20m,
            new DateTime(2026, 11, 13),
            visaGabriel,
            gabriel
        ));
    }

    // Subasta 3: Precio 13, (1x Harry Potter y la Piedra Filosofal a 13.00)
    if (!dbContext.Subastas.Any(s => s.FechaSubasta == new DateTime(2026, 11, 15) && s.Usuario.Email == manuel.Email))
    {
        dbContext.Subastas.Add(new Subasta (
            0,
            13.00m,
            new DateTime(2026, 11, 15),
            paypalManuel,
            manuel
        ));
    }

    // Subasta 4: Precio 60.6, (1x Harry Potter y la Piedra Filosofal a 13.00 + 2x La sombra del viento a 16.00 + 1x Patria a 15.6)
    if (!dbContext.Subastas.Any(s => s.FechaSubasta == new DateTime(2026, 12, 20) && s.Usuario.Email == ismael.Email))
    {
        dbContext.Subastas.Add(new Subasta (
            0,
            60.60m,
            new DateTime(2026, 12, 20),
            googlePayIsmael,
            ismael
        ));
    }

    dbContext.SaveChanges();
}

public static void SeedSubastaItems(ApplicationDbContext dbContext)
{
    // Buscamos todos los libros que vamos a subastar
    var sombraDelViento = dbContext.Libros.FirstOrDefault(l => l.Titulo == "La sombra del viento");
    var detectivesSalvajes = dbContext.Libros.FirstOrDefault(l => l.Titulo == "Los detectives salvajes");
    var patria = dbContext.Libros.FirstOrDefault(l => l.Titulo == "Patria");
    var harryPotter = dbContext.Libros.FirstOrDefault(l => l.Titulo == "Harry Potter y la piedra filosofal");

    // Buscamos las subastas base que acabamos de crear
    var sub1 = dbContext.Subastas.FirstOrDefault(r => r.Id == 001);
    var sub2 = dbContext.Subastas.FirstOrDefault(r => r.Id == 002);
    var sub3 = dbContext.Subastas.FirstOrDefault(r => r.Id == 003);
    var sub4 = dbContext.Subastas.FirstOrDefault(r => r.Id == 004);

    if (sombraDelViento == null || detectivesSalvajes == null || 
        patria == null || harryPotter == null || 
        sub1 == null || sub2 == null || sub3 == null || sub4 == null)
    {
        return;
    }

    // Items para la subasta 1
    if (!dbContext.SubastaItems.Any(ri => ri.LibroId == harryPotter.Id && ri.SubastaId == sub1.Id))
        dbContext.SubastaItems.Add(new SubastaItem("", 20.80m, harryPotter, sub1, 2));  //la descripción es opcional ("")

    // Items para la subasta 2
    if (!dbContext.SubastaItems.Any(ri => ri.LibroId == patria.Id && ri.SubastaId == sub2.Id))
        dbContext.SubastaItems.Add(new SubastaItem("Se han vendido 2 patrias", 31.20m, patria, sub2, 2));

    if (!dbContext.SubastaItems.Any(ri => ri.LibroId == detectivesSalvajes.Id && ri.SubastaId == sub2.Id))
        dbContext.SubastaItems.Add(new SubastaItem("Se ha vendido 1 detective salvaje", 20.00m, detectivesSalvajes, sub2, 1));

    // Items para la subasta 3
    if (!dbContext.SubastaItems.Any(ri => ri.LibroId == harryPotter.Id && ri.SubastaId == sub3.Id))
        dbContext.SubastaItems.Add(new SubastaItem("", 13.00m, harryPotter, sub3, 1));

    // Items para la subasta 4
    if (!dbContext.SubastaItems.Any(ri => ri.LibroId == harryPotter.Id && ri.SubastaId == sub4.Id))
        dbContext.SubastaItems.Add(new SubastaItem("Se ha vendido 1 harry potter", 13.00m, harryPotter, sub4, 1));
        
    if (!dbContext.SubastaItems.Any(ri => ri.LibroId == sombraDelViento.Id && ri.SubastaId == sub4.Id))
        dbContext.SubastaItems.Add(new SubastaItem("Se han vendido 2 sombras del viento", 32.00m, sombraDelViento, sub4, 2));

    if (!dbContext.SubastaItems.Any(ri => ri.LibroId == patria.Id && ri.SubastaId == sub4.Id))
        dbContext.SubastaItems.Add(new SubastaItem("", 15.60m, patria, sub4, 1));


    dbContext.SaveChanges();
}

    }

    
}