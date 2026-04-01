namespace PoultryFarmAPI.Application.Utils
{
    public class JWTOptions
    {
        public string? SecretKey { set; get; }
        public string? Issuer {set; get;}
        public string? Audience {set; get;}
    }
}
