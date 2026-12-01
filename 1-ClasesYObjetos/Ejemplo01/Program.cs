var libro = new Libro("Cien años de soledad");

libro.Prestar();

Console.WriteLine(libro.Descripcion());

class Libro
{
    private string titulo;
    private bool prestado;

    public Libro(string titulo)
    {
        this.titulo = titulo;
    }

    public void Prestar()
    {
        prestado = true;
    }

    public string Descripcion()
    {
        return $"{titulo} - Prestado: {prestado}";
    }
}