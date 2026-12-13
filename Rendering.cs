using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;

partial class Lab12Window
{
    protected override void OnRenderFrame(FrameEventArgs args)
    {
        base.OnRenderFrame(args);
        GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
        GL.UseProgram(program);

        Matrix4 projection = Matrix4.CreatePerspectiveFieldOfView(MathHelper.DegreesToRadians(45f), Size.X / (float)Size.Y, 0.1f, 10f);
        Matrix4 view = Matrix4.CreateTranslation(0, 0, -3.2f);
        GL.BindBuffer(BufferTarget.ArrayBuffer, vbo);
        GL.EnableVertexAttribArray(coord); GL.EnableVertexAttribArray(vertexColor); GL.EnableVertexAttribArray(texCoord);
        GL.VertexAttribPointer(coord, 3, VertexAttribPointerType.Float, false, 8 * sizeof(float), 0);
        GL.VertexAttribPointer(vertexColor, 3, VertexAttribPointerType.Float, false, 8 * sizeof(float), 3 * sizeof(float));
        GL.VertexAttribPointer(texCoord, 2, VertexAttribPointerType.Float, false, 8 * sizeof(float), 6 * sizeof(float));

        GL.ActiveTexture(TextureUnit.Texture0); GL.BindTexture(TextureTarget.Texture2D, texture1);
        GL.Uniform1(GL.GetUniformLocation(program, "textureA"), 0);
        GL.ActiveTexture(TextureUnit.Texture1); GL.BindTexture(TextureTarget.Texture2D, texture2);
        GL.Uniform1(GL.GetUniformLocation(program, "textureB"), 1);
        GL.Uniform1(colorInfluence, 0f); GL.Uniform1(textureMix, 0f); GL.Uniform3(circleScale, Vector3.One);
        GL.Uniform1(colorOnly, 0);

        Draw(TetraFirst, TetraCount, Matrix4.CreateTranslation(-0.9f + tetraMove.X, 0.55f + tetraMove.Y, tetraMove.Z) * Matrix4.CreateRotationY(-0.55f) * Matrix4.CreateRotationX(0.25f), view, projection);
        GL.Uniform1(colorInfluence, colorAmount); GL.Uniform1(textureMix, 0f);
        Draw(CubeFirst, CubeCount, Matrix4.CreateTranslation(0.85f, 0.55f, 0), view, projection);
        GL.Uniform1(textureMix, mixAmount);
        Draw(CubeFirst, CubeCount, Matrix4.CreateTranslation(0.85f, -0.55f, 0), view, projection);
        GL.Uniform1(colorInfluence, 0f); GL.Uniform1(textureMix, 0f); GL.Uniform3(circleScale, circleSize); GL.Uniform1(colorOnly, 1);
        Draw(CircleFirst, CircleCount, Matrix4.CreateTranslation(-0.9f, -0.55f, 0), view, projection);

        GL.DisableVertexAttribArray(coord); GL.DisableVertexAttribArray(vertexColor); GL.DisableVertexAttribArray(texCoord);
        GL.BindBuffer(BufferTarget.ArrayBuffer, 0); GL.UseProgram(0); SwapBuffers();
    }

    private void Draw(int first, int count, Matrix4 objectModel, Matrix4 view, Matrix4 projection)
    {
        Matrix4 transform = projection * view * objectModel;
        GL.UniformMatrix4(model, false, ref transform);
        GL.DrawArrays(PrimitiveType.Triangles, first, count);
    }
}
