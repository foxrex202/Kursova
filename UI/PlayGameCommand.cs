using System;
using Курсова.Services;

namespace Курсова.UI
{
    public class PlayGameCommand : ICommand
    {
        private readonly GameService _service;
        public string Description => "Грати в Хрестики-Нулики";

        public PlayGameCommand(GameService service)
        {
            _service = service;
        }

        public void Execute()
        {
            Console.Clear();
            char[] board = { '1', '2', '3', '4', '5', '6', '7', '8', '9' };
            int moves = 0;
            
            while (true)
            {
                Console.Clear();
                DrawBoard(board);
                Console.Write("Ваш хід (X): ");
                
                if (int.TryParse(Console.ReadLine(), out int move) && move >= 1 && move <= 9 && board[move-1] != 'X' && board[move-1] != 'O')
                {
                    board[move - 1] = 'X';
                    moves++;
                    if (CheckWin(board)) { EndGame("Win"); break; }
                    if (moves == 9) { EndGame("Draw"); break; }

                    for (int i = 0; i < 9; i++) {
                        if (board[i] != 'X' && board[i] != 'O') {
                            board[i] = 'O';
                            moves++;
                            break;
                        }
                    }
                    if (CheckWin(board)) { EndGame("Loss"); break; }
                }
            }
        }

        private void EndGame(string result)
        {
            Console.Clear();
            Console.WriteLine($"Гру закінчено! Результат: {result}");
            _service.RecordGameResult(result);
            Console.ReadKey();
        }

        private bool CheckWin(char[] b)
        {
            int[,] wins = { {0,1,2}, {3,4,5}, {6,7,8}, {0,3,6}, {1,4,7}, {2,5,8}, {0,4,8}, {2,4,6} };
            for(int i=0; i<8; i++) 
                if(b[wins[i,0]] == b[wins[i,1]] && b[wins[i,1]] == b[wins[i,2]]) return true;
            return false;
        }

        private void DrawBoard(char[] b)
        {
            Console.WriteLine($" {b[0]} | {b[1]} | {b[2]} \n---|---|---\n {b[3]} | {b[4]} | {b[5]} \n---|---|---\n {b[6]} | {b[7]} | {b[8]} ");
        }
    }
}