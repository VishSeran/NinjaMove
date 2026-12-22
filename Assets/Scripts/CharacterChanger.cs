
using UnityEngine;
using UnityEngine.InputSystem;


public class CharacterChanger : MonoBehaviour
{

    [SerializeField]
    GameObject prefabObject0;

    [SerializeField]
    GameObject prefabObject1;

    [SerializeField]
    GameObject prefabObject2;

    [SerializeField]
    GameObject prefabObject3;

    [SerializeField]
    GameObject prefabObject4;

    [SerializeField]
    GameObject prefabObject5;

    [SerializeField]
    GameObject prefabObject6;

    GameObject currentGameObject;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        currentGameObject = Instantiate<GameObject>(prefabObject0, Vector3.zero, Quaternion.identity);
        
    }

    // Update is called once per frame
    void Update()
    {

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Destroy(currentGameObject);
            ChangeCharacter();
        }
        
    }

    void ChangeCharacter()
    {

        Vector3 position = currentGameObject.transform.position;

        int prefabNumber = Random.Range(0, 7);

        if (prefabNumber == 0)
        {
            currentGameObject = Instantiate<GameObject>(prefabObject0, position, Quaternion.identity);
        }

        else if(prefabNumber == 1)
        {
            currentGameObject = Instantiate<GameObject>(prefabObject1, position, Quaternion.identity);
        }
        else if (prefabNumber == 2)
        {
            currentGameObject = Instantiate<GameObject>(prefabObject2, position, Quaternion.identity);
        }
        else if (prefabNumber == 3)
        {
            currentGameObject = Instantiate<GameObject>(prefabObject3, position, Quaternion.identity);
        }
        else if (prefabNumber == 4)
        {
            currentGameObject = Instantiate<GameObject>(prefabObject4, position, Quaternion.identity);
        }
        else if (prefabNumber == 5)
        {
            currentGameObject = Instantiate<GameObject>(prefabObject5, position, Quaternion.identity);
        }
        else if (prefabNumber == 6)
        {
            currentGameObject = Instantiate<GameObject>(prefabObject6, position, Quaternion.identity);
        }
    }
    
}
