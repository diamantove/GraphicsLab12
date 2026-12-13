using OpenTK.Graphics.OpenGL4;
using StbImageSharp;

partial class Lab12Window
{
    private void InitTextures()
    {
        StbImage.stbi_set_flip_vertically_on_load(1);
        texture1 = CreateTexture("image1.jpg");
        texture2 = CreateTexture("image2.jpg");
    }

    private static int CreateTexture(string filename)
    {
        using var stream = File.OpenRead(Path.Combine(AppContext.BaseDirectory, filename));
        var image = ImageResult.FromStream(stream, ColorComponents.RedGreenBlueAlpha);

        int id = GL.GenTexture();
        GL.BindTexture(TextureTarget.Texture2D, id);
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Linear);
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);
        GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgba, image.Width, image.Height, 0, PixelFormat.Rgba, PixelType.UnsignedByte, image.Data);
        GL.BindTexture(TextureTarget.Texture2D, 0);
        return id;
    }
}
