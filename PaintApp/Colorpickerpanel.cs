using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace PaintApp
{
    // =========================================================================
    //  ColorPickerPanel
    //  Floating panel:
    //    [Gradient SB square] [Hue bar]
    //    [Hex: #RRGGBB       ]  [v/^]
    //    ---- expand ----
    //    R [===gradient===] [val]
    //    G [===gradient===] [val]
    //    B [===gradient===] [val]
    //    H [===rainbow====] [val]
    //    S [===gradient===] [val]
    //    B [===gradient===] [val]
    // =========================================================================
    public class ColorPickerPanel : UserControl
    {
        // ── Layout constants (generous margins, larger square) ───────────
        private const int PAD = 12;               // outer margin
        private const int GW = 210;               // gradient square width
        private const int GH = 160;               // gradient square height
        private const int HW = 22;                // hue bar width
        private const int GAP = 10;               // gap between gradient & hue bar
        public const int PW = PAD + GW + GAP + HW + PAD;     // panel width = 266
        private const int HueX = PAD + GW + GAP;             // hue bar x
        private const int HexY = PAD + GH + 12;              // y of hex row
        private const int HexH = 26;                         // hex row height
        private const int CollH = HexY + HexH + PAD;         // collapsed height
        private const int SlH = 26;                          // slider row height
        private const int ExpH = CollH + 6 * SlH + PAD;      // expanded height

        // ── Events ───────────────────────────────────────────────────────
        public event EventHandler<Color> ColorChanged;

        // ── HSB colour state  (h: 0-360, s/b: 0-1) ──────────────────────
        private float _h = 0f, _s = 0f, _b = 0f;
        private Color _color = Color.Black;
        private bool _upd = false;          // guard against re-entrant updates

        // ── Sub-controls ─────────────────────────────────────────────────
        private readonly PictureBox picGrad;
        private readonly PictureBox picHue;
        private readonly Label lblHex;
        private readonly TextBox txtHex;
        private readonly Button btnExp;
        private readonly Panel pnlSliders;
        private readonly ColorSlider[] sliders = new ColorSlider[6];
        private readonly TextBox[] sliderBoxes = new TextBox[6];

        // ── Bitmaps ──────────────────────────────────────────────────────
        private Bitmap _gradBmp;
        private Bitmap _hueBmp;

        // ── Drag flags ───────────────────────────────────────────────────
        private bool _dragGrad, _dragHue, _expanded;

        // ═════════════════════════════════════════════════════════════════
        //  Constructor
        // ═════════════════════════════════════════════════════════════════
        public ColorPickerPanel()
        {
            // Manage our own pixel layout – do not let the parent form's font/DPI
            // auto-scaling resize this control or its children (that was clipping
            // the hex row and expand button).
            AutoScaleMode = AutoScaleMode.None;
            DoubleBuffered = true;
            BackColor = SystemColors.ControlLightLight;
            BorderStyle = BorderStyle.FixedSingle;
            Padding = new Padding(0);
            Size = new Size(PW, CollH);

            // ── Gradient square ──────────────────────────────────────────
            picGrad = new PictureBox
            {
                Location = new Point(PAD, PAD),
                Size = new Size(GW, GH),
                Cursor = Cursors.Cross
            };
            picGrad.Paint += (s, e) => PaintGrad(e.Graphics);
            picGrad.MouseDown += (s, e) => { _dragGrad = true; PickGrad(e.X, e.Y); };
            picGrad.MouseMove += (s, e) => { if (_dragGrad) PickGrad(e.X, e.Y); };
            picGrad.MouseUp += (s, e) => _dragGrad = false;

            // ── Hue bar ──────────────────────────────────────────────────
            picHue = new PictureBox
            {
                Location = new Point(HueX, PAD),
                Size = new Size(HW, GH),
                Cursor = Cursors.Hand
            };
            picHue.Paint += (s, e) => PaintHue(e.Graphics);
            picHue.MouseDown += (s, e) => { _dragHue = true; PickHue(e.Y); };
            picHue.MouseMove += (s, e) => { if (_dragHue) PickHue(e.Y); };
            picHue.MouseUp += (s, e) => _dragHue = false;

            // ── Hex row ──────────────────────────────────────────────────
            lblHex = new Label
            {
                Text = "Hex:",
                Location = new Point(PAD, HexY + 6),
                Size = new Size(32, 16),
                Font = new Font("Segoe UI", 8f)
            };

            int expW = 28;
            int expX = PW - PAD - expW;
            int hexX = PAD + 36;

            txtHex = new TextBox
            {
                Location = new Point(hexX, HexY + 3),
                Size = new Size(expX - 8 - hexX, 20),
                Font = new Font("Consolas", 9f),
                MaxLength = 7,
                Text = "#000000"
            };
            txtHex.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { ApplyHex(); e.SuppressKeyPress = true; } };
            txtHex.LostFocus += (s, e) => ApplyHex();

            btnExp = new Button
            {
                Text = "∨",
                Location = new Point(expX, HexY + 1),
                Size = new Size(expW, 24),
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                TabStop = false
            };
            btnExp.FlatAppearance.BorderSize = 1;
            btnExp.Click += ToggleExpand;

            // ── Expandable slider panel ───────────────────────────────────
            pnlSliders = new Panel
            {
                Location = new Point(1, CollH),
                Size = new Size(PW - 2, 6 * SlH + PAD - 2),
                Visible = false,
                BackColor = SystemColors.Control
            };
            BuildSliders();

            Controls.AddRange(new Control[] { picGrad, picHue, lblHex, txtHex, btnExp, pnlSliders });

            BuildHueBitmap();
            BuildGradBitmap();
        }

        // The control's size is always driven by our own layout constants, never
        // by the designer's serialized Size or by DPI auto-scaling. Position
        // (x, y) is still honoured so the form can place the panel freely.
        protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
        {
            base.SetBoundsCore(x, y, PW, _expanded ? ExpH : CollH, specified);
        }

        // ═════════════════════════════════════════════════════════════════
        //  Public API
        // ═════════════════════════════════════════════════════════════════
        public Color CurrentColor => _color;
        public bool IsExpanded => _expanded;

        public void SetColor(Color c)
        {
            _color = c;
            (_h, _s, _b) = ToHSB(c);
            BuildGradBitmap();
            SyncUI();
        }

        // ═════════════════════════════════════════════════════════════════
        //  Slider panel builder
        // ═════════════════════════════════════════════════════════════════
        private void BuildSliders()
        {
            string[] names = { "R", "G", "B", "H", "S", "B" };
            Color[] fgColors = { Color.Firebrick, Color.ForestGreen, Color.RoyalBlue,
                                  Color.DimGray, Color.DimGray, Color.DimGray };
            int[] maxVals = { 255, 255, 255, 360, 100, 100 };

            int labelX = PAD - 2;
            int sliderX = PAD + 14;
            int boxW = 38;
            int boxX = PW - 2 - PAD - boxW;
            int sliderW = boxX - 6 - sliderX;

            for (int i = 0; i < 6; i++)
            {
                int y = i * SlH + 4;
                int idx = i;

                var lbl = new Label
                {
                    Text = names[i],
                    Location = new Point(labelX, y + 4),
                    Size = new Size(14, 16),
                    Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                    ForeColor = fgColors[i],
                    TextAlign = ContentAlignment.MiddleCenter
                };

                sliders[i] = new ColorSlider
                {
                    IsRainbow = (i == 3),
                    Maximum = maxVals[i],
                    Location = new Point(sliderX, y + 1),
                    Size = new Size(sliderW, SlH - 6)
                };
                sliders[i].ValueChanged += (s, e) =>
                {
                    if (_upd) return;
                    _upd = true;
                    sliderBoxes[idx].Text = sliders[idx].Value.ToString();
                    _upd = false;
                    OnSliderEdit(idx);
                };

                sliderBoxes[i] = new TextBox
                {
                    Location = new Point(boxX, y + 1),
                    Size = new Size(boxW, SlH - 6),
                    Font = new Font("Segoe UI", 8f),
                    MaxLength = 3,
                    TabStop = false,
                    Text = "0"
                };
                int ci = i;
                sliderBoxes[i].KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) CommitBox(ci); };
                sliderBoxes[i].LostFocus += (s, e) => CommitBox(ci);

                pnlSliders.Controls.AddRange(new Control[] { lbl, sliders[i], sliderBoxes[i] });
            }
        }

        // ═════════════════════════════════════════════════════════════════
        //  Gradient / hue bar interactions
        // ═════════════════════════════════════════════════════════════════
        private void PickGrad(int x, int y)
        {
            _s = Clamp01((float)x / (GW - 1));
            _b = Clamp01(1f - (float)y / (GH - 1));
            _color = FromHSB(_h, _s, _b);
            SyncUI();
            ColorChanged?.Invoke(this, _color);
        }

        private void PickHue(int y)
        {
            _h = ClampF(360f * y / (GH - 1), 0f, 360f);
            _color = FromHSB(_h, _s, _b);
            BuildGradBitmap();
            SyncUI();
            ColorChanged?.Invoke(this, _color);
        }

        // ═════════════════════════════════════════════════════════════════
        //  Hex input
        // ═════════════════════════════════════════════════════════════════
        private void ApplyHex()
        {
            try
            {
                string raw = txtHex.Text.Trim().TrimStart('#');
                if (raw.Length != 6) return;
                int r = Convert.ToInt32(raw.Substring(0, 2), 16);
                int g = Convert.ToInt32(raw.Substring(2, 2), 16);
                int b = Convert.ToInt32(raw.Substring(4, 2), 16);
                _color = Color.FromArgb(r, g, b);
                (_h, _s, _b) = ToHSB(_color);
                BuildGradBitmap();
                SyncUI();
                ColorChanged?.Invoke(this, _color);
            }
            catch { /* ignore malformed hex */ }
        }

        // ═════════════════════════════════════════════════════════════════
        //  Expand / collapse
        // ═════════════════════════════════════════════════════════════════
        private void ToggleExpand(object sender, EventArgs e)
        {
            _expanded = !_expanded;
            btnExp.Text = _expanded ? "∧" : "∨";
            pnlSliders.Visible = _expanded;
            Height = _expanded ? ExpH : CollH;
            if (_expanded) SyncSliders();
        }

        // ═════════════════════════════════════════════════════════════════
        //  Slider editing
        // ═════════════════════════════════════════════════════════════════
        private void OnSliderEdit(int idx)
        {
            if (_upd) return;

            if (idx <= 2)
            {
                // An RGB slider changed → rebuild colour from RGB.
                _color = Color.FromArgb(sliders[0].Value, sliders[1].Value, sliders[2].Value);
                (_h, _s, _b) = ToHSB(_color);
            }
            else
            {
                // An HSB slider changed → rebuild colour from HSB.
                _h = sliders[3].Value;
                _s = sliders[4].Value / 100f;
                _b = sliders[5].Value / 100f;
                _color = FromHSB(_h, _s, _b);
            }

            BuildGradBitmap();
            SyncUI();
            ColorChanged?.Invoke(this, _color);
        }

        private void CommitBox(int idx)
        {
            if (_upd) return;
            if (!int.TryParse(sliderBoxes[idx].Text, out int v)) return;
            v = Math.Max(0, Math.Min(sliders[idx].Maximum, v));
            _upd = true;
            sliders[idx].Value = v;
            sliderBoxes[idx].Text = v.ToString();
            _upd = false;
            OnSliderEdit(idx);
        }

        // ═════════════════════════════════════════════════════════════════
        //  UI sync
        // ═════════════════════════════════════════════════════════════════
        private void SyncUI()
        {
            string hex = $"#{_color.R:X2}{_color.G:X2}{_color.B:X2}";
            if (txtHex.Text != hex) txtHex.Text = hex;
            picGrad.Invalidate();
            picHue.Invalidate();
            if (_expanded) SyncSliders();   // always – keeps bar colours live
        }

        private void SyncSliders()
        {
            _upd = true;

            // Values
            sliders[0].Value = _color.R; sliderBoxes[0].Text = _color.R.ToString();
            sliders[1].Value = _color.G; sliderBoxes[1].Text = _color.G.ToString();
            sliders[2].Value = _color.B; sliderBoxes[2].Text = _color.B.ToString();

            int hi = (int)Math.Round(_h), si = (int)Math.Round(_s * 100), bi = (int)Math.Round(_b * 100);
            sliders[3].Value = hi; sliderBoxes[3].Text = hi.ToString();
            sliders[4].Value = si; sliderBoxes[4].Text = si.ToString();
            sliders[5].Value = bi; sliderBoxes[5].Text = bi.ToString();

            // Live gradient bar colours (this is what makes the bars track the
            // current colour in real time as any channel changes).
            sliders[0].LeftColor = Color.FromArgb(0, _color.G, _color.B);
            sliders[0].RightColor = Color.FromArgb(255, _color.G, _color.B);
            sliders[1].LeftColor = Color.FromArgb(_color.R, 0, _color.B);
            sliders[1].RightColor = Color.FromArgb(_color.R, 255, _color.B);
            sliders[2].LeftColor = Color.FromArgb(_color.R, _color.G, 0);
            sliders[2].RightColor = Color.FromArgb(_color.R, _color.G, 255);
            sliders[4].LeftColor = FromHSB(_h, 0f, _b);
            sliders[4].RightColor = FromHSB(_h, 1f, _b);
            sliders[5].LeftColor = Color.Black;
            sliders[5].RightColor = FromHSB(_h, _s, 1f);
            for (int i = 0; i < 6; i++) sliders[i].Invalidate();

            _upd = false;
        }

        // ═════════════════════════════════════════════════════════════════
        //  Bitmap builders
        // ═════════════════════════════════════════════════════════════════
        private float _lastGradHue = -1f;

        private void BuildGradBitmap()
        {
            // The saturation/brightness square only depends on hue, so skip the
            // (relatively expensive) per-pixel rebuild unless the hue changed.
            if (_gradBmp != null && _gradBmp.Width == GW && _gradBmp.Height == GH
                && Math.Abs(_h - _lastGradHue) < 0.01f)
                return;
            _lastGradHue = _h;

            if (_gradBmp == null || _gradBmp.Width != GW || _gradBmp.Height != GH)
            {
                _gradBmp?.Dispose();
                _gradBmp = new Bitmap(GW, GH, PixelFormat.Format32bppArgb);
            }
            FillBmp(_gradBmp, (x, y) =>
            {
                float s = (float)x / (GW - 1);
                float b = 1f - (float)y / (GH - 1);
                return FromHSB(_h, s, b);
            });
        }

        private void BuildHueBitmap()
        {
            if (_hueBmp == null)
                _hueBmp = new Bitmap(HW, GH, PixelFormat.Format32bppArgb);
            FillBmp(_hueBmp, (x, y) => FromHSB(360f * y / (GH - 1), 1f, 1f));
        }

        private static void FillBmp(Bitmap bmp, Func<int, int, Color> fn)
        {
            var bd = bmp.LockBits(new Rectangle(0, 0, bmp.Width, bmp.Height),
                             ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            int stride = bd.Stride;
            var buf = new byte[stride * bmp.Height];
            for (int y = 0; y < bmp.Height; y++)
                for (int x = 0; x < bmp.Width; x++)
                {
                    Color c = fn(x, y);
                    int i = y * stride + x * 4;
                    buf[i] = c.B; buf[i + 1] = c.G;
                    buf[i + 2] = c.R; buf[i + 3] = 255;
                }
            Marshal.Copy(buf, 0, bd.Scan0, buf.Length);
            bmp.UnlockBits(bd);
        }

        // ═════════════════════════════════════════════════════════════════
        //  PictureBox paint handlers
        // ═════════════════════════════════════════════════════════════════
        private void PaintGrad(Graphics g)
        {
            if (_gradBmp != null) g.DrawImage(_gradBmp, 0, 0);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int mx = (int)(_s * (GW - 1));
            int my = (int)((1f - _b) * (GH - 1));
            g.DrawEllipse(new Pen(Color.White, 2f), mx - 5, my - 5, 10, 10);
            g.DrawEllipse(new Pen(Color.Black, 1f), mx - 6, my - 6, 12, 12);
        }

        private void PaintHue(Graphics g)
        {
            if (_hueBmp != null) g.DrawImage(_hueBmp, 0, 0);
            int my = (int)(_h / 360f * (GH - 1));
            g.DrawLine(new Pen(Color.White, 2f), 0, my, HW - 1, my);
            g.DrawLine(Pens.Black, 0, my - 1, HW - 1, my - 1);
            g.DrawLine(Pens.Black, 0, my + 1, HW - 1, my + 1);
        }

        // ═════════════════════════════════════════════════════════════════
        //  HSB ↔ Color math
        // ═════════════════════════════════════════════════════════════════
        public static Color FromHSB(float h, float s, float b)
        {
            if (s <= 0f) { int v = (int)Math.Round(b * 255); return Color.FromArgb(v, v, v); }
            float hh = (h >= 360f ? 0f : h) / 60f;
            int i = (int)hh;
            float f = hh - i;
            float p = b * (1f - s);
            float q = b * (1f - s * f);
            float t = b * (1f - s * (1f - f));
            float r, g, bv;
            switch (i)
            {
                case 0: r = b; g = t; bv = p; break;
                case 1: r = q; g = b; bv = p; break;
                case 2: r = p; g = b; bv = t; break;
                case 3: r = p; g = q; bv = b; break;
                case 4: r = t; g = p; bv = b; break;
                default: r = b; g = p; bv = q; break;
            }
            return Color.FromArgb((int)Math.Round(r * 255), (int)Math.Round(g * 255), (int)Math.Round(bv * 255));
        }

        public static (float h, float s, float b) ToHSB(Color c)
        {
            float r = c.R / 255f, g = c.G / 255f, bv = c.B / 255f;
            float mx = Math.Max(r, Math.Max(g, bv));
            float mn = Math.Min(r, Math.Min(g, bv));
            float d = mx - mn;
            float sat = mx < 1e-6f ? 0f : d / mx;
            float hue = 0f;
            if (d > 1e-6f)
            {
                if (mx == r) hue = ((g - bv) / d) % 6f;
                else if (mx == g) hue = (bv - r) / d + 2f;
                else hue = (r - g) / d + 4f;
                hue *= 60f;
                if (hue < 0) hue += 360f;
            }
            return (hue, sat, mx);
        }

        private static float Clamp01(float v) => v < 0 ? 0 : v > 1 ? 1 : v;
        private static float ClampF(float v, float lo, float hi) => v < lo ? lo : v > hi ? hi : v;

        protected override void OnHandleDestroyed(EventArgs e)
        {
            _gradBmp?.Dispose();
            _hueBmp?.Dispose();
            base.OnHandleDestroyed(e);
        }
    }

    // =========================================================================
    //  ColorSlider  — a gradient-background track with a rounded thumb
    // =========================================================================
    public class ColorSlider : Control
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color LeftColor { get; set; } = Color.Black;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color RightColor { get; set; } = Color.White;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Maximum { get; set; } = 255;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsRainbow { get; set; } = false;

        private int _val = 0;
        private bool _drag = false;
        private const int TW = 10;   // thumb width

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Value
        {
            get => _val;
            set { int v = Math.Max(0, Math.Min(Maximum, value)); if (v != _val) { _val = v; Invalidate(); } }
        }
        public event EventHandler ValueChanged;

        public ColorSlider()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        private static GraphicsPath Rounded(Rectangle r, int radius)
        {
            int d = radius * 2;
            var p = new GraphicsPath();
            if (d > r.Width) d = r.Width;
            if (d > r.Height) d = r.Height;
            if (d <= 0) { p.AddRectangle(r); return p; }
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int trackH = Math.Min(Height - 2, 12);
            var rc = new Rectangle(TW / 2, (Height - trackH) / 2, Width - TW - 1, trackH);
            if (rc.Width < 2) return;

            int radius = trackH / 2;
            using (var path = Rounded(rc, radius))
            {
                if (IsRainbow)
                {
                    var blend = new ColorBlend(7)
                    {
                        Positions = new[] { 0f, 1 / 6f, 2 / 6f, 3 / 6f, 4 / 6f, 5 / 6f, 1f },
                        Colors = new[] { Color.Red, Color.Yellow, Color.Lime,
                                            Color.Cyan, Color.Blue, Color.Magenta, Color.Red }
                    };
                    using (var br = new LinearGradientBrush(rc, Color.Red, Color.Red, LinearGradientMode.Horizontal))
                    {
                        br.InterpolationColors = blend;
                        g.FillPath(br, path);
                    }
                }
                else if (LeftColor == RightColor)
                {
                    using (var br = new SolidBrush(LeftColor)) g.FillPath(br, path);
                }
                else
                {
                    using (var br = new LinearGradientBrush(
                        new Point(rc.Left, rc.Top), new Point(rc.Right, rc.Top), LeftColor, RightColor))
                        g.FillPath(br, path);
                }
                using (var pen = new Pen(Color.FromArgb(150, 150, 150)))
                    g.DrawPath(pen, path);
            }

            // Thumb — vertical rounded bar
            int tx = TW / 2 + (Maximum == 0 ? 0 : (int)((float)_val / Maximum * (Width - TW - 1)));
            var thumb = new Rectangle(tx - TW / 2, 0, TW, Height - 1);
            using (var path = Rounded(thumb, 3))
            {
                using (var br = new SolidBrush(Color.White)) g.FillPath(br, path);
                using (var pen = new Pen(Color.FromArgb(90, 90, 90), 1.2f)) g.DrawPath(pen, path);
            }
            using (var pen = new Pen(Color.FromArgb(120, 120, 120)))
                g.DrawLine(pen, tx, 3, tx, Height - 4);
        }

        protected override void OnMouseDown(MouseEventArgs e) { _drag = true; SetX(e.X); }
        protected override void OnMouseMove(MouseEventArgs e) { if (_drag) SetX(e.X); }
        protected override void OnMouseUp(MouseEventArgs e) => _drag = false;

        private void SetX(int x)
        {
            int v = Maximum == 0 ? 0 : (int)Math.Round((float)(x - TW / 2) / (Width - TW - 1) * Maximum);
            v = Math.Max(0, Math.Min(Maximum, v));
            if (v == _val) return;
            _val = v;
            Invalidate();
            ValueChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
