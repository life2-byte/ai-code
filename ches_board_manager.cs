using UnityEngine;
using System.Collections.Generic;

public class ChessBoard : MonoBehaviour
{
    [Header("Board Settings")]
    public int boardSize = 8;
    public float squareSize = 1f;
    public Material lightSquareMaterial;
    public Material darkSquareMaterial;

    [Header("Piece Prefabs")]
    public GameObject[] whitePiecesPrefabs;
    public GameObject[] blackPiecesPrefabs;

    private GameObject[,] boardSquares;
    private ChessPiece[,] pieces;
    private GameObject boardParent;
    private GameObject piecesParent;

    private ChessPiece selectedPiece = null;
    private List<Vector2Int> validMoves = new List<Vector2Int>();

    void Start()
    {
        InitializeBoard();
        SetupPieces();
    }

    void InitializeBoard()
    {
        boardParent = new GameObject("ChessBoard");
        piecesParent = new GameObject("ChessPieces");
        
        boardSquares = new GameObject[boardSize, boardSize];
        pieces = new ChessPiece[boardSize, boardSize];

        // Create board squares
        for (int x = 0; x < boardSize; x++)
        {
            for (int y = 0; y < boardSize; y++)
            {
                GameObject square = GameObject.CreatePrimitive(PrimitiveType.Quad);
                square.transform.parent = boardParent.transform;
                square.transform.position = new Vector3(x * squareSize, y * squareSize, 1);
                square.transform.localScale = Vector3.one * squareSize;

                // Alternate materials for checkered pattern
                Material material = (x + y) % 2 == 0 ? lightSquareMaterial : darkSquareMaterial;
                square.GetComponent<Renderer>().material = material;

                // Add click handler
                ChessSquare chessSquare = square.AddComponent<ChessSquare>();
                chessSquare.boardPosition = new Vector2Int(x, y);
                chessSquare.board = this;

                boardSquares[x, y] = square;
            }
        }

        // Center the board
        boardParent.transform.position = new Vector3(-boardSize * squareSize / 2 + squareSize / 2, 
                                                    -boardSize * squareSize / 2 + squareSize / 2, 0);
    }

    void SetupPieces()
    {
        // Setup pawns
        for (int x = 0; x < boardSize; x++)
        {
            CreatePiece(ChessPiece.PieceType.Pawn, ChessPiece.PieceColor.White, new Vector2Int(x, 1));
            CreatePiece(ChessPiece.PieceType.Pawn, ChessPiece.PieceColor.Black, new Vector2Int(x, 6));
        }

        // Setup back row pieces
        ChessPiece.PieceType[] backRowTypes = {
            ChessPiece.PieceType.Rook, ChessPiece.PieceType.Knight, ChessPiece.PieceType.Bishop,
            ChessPiece.PieceType.Queen, ChessPiece.PieceType.King, ChessPiece.PieceType.Bishop,
            ChessPiece.PieceType.Knight, ChessPiece.PieceType.Rook
        };

        for (int x = 0; x < boardSize; x++)
        {
            CreatePiece(backRowTypes[x], ChessPiece.PieceColor.White, new Vector2Int(x, 0));
            CreatePiece(backRowTypes[x], ChessPiece.PieceColor.Black, new Vector2Int(x, 7));
        }
    }

    void CreatePiece(ChessPiece.PieceType type, ChessPiece.PieceColor color, Vector2Int position)
    {
        GameObject[] prefabArray = color == ChessPiece.PieceColor.White ? whitePiecesPrefabs : blackPiecesPrefabs;
        GameObject piecePrefab = prefabArray[(int)type];

        if (piecePrefab != null)
        {
            Vector3 worldPosition = GetWorldPosition(position);
            GameObject pieceObject = Instantiate(piecePrefab, worldPosition, Quaternion.identity, piecesParent.transform);
            ChessPiece piece = pieceObject.GetComponent<ChessPiece>();
            piece.type = type;
            piece.color = color;
            piece.boardPosition = position;

            pieces[position.x, position.y] = piece;
        }
    }

    public Vector3 GetWorldPosition(Vector2Int boardPosition)
    {
        return boardParent.transform.TransformPoint(new Vector3(
            boardPosition.x * squareSize, 
            boardPosition.y * squareSize, 
            -0.1f
        ));
    }

    public void OnSquareClicked(Vector2Int position)
    {
        ChessPiece pieceAtPosition = GetPieceAt(position);

        if (selectedPiece == null)
        {
            // Select piece if there's one at this position
            if (pieceAtPosition != null)
            {
                selectedPiece = pieceAtPosition;
                validMoves = CalculateValidMoves(selectedPiece);
                HighlightValidMoves();
            }
        }
        else
        {
            // Check if clicked on a valid move
            if (validMoves.Contains(position))
            {
                MovePiece(selectedPiece, position);
                ClearSelection();
            }
            else if (pieceAtPosition != null && pieceAtPosition.color == selectedPiece.color)
            {
                // Select different piece of same color
                selectedPiece = pieceAtPosition;
                validMoves = CalculateValidMoves(selectedPiece);
                HighlightValidMoves();
            }
            else
            {
                // Clicked elsewhere, deselect
                ClearSelection();
            }
        }
    }

    void MovePiece(ChessPiece piece, Vector2Int targetPosition)
    {
        // Handle captures
        ChessPiece targetPiece = GetPieceAt(targetPosition);
        if (targetPiece != null)
        {
            Destroy(targetPiece.gameObject);
        }

        // Update board array
        pieces[piece.boardPosition.x, piece.boardPosition.y] = null;
        pieces[targetPosition.x, targetPosition.y] = piece;

        // Move piece
        Vector3 worldPosition = GetWorldPosition(targetPosition);
        piece.MoveToPosition(targetPosition, worldPosition);
    }

    List<Vector2Int> CalculateValidMoves(ChessPiece piece)
    {
        List<Vector2Int> moves = new List<Vector2Int>();

        switch (piece.type)
        {
            case ChessPiece.PieceType.Pawn:
                moves.AddRange(CalculatePawnMoves(piece));
                break;
            case ChessPiece.PieceType.Rook:
                moves.AddRange(CalculateRookMoves(piece));
                break;
            case ChessPiece.PieceType.Knight:
                moves.AddRange(CalculateKnightMoves(piece));
                break;
            case ChessPiece.PieceType.Bishop:
                moves.AddRange(CalculateBishopMoves(piece));
                break;
            case ChessPiece.PieceType.Queen:
                moves.AddRange(CalculateQueenMoves(piece));
                break;
            case ChessPiece.PieceType.King:
                moves.AddRange(CalculateKingMoves(piece));
                break;
        }

        return moves;
    }

    List<Vector2Int> CalculatePawnMoves(ChessPiece pawn)
    {
        List<Vector2Int> moves = new List<Vector2Int>();
        int direction = pawn.color == ChessPiece.PieceColor.White ? 1 : -1;

        // Forward move
        Vector2Int forward = pawn.boardPosition + new Vector2Int(0, direction);
        if (IsInBounds(forward) && GetPieceAt(forward) == null)
        {
            moves.Add(forward);

            // Double move from starting position
            if (!pawn.hasMoved)
            {
                Vector2Int doubleForward = pawn.boardPosition + new Vector2Int(0, 2 * direction);
                if (IsInBounds(doubleForward) && GetPieceAt(doubleForward) == null)
                {
                    moves.Add(doubleForward);
                }
            }
        }

        // Captures
        Vector2Int[] captureDirections = { new Vector2Int(-1, direction), new Vector2Int(1, direction) };
        foreach (Vector2Int captureDir in captureDirections)
        {
            Vector2Int capturePos = pawn.boardPosition + captureDir;
            if (IsInBounds(capturePos))
            {
                ChessPiece targetPiece = GetPieceAt(capturePos);
                if (targetPiece != null && targetPiece.color != pawn.color)
                {
                    moves.Add(capturePos);
                }
            }
        }

        return moves;
    }

    List<Vector2Int> CalculateRookMoves(ChessPiece rook)
    {
        List<Vector2Int> moves = new List<Vector2Int>();
        Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

        foreach (Vector2Int direction in directions)
        {
            Vector2Int currentPos = rook.boardPosition + direction;
            while (IsInBounds(currentPos))
            {
                ChessPiece pieceAtPos = GetPieceAt(currentPos);
                if (pieceAtPos == null)
                {
                    moves.Add(currentPos);
                }
                else
                {
                    if (pieceAtPos.color != rook.color)
                    {
                        moves.Add(currentPos);
                    }
                    break;
                }
                currentPos += direction;
            }
        }

        return moves;
    }

    List<Vector2Int> CalculateKnightMoves(ChessPiece knight)
    {
        List<Vector2Int> moves = new List<Vector2Int>();
        Vector2Int[] knightMoves = {
            new Vector2Int(2, 1), new Vector2Int(2, -1), new Vector2Int(-2, 1), new Vector2Int(-2, -1),
            new Vector2Int(1, 2), new Vector2Int(1, -2), new Vector2Int(-1, 2), new Vector2Int(-1, -2)
        };

        foreach (Vector2Int move in knightMoves)
        {
            Vector2Int targetPos = knight.boardPosition + move;
            if (IsInBounds(targetPos))
            {
                ChessPiece pieceAtPos = GetPieceAt(targetPos);
                if (pieceAtPos == null || pieceAtPos.color != knight.color)
                {
                    moves.Add(targetPos);
                }
            }
        }

        return moves;
    }

    List<Vector2Int> CalculateBishopMoves(ChessPiece bishop)
    {
        List<Vector2Int> moves = new List<Vector2Int>();
        Vector2Int[] directions = {
            new Vector2Int(1, 1), new Vector2Int(1, -1), new Vector2Int(-1, 1), new Vector2Int(-1, -1)
        };

        foreach (Vector2Int direction in directions)
        {
            Vector2Int currentPos = bishop.boardPosition + direction;
            while (IsInBounds(currentPos))
            {
                ChessPiece pieceAtPos = GetPieceAt(currentPos);
                if (pieceAtPos == null)
                {
                    moves.Add(currentPos);
                }
                else
                {
                    if (pieceAtPos.color != bishop.color)
                    {
                        moves.Add(currentPos);
                    }
                    break;
                }
                currentPos += direction;
            }
        }

        return moves;
    }

    List<Vector2Int> CalculateQueenMoves(ChessPiece queen)
    {
        List<Vector2Int> moves = CalculateRookMoves(queen);
        moves.AddRange(CalculateBishopMoves(queen));
        return moves;
    }

    List<Vector2Int> CalculateKingMoves(ChessPiece king)
    {
        List<Vector2Int> moves = new List<Vector2Int>();
        Vector2Int[] kingMoves = {
            Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right,
            new Vector2Int(1, 1), new Vector2Int(1, -1), new Vector2Int(-1, 1), new Vector2Int(-1, -1)
        };

        foreach (Vector2Int move in kingMoves)
        {
            Vector2Int targetPos = king.boardPosition + move;
            if (IsInBounds(targetPos))
            {
                ChessPiece pieceAtPos = GetPieceAt(targetPos);
                if (pieceAtPos == null || pieceAtPos.color != king.color)
                {
                    moves.Add(targetPos);
                }
            }
        }

        return moves;
    }

    bool IsInBounds(Vector2Int position)
    {
        return position.x >= 0 && position.x < boardSize && position.y >= 0 && position.y < boardSize;
    }

    ChessPiece GetPieceAt(Vector2Int position)
    {
        if (IsInBounds(position))
        {
            return pieces[position.x, position.y];
        }
        return null;
    }

    void HighlightValidMoves()
    {
        // Implementation for highlighting valid moves
        foreach (Vector2Int move in validMoves)
        {
            // You can add highlighting logic here
            // For example: change square color or add markers
        }
    }

    void ClearSelection()
    {
        selectedPiece = null;
        validMoves.Clear();
        // Clear highlighting
    }
}