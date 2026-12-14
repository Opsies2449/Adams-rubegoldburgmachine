using UnityEngine;

public class followCamera : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public GameObject target;
    public Vector3 offset;

    void Update()
    {
        if (target != null)
        {
            transform.position = target.transform.position + offset;
        }
    }
}