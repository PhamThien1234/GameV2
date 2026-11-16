using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class MapBounds : MonoBehaviour
{
    [Header("Cài đặt tường chắn (Bound)")]
    [Tooltip("Bề dày của bức tường chắn xung quanh map")]
    public float wallThickness = 2f;
    
    [Tooltip("Vật liệu vật lý cho tường (không bắt buộc)")]
    public PhysicsMaterial2D wallMaterial;

    private BoxCollider2D mapCollider;

    private void Awake()
    {
        mapCollider = GetComponent<BoxCollider2D>();
        mapCollider.isTrigger = true; 
        
        GenerateBoundaryWalls();
    }

    private void GenerateBoundaryWalls()
    {
        Vector2 size = mapCollider.size;
        Vector2 offset = mapCollider.offset;
        
        CreateWall("Wall_Top", new Vector2(size.x + wallThickness * 2, wallThickness), new Vector2(offset.x, offset.y + size.y / 2 + wallThickness / 2));
        CreateWall("Wall_Bottom", new Vector2(size.x + wallThickness * 2, wallThickness), new Vector2(offset.x, offset.y - size.y / 2 - wallThickness / 2));
        CreateWall("Wall_Left", new Vector2(wallThickness, size.y), new Vector2(offset.x - size.x / 2 - wallThickness / 2, offset.y));
        CreateWall("Wall_Right", new Vector2(wallThickness, size.y), new Vector2(offset.x + size.x / 2 + wallThickness / 2, offset.y));
    }

    private void CreateWall(string wallName, Vector2 size, Vector2 localPosition)
    {
        GameObject wall = new GameObject(wallName);
        wall.transform.SetParent(transform);
        wall.transform.localPosition = localPosition;
        
        BoxCollider2D wallCollider = wall.AddComponent<BoxCollider2D>();
        wallCollider.size = size;
        
        if (wallMaterial != null)
        {
            wallCollider.sharedMaterial = wallMaterial;
        }

        Rigidbody2D rb = wall.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Static;
    }
}
