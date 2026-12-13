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

        GL.BindBuffer(BufferTarget.ArrayBuffer, vbo);
        GL.EnableVertexAttribArray(coord); GL.EnableVertexAttribArray(vertexColor); GL.EnableVertexAttribArray(texCoord);
        GL.VertexAttribPointer(coord, 3, VertexAttribPointerType.Float, false, 8 * sizeof(float), 0);
        GL.VertexAttribPointer(vertexColor, 3, VertexAttribPointerType.Float, false, 8 * sizeof(float), 3 * sizeof(float));
        GL.VertexAttribPointer(texCoord, 2, VertexAttribPointerType.Float, false, 8 * sizeof(float), 6 * sizeof(float));

        GL.ActiveTexture(TextureUnit.Texture0); GL.BindTexture(TextureTarget.Texture2D, texture1);
        GL.Uniform1(textureA, 0);
        GL.ActiveTexture(TextureUnit.Texture1); GL.BindTexture(TextureTarget.Texture2D, texture2);
        GL.Uniform1(textureB, 1);
        float aspectRatio = Math.Max(1, FramebufferSize.X) / (float)Math.Max(1, FramebufferSize.Y);
        Matrix4 projectionMatrix = Matrix4.CreatePerspectiveFieldOfView(
            MathHelper.DegreesToRadians(45f), aspectRatio, 0.1f, 100f);
        Matrix4 viewMatrix = Matrix4.CreateTranslation(0f, 0f, -2.5f);
        Matrix4 viewProjection = viewMatrix * projectionMatrix;
        GL.UniformMatrix4(projection, false, ref viewProjection);
        GL.Uniform1(colorInfluence, 0f);
        GL.Uniform1(textureMix, 0f);
        GL.Uniform1(colorOnly, 1);

        Draw(TetraFirst, TetraCount, new Vector3(-.6f, .5f, 0) + tetraMove, new Vector3(.6f), new Vector2(-.3f, .8f));
        GL.Uniform1(colorOnly, 0);
        GL.Uniform1(colorInfluence, colorAmount); GL.Uniform1(textureMix, 0f);
        Draw(CubeFirst, CubeCount, new Vector3(.6f, .5f, 0), new Vector3(.55f), new Vector2(.4f, -.6f));
        GL.Uniform1(colorInfluence, 0f);
        GL.Uniform1(textureMix, mixAmount);
        Draw(CubeFirst, CubeCount, new Vector3(.6f, -.5f, 0), new Vector3(.55f), new Vector2(-.4f, -.6f));
        GL.Uniform1(colorOnly, 1);
        Draw(CircleFirst, CircleCount, new Vector3(-.6f, -.5f, 0), new Vector3(.65f) * circleSize, Vector2.Zero);

        GL.DisableVertexAttribArray(coord); GL.DisableVertexAttribArray(vertexColor); GL.DisableVertexAttribArray(texCoord);
        GL.BindBuffer(BufferTarget.ArrayBuffer, 0); GL.UseProgram(0);
        SwapBuffers();
    }

    private void Draw(int first, int count, Vector3 offset, Vector3 scale, Vector2 rotation)
    {
        GL.Uniform3(objectOffset, offset);
        GL.Uniform3(objectScale, scale);
        GL.Uniform2(objectRotation, rotation);
        GL.DrawArrays(PrimitiveType.Triangles, first, count);
    }
}
