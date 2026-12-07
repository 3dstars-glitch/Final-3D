using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class timer : MonoBehaviour
{
    [SerializeField] private float clockdown;
    [SerializeField] private GameObject a;

    private void Update()
    {
        a.SetActive(true);
       clockdown-=Time.deltaTime; 
       if (clockdown<=0)
        {
            //a.SetActive(false);
            timer.Destroy(a);
            //timer.Destroy(this);
            //timer.Destroy(GetComponentInParent<GameObject>());
        }
    }
}