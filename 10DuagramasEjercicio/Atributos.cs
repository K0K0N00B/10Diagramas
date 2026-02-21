namespace _10DiagramasEjercicio
{
    public class Book
    {
        private string title;
        private string author;
        private int pages;
        private bool open;
        public Book(string title, string author, int pages)
        {
            this.title = title;
            this.author = author;
            this.pages = pages;
            this.open = false;
        }
        public void Open()
        {
            open = true;
            Console.WriteLine("Abierto");
        }
        public void Close()
        {
            open = false;
            Console.WriteLine("Cerrado");
        }
        public void ShowInfo()
        {
            Console.WriteLine("Informacion del Libro");
            Console.WriteLine($"Titulo: {title}");
            Console.WriteLine($"Autor: {author}");
            Console.WriteLine($"Paginas: {pages}");
            Console.WriteLine($"Estado: {(open ? "Abierto" : "Cerrado")}");
        }
    }
}