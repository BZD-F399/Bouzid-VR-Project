using UnityEngine;
using System.Collections;

public class Target : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator ResetTarget()
    {
        yield return new WaitForSeconds(2f);
        transform.rotation = Quaternion.identity;
    }
}
