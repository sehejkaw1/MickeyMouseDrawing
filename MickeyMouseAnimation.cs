using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class MickeyVgaForm : Form
{
    private Timer animationTimer;
    private float animationTime = 0.0f;

    public MickeyVgaForm()
    {
        // Standard VGA 640x480 canvas size
        this.ClientSize = new Size(640, 480);
        this.Text = "Animated Mickey Mouse - VGA Canvas";
        this.BackColor = Color.White; 
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;

        // Enable double buffering to eliminate flickering during animation
        this.DoubleBuffered = true;

        // Setup a 60 FPS animation timer (~16ms interval)
        animationTimer = new Timer();
        animationTimer.Interval = 16;
        animationTimer.Tick += (sender, e) =>
        {
            animationTime += 0.05f; // Control animation speed
            this.Invalidate();      // Triggers OnPaint to redraw the frame
        };
        animationTimer.Start();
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

        // Dynamic Pupil Coordinates (Eye Roll / Circular Motion Calculation)
        float eyeRollRadius = 6.0f;
        float pupilOffsetX = (float)(Math.Cos(animationTime) * eyeRollRadius);
        float pupilOffsetY = (float)(Math.Sin(animationTime * 1.5) * (eyeRollRadius * 0.6f));

        float leftPupilX = 301 + pupilOffsetX;
        float leftPupilY = 210 + pupilOffsetY;
        float rightPupilX = 323 + pupilOffsetX;
        float rightPupilY = 210 + pupilOffsetY;

        // Pupils (Animated rolling effect)
        g.FillEllipse(vgaBlack, leftPupilX, leftPupilY, 16, 28);
        g.FillEllipse(vgaBlack, rightPupilX, rightPupilY, 16, 28);

        // 4. NOSE & SNOUT
        // Character Nose Arc (The character line above the nose)
        g.DrawArc(blackPen, 290, 240, 60, 18, 190, 160);
        // Oval Nose
        g.FillEllipse(vgaBlack, 288, 248, 64, 32);

        // 5. ANIMATED SMILE & MOUTH
        // Dynamic Smile Factor (Sine wave modulated expansion to make him grin wider)
        float smileFactor = (float)(Math.Sin(animationTime) + 1.0f) * 12.0f; 

        // Main smile curve line (Expands vertically and horizontally with the grin)
        g.DrawArc(blackPen, 250 - (smileFactor * 0.5f), 230 - (smileFactor * 0.3f), 140 + smileFactor, 75 + smileFactor, 25, 130);

        // Character dimples / smile anchors at the edges of the mouth
        g.DrawArc(blackPen, 246 - (smileFactor * 0.5f), 246, 16, 16, 140, 180);
        g.DrawArc(blackPen, 378 + (smileFactor * 0.5f), 246, 16, 16, 220, 180);

        // Open mouth cavity (Constructed via paths for perfect scaling)
        GraphicsPath mouth = new GraphicsPath();
        mouth.AddArc(265 - (smileFactor * 0.5f), 260, 110 + smileFactor, 60 + (smileFactor * 0.8f), 0, 180); // Bottom lip line
        mouth.AddArc(265 - (smileFactor * 0.5f), 280, 110 + smileFactor, 20 + (smileFactor * 0.4f), 180, -180); // Inside boundary line
        
        // Clip and fill the mouth cavity with black inside
        g.FillPath(vgaBlack, mouth);

        // Draw Tongue inside the mouth cavity
        GraphicsPath tongue = new GraphicsPath();
        tongue.AddEllipse(295, 290 + (smileFactor * 0.2f), 50, 40);
        
        // Restrict tongue rendering to inside the mouth area
        Region oldRegion = g.Clip;
        Region mouthRegion = new Region(mouth);
        g.Clip = mouthRegion;
        g.FillPath(mickeyRed, tongue);
        g.DrawPath(blackPen, tongue);
        g.Clip = oldRegion; // Restore canvas region

        // Outline the bottom lip to give the mouth depth
        g.DrawArc(blackPen, 265 - (smileFactor * 0.5f), 260, 110 + smileFactor, 60 + (smileFactor * 0.8f), 0, 180);
    }

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new MickeyVgaForm());
    }
}

