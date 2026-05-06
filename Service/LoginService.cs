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

    public async Task<User?> VerifyUser(string Email)
    {
        return await _messagingDb.Users.FirstOrDefaultAsync<User>(u => u.Email.ToLower() == Email.ToLower());
    }

    public async Task<string> Adduser(User user)
    {
        var result = await _messagingDb.Users.AddAsync(user);
        await _messagingDb.SaveChangesAsync();
        return result.Entity.Email;
    }

    public IEnumerable<User> GetAllusers()
    {
        return _messagingDb.Users;
    }

}