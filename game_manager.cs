using UnityEngine;

public class ChessGameManager : MonoBehaviour
{
    [Header("References")]
    public ChessBoard chessBoard;
    
    private ChessPiece.PieceColor currentTurn = ChessPiece.PieceColor.White;

    void Start()
    {
        // Initialize game state
        Debug.Log("Chess Game Started! White's turn.");
    }

    public void SwitchTurn()
    {
        currentTurn = currentTurn == ChessPiece.PieceColor.White ? 
                     ChessPiece.PieceColor.Black : ChessPiece.PieceColor.White;
        
        Debug.Log($"{currentTurn}'s turn");
    }

    public bool IsValidTurn(ChessPiece piece)
    {
        return piece.color == currentTurn;
    }
}