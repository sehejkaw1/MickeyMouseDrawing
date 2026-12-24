using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class MickeyVgaForm : Form
{
    public MickeyVgaForm()
    {
        // Standard VGA 640x480 canvas size
        this.ClientSize = new Size(640, 480);
        this.Text = "Accurate Mickey Mouse - VGA Canvas";
        this.BackColor = Color.White; 
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        
        // High quality rendering for accurate character geometry
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // Palette definitions
        Brush vgaBlack = Brushes.Black;
        Brush vgaWhite = Brushes.White;
        Brush mickeyRed = Brushes.Crimson;
        Brush mickeySkin = new SolidBrush(Color.FromArgb(254, 222, 191)); // Accurate skin tone
        Pen blackPen = new Pen(Color.Black, 3);
        blackPen.StartCap = LineCap.Round;
        blackPen.EndCap = LineCap.Round;

        // 1. BACKGROUND HEAD & EARS
        // Left Ear
        g.FillEllipse(vgaBlack, 160, 65, 115, 115);
        // Right Ear
        g.FillEllipse(vgaBlack, 365, 65, 115, 115);
        // Main Head Base (220x220)
        g.FillEllipse(vgaBlack, 210, 130, 220, 220);

        // =================================================================
        // IMPROVED 2. FACE MASK (Symmetric, Fluid Heart-Shaped Construction)
        // =================================================================
        // Top Widow's Peak / Left & Right Brow Ovals
        g.FillEllipse(mickeySkin, 248, 160, 80, 100); 
        g.FillEllipse(mickeySkin, 310, 160, 80, 100); 

        // Mid Cheeks (Flared perfectly outward to mimic the official 3D snout projection)
        g.FillEllipse(mickeySkin, 220, 215, 102, 105); // Left Cheek
        g.FillEllipse(mickeySkin, 318, 215, 102, 105); // Right Cheek

        // Lower Chin / Deep Jaw base (Smooths out and connects the lower cheeks)
        g.FillEllipse(mickeySkin, 245, 235, 150, 105); 
        // =================================================================

        // 3. THE EYES (Overlapping, Tall Ovals)
        // Left Eye White
        g.FillEllipse(vgaWhite, 287, 175, 33, 65);
        g.DrawEllipse(blackPen, 287, 175, 33, 65);
        // Right Eye White
        g.FillEllipse(vgaWhite, 320, 175, 33, 65);
        g.DrawEllipse(blackPen, 320, 175, 33, 65);

        // Pupils (Side-by-side looking forward/slightly right)
        g.FillEllipse(vgaBlack, 301, 210, 16, 28);
        g.FillEllipse(vgaBlack, 323, 210, 16, 28);

        // 4. NOSE & SNOUT
        // Character Nose Arc (The character line above the nose)
        g.DrawArc(blackPen, 290, 240, 60, 18, 190, 160);
        // Oval Nose
        g.FillEllipse(vgaBlack, 288, 248, 64, 32);

        // 5. SMILE & MOUTH
        // Main smile curve line
        g.DrawArc(blackPen, 250, 230, 140, 75, 25, 130);

        // Character dimples / smile anchors at the edges of the mouth
        g.DrawArc(blackPen, 246, 246, 16, 16, 140, 180);
        g.DrawArc(blackPen, 378, 246, 16, 16, 220, 180);

        // Open mouth cavity (Constructed via paths for perfect scaling)
        GraphicsPath mouth = new GraphicsPath();
        mouth.AddArc(265, 260, 110, 60, 0, 180); // Bottom lip line
        mouth.AddArc(265, 280, 110, 20, 180, -180); // Inside boundary line
        
        // Clip and fill the mouth cavity with black inside
        g.FillPath(vgaBlack, mouth);

        // Draw Tongue inside the mouth cavity
        GraphicsPath tongue = new GraphicsPath();
        tongue.AddEllipse(295, 290, 50, 40);
        
        // Restrict tongue rendering to inside the mouth area
        Region oldRegion = g.Clip;
        Region mouthRegion = new Region(mouth);
        g.Clip = mouthRegion;
        g.FillPath(mickeyRed, tongue);
        g.DrawPath(blackPen, tongue);
        g.Clip = oldRegion; // Restore canvas region

        // Outline the bottom lip to give the mouth depth
        g.DrawArc(blackPen, 265, 260, 110, 60, 0, 180);
    }

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new MickeyVgaForm());
    }
}
