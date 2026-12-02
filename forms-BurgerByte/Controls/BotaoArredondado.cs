using System.Drawing.Drawing2D;

namespace back_BurgerByte.Controls;

public class BotaoArredondado : Button
{
    private int _raio = 15;
    private int _espessuraBorda = 1;
    private Color _corBorda = Color.FromArgb(227, 229, 236);

    public int Raio
    {
        get => _raio;
        set { _raio = value; Invalidate(); }
    }

    public int EspessuraBorda
    {
        get => _espessuraBorda;
        set { _espessuraBorda = value; Invalidate(); }
    }

    public Color CorBorda
    {
        get => _corBorda;
        set { _corBorda = value; Invalidate(); }
    }

    public BotaoArredondado()
    {
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Cursor = Cursors.Hand;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.Clear(Parent?.BackColor ?? BackColor);

        Rectangle area = new Rectangle(0, 0, Width - 1, Height - 1);

        using (GraphicsPath caminho = CriarCaminho(area, Raio))
        using (SolidBrush pincel = new SolidBrush(BackColor))
        {
            e.Graphics.FillPath(pincel, caminho);

            if (EspessuraBorda > 0)
            {
                using (Pen caneta = new Pen(CorBorda, EspessuraBorda))
                {
                    e.Graphics.DrawPath(caneta, caminho);
                }
            }
        }

        TextRenderer.DrawText(e.Graphics, Text, Font, area, ForeColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }

    private static GraphicsPath CriarCaminho(Rectangle area, int raio)
    {
        raio = Math.Max(1, Math.Min(raio, Math.Min(area.Width, area.Height) / 2));
        int d = raio * 2;

        GraphicsPath caminho = new GraphicsPath();
        caminho.AddArc(area.X, area.Y, d, d, 180, 90);                   // canto superior esquerdo
        caminho.AddArc(area.Right - d, area.Y, d, d, 270, 90);           // superior direito
        caminho.AddArc(area.Right - d, area.Bottom - d, d, d, 0, 90);    // inferior direito
        caminho.AddArc(area.X, area.Bottom - d, d, d, 90, 90);           // inferior esquerdo
        caminho.CloseFigure();
        return caminho;
    }
}