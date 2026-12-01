using System.Collections;
using Unity.Collections.Tests.CoreCLR.TestJobs;
using UnityEngine;

public class Weeeee : MonoBehaviour
{
    // Sorry for the silly name this is just a script to mess with the explosion
    public float currScale = 1;
    void Start()
    {
        StartCoroutine(Scaler());
    }

    IEnumerator Scaler()
    {
        while (true)
        {
            transform.localScale = new Vector3(currScale, currScale, currScale);
            if (currScale == 1f)
            {
                currScale = 0.5f;
            }
            else if (currScale == 0.5f)
            {
                currScale = 1f;
            }
            yield return new WaitForSeconds(0.25f);
        }
    }
}
