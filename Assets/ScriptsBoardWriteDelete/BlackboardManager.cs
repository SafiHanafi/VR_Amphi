using UnityEngine;

/// <summary>
/// Put this on the BLACKBOARD (Quad/Plane with a MeshCollider).
/// It owns the drawing surface. The chalk and the sponge ask it to draw or erase.
/// </summary>
[RequireComponent(typeof(MeshCollider))]
public class BlackboardManager : MonoBehaviour
{
    [Header("Board")]
    public Color boardColor = new Color(0.08f, 0.18f, 0.12f);
    public int textureSize = 1024;

    Texture2D tex;
    bool dirty; // true when something changed this frame

    void Awake()
    {
        // Create a blank board texture
        tex = new Texture2D(textureSize, textureSize, TextureFormat.RGBA32, false);
        ClearBoard();

        Renderer r = GetComponent<Renderer>();
        r.material.color = Color.white;   // so the material doesn't tint the chalk
        r.material.mainTexture = tex;
    }

    // Upload changes to the GPU once per frame (cheaper than every call)
    void LateUpdate()
    {
        if (dirty) { tex.Apply(); dirty = false; }
    }

    // ================== PUBLIC PROCEDURES ==================

    /// Called by the chalk.
    public void Draw(Vector2 fromUV, Vector2 toUV, int radius, Color color)
    {
        PaintLine(fromUV, toUV, radius, color);
    }

    /// Called by the sponge. Erasing = painting the board color back.
    public void Erase(Vector2 fromUV, Vector2 toUV, int radius)
    {
        PaintLine(fromUV, toUV, radius, boardColor);
    }

    /// Wipes the whole board (e.g. from a UI button).
    public void ClearBoard()
    {
        var pixels = new Color32[textureSize * textureSize];
        Color32 c = boardColor;
        for (int i = 0; i < pixels.Length; i++) pixels[i] = c;
        tex.SetPixels32(pixels);
        tex.Apply();
    }

    // ================== INTERNAL ==================

    // Fills the gap between two frames with dots so the line has no holes
    void PaintLine(Vector2 from, Vector2 to, int radius, Color color)
    {
        float pixelDist = Vector2.Distance(from, to) * textureSize;
        int steps = Mathf.Max(1, Mathf.CeilToInt(pixelDist / Mathf.Max(1f, radius * 0.5f)));
        for (int i = 0; i <= steps; i++)
            Stamp(Vector2.Lerp(from, to, i / (float)steps), radius, color);
        dirty = true;
    }

    // Paints one round dot
    void Stamp(Vector2 uv, int radius, Color color)
    {
        int cx = (int)(uv.x * tex.width);
        int cy = (int)(uv.y * tex.height);
        for (int y = -radius; y <= radius; y++)
            for (int x = -radius; x <= radius; x++)
            {
                if (x * x + y * y > radius * radius) continue;
                int px = cx + x, py = cy + y;
                if (px >= 0 && px < tex.width && py >= 0 && py < tex.height)
                    tex.SetPixel(px, py, color);
            }
    }
}
