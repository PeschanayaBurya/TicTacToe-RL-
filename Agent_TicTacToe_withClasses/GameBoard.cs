using System;
using System.Collections.Generic;

namespace Agent_TicTacToe_withClasses
{
    public class GameBoard
    {
        public string[] board = { " ", " ", " ", " ", " ", " ", " ", " ", " " };
        public List<int> notVisited = new List<int>();

        public GameBoard()
        {
            board = board;
            notVisited = notVisited;
            for (int i = 0; i < board.Length; i++) { notVisited.Add(i); }
        }

        // Ход символом во время игры
        public void MakeMove(int indexCell, string symbol)
        {
            board[indexCell] = symbol; // на клетке игрового поля появляется символ
            notVisited.Remove(indexCell); // эта клетка становится посещенной
        }

        // ход символом без удаления из списка непосещенных клеток для проверок
        public void MakePossibleMove(int indexCell, string symbol)
        {
            board[indexCell] = symbol;
        }

        // Форматирование состояния доски из массива в строковый формат (в основном для сохранения в словарь состояний)
        public string CurrentStateBoard()
        {
            string currentStateBoard = "";
            foreach (string symbol in board)
            {
                if (symbol == " ") { currentStateBoard += "-"; }
                else { currentStateBoard += symbol; }
            }
            return currentStateBoard;
        }

        // Проверка на победу, поражение или ничью
        public string ThreeInRow()
        {
            int cntX = 0; int cntO = 0;
            for (int i = 0; i < board.Length; i += 3) // по горизонтали
            {
                cntO = 0; cntX = 0;
                for (int j = i; j < i + 3; j++)
                {
                    if (board[j] == "x") cntX++;
                    if (board[j] == "o") cntO++;
                }
                if (cntX == 3)
                    return "Победа крестиков";
                if (cntO == 3)
                    return "Поражение крестиков";
            }

            for (int i = 0; i < 3; i++) // по вертикали
            {
                cntO = 0; cntX = 0;
                for (int j = i; j < board.Length; j += 3)
                {
                    if (board[j] == "x") cntX++;
                    if (board[j] == "o") cntO++;
                }
                if (cntX == 3)
                    return "Победа крестиков";
                if (cntO == 3)
                    return "Поражение крестиков";
            }

            cntO = 0; cntX = 0;
            for (int i = 0; i < board.Length; i += 4) // по диагонали cлева направо
            {
                if (board[i] == "x") cntX++;
                if (board[i] == "o") cntO++;
            }
            if (cntX == 3)
                return "Победа крестиков";
            if (cntO == 3)
                return "Поражение крестиков";

            cntO = 0; cntX = 0;
            for (int i = 2; i <= 2 * 3; i += 2) // по диагонали справа налево
            {
                if (board[i] == "x") cntX++;
                if (board[i] == "o") cntO++;
            }
            if (cntX == 3)
                return "Победа крестиков";
            if (cntO == 3)
                return "Поражение крестиков";
            return "Ничья";
        }

        // печать игровой доски в консоль в удобном формате
        public void PrintBoard()
        {
            for (int i = 0; i < board.Length; i += 3)
            {
                for (int j = i; j < i + 3; j++)
                {
                    Console.Write(" {0} |", board[j]);
                }
                Console.WriteLine();
                Console.WriteLine("------------");
            }
            Console.WriteLine();
        }
    }
}
