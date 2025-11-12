using Dapper;
using Microsoft.Data.Sqlite;
using StarTraider.Models;

namespace StarTraider.Data;

/*Работа с сущностью пользователя*/
public class UserRepository
{
    public void EnsureUser(long chatId, string username)
    {
        using var db = Database.GetConnection();
        db.Open();

        var user = db.QueryFirstOrDefault<User>("SELECT * FROM Users WHERE ChatId = @ChatId", new { ChatId = chatId });
        if (user == null)
        {
            db.Execute("INSERT INTO Users (ChatId, Username, Stars) VALUES (@ChatId, @Username, @Stars)",
                new { ChatId = chatId, Username = username, Stars = 100 });
        }
    }

    public int GetBalance(long chatId)
    {
        using var db = Database.GetConnection();
        db.Open();

        return db.QueryFirstOrDefault<int>("SELECT Stars FROM Users WHERE ChatId = @ChatId", new { ChatId = chatId });
    }
}