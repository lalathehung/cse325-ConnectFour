namespace ConnectFour;

public class GameState
{
    public enum WinState
    {
        No_Winner,
        Player1_Wins,
        Player2_Wins,
        Tie
    }

    private readonly byte[,] board = new byte[6, 7];

    public byte PlayerTurn { get; private set; } = 1;

    public byte CurrentTurn { get; private set; }

    public void ResetBoard()
    {
        Array.Clear(board);

        PlayerTurn = 1;
        CurrentTurn = 0;
    }

    public byte PlayPiece(byte column)
    {
        if (column > 6)
        {
            throw new ArgumentException(
                "The selected column is not valid.");
        }

        for (var row = 5; row >= 0; row--)
        {
            if (board[row, column] == 0)
            {
                board[row, column] = PlayerTurn;

                CurrentTurn++;

                var landingRow = (byte)(row + 1);

                PlayerTurn = PlayerTurn == 1
                    ? (byte)2
                    : (byte)1;

                return landingRow;
            }
        }

        throw new ArgumentException(
            "This column is full. Please choose another column.");
    }

    public WinState CheckForWin()
    {
        for (var row = 0; row < 6; row++)
        {
            for (var column = 0; column < 7; column++)
            {
                var player = board[row, column];

                if (player == 0)
                {
                    continue;
                }

                // Horizontal win
                if (column <= 3 &&
                    player == board[row, column + 1] &&
                    player == board[row, column + 2] &&
                    player == board[row, column + 3])
                {
                    return GetWinner(player);
                }

                // Vertical win
                if (row <= 2 &&
                    player == board[row + 1, column] &&
                    player == board[row + 2, column] &&
                    player == board[row + 3, column])
                {
                    return GetWinner(player);
                }

                // Diagonal down-right win
                if (row <= 2 &&
                    column <= 3 &&
                    player == board[row + 1, column + 1] &&
                    player == board[row + 2, column + 2] &&
                    player == board[row + 3, column + 3])
                {
                    return GetWinner(player);
                }

                // Diagonal up-right win
                if (row >= 3 &&
                    column <= 3 &&
                    player == board[row - 1, column + 1] &&
                    player == board[row - 2, column + 2] &&
                    player == board[row - 3, column + 3])
                {
                    return GetWinner(player);
                }
            }
        }

        if (CurrentTurn >= 42)
        {
            return WinState.Tie;
        }

        return WinState.No_Winner;
    }

    private static WinState GetWinner(byte player)
    {
        return player == 1
            ? WinState.Player1_Wins
            : WinState.Player2_Wins;
    }
}