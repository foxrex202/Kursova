using System.Collections.Generic;
using Курсова.Entities;

namespace Курсова.Data
{
    public class DbContext
    {
        public List<Account> Accounts { get; set; }
        public List<GameEntity> Games { get; set; }

        public DbContext()
        {
            Accounts = new List<Account>();
            Games = new List<GameEntity>();
        }
    }
}