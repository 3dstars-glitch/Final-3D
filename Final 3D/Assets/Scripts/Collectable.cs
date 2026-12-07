using UnityEngine;

// Add an enum to represent an item's rarity.
public enum Rarity
{
    common =1,uncommon=2,rare=3
}

public class Collectable : MonoBehaviour
{
    // Add a member varible to represent each collectable's rarity. Make sure
    //      it can be tuned from the Inspector.
    public Rarity _rarity;
    [SerializeField] private Collider[] _colliders;
    [SerializeField] private Rigidbody _rigidbody;
    [SerializeField] private GameController _gameController;

    // ------------------------------------------------------------------------
    private void Start ()
    {
       // _gameController = FindAnyObjectByType<GameController>();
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
        _gameController.CollectItem(_rarity);
    }

    // ------------------------------------------------------------------------
    // You might want to add parameters to this method.
    public void Drop (float skyY)
    {
        // Reset this object's parent so it's no longer attached to the Katamari,
        //  and give it a new position ABOVE the Katamari sphere.
        this.transform.SetParent(null);
        this.transform.position = new Vector3(this.transform.position.x,10,this.transform.position.z);
        // most likely to do with this part of the code that your having issues ^^^
// this is an orginal note ^^^^ 


        // Enable all of this object's colliders.
        foreach(Collider x in _colliders)
        {
            x.enabled=true;
        }

        // This line sets the rigidbody to kinematic so it'll start using physics again.
        // (You don't need to change this.)
        _rigidbody.isKinematic = false;

        // Add a force to the rigidbody to make it fly upwards.
        //_rigidbody.linearVelocity=new Vector3 (Random.Range(this.transform.position.x-10,this.transform.position.x+10),skyY*1.2f);
        _rigidbody.AddForce(new Vector3 (Random.Range(this.transform.position.x-10,this.transform.position.x+10),skyY*1.2f));
        Debug.Log("ran drop");
        // Tell the UI that we removed this item.
        _gameController.RemoveItem(_rarity);
    }
}