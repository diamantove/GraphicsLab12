using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

partial class Lab12Window : GameWindow
{
    private int program;
    private int vbo;
    private int vertexShader;
    private int fragmentShader;
    private int coord;
    private int vertexColor;
    private int texCoord;
    private int model;
    private int colorInfluence;
    private int textureMix;
    private int circleScale;
    private int tetraPosition;
    private int colorOnly;
    private int texture1;
    private int texture2;

    private Vector3 tetraMove = new(0f, 0.02f, 0f);
    private float colorAmount = 0.5f;
    private float mixAmount = 0.5f;
    private Vector3 circleSize = Vector3.One;

    public Lab12Window() : base(GameWindowSettings.Default, new NativeWindowSettings
    {
        ClientSize = new Vector2i(900, 700),
        Title = "Lab 12: attributes, uniforms and textures",
        APIVersion = new Version(3, 3),
        Profile = ContextProfile.Compatability,
        Flags = ContextFlags.Default
    })
    {
        VSync = VSyncMode.On;
    }

    private static void CompileShader(int shader, string source)
    {
        GL.ShaderSource(shader, source);
        GL.CompileShader(shader);
        GL.GetShader(shader, ShaderParameter.CompileStatus, out int success);
        if (success == 0)
            throw new Exception(GL.GetShaderInfoLog(shader));
    }

    protected override void OnLoad()
    {
        base.OnLoad();
        InitShader();
        InitVbo();
        InitTextures();

        GL.ClearColor(0.06f, 0.06f, 0.08f, 1f);
        GL.Enable(EnableCap.DepthTest);
        GL.Viewport(0, 0, FramebufferSize.X, FramebufferSize.Y);
    }

    protected override void OnKeyDown(KeyboardKeyEventArgs e)
    {
        base.OnKeyDown(e);
        const float move = 0.05f;
        const float scale = 0.05f;

        if (e.Key == Keys.Left) tetraMove.X -= move;
        if (e.Key == Keys.Right) tetraMove.X += move;
        if (e.Key == Keys.Up) tetraMove.Y += move;
        if (e.Key == Keys.Down) tetraMove.Y -= move;
        if (e.Key == Keys.PageUp) tetraMove.Z += move;
        if (e.Key == Keys.PageDown) tetraMove.Z -= move;

        if (e.Key == Keys.C) colorAmount = MathF.Min(1f, colorAmount + 0.05f);
        if (e.Key == Keys.V) colorAmount = MathF.Max(0f, colorAmount - 0.05f);
        if (e.Key == Keys.N) mixAmount = MathF.Min(1f, mixAmount + 0.05f);
        if (e.Key == Keys.M) mixAmount = MathF.Max(0f, mixAmount - 0.05f);

        if (e.Key == Keys.U) circleSize.X += scale;
        if (e.Key == Keys.J) circleSize.X = MathF.Max(0.1f, circleSize.X - scale);
        if (e.Key == Keys.I) circleSize.Y += scale;
        if (e.Key == Keys.K) circleSize.Y = MathF.Max(0.1f, circleSize.Y - scale);
        if (e.Key == Keys.O) circleSize.Z += scale;
        if (e.Key == Keys.L) circleSize.Z = MathF.Max(0.1f, circleSize.Z - scale);
    }

    protected override void OnFramebufferResize(FramebufferResizeEventArgs args)
    {
        base.OnFramebufferResize(args);
        GL.Viewport(0, 0, args.Width, args.Height);
    }

    protected override void OnUnload()
    {
        GL.DeleteTexture(texture1);
        GL.DeleteTexture(texture2);
        GL.DeleteProgram(program);
        GL.DeleteShader(vertexShader);
        GL.DeleteShader(fragmentShader);
        GL.DeleteBuffer(vbo);
        base.OnUnload();
    }
}
