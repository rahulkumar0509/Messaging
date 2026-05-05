using Domain.Dto;
using Domain.Entity;
using Microsoft.EntityFrameworkCore;

public class LoginService
{
    private MessagingDbContext _messagingDb;
    public LoginService(MessagingDbContext messagingDb)
    {
        _messagingDb = messagingDb;
    }

    public async Task<User?> LoginUser(string Email, string Password)
    {
        return await _messagingDb.Users.FirstOrDefaultAsync<User>(u => u.Email == Email);
    }

    public async Task<string> Adduser(User user)
    {
        var result = await _messagingDb.Users.AddAsync(user);
        await _messagingDb.SaveChangesAsync();
        return result.Entity.Email;
    }
}