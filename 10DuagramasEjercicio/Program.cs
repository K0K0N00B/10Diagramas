using _10DiagramasEjercicio;

class Program
{
    static void Main(string[] args)
    {
        Book miLibro = new Book("Libro luna de pluton", "Marco", 471);
        miLibro.ShowInfo();
        miLibro.Open();
        miLibro.ShowInfo();
        miLibro.Close();
    }
}


