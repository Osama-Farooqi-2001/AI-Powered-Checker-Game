 using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace AI_Project
{
    public class GameLogic 
    {
        #region "Decleration"
        public char[,] Game_Board = new char[8, 8];

        private const int MAX_DEPTH = 4;
        public int UserCaptures { get; private set; }
        public int CpuCaptures { get; private set; }
        public int CurrentGame { get; private set; } = 1;
        public int TotalUserCaptures { get; private set; }
        public int TotalCpuCaptures { get; private set; }
        public bool SeriesFinished { get; private set; } = false;

        #endregion

        #region Initialization

        public void InitializeBoard()
        {
            UserCaptures = 0;
            CpuCaptures = 0;

            for (int board_rows = 0; board_rows < 8; board_rows++)
            {
                for (int board_columns = 0; board_columns < 8; board_columns++)
                {
                    Game_Board[board_rows, board_columns] = '.';
                }
            }

            for (int Cpu_pieces_row = 0; Cpu_pieces_row < 3; Cpu_pieces_row++)
            {
                for (int Cpu_pieces_columns = 0; Cpu_pieces_columns < 8; Cpu_pieces_columns++)
                {
                    if ((Cpu_pieces_row + Cpu_pieces_columns) % 2 == 1)
                    {
                        Game_Board[Cpu_pieces_row, Cpu_pieces_columns] = 'c';
                    }
                }
            }

            for (int User_piece_row = 5; User_piece_row < 8; User_piece_row++)
            {
                for (int User_piece_columns = 0; User_piece_columns < 8; User_piece_columns++)
                {
                    if ((User_piece_row + User_piece_columns) % 2 == 1)
                    {
                        Game_Board[User_piece_row, User_piece_columns] = 'u';
                    }
                }
            }
        }

        #endregion

        #region Turns

        public bool PlayerTurn(int from_row, int from_column, int to_row, int to_column)
        {
            if (SeriesFinished) return false;

            if (!IsValidMove(from_row, from_column, to_row, to_column, 'u'))
            {
                MessageBox.Show("Invalid Move");
                return false;
            }

            CountCapture(from_row, from_column, to_row, to_column, true);
            ExecuteMove(from_row, from_column, to_row, to_column);

            CheckWin();
            return true;
        }

        public void ComputerTurn()
        {
            if (SeriesFinished)
            {
                return;
            }

            Move move = FindBestMove();
            if (move == null)
            {
                return;
            }

            CountCapture(move.FromRow, move.FromColumn, move.ToRow, move.ToColumn, false);
            ExecuteMove(move.FromRow, move.FromColumn, move.ToRow, move.ToColumn);

            CheckWin();
        }


        #endregion

        #region Capture Counting

        private void CountCapture(int from_row, int from_colmun, int from_column, int to_column, bool userMove)
        {
            if (Math.Abs(from_row - from_column) == 2)
            {
                if (userMove)
                {
                    UserCaptures++;
                }
                else
                {
                    CpuCaptures++;
                }
            }
        }

        #endregion

        #region Game / Series Win Logic

        private void CheckWin()
        {
            bool userAlive = false;
            bool cpuAlive = false;

            foreach (char can_win in Game_Board)
            {
                if (can_win == 'u' || can_win == 'U')
                {
                    userAlive = true;
                }

                if (can_win == 'c' || can_win == 'C')
                {
                    cpuAlive = true;
                }
            }

            if (!userAlive || !cpuAlive)
            {
                EndGame();
            }
        }

        private void EndGame()
        {
            TotalUserCaptures += UserCaptures;
            TotalCpuCaptures += CpuCaptures;

            MessageBox.Show($"Game {CurrentGame} Over\n\n" + $"User Captures: {UserCaptures}\n" + $"CPU Captures: {CpuCaptures}");

            CurrentGame++;

            if (CurrentGame > 3)
            {
                SeriesFinished = true;
                DeclareSeriesWinner();
            }
            else
            {
                InitializeBoard();
            }
        }

        private void DeclareSeriesWinner()
        {
            string winner;

            if (TotalUserCaptures > TotalCpuCaptures)
            {
                winner = "USER WINS THE SERIES!";
            }
            else if (TotalCpuCaptures > TotalUserCaptures)
            {
                winner = "CPU WINS THE SERIES!";
            }
            else
            {
                winner = "SERIES DRAW!";
            }

            MessageBox.Show($"SERIES COMPLETE (3 Games)\n\n" + $"Total User Captures: {TotalUserCaptures}\n" + $"Total CPU Captures: {TotalCpuCaptures}\n\n" + winner);

            ResetSeries();
        }

        private void ResetSeries()
        {
            CurrentGame = 1;
            TotalUserCaptures = 0;
            TotalCpuCaptures = 0;
            SeriesFinished = false;
            InitializeBoard();
        }


        #endregion

        #region AI + Movement (UNCHANGED)

        private Move FindBestMove()
        {
            List<Move> moves = GetAllMoves('c');

            foreach (var best_move in moves)
            {
                if (Math.Abs(best_move.FromRow - best_move.ToRow) == 2)
                {
                    return best_move;
                }
            }

            int bestScore = int.MinValue;
            Move bestMove = null;

            foreach (Move move in moves)
            {
                char[,] backup = (char[,])Game_Board.Clone();

                ExecuteMove(move.FromRow, move.FromColumn, move.ToRow, move.ToColumn);
                int score = Minimax(MAX_DEPTH - 1, false);

                Game_Board = backup;

                if (score > bestScore)
                {
                    bestScore = score;
                    bestMove = move;
                }
            }

            return bestMove;
        }

        private int Minimax(int depth, bool cpuTurn)
        {
            if (depth == 0)
            {
                return EvaluateBoard();
            }

            char player = cpuTurn ? 'c' : 'u';
            List<Move> moves = GetAllMoves(player);

            if (moves.Count == 0)
            {
                return cpuTurn ? int.MinValue : int.MaxValue;
            }

            int best = cpuTurn ? int.MinValue : int.MaxValue;

            foreach (Move m in moves)
            {
                char[,] backup = (char[,])Game_Board.Clone();

                ExecuteMove(m.FromRow, m.FromColumn, m.ToRow, m.ToColumn);
                int score = Minimax(depth - 1, !cpuTurn);

                Game_Board = backup;

                if (cpuTurn)
                {
                    best = Math.Max(best, score);
                }
                else
                {
                    best = Math.Min(best, score);
                }
            }

            return best;
        }

        private int EvaluateBoard()
        {
            int score = 0;

            foreach (char p in Game_Board)
            {
                if (p == 'c')
                {
                    score += 5;
                }

                if (p == 'C')
                {
                    score += 10;
                }

                if (p == 'u')
                {
                    score -= 5;
                }

                if (p == 'U')
                {
                    score -= 10;
                }
            }

            return score;
        }

        private void ExecuteMove(int fr, int fc, int tr, int tc)
        {
            if (Math.Abs(fr - tr) == 2)
            {
                Game_Board[(fr + tr) / 2, (fc + tc) / 2] = '.';
            }

            Game_Board[tr, tc] = Game_Board[fr, fc];
            Game_Board[fr, fc] = '.';

            if (Game_Board[tr, tc] == 'c' && tr == 7)
            {
                Game_Board[tr, tc] = 'C';
            }

            if (Game_Board[tr, tc] == 'u' && tr == 0)
            {
                Game_Board[tr, tc] = 'U';
            }
        }

        private List<Move> GetAllMoves(char player)
        {
            List<Move> moves = new List<Move>();

            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    char p = Game_Board[r, c];

                    if (char.ToLower(p) != player)
                    {
                        continue;
                    }

                    int dir = player == 'c' ? 1 : -1;
                    bool king = char.IsUpper(p);

                    int[] steps = king ? new[] { -1, 1 } : new[] { dir };
                    int[] caps = king ? new[] { -2, 2 } : new[] { 2 * dir };

                    foreach (int dr in steps)
                    {
                        foreach (int dc in new[] { -1, 1 })
                        {
                            if (IsValidMove(r, c, r + dr, c + dc, player))
                            {
                                moves.Add(new Move(r, c, r + dr, c + dc));
                            }
                        }
                    }

                    foreach (int dr in caps)
                    {
                        foreach (int dc in new[] { -2, 2 })
                        {
                            if (IsValidMove(r, c, r + dr, c + dc, player))
                            {
                                moves.Add(new Move(r, c, r + dr, c + dc));
                            }
                        }
                    }
                }
            }

            return moves;
        }

        private bool IsValidMove(int fr, int fc, int tr, int tc, char player)
        {
            if (tr < 0 || tr >= 8 || tc < 0 || tc >= 8)
            {
                return false;
            }

            if (Game_Board[tr, tc] != '.')
            {
                return false;
            }

            int dr = tr - fr;
            int dc = tc - fc;
            int dir = player == 'c' ? 1 : -1;

            if (!char.IsUpper(Game_Board[fr, fc]))
            {
                if (Math.Abs(dc) == 1 && dr == dir)
                {
                    return true;
                }

                if (Math.Abs(dc) == 2 && dr == 2 * dir)
                {
                    return IsEnemy(fr, fc, tr, tc, player);
                }
            }
            else
            {
                if (Math.Abs(dc) == 1 && Math.Abs(dr) == 1)
                {
                    return true;
                }

                if (Math.Abs(dc) == 2 && Math.Abs(dr) == 2)
                {
                    return IsEnemy(fr, fc, tr, tc, player);
                }
            }

            return false;
        }

        private bool IsEnemy(int fr, int fc, int tr, int tc, char player)
        {
            char mid = Game_Board[(fr + tr) / 2, (fc + tc) / 2];

            return mid != '.' && char.ToLower(mid) != player;
        }


        #endregion
    }

    public class Move
    {
        public int FromRow, FromColumn, ToRow, ToColumn;
        public Move(int fr, int fc, int tr, int tc)
        {
            FromRow = fr;
            FromColumn = fc;
            ToRow = tr;
            ToColumn = tc;
        }
    }
}
