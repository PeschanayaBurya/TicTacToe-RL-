using System;

namespace Agent_TicTacToe_withClasses
{
    public class Opponent
    {
        private Random random = new Random();
        private string symbol = "o";

        public Opponent(Random random, string symbol)
        {
            this.random = random;
            this.symbol = symbol;
        }

        // ход соперником (за нолики) (случайный выбор)
        public void OpponentsMove(GameBoard board)
        {
            int stepIndex = random.Next(board.notVisited.Count);
            int step = board.notVisited[stepIndex];
            board.MakeMove(step, symbol);
        }

        // ход ноликом через консоль
        public void HumanMove(GameBoard board)
        {
            string stepIndex = Console.ReadLine();
            int step = Convert.ToInt32(stepIndex);
            board.MakeMove(step, symbol);
        }
    }
}