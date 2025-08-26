using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomSizeAndRotation : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        //Random Scale and rotation of the laser
        transform.localScale = new Vector2(Random.Range(2, 5), 0.5f);
        transform.rotation = Quaternion.Euler(0, 0, Random.Range(0, 360));
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
