using System.Collections;
using UnityEngine;

public class BackgroundMovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(ResetBackground());
    }

    
    public void FixedUpdate()
    {
        transform.position = new Vector3(transform.position.x+0.01f, transform.position.y, transform.position.z);
        GameObject.Find("RandomPlanet").transform.Rotate(0f, 0f, 5f * Time.deltaTime);
    }

    IEnumerator ResetBackground()
    {
        while (true)
        {
            yield return new WaitForSeconds(25f);
            transform.position = new Vector3(-6.32f, transform.position.y, transform.position.z);
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
