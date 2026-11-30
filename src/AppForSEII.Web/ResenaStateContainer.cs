using AppForSEII.Web.API;

namespace AppForSEII.Web;

public class ResenaStateContainer
{
    public List<LibroParaResenarDTO> LibrosSeleccionados { get; private set; } = new();
    public ResenaForCreateDTO Resena { get; private set; } = new();

    
public void AddLibro(LibroParaResenarDTO libro)
{
    if (!LibrosSeleccionados.Any(l => l.Id == libro.Id))
    {
        LibrosSeleccionados.Add(libro);

        Resena.ResenaItems.Add(new ResenaItemDTO()
        {
            Titulo = libro.Titulo,
            Editorial = libro.Editorial,
            TipoLibro = libro.TipoLibro,
            Calificacion = 0,
            Descripcion = ""
        });
    }
}

public void RemoveLibro(LibroParaResenarDTO libro)
{
    LibrosSeleccionados.RemoveAll(l => l.Id == libro.Id);

    var item = Resena.ResenaItems.FirstOrDefault(
        ri => ri.Titulo == libro.Titulo);

    if (item != null)
    {
        Resena.ResenaItems.Remove(item);
    }
}

public void Clear()
{
    LibrosSeleccionados.Clear();
    Resena.ResenaItems.Clear();
}

public void ResenaProcessed()
{
    LibrosSeleccionados.Clear();

    Resena = new ResenaForCreateDTO()
    {
        ResenaItems = new List<ResenaItemDTO>()
    };
}
}