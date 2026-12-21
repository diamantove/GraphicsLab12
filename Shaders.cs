using OpenTK.Graphics.OpenGL4;

partial class Lab12Window
{
    private const string VertexSource = @"
        #version 330 core
        // входные данные из буфера vbo
        in vec3 coord;
        in vec3 vertexColor;
        in vec2 texCoord;
        // выходные данные, которые пойдут в фрагментный шейдер
        out vec3 color;
        out vec2 uv;
        // сдвиг, масштаб, углы поворота, матрица камеры
        uniform vec3 objectOffset;
        uniform vec3 objectScale;
        uniform vec2 objectRotation;
        uniform mat4 projection;
        void main() {
            // преобразование координат в пространстве камеры
            vec3 p = coord * objectScale;
            // поворот вокруг оси X. син и кос для того, чтобы фигура вращалась по идеальной окружности
            float cx = cos(objectRotation.x), sx = sin(objectRotation.x);
            // поворот вокруг оси Y
            float cy = cos(objectRotation.y), sy = sin(objectRotation.y);
            // наклон вверх/вниз
            p = vec3(p.x, cx * p.y - sx * p.z, sx * p.y + cx * p.z);
            // вращение влево/вправо
            p = vec3(cy * p.x + sy * p.z, p.y, -sy * p.x + cy * p.z);
            // сдвиг вершины в нужное место сцены
            p += objectOffset;
            // итоговые координаты вершины на экране
            gl_Position = projection * vec4(p, 1.0);
            color = vertexColor;
            uv = texCoord;
        }
    ";

    private const string FragmentSource = @"
        #version 330 core
        in vec3 color;
        in vec2 uv;
        // каналы доступа к слоям с изображениями
        uniform sampler2D textureA;
        uniform sampler2D textureB; 
        // насколько сильно цвет фигуры закрашивает картинку
        uniform float colorInfluence;
        // коэф картинок (пропорция)
        uniform float textureMix;
        // только цвет
        uniform int colorOnly;
        // финальный цвет
        out vec4 result;
        void main() {
            // если только цвет, то берем краску фигуры и непрозрачность 100%
            if (colorOnly == 1) {
                result = vec4(color, 1.0);
                return;
            }
            // по координатам картинки берем пиксель с нее
            vec4 first = texture(textureA, uv);
            vec4 second = texture(textureB, uv);
            // плавное смешивание двух картинок
            vec4 textured = mix(first, second, textureMix);
            // смешивание чистой картинки с покрашенной и цветом пикселя фигуры
            result = mix(textured, textured * vec4(color, 1.0), colorInfluence);
        }
    ";

    private void InitShader()
    {
        vertexShader = GL.CreateShader(ShaderType.VertexShader);
        CompileShader(vertexShader, VertexSource);
        fragmentShader = GL.CreateShader(ShaderType.FragmentShader);
        CompileShader(fragmentShader, FragmentSource);

        program = GL.CreateProgram();
        GL.AttachShader(program, vertexShader);
        GL.AttachShader(program, fragmentShader);
        GL.LinkProgram(program);
        GL.GetProgram(program, GetProgramParameterName.LinkStatus, out int linked);
        if (linked == 0)
            throw new Exception(GL.GetProgramInfoLog(program));

        coord = GL.GetAttribLocation(program, "coord");
        vertexColor = GL.GetAttribLocation(program, "vertexColor");
        texCoord = GL.GetAttribLocation(program, "texCoord");
        objectOffset = GL.GetUniformLocation(program, "objectOffset");
        objectScale = GL.GetUniformLocation(program, "objectScale");
        colorInfluence = GL.GetUniformLocation(program, "colorInfluence");
        textureMix = GL.GetUniformLocation(program, "textureMix");
        objectRotation = GL.GetUniformLocation(program, "objectRotation");
        projection = GL.GetUniformLocation(program, "projection");
        textureA = GL.GetUniformLocation(program, "textureA");
        textureB = GL.GetUniformLocation(program, "textureB");
        colorOnly = GL.GetUniformLocation(program, "colorOnly");
    }
}
