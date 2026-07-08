using UnityEngine;

public class look : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 direction = transform.position - Camera.main.transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude <= 0.001f) return;

        transform.rotation = Quaternion.LookRotation(direction);
    }
}
