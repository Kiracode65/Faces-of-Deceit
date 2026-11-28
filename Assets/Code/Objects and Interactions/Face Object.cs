using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public enum FaceAttribute
{
    normal,
    damaged,
    young,
    old,
    pale,
    dark,
}
public class FaceObject : MonoBehaviour
{
    public storedFace FaceDetails;
    [SerializeField] private SpriteRenderer spriteRenderer;

    private bool dragging = false;
    private Vector2 offset;
    private float baseZOffset = -5f;

    public UnityEvent<FaceObject> onMouseEnter;
    public UnityEvent<FaceObject> onMouseExit;

    void Update()
    {
        if (dragging)
        {
            transform.position = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            transform.position = new Vector3(transform.position.x, transform.position.y, baseZOffset);
            transform.position += new Vector3(offset.x, offset.y);
        }
    }

    private void OnMouseOver()
    {
        onMouseEnter.Invoke(this);
    }

    private void OnMouseExit()
    {
        onMouseExit.Invoke(this);
    }
    private void OnMouseDown()
    {
        offset = transform.position - Camera.main.ScreenToWorldPoint(Input.mousePosition);
        InventoryManager.Instance.PickupFace(this);
        dragging = true;
    }
    private void OnMouseUp()
    {
        dragging = false;
    }

    public void initialise(storedFace storedFace)
    {
        FaceDetails = storedFace;
        spriteRenderer.sprite = storedFace.faceScriptable.sprite;
    }
    public void StoreFace() // havent figured out how to do this yet, probably needs a shelf manager
    {
        InventoryManager.Instance.StoreFace(FaceDetails);

        ShelfLayout shelf = FindObjectOfType<ShelfLayout>();

        if (shelf != null)
        {
            shelf.RestoreFace(this);
        }
        else
        {
            Destroy(gameObject);
        }

    }

    public void SellFace() // function here just in case we want the faces to do anything before dying, like an animation or smthn
    {
        Destroy(gameObject);
    }
}
