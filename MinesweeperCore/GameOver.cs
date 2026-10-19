namespace MinesweeperCore
{
    /// <summary>
    /// A játék végetérését figyeli, a nyerést és vesztést
    /// </summary>
    public class GameOver
    {
        /// <summary>
        /// A játék vége lehetőségei, ide tartozik még az is, hogy nincs vége
        /// </summary>
        public enum GameOverType
        {
            None = -1,
            Win = 0,
            Lose = 1,

        }

        private readonly CellStatus[,] _board;
        private readonly Cell[,] _undercover;
        private GameOverType _type = GameOverType.None;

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
        public GameOverType CheckGameOver()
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
                _type = GameOverType.Lose;
                return _type;
            }

            if (isThereCoveredNotMine)
            {
                _type = GameOverType.None;
                return _type;
            }

            _type = GameOverType.Win;
            return _type;
        }

        /// <summary>
        /// Megnézi vége van-e a játéknak
        /// </summary>
        /// <returns>Vége van-e? Igen / Nem</returns>
        public bool IsGameOver()
        {
            return _type != GameOverType.None;
        }
    }
}
