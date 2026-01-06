using MyGrid;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MyTile : TileController
{
    public Movable Movable { get; private set; }
    public MyTile OnMyTile; //{ get; set; }

    private Collider2D collider;

    private void Start()
    {
        Movable = GetComponent<Movable>();
        collider = GetComponent<Collider2D>();
    }

    public void SetActiveCollider(bool active)
    {
        collider.enabled = active;
    }
}
