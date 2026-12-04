namespace CSharpBasics5
{
    class Program
    {
        static void Main(string[] args)
        {

            //#region Q1
            //Add a private string password = "secret"; field to a Book class. Try to print it from Main (outside the class). What happens, and why?

            //Book book = new Book();
            //Console.WriteLine(book.password);
            //// error because password is private Access Modefire and cannot be accessed from outside the Book class

            //#endregion

            //#region Q2

            ////Add an internal int copiesInStock = 5; field to Book. Print it from Main. Does it compile? Why?

            //Book book = new Book();
            //Console.WriteLine(book.copiesInStock);

            //// sucessfully compiles because internal access modifier allows access to the field within the same solution

            //#endregion

            #region Q3 
            //Add a public string Title; field to Book. Set it and print it from Main.

            Book book = new Book();
            book.Title = "Mohamed ashraf";  
            Console.WriteLine(book.Title);

            #endregion

        }
    }
}
