namespace MinesweeperCore
{
    /// <summary>
    /// tábla körbejárása és közben adott ellenőrzés
    /// </summary>
    internal class BoardChecker
    {
        /// <summary>
        /// Megnézi minden cella fedve van-e.
        /// </summary>
        /// <param name="board">Játéktábla cella státuszai</param>
        /// <returns>Minden cella fedett-e</returns>
        public static bool AllCellsAreHidden(CellStatus[,] board)
        {
            foreach (CellStatus item in board)
            {
                if (item != CellStatus.Covered) return false;
            }
            return true;
        }
    }
}
