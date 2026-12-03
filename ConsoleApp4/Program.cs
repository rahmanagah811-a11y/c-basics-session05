namespace ConsoleApp4
{

    using System;

    class Book
    {
        private string password = "secret";

        internal int copiesInStock = 5;

        public string Title;

        public Genre Genre { get; set; }
    }

    enum Genre
    {
        Fiction,
        NonFiction,
        Science
    }

    class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book();

            // Q1

            // Console.WriteLine(book.password);

            // This line causes a compilation error because password is declared as private.
            // Private members can only be accessed inside the class in which they are declared.


            // Q2


            Console.WriteLine(book.copiesInStock);

            // Internal members can be accessed from anywhere inside the same assembly (project).



            // Q3

   

            book.Title = "C# Programming";

            Console.WriteLine(book.Title);


            // Q4

           

            book.Genre = Genre.Science;

            Console.WriteLine(book.Genre);


         
            // Q5
           

            Console.WriteLine((int)Genre.Fiction);
            Console.WriteLine((int)Genre.NonFiction);
            Console.WriteLine((int)Genre.Science);


            
            // Q6

          

            int genreNumber = 1;

            Genre selectedGenre = (Genre)genreNumber;

            Console.WriteLine(selectedGenre);


           
            // Q7


            Genre genre = Genre.Fiction;

            string genreString = genre.ToString();

            Console.WriteLine(genreString);


          
            // Q8

         

            string genreText = "Science";

            Genre parsedGenre = (Genre)Enum.Parse(typeof(Genre), genreText);

            Console.WriteLine(parsedGenre);


            // Q9


            string invalidGenreText = "Mystery";

            if (Enum.TryParse(invalidGenreText, out Genre result))
            {
                Console.WriteLine(result);
            }
            else
            {
                Console.WriteLine("Unknown genre");
            }
        }
    }

}
