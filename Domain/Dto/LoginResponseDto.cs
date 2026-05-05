namespace Domain.Dto
{
    public class LoginResponseDto
    {
        public required string UserName {get; set;}
        public required string AccessToken {get; set;}
        
    }
}