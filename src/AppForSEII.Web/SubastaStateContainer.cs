using AppForSEII.Web.API;

namespace AppForSEII.Web
{
    public class SubastaStateContainer
    {
        public SubastaForCreateDTO Subasta { get; private set; } = new SubastaForCreateDTO()
        {
            SubastaItems = new List<SubastaItemDTO>()
        };

        public List<LibroParaSubastarDTO> librosSubasta { get; private set; } = new List<LibroParaSubastarDTO>();

        public bool EstaLibroSeleccionado(LibroParaSubastarDTO libro)
        {
            return librosSubasta.Any(l => l.Titulo == libro.Titulo);
        }

        public void AnadirLibroSubasta(LibroParaSubastarDTO libro)
        {
            Subasta.SubastaItems ??= new List<SubastaItemDTO>();

            if (!librosSubasta.Any(l => l.Titulo == libro.Titulo))
            {
                librosSubasta.Add(libro);
            }

            if (!Subasta.SubastaItems.Any(si => si.Titulo == libro.Titulo))
            {
                Subasta.SubastaItems.Add(new SubastaItemDTO
                {
                    Titulo = libro.Titulo,
                    Autor = libro.Autor,
                    Descripcion = "",
                    PrecioPuja = 0
                });
            }
        }

        public void EliminarLibro(LibroParaSubastarDTO libro)
        {
            librosSubasta.RemoveAll(l => l.Titulo == libro.Titulo);

            var item = Subasta.SubastaItems?.FirstOrDefault(si => si.Titulo == libro.Titulo);
            if (item != null)
            {
                Subasta.SubastaItems.Remove(item);
            }
        }

        public void VaciarCarritoSubasta()
        {
            librosSubasta.Clear();
            Subasta.SubastaItems?.Clear();
        }
    }
}