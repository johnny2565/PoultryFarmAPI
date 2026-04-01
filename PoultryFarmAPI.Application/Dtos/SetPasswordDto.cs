namespace PoultryFarmAPI.Application.Dtos
{
    public class SetPasswordDto 
    {
        public required string Email { get; set; }
        public string? OldPassword { get; set; }
        public required string Password { get; set; }
        public required string RetypePassword { get; set; }
    }
}
