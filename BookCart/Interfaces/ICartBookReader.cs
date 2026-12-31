using BookCart.Dto;

namespace BookCart.Interfaces
{
    public interface ICartBookReader
    {
        List<CartItemDto> GetBooksAvailableInCart(string cartId);
    }
}
