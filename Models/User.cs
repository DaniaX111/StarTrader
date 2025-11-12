namespace StarTraider.Models;

/*Модель сущности пользователя*/
public class User
{
    public long ChatId { get; set; }
    public string Username { get; set; } = "";
    public int Stars { get; set; }
    
    // Для распаковки через foreach
    public void Deconstruct(out string username, out int stars)
    {
        username = this.Username;
        stars = this.Stars;
    }
}