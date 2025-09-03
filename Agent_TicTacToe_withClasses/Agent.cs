using System;
using System.Collections.Generic;

namespace Agent_TicTacToe_withClasses
{
    public class Agent
    {
        private Random random = new Random();
        private string symbol = "x";
        private double alpha = 0.1;
        private int exploratoryMove = 10; // для вероятности разведочного хода
        private Dictionary<string, double> probabilityStateBoard = new Dictionary<string, double>();
        private Dictionary<string, double> stateBoard = new Dictionary<string, double>();

        public Agent(Random random, string symbol, double alpha)
        {
            probabilityStateBoard = new Dictionary<string, double>();
            this.random = random;
            this.symbol = symbol;
            this.alpha = alpha;
            stateBoard = new Dictionary<string, double>(probabilityStateBoard);

        }

        // вспомогательный метод, который в строковом представлении состояния доски рассматривает состояния доски послы хода
        private string ReplaceSymbolInLine(string line, int index)
        {
            line = line.Remove(index, 1).Insert(index, symbol); // меняет "пустую клетку" на символ
            return line;
        }

        // нахождения варианта состояния доски с максимальной вероятностью
        private int FindMax(GameBoard board)
        {
            var notVisited = board.notVisited;
            string fromStateBoard = board.CurrentStateBoard();

            int stepIndex = random.Next(notVisited.Count);
            int indexMaxValue = notVisited[stepIndex];
            double maxValue = -100; // или поставить первоначальное значение 0.5

            foreach (int i in notVisited)
            {
                string possibleKey = ReplaceSymbolInLine(fromStateBoard, i);
                if (!stateBoard.ContainsKey(possibleKey))
                {
                    board.MakePossibleMove(i, symbol);
                    if (board.ThreeInRow() == "Победа крестиков")
                        stateBoard.Add(possibleKey, 1);
                    else
                        stateBoard.Add(possibleKey, 0.5);
                    board.MakePossibleMove(i, " ");
                }

                if (maxValue < stateBoard[possibleKey])
                {
                    maxValue = stateBoard[possibleKey];
                    indexMaxValue = i;
                }
            }

            return indexMaxValue;
        }

        ////////////////////////////////////////////////////////////
        // рассмотрение возможности "заблокировать" соперника 
        public int Block(GameBoard board)
        {
            int[,] indexsCells = new int[8, 3] {
            { 0, 1, 2 },
            { 3, 4, 5 },
            { 6, 7, 8 },
            { 0, 3, 6 },
            { 1, 4, 7 },
            { 2, 5, 8 },
            { 0, 4, 8 },
            { 2, 4, 6 }
            };
            int blockIndex = -1;
            var notVisited = board.notVisited;
            string state = board.CurrentStateBoard();
            for (int i = 0; i < 8; i++)
            {
                if (state[indexsCells[i, 0]] == 'o' && state[indexsCells[i, 1]] == 'o')
                    if (notVisited.Contains(indexsCells[i, 2]))
                        return indexsCells[i, 2];
                if (state[indexsCells[i, 0]] == 'o' && state[indexsCells[i, 2]] == 'o')
                    if (notVisited.Contains(indexsCells[i, 1]))
                        return indexsCells[i, 1];
                if (state[indexsCells[i, 2]] == 'o' && state[indexsCells[i, 1]] == 'o')
                    if (notVisited.Contains(indexsCells[i, 0]))
                        return indexsCells[i, 0];
            }
            return blockIndex;
        }
        ////////////////////////////////////////////////////////////

        // воспроизведение первого хода
        public void FirstMove(GameBoard board, int from, ref string fromStateBoard)
        {
            board.MakeMove(from, "x");
            fromStateBoard = board.CurrentStateBoard();
            if (!stateBoard.ContainsKey(fromStateBoard))
                stateBoard.Add(fromStateBoard, 0.5);
        }

        // ход агента
        public void AgentsMove(GameBoard board, ref string fromStateBoard)
        {
            string currentStateBoard = board.CurrentStateBoard();
            int curr = FindMax(board);
            int value = random.Next(1, 100); // для выбора разведочного хода 

            if (value <= exploratoryMove && board.notVisited.Count > 1) // вероятность случайного хода 10%
            {
                List<int> possibleSteps = new List<int>(board.notVisited);
                possibleSteps.Remove(curr); // для выбора ячейки разведочного хода исключаем оптимальную ячейку
                int stepIndex = random.Next(possibleSteps.Count);
                int current = possibleSteps[stepIndex];

                board.MakeMove(current, symbol);

                currentStateBoard = board.CurrentStateBoard();
                if (!stateBoard.ContainsKey(currentStateBoard))
                {
                    stateBoard.Add(currentStateBoard, 0.5);
                }

                string valueThreeInRow = board.ThreeInRow();
                if (valueThreeInRow == "Победа крестиков")
                {
                    stateBoard[currentStateBoard] = 1;
                    double newValue = stateBoard[fromStateBoard] + alpha * (stateBoard[currentStateBoard] - stateBoard[fromStateBoard]);
                    stateBoard[fromStateBoard] = Math.Max(newValue, stateBoard[fromStateBoard]);
                    if (stateBoard[fromStateBoard] > 0.999999999999999)
                        stateBoard[fromStateBoard] = 0.999999999999999;
                }
            }
            else
            {
                board.MakeMove(curr, symbol);
                currentStateBoard = board.CurrentStateBoard();
                if (!stateBoard.ContainsKey(currentStateBoard))
                    stateBoard.Add(currentStateBoard, 0.5);

                string valueThreeInRow = board.ThreeInRow();
                if (valueThreeInRow == "Победа крестиков")
                    stateBoard[currentStateBoard] = 1;

                if (stateBoard[currentStateBoard] != 0.5)
                {
                    double newValue = stateBoard[fromStateBoard] + alpha * (stateBoard[currentStateBoard] - stateBoard[fromStateBoard]);
                    stateBoard[fromStateBoard] = Math.Max(newValue, stateBoard[fromStateBoard]);
                    if (stateBoard[fromStateBoard] > 0.999999999999999)
                        stateBoard[fromStateBoard] = 0.999999999999999;
                }
            }

            fromStateBoard = currentStateBoard;

            if (board.ThreeInRow() == "Победа крестиков" || board.ThreeInRow() == "Ничья") // обновление главного словаря после победы
            {
                probabilityStateBoard = new Dictionary<string, double>(stateBoard);
            }
        }

        // обучение с учетом возможности блокирования
        //public void AgentsMove(GameBoard board, ref string fromStateBoard)
        //{
        //    string currentStateBoard = board.CurrentStateBoard();
        //    int curr = FindMax(board);
        //    int value = random.Next(1, 100);

        //    if (value <= exploratoryMove && board.notVisited.Count > 1) // вероятность случайного хода 10%
        //    {
        //        List<int> possibleSteps = new List<int>(board.notVisited);
        //        possibleSteps.Remove(curr);
        //        int stepIndex = random.Next(possibleSteps.Count);
        //        int current = possibleSteps[stepIndex];

        //        board.MakeMove(current, symbol);

        //        currentStateBoard = board.CurrentStateBoard();
        //        if (!stateBoard.ContainsKey(currentStateBoard))
        //        {
        //            stateBoard.Add(currentStateBoard, 0.5);
        //        }

        //        string valueThreeInRow = board.ThreeInRow();
        //        if (valueThreeInRow == "Победа крестиков")
        //        {
        //            stateBoard[currentStateBoard] = 1;
        //            double newValue = stateBoard[fromStateBoard] + alpha * (stateBoard[currentStateBoard] - stateBoard[fromStateBoard]);
        //            stateBoard[fromStateBoard] = Math.Max(newValue, stateBoard[fromStateBoard]);
        //            if (stateBoard[fromStateBoard] > 0.999999999999999)
        //                stateBoard[fromStateBoard] = 0.999999999999999;
        //        }
        //    }
        //    else
        //    {
        //        board.MakePossibleMove(curr, symbol);
        //        if (board.ThreeInRow() == "Победа крестиков")
        //        {
        //            board.MakeMove(curr, symbol);
        //        }
        //        else
        //        {
        //            board.MakePossibleMove(curr, " ");
        //            int blockMove = Block(board);
        //            if (blockMove != -1)
        //                board.MakeMove(blockMove, symbol);
        //            else
        //                board.MakeMove(curr, symbol);
        //            currentStateBoard = board.CurrentStateBoard();
        //            if (!stateBoard.ContainsKey(currentStateBoard))
        //                stateBoard.Add(currentStateBoard, 0.5);

        //            string valueThreeInRow = board.ThreeInRow();
        //            if (valueThreeInRow == "Победа крестиков")
        //                stateBoard[currentStateBoard] = 1;

        //            if (stateBoard[currentStateBoard] != 0.5)
        //            {
        //                double newValue = stateBoard[fromStateBoard] + alpha * (stateBoard[currentStateBoard] - stateBoard[fromStateBoard]);
        //                stateBoard[fromStateBoard] = Math.Max(newValue, stateBoard[fromStateBoard]);
        //                if (stateBoard[fromStateBoard] > 0.999999999999999)
        //                    stateBoard[fromStateBoard] = 0.999999999999999;
        //            }
        //        }
        //    }

        //    fromStateBoard = currentStateBoard;

        //    if (board.ThreeInRow() == "Победа крестиков" || board.ThreeInRow() == "Ничья") // обновление главного словаря после победы
        //    {
        //        probabilityStateBoard = new Dictionary<string, double>(stateBoard);
        //    }
        //}

        // ход агентом в игре после обучения (ходит только оптимальным путем)
        //public void AgentsMoveWithoutTraining(GameBoard board, ref string fromStateBoard)
        //{
        //    int curr = FindMax(board);
        //    board.MakeMove(curr, symbol);
        //}

        // ход агентом С БЛОКИРОВАНИЕМ в игре после обучения (ходит только оптимальным путем)
        public void AgentsMoveWithoutTraining(GameBoard board, ref string fromStateBoard)
        {
            int curr = FindMax(board);
            board.MakePossibleMove(curr, symbol);
            if (board.ThreeInRow() == "Победа крестиков")
            {
                board.MakeMove(curr, symbol);
            }
            else
            {
                board.MakePossibleMove(curr, " ");
                int blockMove = Block(board);
                if (blockMove != -1)
                    board.MakeMove(blockMove, symbol);
                else
                    board.MakeMove(curr, symbol);
            }
        }

        // обновление коэффициента альфа
        public void UpdateAlpha(double newAlpha)
        {
            alpha = newAlpha;
        }

        // создание нового словаря состояний в начале игры
        public void NewStateBoard()
        {
            stateBoard = new Dictionary<string, double>(probabilityStateBoard);
        }

        // вывод в консоли главного словаря состояний с вероятностями
        public void PrintProbabilityStateBoard()
        {
            int cntKey = 1;
            foreach (KeyValuePair<string, double> kvp in stateBoard)
            {
                Console.WriteLine($"{cntKey}) key: {kvp.Key}  value: {kvp.Value}");
                cntKey++;
            }
        }
    }
}