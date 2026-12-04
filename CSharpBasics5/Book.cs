 

namespace CSharpBasics5
{
    public class Book
    {
        private string password = "secret";
        internal int copiesInStock = 5;

        public string Title;

        public Genre Genre { get; set; }

    }
}
