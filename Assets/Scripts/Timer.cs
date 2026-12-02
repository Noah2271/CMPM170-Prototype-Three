using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public TextMeshProUGUI text;
    private float time = 0f;
    // Update is called once per frame
    void Update()
    {
        time += Time.deltaTime;
        text.text = "Time: " + Mathf.Round(time);
    }
}
