using BookCart.Models;

namespace BookCart.Interfaces
{
    public interface IWishlistBookReader
    {
        List<Book> GetBooksAvailableInWishlist(string wishlistID);
    }
}
