using System.Security.Claims;
using Microsoft.AspNetCore.SignalR;

public class EmailAsUserIdProvider: IUserIdProvider
{
    public string GetUserId(HubConnectionContext connection)
    {
        // Extract the Email claim from the authenticated user
        return connection.User?.FindFirst(ClaimTypes.Email)?.Value;
    }
}