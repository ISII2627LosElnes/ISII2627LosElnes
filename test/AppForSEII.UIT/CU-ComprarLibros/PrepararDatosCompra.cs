using Microsoft.Data.SqlClient;

namespace AppForSEII.UIT.ComprarLibros
{
    // Prepara y restaura los datos. Usar solo en local, sin otras pruebas a la vez.
    public class PrepararDatosCompras : IDisposable
    {
        // Mantenemos la conexión abierta para conservar las tablas temporales.
        private readonly SqlConnection _connection;
        private bool _disposed;

        public PrepararDatosCompras()
        {
            // La API y el script deben usar la misma base de datos local.
            string conexion = @"Server=localhost\SQLEXPRESS;Initial Catalog=AppForSEII_Web-26-27;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;Pooling=False;";

            _connection = new SqlConnection(conexion);

            try
            {
                _connection.Open();

                // Comprobamos la conexión antes de modificar los datos.
                if (!_connection.Database.Equals("AppForSEII_Web-26-27", StringComparison.OrdinalIgnoreCase)
                    || !_connection.DataSource.Equals(@"localhost\SQLEXPRESS", StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException("La base de datos de pruebas no es la esperada.");
                }

                GuardarDatosOriginales();
            }
            catch
            {
                _connection.Dispose();
                throw;
            }
        }

        // Ejecutamos las operaciones juntas en una transacción.
        private void EjecutarSQL(string sql)
        {
            using var transaction = _connection.BeginTransaction();
            using var command = _connection.CreateCommand();

            command.Transaction = transaction;
            command.CommandText = "SET XACT_ABORT ON;\n" + sql;

            command.ExecuteNonQuery();

            transaction.Commit();
        }

        // Guardamos los datos originales en tablas temporales.
        private void GuardarDatosOriginales()
        {
            EjecutarSQL(@"
                -- Guardamos el stock de los ocho libros.
                SELECT Id, Titulo, Stock
                INTO #StockOriginal
                FROM dbo.Libros
                WHERE Titulo IN (
                    N'La sombra del viento',
                    N'El juego del ángel',
                    N'Los detectives salvajes',
                    N'Harry Potter y la piedra filosofal',
                    N'Patria',
                    N'En el blanco',
                    N'Berserk',
                    N'Cinco semanas en globo'
                );

                IF (SELECT COUNT(*) FROM #StockOriginal) <> 8
                    OR (SELECT COUNT(DISTINCT Titulo) FROM #StockOriginal) <> 8
                    THROW 50001, 'No se han encontrado los ocho libros de prueba.', 1;

                -- Guardamos los datos originales del cliente.
                SELECT Id, Name, Surname, Address, PhoneNumber,
                       ConcurrencyStamp, NormalizedUserName, NormalizedEmail
                INTO #ClienteOriginal
                FROM dbo.AspNetUsers
                WHERE Email = N'ismael@test.com';

                IF (SELECT COUNT(*) FROM #ClienteOriginal) <> 1
                    THROW 50002, 'No se ha encontrado el cliente de pruebas.', 1;

                -- Guardamos los IDs de las compras que ya existen.
                SELECT Id
                INTO #ComprasOriginales
                FROM dbo.Compras;

                CREATE TABLE #ComprasNuevas (
                    Id INT PRIMARY KEY
                );
            ");
        }

        // Identificamos las compras nuevas del cliente de pruebas.
        private const string LimpiarCompras = @"
            DELETE FROM #ComprasNuevas;

            -- Buscamos la columna que relaciona la compra con el usuario.
            DECLARE @ColumnaUsuario SYSNAME;

            IF (
                SELECT COUNT(*)
                FROM sys.foreign_key_columns
                WHERE parent_object_id = OBJECT_ID(N'dbo.Compras')
                  AND referenced_object_id = OBJECT_ID(N'dbo.AspNetUsers')
            ) <> 1
                THROW 50003, 'No se ha encontrado la relacion esperada entre compras y usuarios.', 1;

            SELECT @ColumnaUsuario = COL_NAME(
                parent_object_id, parent_column_id
            )
            FROM sys.foreign_key_columns
            WHERE parent_object_id = OBJECT_ID(N'dbo.Compras')
              AND referenced_object_id = OBJECT_ID(N'dbo.AspNetUsers');

            -- Seleccionamos las compras nuevas de ese usuario.
            DECLARE @SQL NVARCHAR(MAX);

            SET @SQL = N'
                INSERT INTO #ComprasNuevas (Id)
                SELECT c.Id
                FROM dbo.Compras c
                INNER JOIN #ClienteOriginal u
                    ON c.' + QUOTENAME(@ColumnaUsuario) + N' = u.Id
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM #ComprasOriginales o
                    WHERE o.Id = c.Id
                );';

            EXEC sys.sp_executesql @SQL;

            -- Borramos los items antes que las compras.
            DELETE ci
            FROM dbo.CompraItems ci
            INNER JOIN #ComprasNuevas n ON ci.CompraId = n.Id;

            DELETE c
            FROM dbo.Compras c
            INNER JOIN #ComprasNuevas n ON c.Id = n.Id;
        ";

        // Preparamos los datos antes de cada prueba.
        public void PrepararPrueba()
        {
            EjecutarSQL(LimpiarCompras + @"

                -- Ponemos 10 unidades por libro. CP29 solicita 11 y debe fallar.
                UPDATE l
                SET l.Stock = 10
                FROM dbo.Libros l
                INNER JOIN #StockOriginal o ON l.Id = o.Id;

                -- Recuperamos los datos que esperan CP13 y CP15.
                UPDATE u
                SET u.Name = N'Ismael',
                    u.Surname = N'Isvoranu',
                    u.Address = N'Calle post',
                    u.PhoneNumber = N'60000001'
                FROM dbo.AspNetUsers u
                INNER JOIN #ClienteOriginal o ON u.Id = o.Id;
            ");
        }

        // Restauramos los datos al terminar las pruebas. No forzar el cierre.
        public void Dispose()
        {
            if (_disposed)
                return;

            try
            {
                EjecutarSQL(LimpiarCompras + @"

                    -- Recuperamos el stock original.
                    UPDATE l
                    SET l.Stock = o.Stock
                    FROM dbo.Libros l
                    INNER JOIN #StockOriginal o ON l.Id = o.Id;

                    -- Recuperamos los datos originales del cliente.
                    UPDATE u
                    SET u.Name = o.Name,
                        u.Surname = o.Surname,
                        u.Address = o.Address,
                        u.PhoneNumber = o.PhoneNumber,
                        u.ConcurrencyStamp = o.ConcurrencyStamp,
                        u.NormalizedUserName = o.NormalizedUserName,
                        u.NormalizedEmail = o.NormalizedEmail
                    FROM dbo.AspNetUsers u
                    INNER JOIN #ClienteOriginal o ON u.Id = o.Id;
                ");
            }
            finally
            {
                // Cerramos la conexión y se eliminan las tablas temporales.
                _disposed = true;
                _connection.Dispose();
            }
        }
    }
}
