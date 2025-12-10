namespace Курсова.Entities
{
    public class Account : BaseEntity
    {
        public string UserName { get; set; }
        public string Password { get; set; }
        public int Rating { get; set; }
        public int GamesPlayed { get; set; }

        public Account()
        {
            Rating = 0;
            GamesPlayed = 0;
        }
    }
}