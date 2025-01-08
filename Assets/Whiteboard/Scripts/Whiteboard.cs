using UnityEngine;

public class Whiteboard : MonoBehaviour
{
    public Texture2D texture; // The texture currently on the whiteboard
    public Vector2 textureSize = new Vector2(2048, 2048); // Default texture size

    private Texture2D originalTexture; // Cached original texture
    private Renderer _renderer;

    void Start()
    {
        // Initialize the whiteboard texture
        _renderer = GetComponent<Renderer>();

        // Duplicate the material to avoid sharing across objects
        _renderer.material = new Material(_renderer.material);

        // Create a new texture for drawing
        texture = new Texture2D((int)textureSize.x, (int)textureSize.y, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Bilinear;
        texture.wrapMode = TextureWrapMode.Clamp;

        // Fill the texture with a default color (e.g., white)
        Color[] colors = new Color[(int)textureSize.x * (int)textureSize.y];
        for (int i = 0; i < colors.Length; i++)
        {
            colors[i] = Color.white;
        }
        texture.SetPixels(colors);
        texture.Apply();

        // Set the texture on the material
        _renderer.material.mainTexture = texture;

        // Cache the original texture state
        originalTexture = Instantiate(texture);
    }

    public Texture2D GetOriginalTexture()
    {
        // Returns the original texture for restoration
        return originalTexture;
    }
}
