
using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterChanger : MonoBehaviour
{
    [SerializeField]
    private GameObject[] characterPrefabs;

    [SerializeField]
    private InputActionReference characterChange;

    private GameObject currentGameObject;

    void Start()
    {
        if (characterPrefabs.Length == 0)
            return;

        currentGameObject = Instantiate(
            characterPrefabs[0],
            Vector3.zero,
            Quaternion.identity
        );
    }


    private void OnEnable()
    {
        characterChange.action.Enable();
    }

    private void OnDisable()
    {
        characterChange.action.Disable();
    }

    void Update()
    {
        if (characterChange.action.WasPressedThisFrame())
        {
            ChangeCharacter();
        }
    }

    void ChangeCharacter()
    {
        if (currentGameObject == null || characterPrefabs.Length == 0)
            return;

        Vector3 position = currentGameObject.transform.position;

        int prefabNumber = Random.Range(0, characterPrefabs.Length);

        GameObject newCharacter = Instantiate(
            characterPrefabs[prefabNumber],
            position,
            Quaternion.identity
        );

        Destroy(currentGameObject);

        currentGameObject = newCharacter;
    }
}
