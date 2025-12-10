using Курсова.Entities;

namespace Курсова.Repositories
{
    public interface IAccountRepository : IRepository<Account>
    {
        Account GetByUserName(string username);
        void Update(Account account);
    }
}