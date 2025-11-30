using UnityEngine;

public class ChessSquare : MonoBehaviour
{
    public Vector2Int boardPosition;
    public ChessBoard board;

    void OnMouseDown()
    {
        board.OnSquareClicked(boardPosition);
    }
}