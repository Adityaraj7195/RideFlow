namespace RideFlow.Options
{
    public class JwtOptions
    {
        public string Audience {  get; set; }
        public string Issuer { get; set; }
        public int Expiry {  get; set; }
        public string Key { get; set; }
    }
}
