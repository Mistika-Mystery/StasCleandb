using cleandb1.Models;

public partial class User
{
    public int Id { get; set; }
    public int RoleId { get; set; }
    public string FullName { get; set; } = null!;



    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string Password { get; set; } = null!;

    public virtual ICollection<Cart> Carts { get; set; } = new List<Cart>();
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    public virtual Role Role { get; set; } = null!;
}