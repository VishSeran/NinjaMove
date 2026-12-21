using UnityEngine;

public class GameInitializer : MonoBehaviour
{
    //Avake is call before Start

    private void Awake()
    {
        ScreenUtils.Initialize();
    }
}
