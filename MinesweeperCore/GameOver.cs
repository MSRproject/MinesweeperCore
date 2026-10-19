using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MinesweeperCore
{
    public class GameOver
    {
        public enum GameOverType
        {
            none = -1,
            win = 0,
            lose = 1,

        }

        private readonly CellStatus[,] Board;
        private readonly Cell[,] Undercover;
        private GameOverType type = GameOverType.none;

        /// <summary>
        /// Játék végeinek ellenőrzése
        /// </summary>
        /// <param name="board">Mezők láthatósága</param>
        /// <param name="undercover">Játéktábla elemei</param>
        public GameOver(CellStatus[,] board, Cell[,] undercover)
        {
            Board = board;
            Undercover = undercover;
        }

        /// <summary>
        /// Ellenőrzi hogy van-e nyerés vagy vesztés elérve
        /// </summary>
        /// <returns>nyerés/vesztés/semmi</returns>
        public GameOverType CheckGameOver()
        {
            bool IsThereClickedMine = false;

            bool IsThereCoveredNotMine = false;
            
            for (int row = 0; row < Board.GetLength(0); row++)
            {
                for (int column = 0; column < Board.GetLength(1); column++)
                {
                    if (Undercover[row, column] == Cell.Mine && Board[row, column] == CellStatus.Uncovered) // olyan akna ami fel van fedve
                    {
                        IsThereClickedMine = true;
                    }
                    if (Undercover[row, column] != Cell.Mine && Board[row, column] != CellStatus.Uncovered) // bármilyen fedett cella ami nem akna
                    {
                        IsThereCoveredNotMine = true;
                        
                    }
                }
            }
            
            if (IsThereClickedMine)
            {
                type = GameOverType.lose;
                return type;
            }

            if (IsThereCoveredNotMine)
            {
                type = GameOverType.none;
                return type;
            }

            type = GameOverType.win;
            return type;
        }

        public bool IsGameOver()
        {
            return type != GameOverType.none;
        }
    }
}
