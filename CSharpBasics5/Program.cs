namespace CSharpBasics5
{
    class Program
    {
        static void Main(string[] args)
        {

            Book book = new Book();
            Console.WriteLine(book.password);
            // error because password is private and cannot be accessed from outside the Book class
        }
    }
}
