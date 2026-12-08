using UnityEngine;
using UnityEngine.UI;

// Seen from the wearer's side, with the silver trigger above the right lens.
public class CardboardPressIcon : MaskableGraphic
{
    private float startTime;

    protected override void OnEnable()
    {
        startTime = Time.unscaledTime;
        base.OnEnable();
    }

    private void Update() => SetVerticesDirty();

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        Color edge = new Color32(105, 68, 42, 255);
        Color kraft = new Color32(212, 165, 104, 255);
        Color lens = new Color32(47, 42, 41, 255);
        Color glass = new Color32(150, 203, 207, 255);
        float t = (Time.unscaledTime - startTime) % 1.8f;
        float reach = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.15f, .65f, t))
                    * (1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.95f, 1.35f, t)));
        float down = Mathf.InverseLerp(.75f, 1, reach);

        Quad(mesh, edge, new(-60, 10), new(-49, 25), new(49, 25), new(60, 10));
        Quad(mesh, kraft, new(-60, 10), new(60, 10), new(54, -36), new(-54, -36));
        Oval(mesh, new(-29, -11), new(18, 17), lens);
        Oval(mesh, new(29, -11), new(18, 17), lens);
        Oval(mesh, new(-29, -11), new(11, 11), glass);
        Oval(mesh, new(29, -11), new(11, 11), glass);
        Oval(mesh, new(36, 20), new(14, 5), lens);
        Oval(mesh, new(36, 25 - 4 * down), new(12, 4), Color.Lerp(Color.gray, Color.white, down));

        // Rounded fingertip descends, holds the button down, then releases.
        float tip = 49 - 22 * reach - 4 * down;
        Color finger = new Color32(255, 213, 171, 255);
        Quad(mesh, finger, new(30, tip + 5), new(42, tip + 5), new(48, tip + 23), new(36, tip + 23));
        Oval(mesh, new(36, tip + 5), new(6, 6), finger);
    }

    private static void Quad(VertexHelper mesh, Color color, Vector2 a, Vector2 b, Vector2 c, Vector2 d)
    {
        int i = mesh.currentVertCount;
        mesh.AddVert(a, color, Vector2.zero);
        mesh.AddVert(b, color, Vector2.zero);
        mesh.AddVert(c, color, Vector2.zero);
        mesh.AddVert(d, color, Vector2.zero);
        mesh.AddTriangle(i, i + 1, i + 2);
        mesh.AddTriangle(i, i + 2, i + 3);
    }

    private static void Oval(VertexHelper mesh, Vector2 center, Vector2 radius, Color color)
    {
        const int sides = 24;
        int i = mesh.currentVertCount;
        mesh.AddVert(center, color, Vector2.zero);
        for (int n = 0; n < sides; n++)
        {
            float angle = n * (2 * Mathf.PI / sides);
            mesh.AddVert(center + new Vector2(radius.x * Mathf.Cos(angle), radius.y * Mathf.Sin(angle)), color, Vector2.zero);
        }
        for (int n = 0; n < sides; n++)
            mesh.AddTriangle(i, i + 1 + n, i + 1 + (n + 1) % sides);
    }
}
