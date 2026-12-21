using UnityEngine;
using UnityEngine.InputSystem;

public class Character : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        Vector3 position = Mouse.current.position.ReadValue();
        position.z = -Camera.main.transform.position.z;


        Vector3 worldPosition = Camera.main.ScreenToWorldPoint(position);

        gameObject.transform.position = worldPosition;

    }
}
