/*

- Copyright (C) 2026-2027 vgeri108
- 
- This file is part of MinesweeperCore.
- 
- MinesweeperCore is free software: you can redistribute it and/or modify
- it under the terms of the GNU General Public License as published by
- the Free Software Foundation, version 3 only.
- 
- MinesweeperCore is distributed in the hope that it will be useful,
- but WITHOUT ANY WARRANTY; without even the implied warranty of
- MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.
- See the GNU General Public License for more details.
- 
- You should have received a copy of the GNU General Public License
- along with MinesweeperCore. If not, see [https://www.gnu.org/licenses/](https://www.gnu.org/licenses/).
*/
using System.Diagnostics;

namespace MinesweeperCore
{
    /// <summary>
    /// Időmérő stopper
    /// </summary>
    public class Timer
    {
        private readonly Stopwatch _stopwatch = new();
        private double _initialSeconds;

        /// <summary>
        /// Eltelt idő (mp)
        /// </summary>
        public double ElapsedSeconds => _initialSeconds + _stopwatch.Elapsed.TotalSeconds;

        /// <summary>
        /// Időmérő létrehozása
        /// </summary>
        /// <param name="seconds">Kezdőérték, opcionális</param>
        public Timer(double seconds = 0)
        {
            _initialSeconds = seconds;
        }

        /// <summary>
        /// Elindítja vagy folytatja a stoppert
        /// </summary>
        public void Start()
        {
            if (_initialSeconds == 0 && _stopwatch.Elapsed == TimeSpan.Zero)
            {
                _initialSeconds = 1;
            }

            _stopwatch.Start();
        }

        /// <summary>
        /// Megállítja a stoppert
        /// </summary>
        public void Stop()
        {
            _stopwatch.Stop();
        }

        /// <summary>
        /// Stopper visszaállítása
        /// </summary>
        /// <param name="seconds">Beállítandó érték (alapból 0)</param>
        public void Reset(double seconds = 0)
        {
            _stopwatch.Reset();
            _initialSeconds = seconds;
        }
    }
}
