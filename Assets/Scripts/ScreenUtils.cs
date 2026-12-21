using UnityEngine;

public static class ScreenUtils
{

    #region Fields

    static int screenWidth;
    static int screenHeight;

    static float screenLeft;
    static float screenRight;
    static float screenTop;
    static float screenBottom;

    #endregion


    #region Properties

    public static int ScreenWidth
    {
        get
        {
            //CheckScreenSizeChanged();
            return screenWidth;
        }
    }

    public static int ScreenHeight
    {
        get
        {
            //CheckScreenSizeChanged();
            return screenHeight;
        }
    }

    public static float ScreenLeft
    {
        get
        {
            //CheckScreenSizeChanged();
            return screenLeft;
        }
    }

    public static float ScreenRight{
        get
        {
            return screenRight;
        }
    }

    public static float ScreenTop
    {
        get
        {
            //CheckScreenSizeChanged();
            return screenTop;
        }
    }

    public static float ScreenBottom
    {
        get
        {
            //CheckScreenSizeChanged();
            return screenBottom;
        }
    }

    #endregion

    #region Methods

    public static void Initialize()
    {

        screenWidth = Screen.width;
        screenHeight = Screen.height;

        float screenZ = -Camera.main.transform.position.z;

        Vector3 lowerLeftCorner = new Vector3(0, 0, screenZ);
        Vector3 upperRightCorner = new Vector3(screenWidth, screenHeight, screenZ);

        Vector3 lowerLeftCornerWorld = Camera.main.ScreenToWorldPoint(lowerLeftCorner);
        Vector3 upperRightCornerWorld = Camera.main.ScreenToWorldPoint(upperRightCorner);

        screenLeft = lowerLeftCornerWorld.x;
        screenRight = upperRightCornerWorld.x;
        screenTop = upperRightCornerWorld.y;
        screenBottom = lowerLeftCornerWorld.y;
    }

    #endregion

}
