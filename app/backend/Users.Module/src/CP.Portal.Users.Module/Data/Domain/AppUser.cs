using Microsoft.AspNetCore.Identity;

namespace CP.Portal.Users.Module.Data.Domain;

public sealed class AppUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    private readonly List<CartMovie> CartMovies = [];
    public IReadOnlyList<CartMovie> CartItems => CartMovies.AsReadOnly();

    public AppUser() { }

    public AppUser(string userName, string fullName) : base(userName)
    {
        FullName = fullName;
    }

    internal void UpdateFullName(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new ArgumentException("Full name cannot be null or empty.", nameof(fullName));
        }
        FullName = fullName;
    }

    internal CartMovie AddMovieToCart(CartMovie item)
    {
        ArgumentNullException.ThrowIfNull(item, nameof(item));

        var itemFromCart = CartMovies.FirstOrDefault(cm => cm.MovieId == item.MovieId);
        if (itemFromCart is not null)
        {
            var newQuantity = itemFromCart.Quantity + item.Quantity;
            if (newQuantity <= 0)
            {
                throw new InvalidOperationException("Total quantity must be greater than zero.");
            }
            itemFromCart.UpdateQuantity(newQuantity);
            itemFromCart.UpdateDescription(item.Description);
            itemFromCart.UpdateUnitPrice(item.UnitPrice);
            return itemFromCart;
        }

        CartMovies.Add(item);

        return item;
    }

    internal void RemoreItemFromCart(Guid movieId)
    {
        var itemFromCart = CartMovies.FirstOrDefault(cm => cm.MovieId == movieId);
        if (itemFromCart is null)
        {
            return;
        }
        CartMovies.Remove(itemFromCart);
    }

    public void ClearCart() => CartMovies.Clear();
}

