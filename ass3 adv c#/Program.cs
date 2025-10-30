namespace ass3_adv_c_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Book> library = new List<Book>()
        {
            new Book("111", "C# Advanced", new string[]{"Ahmed", "Salma"}, new DateTime(2024, 5, 1), 300),
            new Book("222", "ASP.NET Core", new string[]{"Omar"}, new DateTime(2023, 10, 10), 450)
        };
            LibraryEngine.DelegatesDemo(library);
        }
    }
}
