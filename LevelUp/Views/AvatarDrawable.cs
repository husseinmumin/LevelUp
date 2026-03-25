using Microsoft.Maui.Graphics;

namespace LevelUp;

public class AvatarDrawable : IDrawable
{
    
    public Domain.Models.Avatar Avatar { get; set; } = new();

    public void Draw(ICanvas canvas, RectF rect)
    {
        float cx = rect.Width / 2;
        float cy = rect.Height / 2;

        var skin = Color.FromArgb(Avatar.SkinColor);
        var hair = Color.FromArgb(Avatar.HairColor);
        var eye = Color.FromArgb(Avatar.EyeColor);
        var clothing = Color.FromArgb(Avatar.ClothingColor);

        DrawHairBack(canvas, cx, cy, hair);
        DrawFace(canvas, cx, cy, skin);
        DrawEyes(canvas, cx, cy, eye);
        DrawHairFront(canvas, cx, cy, hair);
        DrawClothing(canvas, cx, cy, clothing);
    }

    void DrawHairBack(ICanvas c, float cx, float cy, Color hair)
    {
        c.FillColor = hair;
        c.FillEllipse(cx - 72, cy - 115, 144, 110);
        c.FillEllipse(cx - 88, cy - 60, 52, 110);
        c.FillEllipse(cx + 36, cy - 60, 52, 110);
    }

    void DrawFace(ICanvas c, float cx, float cy, Color skin)
    {
        c.FillColor = skin;
        c.FillEllipse(cx - 66, cy - 85, 132, 150);
        c.FillRectangle(cx - 20, cy + 58, 40, 40);
        c.FillEllipse(cx - 76, cy - 18, 20, 28);
        c.FillEllipse(cx + 56, cy - 18, 20, 28);
    }

    void DrawEyes(ICanvas c, float cx, float cy, Color eyeColor)
    {
        float eyeY = cy - 20;
        foreach (float ex in new[] { cx - 30f, cx + 30f })
        {
            c.FillColor = Colors.White;
            c.FillEllipse(ex - 18, eyeY - 22, 36, 44);
            c.FillColor = eyeColor;
            c.FillEllipse(ex - 12, eyeY - 14, 24, 28);
            c.FillColor = Color.FromArgb("#1E1E30");
            c.FillEllipse(ex - 6, eyeY - 7, 12, 14);
            c.FillColor = Colors.White;
            c.FillEllipse(ex - 5, eyeY - 12, 7, 7);
        }
    }

    void DrawHairFront(ICanvas c, float cx, float cy, Color hair)
    {
        c.FillColor = hair;

        var b1 = new PathF();
        b1.MoveTo(cx - 60, cy - 80);
        b1.LineTo(cx - 25, cy - 80);
        b1.LineTo(cx - 40, cy - 30);
        b1.Close();
        c.FillPath(b1);

        var b2 = new PathF();
        b2.MoveTo(cx - 18, cy - 85);
        b2.LineTo(cx + 18, cy - 85);
        b2.LineTo(cx, cy - 28);
        b2.Close();
        c.FillPath(b2);

        var b3 = new PathF();
        b3.MoveTo(cx + 25, cy - 80);
        b3.LineTo(cx + 60, cy - 80);
        b3.LineTo(cx + 40, cy - 30);
        b3.Close();
        c.FillPath(b3);
    }

    void DrawClothing(ICanvas c, float cx, float cy, Color clothing)
    {
        c.FillColor = clothing;
        
        c.FillRoundedRectangle(cx - 70, cy + 90, 140, 100, 12);
       
        c.FillRoundedRectangle(cx - 100, cy + 95, 34, 80, 10);
        
        c.FillRoundedRectangle(cx + 66, cy + 95, 34, 80, 10);
    }
}