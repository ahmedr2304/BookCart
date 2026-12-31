using BookCart.Models;

namespace BookCart.Interfaces
{
    public interface IBookCatalogService
    {
        List<Book> GetAllBooks();
        int AddBook(Book book);
        int UpdateBook(Book book);
        Book GetBookData(int bookId);
        string DeleteBook(int bookId);
        List<Categories> GetCategories();
        List<Book> GetSimilarBooks(int bookId);
    }
}
