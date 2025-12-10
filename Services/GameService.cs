using System;
using System.Collections.Generic;
using Курсова.Entities;
using Курсова.Repositories;

namespace Курсова.Services
{
    public class GameService
    {
        private readonly GameRepository _gameRepo;
        private readonly AccountRepository _accountRepo;
        private Account _currentUser;

        public GameService(GameRepository gameRepo, AccountRepository accountRepo)
        {
            _gameRepo = gameRepo;
            _accountRepo = accountRepo;
        }

        public bool Login(string username, string password)
        {
            var account = _accountRepo.GetByUserName(username);
            if (account != null && account.Password == password)
            {
                _currentUser = account;
                return true;
            }
            return false;
        }

        public void Register(string username, string password)
        {
            if (_accountRepo.GetByUserName(username) == null)
            {
                _accountRepo.Create(new Account { UserName = username, Password = password });
            }
        }

        public Account GetCurrentUser() => _currentUser;
        
        public void Logout() => _currentUser = null;

        public void RecordGameResult(string result)
        {
            if (_currentUser == null) return;

            int ratingChange = 0;
            if (result == "Win") ratingChange = 20;
            else if (result == "Loss") ratingChange = -10;
            
            _currentUser.Rating += ratingChange;
            _currentUser.GamesPlayed++;
            
            _accountRepo.Update(_currentUser);

            var game = new GameEntity
            {
                PlayerId = _currentUser.Id,
                Result = result,
                RatingChange = ratingChange,
                DatePlayed = DateTime.Now
            };
            _gameRepo.Create(game);
        }

        public List<GameEntity> GetMyHistory()
        {
            if (_currentUser == null) return new List<GameEntity>();
            return _gameRepo.GetByPlayerId(_currentUser.Id);
        }
    }
}