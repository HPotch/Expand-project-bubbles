// This script spawn new colliders to the outside of the current boxCollider (so it essentialy functions as an "inside" collider)
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class GameField : MonoBehaviour
{
    [SerializeField] private float width = 10f;
    private BoxCollider2D _col;
    private void Awake()
    {
        _col = GetComponent<BoxCollider2D>();
        // Add left collider
        BoxCollider2D leftCol = transform.AddComponent<BoxCollider2D>();
        leftCol.size = new Vector2(width, _col.size.y + width * 2f);
        leftCol.offset = new Vector2(-(_col.size.x + width) / 2f, 0f)  + _col.offset;
        // Add right collider
        BoxCollider2D rightCol = transform.AddComponent<BoxCollider2D>();
        rightCol.size = new Vector2(width, _col.size.y + width * 2f);
        rightCol.offset = new Vector2((_col.size.x + width) / 2f, 0f) + _col.offset;
        // Add top collider
        BoxCollider2D topCol = transform.AddComponent<BoxCollider2D>();
        topCol.size = new Vector2(_col.size.x + width * 2f, width);
        topCol.offset = new Vector2(0f, (_col.size.y + width) / 2f)  + _col.offset;
        // Add bottom collider
        BoxCollider2D bottomCol = transform.AddComponent<BoxCollider2D>();
        bottomCol.size = new Vector2(_col.size.x + width * 2f, width);
        bottomCol.offset = new Vector2(0f, -(_col.size.y + width) / 2f)  + _col.offset;
    }
    
}
