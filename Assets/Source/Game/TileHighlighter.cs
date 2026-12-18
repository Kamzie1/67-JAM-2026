using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using YANG.Core.Map;

namespace YANG.Game
{
    public class TileHighlighter : MonoBehaviour
    {
        public Tilemap highlightMap;

        public TileBase highlightTile;
        public List<Position> Highlights { get; private set; }
        public int Cols;
        public int Rows;

        public void Start()
        {
            Highlights = new List<Position>();
        }

        public void Highlight(List<Position> highlights)
        {
            Highlights = highlights;
            highlightMap.ClearAllTiles();

            foreach (var hexCoords in Highlights)
            {
                Vector3Int position = new Vector3Int(hexCoords.Y-Cols/2, Rows/2 - hexCoords.X, 0);
                highlightMap.SetTile(position, highlightTile);
            }
        }
        
        public void ClearHighlights()
        {
            highlightMap.ClearAllTiles();
            Highlights.Clear();
        }
    }
}