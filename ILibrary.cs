public interface ILibrary
{
    void AddBook(Book book);
    void DisplayBooks();
    void Updatebook(int Id);
    void DeleteBook(Book book);
    Book? SearchByTitle(string Author);
    Book? SearchByAuthor(string title);



}