namespace Assignment_Session_05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Book book = new Book();

            #region Q1
            Console.WriteLine("------------------------------[1]------------------------------");

            //Console.WriteLine(book.password);

            Console.WriteLine("password in Book Class can't be seen outside its class becuase its Access Modifier is [Private]");

            Console.WriteLine();
            #endregion

            #region Q2
            Console.WriteLine("------------------------------[2]------------------------------");

            Console.WriteLine($"Number Of Copies in Stock: {book.copiesInStock}");
            Console.WriteLine("Yes, its compile successfully because its access modifier is [internal] so can be seen in Project scoop");

            Console.WriteLine();
            #endregion

            #region Q3
            Console.WriteLine("------------------------------[3]------------------------------");

            book.title = "Clean Code";
            Console.WriteLine($"Book Title: {book.title}");


            Console.WriteLine();
            #endregion

            #region Q4
            Console.WriteLine("------------------------------[4]------------------------------");

            book.Genre = Genre.Science;
            Console.WriteLine($"Genre: {book.Genre}");


            Console.WriteLine();
            #endregion

            #region Q5
            Console.WriteLine("------------------------------[5]------------------------------");

            Console.WriteLine($"Fiction intger: {(int)Genre.Fiction}");
            Console.WriteLine($"NonFiction intger: {(int)Genre.NonFiction}");
            Console.WriteLine($"Science intger: {(int)Genre.Science}");

            Console.WriteLine();
            #endregion

            #region Q6
            Console.WriteLine("------------------------------[6]------------------------------");

            int genreNumber = 1;
            Genre result = (Genre)genreNumber;
            Console.WriteLine($"Genre of [genreNumber]: {result}");

            Console.WriteLine();
            #endregion

            #region Q7
            Console.WriteLine("------------------------------[7]------------------------------");

            Genre genre = Genre.Fiction;
            string answer = genre.ToString();
            Console.WriteLine($"After Convert To String: {answer}");

            Console.WriteLine();
            #endregion

            #region Q8
            Console.WriteLine("------------------------------[8]------------------------------");

            string genreText = "Science";
            Genre res = (Genre)Enum.Parse(typeof(Genre), genreText, true);
            Console.WriteLine(res);

            Console.WriteLine();
            #endregion
            
            #region Q9
            Console.WriteLine("------------------------------[9]------------------------------");

            string genreText09 = "Mystery";
            Genre ans;
            bool isValid = Enum.TryParse<Genre>(genreText09, true, out ans);
            Console.WriteLine(isValid ? $"Convert Success: {ans}" : "Unknown genre");


            Console.WriteLine();
            #endregion

        }
    }
}
