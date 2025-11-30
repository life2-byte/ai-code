using UnityEngine;

public class ChessPiece : MonoBehaviour
{
    public enum PieceType
    {
        Pawn,
        Rook,
        Knight,
        Bishop,
        Queen,
        King
    }

    public enum PieceColor
    {
        White,
        Black
    }

    public PieceType type;
    public PieceColor color;
    public Vector2Int boardPosition;
    public bool hasMoved = false;

    private Vector3 targetPosition;
    private bool isMoving = false;
    private float moveSpeed = 10f;

    void Update()
    {
        if (isMoving)
        {
            transform.position = Vector3.Lerp(transform.position, targetPosition, moveSpeed * Time.deltaTime);
            if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
            {
                transform.position = targetPosition;
                isMoving = false;
            }
        }
    }

    public void MoveToPosition(Vector2Int newPosition, Vector3 worldPosition)
    {
        boardPosition = newPosition;
        targetPosition = worldPosition;
        isMoving = true;
        hasMoved = true;
    }
}