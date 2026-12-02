public class Library : ILibrary
{
    List<Book> books = [];
    public void AddBook(Book book)
    {
        books.Add(book);
    }
    public void   DeleteBook(Book book)
    {
          books.Remove(book);    
    }
    public void DisplayBooks()
    {
        foreach (var item in books)
        {
            System.Console.Write($"{item.Id} {item.Title} {item.Author}");
            System.Console.WriteLine();
        }
    }
    public Book SearchByAuthor(string  Author)
    {
            foreach (var item in books)
            {
                  if(item.Author == Author)
                 {
                     return item;
                 }
            }
        return null;
    }
    public Book SearchByTitle(string Title)
    {
        foreach (var item in books)
        {
            if(item.Title == Title)
            {
                return item;
            }
        }
        return null;
    }
    public void Updatebook(int Id)
    {
       foreach (var item in books)
       {
           if(item.Id == Id)
            {
                System.Console.WriteLine($"Enter title of Book: ");
                string title = Console.ReadLine();
                System.Console.WriteLine($"Enter Author of Book: ");
                string Author = Console.ReadLine();

                item.Title=title;
                item.Author=Author;

            }
       } 
    }
}