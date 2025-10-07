using System;

namespace ConnectFour
{
    public enum Cell { Empty = 0, P1 = 1, P2 = 2 }
    public enum WinState { Player1_Wins, Player2_Wins, Tie, NoWin }

    public class GameState
    {
        public const int Rows = 6;
        public const int Cols = 7;

        public Cell[,] Board { get; } = new Cell[Rows, Cols];
        public int CurrentPlayer { get; private set; } = 1;   // 1 or 2
        public bool GameOver { get; private set; } = false;
        public int RoundsPlayed { get; private set; } = 0;
        public (int row, int col)? LastMove { get; private set; } = null;

        // --- Streak tracking ---
        public int Player1Streak { get; private set; } = 0;
        public int Player2Streak { get; private set; } = 0;

        // 1 = P1 last won, 2 = P2 last won, null = no last winner or tie
        private int? _lastWinner = null;

        public void ResetGame()
        {
            Array.Clear(Board, 0, Board.Length);
            CurrentPlayer = 1;
            GameOver = false;
            LastMove = null;
        }

        // Drop a piece into a column; returns true if placed
        public bool Drop(int col, out int rowPlaced)
        {
            rowPlaced = -1;
            if (GameOver || col < 0 || col >= Cols) return false;

            for (int r = 0; r < Rows; r++)
            {
                if (Board[r, col] == Cell.Empty)
                {
                    Board[r, col] = CurrentPlayer == 1 ? Cell.P1 : Cell.P2;
                    rowPlaced = r;
                    LastMove = (r, col);

                    // Next player's turn
                    CurrentPlayer = (CurrentPlayer == 1) ? 2 : 1;
                    return true;
                }
            }
            return false; // column full
        }

        public void EndGame()
        {
            GameOver = true;
            RoundsPlayed++;
        }

        // Call this once when a game ends (win or tie)
        public void RecordResult(WinState result)
        {
            switch (result)
            {
                case WinState.Player1_Wins:
                    Player1Streak = (_lastWinner == 1) ? Player1Streak + 1 : 1;
                    Player2Streak = 0;
                    _lastWinner = 1;
                    break;

                case WinState.Player2_Wins:
                    Player2Streak = (_lastWinner == 2) ? Player2Streak + 1 : 1;
                    Player1Streak = 0;
                    _lastWinner = 2;
                    break;

                case WinState.Tie:
                    // A tie breaks both streaks
                    Player1Streak = 0;
                    Player2Streak = 0;
                    _lastWinner = null;
                    break;

                default:
                    // No winner yet — do nothing
                    break;
            }
        }

        // Optional: button support to clear streaks manually
        public void ResetStreaks()
        {
            Player1Streak = 0;
            Player2Streak = 0;
            _lastWinner = null;
        }
    }
}
