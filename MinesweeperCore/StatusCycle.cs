namespace MinesweeperCore
{
    /// <summary>
    /// A fedéseken történő akciók kezelése. Zászlózás és kérdőjelek forgatása.
    /// </summary>
    internal class StatusCycle
    {
        private readonly CellStatus[,] _board;
        private readonly GameOver _gameOver;
        
        /// <summary>
        /// A fedések állapota és a tábla fedett részének átadása a státusz forgató rendszernek
        /// </summary>
        /// <param name="board">Játéktábla fedés része</param>
        /// <param name="gameOver">Játék vége kezelő</param>
        public StatusCycle(CellStatus[,] board, GameOver gameOver)
        {
            _board = board;
            _gameOver = gameOver;
        }

        /// <summary>
        /// Adott mező jelölésének váltogatása sorban
        /// </summary>
        /// <param name="row">Sor</param>
        /// <param name="column">Oszlop</param>
        public void Cycle(int row, int column)
        {
            if (_gameOver.IsGameOver()) return;

            switch (_board[row, column])
            {
                case CellStatus.Uncovered:
                    break;
                case CellStatus.Covered:
                    _board[row, column] = CellStatus.Flagged;
                    break;
                case CellStatus.Flagged:
                    _board[row, column] = CellStatus.Questioned;
                    break;
                case CellStatus.Questioned:
                    _board[row, column] = CellStatus.Covered;
                    break;
            }
        }
    }
}
