using System.Collections.Generic;
using MyGrid;
using UnityEngine;


public class BaseGrid : MonoBehaviour
{
    public static BaseGrid Instance { get; private set; }

    [SerializeField] private GridManager manager;

    public void CheckGrid()
    {
        List<int> willDestroyerRowIndex = new List<int>();
        List<int> willDestroyerColumnIndex = new List<int>();
        for (int i = 0; i < 10; i++)
        {
            if (IsFullRow(i))
            {
                Debug.Log($"IsFullRow{i}");
                willDestroyerRowIndex.Add(i);
            }


            if (IsFullColumn(i))
            {
                Debug.Log($"IsFullColumn{i}");
                willDestroyerColumnIndex.Add(i);
            }        
        }

        foreach(var rowIndex in willDestroyerRowIndex)
        {
            for (int x = 0; x < 10; x++)
            {
              var tile=(MyTile)manager.GetTile(new Vector2Int(x, rowIndex));
                if (tile.OnMyTile) Destroy(tile.OnMyTile.gameObject);
            }
        }

        foreach (var column in willDestroyerColumnIndex)
        {
            for (int y = 0; y < 10; y++)
            {
                var tile = (MyTile)manager.GetTile(new Vector2Int(column, y));
                if (tile)
                    if (tile.OnMyTile) Destroy(tile.OnMyTile.gameObject);
            }
        }


    }



    private bool IsFullRow(int row)
    {
        for (int i = 0; i < 10; i++)
        {
            var tile = (MyTile)manager.GetTile(new Vector2Int(i,row));
            if (!tile.OnMyTile) return false;
        }

        return true;
    }

    private bool IsFullColumn(int column)
    {
        for (int i = 0; i < 10; i++)
        {
            var tile = (MyTile)manager.GetTile(new Vector2Int(column, i));
            if (!tile.OnMyTile) return false;
        }
        return true;
    }

}
