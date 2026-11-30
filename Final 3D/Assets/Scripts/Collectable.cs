using System;
using UnityEngine;

// Add an enum to represent an item's rarity.
public enum  Rarity
{
    common =1,uncommon=2,rare=3
}
public class Collectable : MonoBehaviour
{
    // Add a member varible to represent each collectable's rarity. Make sure
    //      it can be tuned from the Inspector.
    [SerializeField] private Rarity rarity;
    [SerializeField] private Collider[] _colliders;
    [SerializeField] private Rigidbody _rigidbody;
    private GameController _gameController;

    // ------------------------------------------------------------------------
    private void Start ()
    {
        _gameController = FindAnyObjectByType<GameController>();
    }

    // ------------------------------------------------------------------------
    // You might want to add parameters to this method.
    public void Collect (Transform Katamari)
    {
        // Set the new parent and position of the Collectable.
        // Disable all of this object's colliders.
        this.transform.SetParent(Katamari);
        this.transform.position=Katamari.position;
        // This line sets the rigidbody to kinematic so it'll stop using physics.
        // (You don't need to change this.)
        foreach(Collider x in _colliders)
        {
            x.enabled=false;
        }
        _rigidbody.isKinematic = true;
        Debug.Log("ran collect");
        // Tell the GameController that we collected this item.
        _gameController.CollectItem(rarity);
    }

    // ------------------------------------------------------------------------
    // You might want to add parameters to this method.
    public void Drop (float X)
    {
        // Reset this object's parent so it's no longer attached to the Katamari,
        //  and give it a new position ABOVE the Katamari sphere.
        this.transform.SetParent(null);

        // Enable all of this object's colliders.
        foreach(Collider x in _colliders)
        {
            x.enabled=true;
        }

        // This line sets the rigidbody to kinematic so it'll start using physics again.
        // (You don't need to change this.)
        _rigidbody.isKinematic = false;

        // Add a force to the rigidbody to make it fly upwards.
        _rigidbody.linearVelocity=new Vector3 (X,_rigidbody.linearVelocity.y*1.2f);
        Debug.Log("ran drop");
        // Tell the UI that we removed this item.
        _gameController.RemoveItem(rarity);
    }
}