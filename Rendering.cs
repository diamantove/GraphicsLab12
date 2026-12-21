using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;

partial class Lab12Window
{
    protected override void OnRenderFrame(FrameEventArgs args)
    {
        base.OnRenderFrame(args);
        // очистка нарисованных пикселей и глубины
        GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
        GL.UseProgram(program);

        // переключение видеокарты на работу с 0-м текстурным слотом
        GL.ActiveTexture(TextureUnit.Texture0);
        // кладем картинку в этот слот
        GL.BindTexture(TextureTarget.Texture2D, texture1);
        // использование слота 0 для uniform-переменной шейдера при чтении пикселей из текстуры
        GL.Uniform1(textureA, 0);

        GL.ActiveTexture(TextureUnit.Texture1);
        GL.BindTexture(TextureTarget.Texture2D, texture2);
        GL.Uniform1(textureB, 1);

        // Настройка камеры и перспективы
        // сотноошение сторон от растяжений
        float aspectRatio = Math.Max(1, FramebufferSize.X) / (float)Math.Max(1, FramebufferSize.Y);
        // матрица проекции. угол обзора, пропорции экрана, ближняя и дальняя плоскости отсечения
        Matrix4 projectionMatrix = Matrix4.CreatePerspectiveFieldOfView(
            MathHelper.DegreesToRadians(45f), aspectRatio, 0.1f, 100f);
        // матрица вида. сдвиг назад на 2.5 по оси Z
        Matrix4 viewMatrix = Matrix4.CreateTranslation(0f, 0f, -2.5f);
        Matrix4 viewProjection = viewMatrix * projectionMatrix;

        // загрузка матрицы проекции в uniform-переменную шейдера
        GL.UniformMatrix4(projection, false, ref viewProjection);
        // обнуление влияния цвета вершин и смешивания текстур

        GL.Uniform1(colorInfluence, 0f);
        GL.Uniform1(textureMix, 0f);
        // текстуры выключены, рисуется только цветом вершин
        GL.Uniform1(colorOnly, 1);
        // индекс первой вершины, кол-во вершин, координаты, масштаб scale, углы поворота вокруг осей X, Y
        Draw(tetraVbo, TetraCount, new Vector3(-.6f, .5f, 0) + tetraMove, new Vector3(.6f), new Vector2(-.3f, .8f));

        // режим - только цвет
        GL.Uniform1(colorOnly, 0);
        // коэффициент смешивания цвета вершины и текстуры
        GL.Uniform1(colorInfluence, colorAmount);
        // используется только первая текстура
        GL.Uniform1(textureMix, 0f);
        Draw(cubeVbo, CubeCount, new Vector3(.6f, .5f, 0), new Vector3(.55f), new Vector2(.4f, -.6f));

        // выключение влияния цветов вершин
        GL.Uniform1(colorInfluence, 0f);
        // пропорция наложения второй текстуры поверх первой
        GL.Uniform1(textureMix, mixAmount);
        Draw(cubeVbo, CubeCount, new Vector3(.6f, -.5f, 0), new Vector3(.55f), new Vector2(-.4f, -.6f));

        GL.Uniform1(colorOnly, 1);
        Draw(circleVbo, CircleCount, new Vector3(-.6f, -.5f, 0), new Vector3(.65f) * circleSize, Vector2.Zero);

        GL.UseProgram(0);
        SwapBuffers();
    }

    // Отрисовка объекта
    private void Draw(int buffer, int count, Vector3 offset, Vector3 scale, Vector2 rotation)
    {
        GL.BindBuffer(BufferTarget.ArrayBuffer, buffer);
        GL.EnableVertexAttribArray(coord);
        GL.EnableVertexAttribArray(vertexColor);
        GL.EnableVertexAttribArray(texCoord);
        GL.VertexAttribPointer(coord, 3, VertexAttribPointerType.Float, false, 8 * sizeof(float), 0);
        GL.VertexAttribPointer(vertexColor, 3, VertexAttribPointerType.Float, false, 8 * sizeof(float), 3 * sizeof(float));
        GL.VertexAttribPointer(texCoord, 2, VertexAttribPointerType.Float, false, 8 * sizeof(float), 6 * sizeof(float));
        // куда сдвинуть центр фигуры
        GL.Uniform3(objectOffset, offset);
        // вектор масшатаба
        GL.Uniform3(objectScale, scale);
        // Вектор углов поворота
        GL.Uniform2(objectRotation, rotation);
        GL.DrawArrays(PrimitiveType.Triangles, 0, count);
        GL.DisableVertexAttribArray(coord);
        GL.DisableVertexAttribArray(vertexColor);
        GL.DisableVertexAttribArray(texCoord);
        GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
    }
}
