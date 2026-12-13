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
        uniform vec3 objectOffset;
        uniform vec3 objectScale;
        uniform vec2 objectRotation;
        uniform mat4 projection;
        void main() {
            vec3 p = coord * objectScale;
            float cx = cos(objectRotation.x), sx = sin(objectRotation.x);
            float cy = cos(objectRotation.y), sy = sin(objectRotation.y);
            p = vec3(p.x, cx * p.y - sx * p.z, sx * p.y + cx * p.z);
            p = vec3(cy * p.x + sy * p.z, p.y, -sy * p.x + cy * p.z);
            p += objectOffset;
            gl_Position = projection * vec4(p, 1.0);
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
