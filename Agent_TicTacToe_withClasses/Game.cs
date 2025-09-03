using System;

namespace Agent_TicTacToe_withClasses
{
    public class Game
    {
        private Agent agent;
        private Opponent opponent;
        private AgentO agentO;
        private Random random = new Random();

        public Game(Agent agent, Opponent opponent, Random random)
        {
            this.agent = agent;
            this.opponent = opponent;
            this.random = random;
        }
        public Game(Agent agent, AgentO agentO, Random random)
        {
            this.agent = agent;
            this.agentO = agentO;
            this.random = random;
        }

        // процесс игры с обучением. Агент против оппонента
        public void PlayGame(ref int cntWin)
        {
            agent.NewStateBoard();
            GameBoard board = new GameBoard();
            int from = random.Next(9);
            string fromStateBoard = "---------";

            agent.FirstMove(board, from, ref fromStateBoard);

            while (board.notVisited.Count > 0 && board.ThreeInRow() == "Ничья")
            {
                opponent.OpponentsMove(board);
                if (board.ThreeInRow() == "Ничья")
                {
                    agent.AgentsMove(board, ref fromStateBoard);
                }
            }

            if (board.ThreeInRow() == "Победа крестиков")
                cntWin++;
        }

        // процесс игры после обучения. Агент против оппонента
        public void PlayGameWithoutTraining(ref int cntWin)
        {
            GameBoard board = new GameBoard();
            int from = random.Next(9);
            string fromStateBoard = "---------";

            board.MakeMove(from, "x");
            fromStateBoard = board.CurrentStateBoard();

            while (board.notVisited.Count > 0 && board.ThreeInRow() == "Ничья")
            {
                opponent.OpponentsMove(board);
                board.PrintBoard(); // вспомогательный вывод
                if (board.ThreeInRow() == "Ничья")
                {
                    agent.AgentsMoveWithoutTraining(board, ref fromStateBoard);
                    board.PrintBoard(); // вспомогательный вывод
                }
            }
            Console.WriteLine("Игра закончилась ({0}), конечное состояние доски:", board.ThreeInRow());
            board.PrintBoard();
            if (board.ThreeInRow() == "Победа крестиков")
                cntWin++;
        }

        // процесс игры после обучения. Агент против человека (ввод с консоли)
        public void PlayGameWithoutTrainingHUMAN(ref int cntWin)
        {
            GameBoard board = new GameBoard();
            int from = random.Next(9);
            string fromStateBoard = "---------";

            board.MakeMove(from, "x");
            fromStateBoard = board.CurrentStateBoard();
            board.PrintBoard(); // вспомогательный вывод
            while (board.notVisited.Count > 0 && board.ThreeInRow() == "Ничья")
            {
                opponent.HumanMove(board);
                board.PrintBoard(); // вспомогательный вывод
                if (board.ThreeInRow() == "Ничья")
                {
                    agent.AgentsMoveWithoutTraining(board, ref fromStateBoard);
                    board.PrintBoard(); // вспомогательный вывод
                }
            }
            Console.WriteLine("Игра закончилась ({0}), конечное состояние доски:", board.ThreeInRow());
            board.PrintBoard();
            if (board.ThreeInRow() == "Победа крестиков")
                cntWin++;
        }

        // процесс игры с обучением. Агент против агента
        public void AgentXAgentPlayGame(ref int cntWin)
        {
            agent.NewStateBoard();
            GameBoard board = new GameBoard();
            int from = random.Next(9);
            string fromStateBoard = "---------";
            string fromStateBoardO = "---------";

            agent.FirstMove(board, from, ref fromStateBoard);

            while (board.notVisited.Count > 0 && board.ThreeInRow() == "Ничья")
            {
                agentO.AgentsMove(board, ref fromStateBoardO);
                if (board.ThreeInRow() == "Ничья")
                {
                    agent.AgentsMove(board, ref fromStateBoard);
                }
            }

            if (board.ThreeInRow() == "Победа крестиков")
                cntWin++;
        }

        // процесс игры после обучения. Агент против агента
        public void AgentXAgentPlayGameWithoutTraining(ref int cntWin)
        {
            agent.NewStateBoard();
            agentO.NewStateBoard();
            GameBoard board = new GameBoard();
            int from = random.Next(9);
            string fromStateBoard = "---------";
            string fromStateBoardO = "---------";

            board.MakeMove(from, "x");
            fromStateBoard = board.CurrentStateBoard();
            board.PrintBoard(); // вспомогательный вывод
            while (board.notVisited.Count > 0 && board.ThreeInRow() == "Ничья")
            {
                agentO.AgentsMoveWithoutTraining(board, ref fromStateBoardO);
                board.PrintBoard(); // вспомогательный вывод
                if (board.ThreeInRow() == "Ничья")
                {
                    agent.AgentsMoveWithoutTraining(board, ref fromStateBoard);
                    board.PrintBoard(); // вспомогательный вывод
                }
            }
            Console.WriteLine("Игра закончилась ({0}), конечное состояние доски:", board.ThreeInRow());
            board.PrintBoard();
            if (board.ThreeInRow() == "Победа крестиков")
                cntWin++;
        }
    }
}
