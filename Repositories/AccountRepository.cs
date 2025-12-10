using System.Collections.Generic;
using System.Linq;
using Курсова.Data;
using Курсова.Entities;

namespace Курсова.Repositories
{
    public class AccountRepository : IAccountRepository
    {
        private readonly DbContext _context;

        public AccountRepository(DbContext context)
        {
            _context = context;
        }

        public void Create(Account entity)
        {
            entity.Id = _context.Accounts.Count + 1;
            _context.Accounts.Add(entity);
        }

        public Account GetById(int id) => _context.Accounts.FirstOrDefault(x => x.Id == id);
        
        public List<Account> GetAll() => _context.Accounts;

        public Account GetByUserName(string username) => _context.Accounts.FirstOrDefault(x => x.UserName == username);

        public void Update(Account account) { }
    }
}