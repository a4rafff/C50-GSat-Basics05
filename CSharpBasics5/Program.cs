namespace CSharpBasics5
{
    class Program
    {
        static void Main(string[] args)
        {

            #region Q1

            Book book = new Book();
            Console.WriteLine(book.password);
            // error because password is private Access Modefire and cannot be accessed from outside the Book class

            #endregion

        }
    }
}
