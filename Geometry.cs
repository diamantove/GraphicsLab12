using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

partial class Lab12Window
{
    private const int TetraFirst = 0;
    private const int TetraCount = 12;
    private const int CubeCount = 36;
    private const int CircleParts = 32;
    private const int CircleCount = CircleParts * 3;

    private void InitVbo()
    {
        var tetrahedron = new List<float>();
        AddTetrahedron(tetrahedron);
        tetraVbo = CreateVbo(tetrahedron);
        var cube = new List<float>();
        AddCube(cube);
        cubeVbo = CreateVbo(cube);
        var circle = new List<float>();
        AddCircle(circle);
        circleVbo = CreateVbo(circle);
    }

    private static int CreateVbo(List<float> vertices)
    {
        int buffer = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ArrayBuffer, buffer);
        GL.BufferData(BufferTarget.ArrayBuffer, vertices.Count * sizeof(float), vertices.ToArray(), BufferUsageHint.StaticDraw);
        GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
        return buffer;
    }

    private static void AddVertex(List<float> data, Vector3 p, Vector3 c, Vector2 uv)
    {
        data.AddRange(new[] { p.X, p.Y, p.Z, c.X, c.Y, c.Z, uv.X, uv.Y });
    }

    private static void AddTriangle(List<float> data, Vector3 a, Vector3 b, Vector3 c, Vector3 ca, Vector3 cb, Vector3 cc)
    {
        AddVertex(data, a, ca, new(0, 0));
        AddVertex(data, b, cb, new(1, 0));
        AddVertex(data, c, cc, new(0.5f, 1));
    }

    private static void AddTetrahedron(List<float> data)
    {
        Vector3 a = new(0, 0.62f, 0), b = new(-0.55f, -0.35f, 0.42f);
        Vector3 c = new(0.55f, -0.35f, 0.42f), d = new(0, -0.35f, -0.55f);
        AddTriangle(data, a, b, c, new(1, 0, 0), new(0, 1, 0), new(0, 0, 1));
        AddTriangle(data, a, c, d, new(1, 0, 0), new(0, 0, 1), new(1, 1, 0));
        AddTriangle(data, a, d, b, new(1, 0, 0), new(1, 1, 0), new(0, 1, 0));
        AddTriangle(data, b, d, c, new(0, 1, 0), new(1, 1, 0), new(0, 0, 1));
    }

    private static void AddCube(List<float> data)
    {
        Vector3[] p = { new(-.45f,-.45f,.45f), new(.45f,-.45f,.45f), new(.45f,.45f,.45f), new(-.45f,.45f,.45f), new(-.45f,-.45f,-.45f), new(.45f,-.45f,-.45f), new(.45f,.45f,-.45f), new(-.45f,.45f,-.45f) };
        int[][] faces = { new[]{0,1,2,3}, new[]{5,4,7,6}, new[]{4,0,3,7}, new[]{1,5,6,2}, new[]{3,2,6,7}, new[]{4,5,1,0} };
        Vector3[] colors = { new(1,.2f,.2f), new(1,1,.2f), new(.2f,1,.2f), new(.2f,1,1), new(1,.2f,1), new(.2f,.2f,1), new(1,1,1), new(1,.5f,.2f) };
        foreach (var face in faces)
        {
            AddVertex(data, p[face[0]], colors[face[0]], new(0, 0));
            AddVertex(data, p[face[1]], colors[face[1]], new(1, 0));
            AddVertex(data, p[face[2]], colors[face[2]], new(1, 1));
            AddVertex(data, p[face[0]], colors[face[0]], new(0, 0));
            AddVertex(data, p[face[2]], colors[face[2]], new(1, 1));
            AddVertex(data, p[face[3]], colors[face[3]], new(0, 1));
        }
    }

    private static Vector3 Hsv(float h)
    {
        h -= MathF.Floor(h);
        float x = 1f - MathF.Abs(h * 6f % 2f - 1f);
        if (h < 1f / 6f) return new(1, x, 0);
        if (h < 2f / 6f) return new(x, 1, 0);
        if (h < 3f / 6f) return new(0, 1, x);
        if (h < 4f / 6f) return new(0, x, 1);
        if (h < 5f / 6f) return new(x, 0, 1);
        return new(1, 0, x);
    }

    private static void AddCircle(List<float> data)
    {
        for (int i = 0; i < CircleParts; i++)
        {
            float a = i * MathF.Tau / CircleParts, b = (i + 1) * MathF.Tau / CircleParts;
            AddVertex(data, Vector3.Zero, Vector3.One, new(.5f, .5f));
            AddVertex(data, new(MathF.Cos(a) * .55f, MathF.Sin(a) * .55f, 0), Hsv(i / (float)CircleParts), new(.5f, .5f));
            AddVertex(data, new(MathF.Cos(b) * .55f, MathF.Sin(b) * .55f, 0), Hsv((i + 1) / (float)CircleParts), new(.5f, .5f));
        }
    }
}
