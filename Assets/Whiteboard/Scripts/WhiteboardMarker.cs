using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.TerrainTools;
using System;

public class WhiteboardMarker : MonoBehaviour
{

    [SerializeField] private Transform tip;
    [SerializeField] private int penSize = 5;

    private Renderer _renderer;
    private Color[] colors;
    private float tipHeight;

    private RaycastHit touch;
    private Whiteboard _whiteboard;
    private Vector2 touchPos;
    private bool touchedLastFrame;
    private Vector2 lastTouchedPos;
    private Quaternion lastTouchedRot;

    
    void Start()
    {
        _renderer = tip.GetComponent<Renderer>();
        colors = Enumerable.Repeat(_renderer.material.color, penSize * penSize).ToArray();
        tipHeight = tip.localScale.y;
    }

    
    void Update()
    {
        Mark();
    }

    private void Mark()
    {
        if (Physics.Raycast(tip.position, transform.up, out touch, tipHeight))
        {
            if (touch.transform.CompareTag("Whiteboard"))
            {
                if (_whiteboard == null)
                {
                    _whiteboard = touch.transform.GetComponent<Whiteboard>();
                }

                touchPos = new Vector2(touch.textureCoord.x, touch.textureCoord.y);


                var x = (int)(touchPos.x * _whiteboard.textureSize.x - (penSize / 2));
                var y = (int)(touchPos.y * _whiteboard.textureSize.y - (penSize / 2));

                if (y < 0 || y > _whiteboard.textureSize.y || x < 0 || x > _whiteboard.textureSize.x) return;


                if (touchedLastFrame)
                {
                    _whiteboard.texture.SetPixels(x, y, penSize, penSize, colors);

                    for (float f = 0.01f; f < 1.00f; f += 0.01f)
                    {
                        var lerpX = (int)Mathf.Lerp(lastTouchedPos.x, x, f);
                        var lerpY = (int)Mathf.Lerp(lastTouchedPos.y, y, f);
                        _whiteboard.texture.SetPixels(lerpX, lerpY, penSize, penSize, colors);
                    }

                    transform.rotation = lastTouchedRot;

                    _whiteboard.texture.Apply();
                }

                lastTouchedPos = new Vector2(x, y);
                lastTouchedRot = transform.rotation;
                touchedLastFrame = true;
                return;

            }
        }

        _whiteboard = null;
        touchedLastFrame = false;
    }

}
