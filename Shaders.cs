using OpenTK.Graphics.OpenGL4;

partial class Lab12Window
{
    private const string VertexSource = @"
        #version 330 core
        in vec3 coord;
        in vec3 vertexColor;
        in vec2 texCoord;
        out vec3 color;
        out vec2 uv;
        uniform mat4 model;
        uniform vec3 tetraPosition;
        uniform vec3 circleScale;
        void main() {
            vec3 position = coord;
            if (circleScale.x != 1.0 || circleScale.y != 1.0 || circleScale.z != 1.0)
                position *= circleScale;
            gl_Position = model * vec4(position, 1.0);
            color = vertexColor;
            uv = texCoord;
        }
    ";

    private const string FragmentSource = @"
        #version 330 core
        in vec3 color;
        in vec2 uv;
        uniform sampler2D textureA;
        uniform sampler2D textureB;
        uniform float colorInfluence;
        uniform float textureMix;
        uniform int colorOnly;
        out vec4 result;
        void main() {
            if (colorOnly == 1) {
                result = vec4(color, 1.0);
                return;
            }
            vec4 first = texture(textureA, uv);
            vec4 second = texture(textureB, uv);
            vec4 textured = mix(first, second, textureMix);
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
        model = GL.GetUniformLocation(program, "model");
        colorInfluence = GL.GetUniformLocation(program, "colorInfluence");
        textureMix = GL.GetUniformLocation(program, "textureMix");
        circleScale = GL.GetUniformLocation(program, "circleScale");
        tetraPosition = GL.GetUniformLocation(program, "tetraPosition");
        colorOnly = GL.GetUniformLocation(program, "colorOnly");
    }
}
