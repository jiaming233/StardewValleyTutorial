using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class PlantManager : MonoBehaviour
{
    public static PlantManager Instance { get; private set; }

    [SerializeField] private Tilemap interactableMap;
    [SerializeField] private Tile interactableTile;
    [SerializeField] private Tile groundHoedTile;

    private void Awake()
    {
        Instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        InitInteractableMap();
    }

    private void InitInteractableMap()
    {
        foreach (Vector3Int position in interactableMap.cellBounds.allPositionsWithin)
        {
            TileBase tile = interactableMap.GetTile(position);
            if (tile != null)
            {
                interactableMap.SetTile(position, interactableTile);
            }
        }
    }

    public void HoeGround(Vector3 position)
    {
        Vector3Int tilePosition = interactableMap.WorldToCell(position);
        TileBase tile = interactableMap.GetTile(tilePosition);
        if (tile != null && tile.name.Equals(interactableTile.name))
        {
            interactableMap.SetTile(tilePosition, groundHoedTile);
        }
    }
}
