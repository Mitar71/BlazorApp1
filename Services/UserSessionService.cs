namespace BlazorApp1.Services
{
        public class UserSessionService
        {
            public string? UserName { get; set; }        // ime korisnika
            public bool IsLoggedIn { get; set; }         // da li je prijavljen
            public List<int> RegisteredEvents { get; set; } = new(); // lista ID-ova događaja na koje je registrovan
        }


}
