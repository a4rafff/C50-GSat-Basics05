using Microsoft.VisualBasic;
using System.Drawing;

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

            //#region Q3 
            ////Add a public string Title; field to Book. Set it and print it from Main.

            //Book book = new Book();
            //book.Title = "Mohamed ashraf";  
            //Console.WriteLine(book.Title);

            //#endregion

            //#region Q4

            //// Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book,assign it Genre.Science, and print it.


            //Book book = new Book();
            //book.Genre = Genre.Science;

            //Console.WriteLine(book.Genre);
            //#endregion

            //#region Q5

            //// Using the Genre enum above, print the underlying int value of Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int.

            //Book book = new Book();

            //Console.WriteLine((int)Genre.Fiction);
            //Console.WriteLine((int)Genre.Science);
            //Console.WriteLine((int)Genre.NonFiction);

            //#endregion

            //#region Q6

            //// Given int genreNumber = 1;, cast it into a Genre value and print the result.


            //Book book = new Book();

            //int genreNumber = 1;
            //Console.WriteLine((Genre)genreNumber);

            //#endregion

            //#region Q7

            //// Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it.



            //Book book = new Book();

            //Genre genre = Genre.Fiction;
            //Console.WriteLine(genre.ToString());

            //#endregion

            //#region Q8

            ////Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and print the result.


            ////Book book = new Book();
            //string genreText = "Science";

            //Genre genre = Enum.Parse<Genre>(genreText);

            //Console.WriteLine(genre);

            //#endregion

            #region Q9

            //Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to attempt the conversion.Print "Unknown genre" if it fails.


            string genreText = "Mystery";

            if (Enum.TryParse(genreText, out Genre genre))
            {
                Console.WriteLine(genre);
            }
            else { 
             Console.WriteLine("Unknown genre");
            }

            #endregion

        }
    }
}
