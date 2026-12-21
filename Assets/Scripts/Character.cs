using UnityEngine;
using UnityEngine.InputSystem;

public class Character : MonoBehaviour
{

    //save for efficiency
    float colliderHalfWidth;
    float colliderHalfHeight;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        BoxCollider2D collider = GetComponent<BoxCollider2D>();
        colliderHalfWidth = collider.size.x/2;
        colliderHalfHeight = collider.size.y / 2;
        
    }

    // Update is called once per frame
    void Update()
    {

        Vector3 position = Mouse.current.position.ReadValue();
        position.z = -Camera.main.transform.position.z;

        Vector3 worldPosition = Camera.main.ScreenToWorldPoint(position);

        if (worldPosition.x -colliderHalfWidth < ScreenUtils.ScreenLeft)
        {
            worldPosition.x = ScreenUtils.ScreenLeft + colliderHalfWidth;
        }

        gameObject.transform.position = worldPosition;

    }
}
