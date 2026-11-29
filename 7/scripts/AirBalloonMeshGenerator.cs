using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class AirBalloonMeshGenerator : MonoBehaviour
{
    [Header("Налаштування повітряної кулі")]
    [SerializeField, Min(0.3f)] private float envelopeRadius = 1.15f;
    [SerializeField, Min(1f)] private float envelopeHeight = 3.4f;
    [SerializeField, Min(0.25f)] private float basketWidth = 0.7f;
    [SerializeField, Min(0.1f)] private float ropeLength = 0.75f;
    [SerializeField, Range(8, 24)] private int radialSegments = 16;
    [SerializeField, Min(0f)] private float bobAmplitude = 0.22f;
    [SerializeField, Min(0f)] private float bobSpeed = 0.8f;

    [Header("Кольори вершин")]
    [SerializeField] private Color panelColorA = new Color(1f, 0.48f, 0.12f, 1f);
    [SerializeField] private Color panelColorB = new Color(1f, 0.82f, 0.42f, 1f);
    [SerializeField] private Color basketColor = new Color(0.25f, 0.095f, 0.035f, 1f);
    [SerializeField] private Color ropeColor = new Color(0.72f, 0.43f, 0.18f, 1f);

    private Mesh generatedMesh;
    private Vector3 playStartPosition;
    private bool hasPlayStartPosition;

    private void OnEnable() => GenerateBalloon();

    private void OnValidate()
    {
        radialSegments = Mathf.Clamp(radialSegments, 8, 24);
        if (isActiveAndEnabled) GenerateBalloon();
    }

    private void Start()
    {
        playStartPosition = transform.position;
        hasPlayStartPosition = true;
    }

    private void Update()
    {
        if (!Application.isPlaying || bobAmplitude <= 0f || bobSpeed <= 0f) return;
        if (!hasPlayStartPosition)
        {
            playStartPosition = transform.position;
            hasPlayStartPosition = true;
        }
        Vector3 p = playStartPosition;
        p.y += Mathf.Sin(Time.time * bobSpeed) * bobAmplitude;
        transform.position = p;
    }

    private void OnDisable()
    {
        if (generatedMesh == null) return;
        if (Application.isPlaying) Destroy(generatedMesh);
        else DestroyImmediate(generatedMesh);
        generatedMesh = null;
    }

    private void GenerateBalloon()
    {
        MeshFilter filter = GetComponent<MeshFilter>();
        if (filter == null) return;

        if (generatedMesh == null)
            generatedMesh = new Mesh { name = "Air Balloon - Combined Mesh" };
        else
            generatedMesh.Clear();

        var vertices = new List<Vector3>(500);
        var colors = new List<Color>(500);
        var triangles = new List<int>(900);

        AddEnvelope(vertices, colors, triangles);
        AddRopes(vertices, colors, triangles);
        AddBasket(vertices, colors, triangles);

        generatedMesh.SetVertices(vertices);
        generatedMesh.SetColors(colors);
        generatedMesh.SetTriangles(triangles, 0);
        generatedMesh.RecalculateNormals();
        generatedMesh.RecalculateBounds();
        filter.sharedMesh = generatedMesh;
    }

    private void AddEnvelope(List<Vector3> vertices, List<Color> colors, List<int> triangles)
    {
        // Профіль оболонки: вузька шийка, округлі боки й заокруглена верхівка.
        float[,] profile =
        {
            { 0.00f, 0.16f }, { 0.08f, 0.36f }, { 0.22f, 0.67f },
            { 0.42f, 0.91f }, { 0.62f, 1.00f }, { 0.80f, 0.90f },
            { 0.93f, 0.64f }, { 0.99f, 0.30f }
        };

        int first = vertices.Count;
        int stride = radialSegments + 1;
        for (int ring = 0; ring < profile.GetLength(0); ring++)
        {
            float y = profile[ring, 0] * envelopeHeight;
            float radius = profile[ring, 1] * envelopeRadius;
            for (int segment = 0; segment <= radialSegments; segment++)
            {
                float angle = segment / (float)radialSegments * Mathf.PI * 2f;
                vertices.Add(new Vector3(Mathf.Cos(angle) * radius, y, Mathf.Sin(angle) * radius));
                colors.Add((segment % radialSegments / 4) % 2 == 0 ? panelColorA : panelColorB);
            }
        }

        for (int ring = 0; ring < profile.GetLength(0) - 1; ring++)
        {
            for (int segment = 0; segment < radialSegments; segment++)
            {
                int lower = first + ring * stride + segment;
                int upper = lower + stride;
                // Порядок вершин спрямовує нормалі назовні.
                triangles.Add(lower); triangles.Add(upper); triangles.Add(upper + 1);
                triangles.Add(lower); triangles.Add(upper + 1); triangles.Add(lower + 1);
            }
        }

        int top = vertices.Count;
        vertices.Add(new Vector3(0f, envelopeHeight, 0f));
        colors.Add(panelColorA);
        int topRing = first + (profile.GetLength(0) - 1) * stride;
        for (int segment = 0; segment < radialSegments; segment++)
        {
            triangles.Add(topRing + segment);
            triangles.Add(top);
            triangles.Add(topRing + segment + 1);
        }
    }

    private void AddRopes(List<Vector3> vertices, List<Color> colors, List<int> triangles)
    {
        float basketTop = -ropeLength;
        float bodyAttach = 0.12f;
        float bodyOffset = envelopeRadius * 0.36f;
        float basketOffset = basketWidth * 0.36f;
        float ropeRadius = Mathf.Max(0.018f, basketWidth * 0.035f);

        for (int x = -1; x <= 1; x += 2)
        for (int z = -1; z <= 1; z += 2)
        {
            Vector3 start = new Vector3(x * bodyOffset, bodyAttach, z * bodyOffset);
            Vector3 end = new Vector3(x * basketOffset, basketTop, z * basketOffset);
            AddTube(vertices, colors, triangles, start, end, ropeRadius, 6, ropeColor);
        }
    }

    private void AddBasket(List<Vector3> vertices, List<Color> colors, List<int> triangles)
    {
        float height = basketWidth * 0.72f;
        float top = -ropeLength;
        Vector3 size = new Vector3(basketWidth, height, basketWidth * 0.78f);
        Vector3 center = new Vector3(0f, top - height * 0.5f, 0f);
        AddBox(vertices, colors, triangles, center, size, basketColor);
        AddBox(vertices, colors, triangles,
            new Vector3(0f, top - 0.025f, 0f),
            new Vector3(basketWidth * 1.06f, 0.05f, basketWidth * 0.84f),
            ropeColor);
    }

    private static void AddTube(List<Vector3> vertices, List<Color> colors, List<int> triangles,
        Vector3 start, Vector3 end, float radius, int sides, Color color)
    {
        Vector3 axis = (end - start).normalized;
        Vector3 right = Vector3.Cross(axis, Vector3.forward);
        if (right.sqrMagnitude < 0.001f) right = Vector3.Cross(axis, Vector3.right);
        right.Normalize();
        Vector3 forward = Vector3.Cross(axis, right).normalized;
        int first = vertices.Count;

        for (int ring = 0; ring < 2; ring++)
        {
            Vector3 center = ring == 0 ? start : end;
            for (int side = 0; side < sides; side++)
            {
                float angle = side / (float)sides * Mathf.PI * 2f;
                vertices.Add(center + (right * Mathf.Cos(angle) + forward * Mathf.Sin(angle)) * radius);
                colors.Add(color);
            }
        }
        for (int side = 0; side < sides; side++)
        {
            int a = first + side;
            int b = first + (side + 1) % sides;
            int c = first + sides + (side + 1) % sides;
            int d = first + sides + side;
            triangles.Add(a); triangles.Add(b); triangles.Add(c);
            triangles.Add(a); triangles.Add(c); triangles.Add(d);
        }
    }

    private static void AddBox(List<Vector3> vertices, List<Color> colors, List<int> triangles,
        Vector3 center, Vector3 size, Color color)
    {
        Vector3 h = size * 0.5f;
        Vector3[] p =
        {
            center + new Vector3(-h.x,-h.y,-h.z), center + new Vector3(h.x,-h.y,-h.z),
            center + new Vector3(h.x,h.y,-h.z), center + new Vector3(-h.x,h.y,-h.z),
            center + new Vector3(-h.x,-h.y,h.z), center + new Vector3(h.x,-h.y,h.z),
            center + new Vector3(h.x,h.y,h.z), center + new Vector3(-h.x,h.y,h.z)
        };
        int[,] faces =
        {
            {0,1,2,3}, {5,4,7,6}, {4,0,3,7},
            {1,5,6,2}, {3,2,6,7}, {4,5,1,0}
        };
        for (int face = 0; face < 6; face++)
        {
            int first = vertices.Count;
            for (int corner = 0; corner < 4; corner++)
            {
                vertices.Add(p[faces[face, corner]]);
                colors.Add(color);
            }
            triangles.Add(first); triangles.Add(first + 2); triangles.Add(first + 1);
            triangles.Add(first); triangles.Add(first + 3); triangles.Add(first + 2);
        }
    }
}
