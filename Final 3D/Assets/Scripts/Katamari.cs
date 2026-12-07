using System.Collections.Generic;
using UnityEngine;



public class Katamari : MonoBehaviour
{
    [SerializeField] private AudioSource _equipAudioSource;
    [SerializeField] private AudioSource _bonkAudioSource;
    [SerializeField] private AudioSource _unequipAudioSource;
    [SerializeField] private float _radiusGrowAmount = 1.0f;
    [SerializeField] private Collider _katamariCollider;
    [SerializeField] private Transform _sphereTransform;

    // Add a member variable to represent a LIST of all of the Collectable 
    //      objects we've collected named _katamariCollection.
    // Then, uncomment the code in SetSpherePosition().
    [SerializeField] private List<Collectable> _katamariCollection;
    // ------------------------------------------------------------------------
    // There's probably a member variable you need to declare in a built-in
    //      Unity method that runs once, before Update starts...
    private void Start()
    {
        SetSpherePosition();
    }

    // ------------------------------------------------------------------------
    private void OnTriggerEnter(Collider otherCollider)
    {
        // Find the Collectable Component on the object we collided with.
        // Modify this if statement to ALSO check and make sure the Collectable
        //      actually exists, since we might collide with other kinds of objects too.
       
        Collectable needed=otherCollider.GetComponent<Collectable>();
        if(otherCollider.bounds.extents.magnitude <= _katamariCollider.bounds.extents.magnitude && needed!=null) {
            // Grow the SPHERE OBJECT, which should be a CHILD of the Katamari object,
            //      by _radiusGrowAmount.
            _sphereTransform.transform.localScale= _sphereTransform.transform.localScale*_radiusGrowAmount;
            
            Transform ball=_sphereTransform;
            // Add the new Collectable to our list of hit objects.
            Debug.Log(needed);
            _katamariCollection.Add(needed);


            // Tell the Collectable that we want to collect it.
            needed.Collect(ball);


// I think this might have to do something to do with your errors ^^^^ - feel free to delete after if you want 

            // If the object has an NPC Component, let it know about being collected
            //      by calling PickUp on the NPC.
            if(otherCollider.GetComponent<NPC>()!=null)
            {
                otherCollider.GetComponent<NPC>().PickUp();
            }
            // AFTER growing the sphere, call SetSpherePosition() to update the sphere's position.
            
            SetSpherePosition();
            
            

            _equipAudioSource.Play();
        }
    }

    // ------------------------------------------------------------------------
    private void OnCollisionEnter (Collision collision)
    {
        // Modify this if statement to ALSO check if we have any entries in our
        //  katamari collection.
        if(collision.gameObject.tag.Equals("Obstacle") && _katamariCollection.Count>0)
        {
            // SHRINK the katamari SPHERE by _radiusGrowAmount.
            // AFTER changing its size, call SetSpherePosition() to fix its position.
            _sphereTransform.transform.localScale= _sphereTransform.transform.localScale/_radiusGrowAmount;
            Debug.Log(_sphereTransform.transform.localScale);
            SetSpherePosition();
            // Grab a RANDOM member of our katamari collection.
            int randy = Random.Range(0,_katamariCollection.Count-1);
            // Generate a position to drop it at- preferably by launching it far above the katamari sphere.
            float skyX = Random.Range(10,39);
            // Then, DROP that Collectable.
            Collectable e = _katamariCollection[randy];
            // Finally, remove the entry from the _katamariCollection.
            _katamariCollection.Remove(_katamariCollection[randy]);
            e.Drop(skyX);
            // Finally, remove the entry from the _katamariCollection.
            
           
            
            
            
            _unequipAudioSource.Play();
        }
    }

    // ------------------------------------------------------------------------
    // Uncomment this method by removing the /* and */ AFTER you've added the
    //      _katamariCollection member variable.
    // You don't need to code anything else in this method :)
    // This method sets up the sphere to be in the corret position in front
    //      of the player, and ensures all of the objects inside the katamari
    //      remain in its center.
    
    private void SetSpherePosition ()
    {
        // place the sphere in front of the player
        _sphereTransform.position = transform.parent.position +
                transform.parent.up * _sphereTransform.lossyScale.x/2.0f +
                transform.parent.forward * (_sphereTransform.lossyScale.x/2.0f + 1.0f);

        // move all of the katamari objects to the new katamari center
        foreach(Collectable collectable in _katamariCollection)
        {
            
            if(collectable != null)
            {
                collectable.transform.position = _sphereTransform.position;   
            }
            else
            {
             Debug.LogError("null item in katamari collectables list");
            }
        }
    }
    
}
