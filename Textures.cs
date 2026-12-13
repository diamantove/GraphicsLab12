using OpenTK.Graphics.OpenGL4;

partial class Lab12Window
{
    private void InitTextures()
    {
        texture1 = CreateTexture(new byte[] { 230, 70, 50, 255, 250, 210, 40, 255, 40, 100, 220, 255, 40, 210, 100, 255 });
        texture2 = CreateTexture(new byte[] { 30, 30, 30, 255, 240, 240, 240, 255, 240, 240, 240, 255, 30, 30, 30, 255 });
    }

    private static int CreateTexture(byte[] pixels)
    {
        int id = GL.GenTexture();
        GL.BindTexture(TextureTarget.Texture2D, id);
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Nearest);
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Nearest);
        GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgba, 2, 2, 0, PixelFormat.Rgba, PixelType.UnsignedByte, pixels);
        GL.BindTexture(TextureTarget.Texture2D, 0);
        return id;
    }
}
