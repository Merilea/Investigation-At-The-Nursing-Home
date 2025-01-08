using UnityEngine;

public class WhiteboardEraser : MonoBehaviour
{
    [SerializeField] private Transform eraserTip; // The tip of the eraser
    [SerializeField] private int eraserSize = 10; // Size of the eraser area

    private RaycastHit touch;
    private Whiteboard _whiteboard;
    private Vector2 touchPos;
    private float eraserTipHeight;

    private bool erasedLastFrame;
    private Vector2 lastErasedPos;
    private Quaternion lastErasedRot;

    private Texture2D originalTexture;

    void Start()
    {
        eraserTipHeight = eraserTip.localScale.y;
    }

    void Update()
    {
        Erase();
    }

    private void Erase()
    {
        if (Physics.Raycast(eraserTip.position, transform.up, out touch, eraserTipHeight))
        {
            if (touch.transform.CompareTag("Whiteboard"))
            {
                if (_whiteboard == null)
                {
                    _whiteboard = touch.transform.GetComponent<Whiteboard>();
                    if (_whiteboard != null)
                    {
                        originalTexture = _whiteboard.GetOriginalTexture(); // Retrieve the original texture from Whiteboard
                    }
                }

                touchPos = new Vector2(touch.textureCoord.x, touch.textureCoord.y);

                int x = (int)(touchPos.x * _whiteboard.textureSize.x - (eraserSize / 2));
                int y = (int)(touchPos.y * _whiteboard.textureSize.y - (eraserSize / 2));

                if (y < 0 || y > _whiteboard.textureSize.y || x < 0 || x > _whiteboard.textureSize.x) return;

                if (erasedLastFrame)
                {
                    RestorePixels(x, y);

                    for (float f = 0.01f; f < 1.00f; f += 0.01f)
                    {
                        int lerpX = (int)Mathf.Lerp(lastErasedPos.x, x, f);
                        int lerpY = (int)Mathf.Lerp(lastErasedPos.y, y, f);
                        RestorePixels(lerpX, lerpY);
                    }

                    transform.rotation = lastErasedRot;

                    _whiteboard.texture.Apply();
                }

                lastErasedPos = new Vector2(x, y);
                lastErasedRot = transform.rotation;
                erasedLastFrame = true;
                return;
            }
        }

        _whiteboard = null;
        erasedLastFrame = false;
    }

    private void RestorePixels(int x, int y)
    {
        Color[] restoredColors = new Color[eraserSize * eraserSize];
        for (int i = 0; i < eraserSize; i++)
        {
            for (int j = 0; j < eraserSize; j++)
            {
                int originalX = Mathf.Clamp(x + i, 0, (int)_whiteboard.textureSize.x - 1);
                int originalY = Mathf.Clamp(y + j, 0, (int)_whiteboard.textureSize.y - 1);

                int index = originalY * (int)_whiteboard.textureSize.x + originalX;
                restoredColors[i * eraserSize + j] = originalTexture.GetPixel(originalX, originalY);
            }
        }

        _whiteboard.texture.SetPixels(x, y, eraserSize, eraserSize, restoredColors);
    }
}
