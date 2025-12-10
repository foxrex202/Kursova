using System.Collections.Generic;
using Курсова.Entities;

namespace Курсова.Repositories
{
    public interface IRepository<T> where T : BaseEntity
    {
        void Create(T entity);
        T GetById(int id);
        List<T> GetAll();
    }
}