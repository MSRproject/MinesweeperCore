namespace MinesweeperCore
{
    /// <summary>
    /// A játék végetérését figyeli, a nyerést és vesztést
    /// </summary>
    internal class GameOver
    {
        private readonly CellStatus[,] _board;
        private readonly Cell[,] _undercover;
        private Game.GameStatus _result = Game.GameStatus.None;

        /// <summary>
        /// Játék végeinek ellenőrzése
        /// </summary>
        /// <param name="board">Mezők láthatósága</param>
        /// <param name="undercover">Játéktábla elemei</param>
        public GameOver(CellStatus[,] board, Cell[,] undercover)
        {
            _board = board;
            _undercover = undercover;
        }

        /// <summary>
        /// Ellenőrzi hogy van-e nyerés vagy vesztés elérve
        /// </summary>
        /// <returns>nyerés/vesztés/semmi</returns>
        public Game.GameStatus CheckGameOver()
        {
            bool isThereClickedMine = false;
            bool isThereCoveredNotMine = false;

            for (int row = 0; row < _board.GetLength(0); row++)
            {
                for (int column = 0; column < _board.GetLength(1); column++)
                {
                    if (_undercover[row, column] == Cell.Mine && _board[row, column] == CellStatus.Uncovered) // olyan akna ami fel van fedve
                    {
                        isThereClickedMine = true;
                    }
                    if (_undercover[row, column] != Cell.Mine && _board[row, column] != CellStatus.Uncovered) // bármilyen fedett cella ami nem akna
                    {
                        isThereCoveredNotMine = true;
                    }
                }
            }

            if (isThereClickedMine)
            {
                _result = Game.GameStatus.Lose;
                return _result;
            }

            if (isThereCoveredNotMine)
            {
                _result = Game.GameStatus.None;
                return _result;
            }

            _result = Game.GameStatus.Win;
            return _result;
        }

        /// <summary>
        /// Megnézi vége van-e a játéknak
        /// </summary>
        /// <returns>Vége van-e? Igen / Nem</returns>
        public bool IsGameOver()
        {
            return _result != Game.GameStatus.None;
            return _result != Game.GameStatus.None;
        }
    }
}
