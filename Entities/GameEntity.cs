using System;

namespace Курсова.Entities
{
    public class GameEntity : BaseEntity
    {
        public int PlayerId { get; set; }
        public string Result { get; set; }
        public int RatingChange { get; set; }
        public DateTime DatePlayed { get; set; }
    }
}