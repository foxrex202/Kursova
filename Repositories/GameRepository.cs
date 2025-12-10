using System.Collections.Generic;
using System.Linq;
using Курсова.Data;
using Курсова.Entities;

namespace Курсова.Repositories
{
    public class GameRepository : IRepository<GameEntity>
    {
        private readonly DbContext _context;

        public GameRepository(DbContext context)
        {
            _context = context;
        }

        public void Create(GameEntity entity)
        {
            entity.Id = _context.Games.Count + 1;
            _context.Games.Add(entity);
        }

        public GameEntity GetById(int id) => _context.Games.FirstOrDefault(x => x.Id == id);
        
        public List<GameEntity> GetAll() => _context.Games;

        public List<GameEntity> GetByPlayerId(int playerId) => _context.Games.Where(g => g.PlayerId == playerId).ToList();
    }
}