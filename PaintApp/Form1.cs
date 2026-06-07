using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace PaintApp
{

    public enum DrawingTool
    {
        Pen, Brush, Eraser, Fill, Zoom,
        Line, Rectangle, Circle, Triangle, Hexagon
    }

    public partial class Form1 : Form
    {
        private Bitmap canvas;
        private Graphics canvasGfx;
        private int canvasWidth = 800;
        private int canvasHeight = 600;


        private string currentFilePath = null;
        private bool isModified = false;

        private DrawingTool currentTool = DrawingTool.Pen;
        private Color primaryColor = Color.Black;
        private Color secondaryColor = Color.White;
        private int brushSize = 3;
        private float zoomFactor = 1.0f;

        private bool isDrawing = false;
        private Point lastPoint;
        private Point startPoint;

        private Point _cursorCanvasPt;
        private bool _cursorOnCanvas;
        private Rectangle _lastIndicatorRect;

        private bool _shapeInProgress;
        private Point _shapeEnd;
        private Color _shapeColor;

        private readonly Color canvasBackground = Color.White;

        private Button _selectedToolButton;

        private readonly List<Color?> _paletteSlots = new List<Color?>();
        private int _selectedPaletteSlot = -1;
        private readonly List<Panel> _paletteSwatchPanels = new List<Panel>();

        [Flags]
        private enum ResizeEdge { None = 0, Left = 1, Right = 2, Top = 4, Bottom = 8 }

        private readonly List<Panel> _resizeHandles = new List<Panel>();
        private bool _handlesVisible = true;
        private bool _resizing;
        private ResizeEdge _resizeDrag;
        private Point _resizeMouseStart;
        private Size _resizeCanvasStart;
        private Rectangle? _resizePreviewRect;
        private const int CanvasMargin = 14;

        private ToolTip _toolTip;

        // Floating colour picker – created in code (the WinForms designer kept
        // dropping it because it can't serialize the custom control).
        private ColorPickerPanel colorPickerPanel1;

        public Form1()
        {
            InitializeComponent();
            CreateColorPicker();
            InitializeEvents();
            SetupToolIcons();
            BuildPalette();
            CreateResizeHandles();
            CreateBlankCanvas(canvasWidth, canvasHeight);
            colorPickerPanel1.SetColor(primaryColor);

            colorPickerPanel1.SizeChanged += (s, e) =>
            {
                if (colorPickerPanel1.IsExpanded) KeepPickerOnScreen();
                else PositionColorPicker();
            };
            panelMain.Resize += (s, e) => { CenterCanvas(); };
            panelLeft.SizeChanged += (s, e) => LayoutLeftPanel();

            UpdateTitle();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LayoutLeftPanel();
            CenterCanvas();
            PositionColorPicker();
            colorPickerPanel1.Visible = true;
            colorPickerPanel1.BringToFront();
        }

        private void LayoutLeftPanel()
        {
            int w = panelLeft.ClientSize.Width;
            int h = panelLeft.ClientSize.Height;
            if (h <= 0) return;

            int rowY = h - 26;
            btnSizeDown.SetBounds(3, rowY, 16, 18);
            lblBrushSizeValue.SetBounds(21, rowY, w - 24 - 18, 18);
            txtBrushSizeInput.SetBounds(21, rowY, w - 24 - 18, 18);
            btnSizeUp.SetBounds(w - 19, rowY, 16, 18);

            lblSizeTitle.SetBounds(2, rowY - 16, w - 4, 14);

            int cd = 26;
            int over = 13;
            int dispBottom = rowY - 18;
            int blockW = cd + over;
            int blockLeft = Math.Max(6, (w - blockW) / 2);
            panelPrimary.SetBounds(blockLeft, dispBottom - cd - over, cd, cd);
            panelSecondary.SetBounds(blockLeft + over, dispBottom - cd, cd, cd);
            panelSecondary.BringToFront();
            panelPrimary.BringToFront();
        }

        private void CenterCanvas()
        {
            if (pictureBoxCanvas == null) return;

            int availW = panelMain.ClientSize.Width;
            int availH = panelMain.ClientSize.Height;

            int x = Math.Max(CanvasMargin, (availW - pictureBoxCanvas.Width) / 2);
            int y = Math.Max(CanvasMargin, (availH - pictureBoxCanvas.Height) / 2);

            panelMain.AutoScrollPosition = new Point(0, 0);
            pictureBoxCanvas.Location = new Point(x, y);
            UpdateResizeHandles();
        }

        // Create the floating colour picker in code and add it to the form.
        private void CreateColorPicker()
        {
            colorPickerPanel1 = new ColorPickerPanel
            {
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                TabStop = false
            };
            Controls.Add(colorPickerPanel1);
            colorPickerPanel1.BringToFront();
        }

        private void PositionColorPicker()
        {
            const int margin = 12;
            int x = ClientSize.Width - colorPickerPanel1.Width - margin;
            int y = panelMain.Bottom - colorPickerPanel1.Height - margin;
            colorPickerPanel1.Location = new Point(
                Math.Max(panelLeft.Right + margin, x),
                Math.Max(panelMain.Top + margin, y));
            colorPickerPanel1.BringToFront();
        }

        private void KeepPickerOnScreen()
        {
            const int margin = 8;
            int maxY = panelMain.Bottom - colorPickerPanel1.Height - margin;
            int minY = panelMain.Top + margin;
            int maxX = ClientSize.Width - colorPickerPanel1.Width - margin;
            int minX = panelLeft.Right + margin;

            int x = Math.Min(Math.Max(colorPickerPanel1.Left, minX), Math.Max(minX, maxX));
            int y = Math.Min(Math.Max(colorPickerPanel1.Top, minY), Math.Max(minY, maxY));
            colorPickerPanel1.Location = new Point(x, y);
            colorPickerPanel1.BringToFront();
        }

        private void InitializeEvents()
        {
            _toolTip = new ToolTip { AutoPopDelay = 5000, InitialDelay = 400 };

            btnTool_Pen.Tag = DrawingTool.Pen;
            btnTool_Brush.Tag = DrawingTool.Brush;
            btnTool_Eraser.Tag = DrawingTool.Eraser;
            btnTool_Fill.Tag = DrawingTool.Fill;
            btnTool_Zoom.Tag = DrawingTool.Zoom;
            btnTool_Line.Tag = DrawingTool.Line;
            btnTool_Rect.Tag = DrawingTool.Rectangle;
            btnTool_Ellip.Tag = DrawingTool.Circle;
            btnTool_Tri.Tag = DrawingTool.Triangle;
            btnTool_Hex.Tag = DrawingTool.Hexagon;

            _toolTip.SetToolTip(btnTool_Pen, "Pencil – freehand thin line");
            _toolTip.SetToolTip(btnTool_Brush, "Brush – freehand thick stroke");
            _toolTip.SetToolTip(btnTool_Eraser, "Eraser – paint with background colour");
            _toolTip.SetToolTip(btnTool_Fill, "Fill – flood-fill a region");
            _toolTip.SetToolTip(btnTool_Zoom, "Zoom – left-click: in   right-click: out");
            _toolTip.SetToolTip(btnTool_Line, "Line – straight line");
            _toolTip.SetToolTip(btnTool_Rect, "Rectangle");
            _toolTip.SetToolTip(btnTool_Ellip, "Ellipse / Circle");
            _toolTip.SetToolTip(btnTool_Tri, "Triangle");
            _toolTip.SetToolTip(btnTool_Hex, "Hexagon");
            _toolTip.SetToolTip(panelPrimary, "Primary colour (left-click to draw)");
            _toolTip.SetToolTip(panelSecondary, "Secondary colour (right-click) – click to change");
            _toolTip.SetToolTip(btnSetPalette, "Save current primary colour to selected slot");
            _toolTip.SetToolTip(btnPaletteAdd, "Add palette slot");
            _toolTip.SetToolTip(btnPaletteRemove, "Remove last palette slot");
            _toolTip.SetToolTip(lblBrushSizeValue, "Click to type a size directly");

            colorPickerPanel1.ColorChanged += ColorPickerPanel_ColorChanged;

            SelectTool(btnTool_Pen, DrawingTool.Pen);
        }

        private void ToolButton_Click(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is DrawingTool tool)
                SelectTool(btn, tool);
        }

        private Button[] AllToolButtons() => new[]
        {
            btnTool_Pen, btnTool_Brush, btnTool_Eraser,
            btnTool_Fill, btnTool_Zoom, btnTool_Line,
            btnTool_Rect, btnTool_Ellip, btnTool_Tri, btnTool_Hex
        };

        private void SetupToolIcons()
        {
            foreach (var btn in AllToolButtons())
            {
                if (btn.Tag is DrawingTool tool)
                {
                    btn.Image = MakeToolIcon(tool, 20);
                    btn.Text = "";
                    btn.ImageAlign = ContentAlignment.MiddleCenter;
                }
            }
        }

        private static Bitmap MakeToolIcon(DrawingTool tool, int s)
        {
            var bmp = new Bitmap(s, s, PixelFormat.Format32bppArgb);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                DrawToolGlyph(g, tool, s);
            }
            return bmp;
        }

        private static void DrawToolGlyph(Graphics g, DrawingTool tool, int s)
        {
            Color ink = Color.FromArgb(55, 55, 60);
            float m = s * 0.16f;
            using (var pen = new Pen(ink, Math.Max(1.4f, s * 0.09f))
            { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
            using (var thick = new Pen(ink, Math.Max(1.8f, s * 0.13f))
            { StartCap = LineCap.Round, EndCap = LineCap.Round })
            using (var fill = new SolidBrush(ink))
            {
                switch (tool)
                {
                    case DrawingTool.Pen:
                        {
                            var tip = new PointF(m, s - m);
                            var top = new PointF(s - m * 1.3f, m * 1.3f);
                            g.DrawLine(thick, tip, top);
                            g.FillPolygon(fill, new[]
                            {
                            new PointF(m * 0.6f, s - m * 0.6f),
                            new PointF(m + s * 0.16f, s - m),
                            new PointF(m, s - m - s * 0.16f)
                        });
                            break;
                        }
                    case DrawingTool.Brush:
                        g.DrawLine(thick, new PointF(s - m, m), new PointF(s * 0.46f, s * 0.54f));
                        g.FillEllipse(fill, m, s * 0.5f, s * 0.34f, s * 0.36f);
                        break;
                    case DrawingTool.Eraser:
                        {
                            var st = g.Save();
                            g.TranslateTransform(s / 2f, s / 2f);
                            g.RotateTransform(-22);
                            g.DrawRectangle(pen, -s * 0.30f, -s * 0.16f, s * 0.60f, s * 0.32f);
                            g.DrawLine(pen, -s * 0.30f, 0, s * 0.30f, 0);
                            g.Restore(st);
                            break;
                        }
                    case DrawingTool.Fill:
                        {
                            var st = g.Save();
                            g.TranslateTransform(s * 0.46f, s * 0.50f);
                            g.RotateTransform(-18);
                            g.DrawPolygon(pen, new[]
                            {
                            new PointF(-s * 0.22f, -s * 0.20f),
                            new PointF(s * 0.20f, -s * 0.20f),
                            new PointF(s * 0.14f, s * 0.20f),
                            new PointF(-s * 0.16f, s * 0.20f)
                        });
                            g.DrawArc(pen, -s * 0.04f, -s * 0.34f, s * 0.26f, s * 0.22f, 160, 200);
                            g.Restore(st);
                            g.FillEllipse(fill, s * 0.66f, s * 0.52f, s * 0.13f, s * 0.18f);
                            break;
                        }
                    case DrawingTool.Zoom:
                        g.DrawEllipse(pen, s * 0.18f, s * 0.18f, s * 0.42f, s * 0.42f);
                        g.DrawLine(thick, s * 0.56f, s * 0.56f, s * 0.84f, s * 0.84f);
                        break;
                    case DrawingTool.Line:
                        g.DrawLine(pen, m, s - m, s - m, m);
                        break;
                    case DrawingTool.Rectangle:
                        g.DrawRectangle(pen, m, s * 0.27f, s - 2 * m, s * 0.46f);
                        break;
                    case DrawingTool.Circle:
                        g.DrawEllipse(pen, m, s * 0.24f, s - 2 * m, s * 0.52f);
                        break;
                    case DrawingTool.Triangle:
                        g.DrawPolygon(pen, new[]
                        {
                            new PointF(s / 2f, m),
                            new PointF(s - m, s - m),
                            new PointF(m, s - m)
                        });
                        break;
                    case DrawingTool.Hexagon:
                        {
                            var hp = new PointF[6];
                            float cx = s / 2f, cy = s / 2f, rad = s * 0.36f;
                            for (int i = 0; i < 6; i++)
                            {
                                double a = Math.PI / 180.0 * (60.0 * i - 30.0);
                                hp[i] = new PointF(cx + (float)(rad * Math.Cos(a)),
                                                   cy + (float)(rad * Math.Sin(a)));
                            }
                            g.DrawPolygon(pen, hp);
                            break;
                        }
                }
            }
        }

        private void SelectTool(Button btn, DrawingTool tool)
        {
            isDrawing = false;
            if (_selectedToolButton != null)
                _selectedToolButton.BackColor = SystemColors.ButtonFace;

            currentTool = tool;
            _selectedToolButton = btn;
            btn.BackColor = SystemColors.ActiveCaption;

            switch (tool)
            {
                case DrawingTool.Fill: pictureBoxCanvas.Cursor = Cursors.Hand; break;
                case DrawingTool.Eraser: pictureBoxCanvas.Cursor = Cursors.Default; break;
                default: pictureBoxCanvas.Cursor = Cursors.Cross; break;
            }
            RefreshStatusBar(Point.Empty, false);
        }

        private void ColorPickerPanel_ColorChanged(object sender, Color c)
        {
            primaryColor = c;
            panelPrimary.BackColor = primaryColor;
        }

        private void PanelPrimary_Click(object sender, EventArgs e)
        {
            colorPickerPanel1.BringToFront();
        }

        private void PanelSecondary_Click(object sender, EventArgs e)
        {
            using (var cd = new ColorDialog { FullOpen = true, Color = secondaryColor })
            {
                if (cd.ShowDialog(this) == DialogResult.OK)
                {
                    secondaryColor = cd.Color;
                    SyncColorPanels();
                }
            }
        }

        private void SyncColorPanels()
        {
            panelPrimary.BackColor = primaryColor;
            panelSecondary.BackColor = secondaryColor;
            if (colorPickerPanel1.CurrentColor != primaryColor)
                colorPickerPanel1.SetColor(primaryColor);
        }

        private void LblBrushSizeValue_Click(object sender, EventArgs e)
        {
            txtBrushSizeInput.Text = brushSize.ToString();
            txtBrushSizeInput.Visible = true;
            lblBrushSizeValue.Visible = false;
            txtBrushSizeInput.Focus();
            txtBrushSizeInput.SelectAll();
        }

        private void TxtBrushSizeInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                CommitBrushSize();
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                txtBrushSizeInput.Visible = false;
                lblBrushSizeValue.Visible = true;
            }
        }

        private void TxtBrushSizeInput_Leave(object sender, EventArgs e)
        {
            CommitBrushSize();
        }

        private void CommitBrushSize()
        {
            if (int.TryParse(txtBrushSizeInput.Text, out int v))
                brushSize = Math.Max(1, Math.Min(60, v));
            lblBrushSizeValue.Text = brushSize.ToString();
            txtBrushSizeInput.Visible = false;
            lblBrushSizeValue.Visible = true;
        }

        private void BtnSizeDown_Click(object sender, EventArgs e)
        {
            brushSize = Math.Max(1, brushSize - 1);
            lblBrushSizeValue.Text = brushSize.ToString();
        }

        private void BtnSizeUp_Click(object sender, EventArgs e)
        {
            brushSize = Math.Min(60, brushSize + 1);
            lblBrushSizeValue.Text = brushSize.ToString();
        }

        private void BuildPalette()
        {
            for (int i = 0; i < 8; i++) _paletteSlots.Add(null);
            RebuildPaletteUI();
        }

        private void RebuildPaletteUI()
        {
            foreach (var p in _paletteSwatchPanels) panelBottom.Controls.Remove(p);
            _paletteSwatchPanels.Clear();

            const int SW = 22, SH = 22, PAD = 5;
            int StartX = btnPaletteAdd.Right + 12;
            int Row0Y = btnPaletteAdd.Top;
            int Row1Y = Row0Y + SH + 3;

            int columns = Math.Max(1, (_paletteSlots.Count + 1) / 2);

            for (int i = 0; i < _paletteSlots.Count; i++)
            {
                bool sel = (i == _selectedPaletteSlot);
                int row = i / columns;
                int col = i % columns;
                var sw = new Panel
                {
                    BackColor = _paletteSlots[i] ?? Color.LightGray,
                    BorderStyle = sel ? BorderStyle.Fixed3D : BorderStyle.FixedSingle,
                    Size = new Size(SW, SH),
                    Location = new Point(StartX + col * (SW + PAD), row == 0 ? Row0Y : Row1Y),
                    Cursor = Cursors.Hand,
                    Tag = i
                };
                sw.MouseDown += PaletteSwatch_MouseDown;

                string tip = _paletteSlots[i].HasValue
                    ? "Left-click → primary   Right-click → secondary   Ctrl+click → select to overwrite"
                    : "Empty slot – click to select, then press Set";
                _toolTip.SetToolTip(sw, tip);

                _paletteSwatchPanels.Add(sw);
                panelBottom.Controls.Add(sw);
            }
        }

        private void PaletteSwatch_MouseDown(object sender, MouseEventArgs e)
        {
            if (!(sender is Panel sw)) return;
            int idx = (int)sw.Tag;

            if (e.Button == MouseButtons.Left)
            {
                if ((Control.ModifierKeys & Keys.Control) == Keys.Control)
                {
                    _selectedPaletteSlot = (_selectedPaletteSlot == idx) ? -1 : idx;
                    RebuildPaletteUI();
                }
                else if (_paletteSlots[idx].HasValue)
                {
                    primaryColor = _paletteSlots[idx].Value;
                    SyncColorPanels();
                }
                else
                {
                    _selectedPaletteSlot = (_selectedPaletteSlot == idx) ? -1 : idx;
                    RebuildPaletteUI();
                }
            }
            else if (e.Button == MouseButtons.Right && _paletteSlots[idx].HasValue)
            {
                secondaryColor = _paletteSlots[idx].Value;
                SyncColorPanels();
            }
        }

        private void BtnSetPalette_Click(object sender, EventArgs e)
        {
            if (_selectedPaletteSlot < 0 || _selectedPaletteSlot >= _paletteSlots.Count)
            {
                _selectedPaletteSlot = _paletteSlots.IndexOf(null);
                if (_selectedPaletteSlot < 0) _selectedPaletteSlot = 0;
            }
            _paletteSlots[_selectedPaletteSlot] = primaryColor;

            int start = (_selectedPaletteSlot + 1) % _paletteSlots.Count;
            int next = _paletteSlots.IndexOf(null, start);
            if (next < 0 && start > 0) next = _paletteSlots.IndexOf(null, 0);
            _selectedPaletteSlot = next;

            RebuildPaletteUI();
        }

        private void BtnPaletteAdd_Click(object sender, EventArgs e)
        {
            if (_paletteSlots.Count >= 24) return;
            _paletteSlots.Add(null);
            RebuildPaletteUI();
        }

        private void BtnPaletteRemove_Click(object sender, EventArgs e)
        {
            if (_paletteSlots.Count <= 1) return;
            _paletteSlots.RemoveAt(_paletteSlots.Count - 1);
            if (_selectedPaletteSlot >= _paletteSlots.Count)
                _selectedPaletteSlot = _paletteSlots.Count - 1;
            RebuildPaletteUI();
        }

        private void CreateResizeHandles()
        {
            AddHandle(ResizeEdge.Left, Cursors.SizeWE);
            AddHandle(ResizeEdge.Right, Cursors.SizeWE);
            AddHandle(ResizeEdge.Top, Cursors.SizeNS);
            AddHandle(ResizeEdge.Bottom, Cursors.SizeNS);
            AddHandle(ResizeEdge.Left | ResizeEdge.Top, Cursors.SizeNWSE);
            AddHandle(ResizeEdge.Right | ResizeEdge.Top, Cursors.SizeNESW);
            AddHandle(ResizeEdge.Left | ResizeEdge.Bottom, Cursors.SizeNESW);
            AddHandle(ResizeEdge.Right | ResizeEdge.Bottom, Cursors.SizeNWSE);

            panelMain.Paint += PanelMain_Paint;
        }

        private void AddHandle(ResizeEdge edge, Cursor cursor)
        {
            bool corner = (edge == (ResizeEdge.Left | ResizeEdge.Top))
                       || (edge == (ResizeEdge.Right | ResizeEdge.Top))
                       || (edge == (ResizeEdge.Left | ResizeEdge.Bottom))
                       || (edge == (ResizeEdge.Right | ResizeEdge.Bottom));
            var h = new Panel
            {
                Cursor = cursor,
                BackColor = corner ? Color.CornflowerBlue : Color.FromArgb(100, 120, 140),
                Tag = edge
            };
            h.MouseDown += ResizeHandle_MouseDown;
            h.MouseMove += ResizeHandle_MouseMove;
            h.MouseUp += ResizeHandle_MouseUp;
            panelMain.Controls.Add(h);
            h.BringToFront();
            _resizeHandles.Add(h);
        }

        private void UpdateResizeHandles()
        {
            if (_resizeHandles.Count == 0) return;
            int x = pictureBoxCanvas.Left, y = pictureBoxCanvas.Top;
            int w = pictureBoxCanvas.Width, h = pictureBoxCanvas.Height;
            const int t = 6;   // edge thickness
            const int c = 12;  // corner size

            foreach (var hp in _resizeHandles)
            {
                hp.Visible = _handlesVisible;
                switch ((ResizeEdge)hp.Tag)
                {
                    case ResizeEdge.Left: hp.SetBounds(x - t, y, t, h); break;
                    case ResizeEdge.Right: hp.SetBounds(x + w, y, t, h); break;
                    case ResizeEdge.Top: hp.SetBounds(x, y - t, w, t); break;
                    case ResizeEdge.Bottom: hp.SetBounds(x, y + h, w, t); break;
                    case ResizeEdge.Left | ResizeEdge.Top: hp.SetBounds(x - c, y - c, c, c); break;
                    case ResizeEdge.Right | ResizeEdge.Top: hp.SetBounds(x + w, y - c, c, c); break;
                    case ResizeEdge.Left | ResizeEdge.Bottom: hp.SetBounds(x - c, y + h, c, c); break;
                    case ResizeEdge.Right | ResizeEdge.Bottom: hp.SetBounds(x + w, y + h, c, c); break;
                }
                if (_handlesVisible) hp.BringToFront();
            }
        }

        private void ResizeHandle_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            var h = (Panel)sender;
            _resizeMouseStart = panelMain.PointToClient(h.PointToScreen(e.Location));
            _resizeCanvasStart = new Size(canvasWidth, canvasHeight);
            _resizing = true;
            _resizeDrag = (ResizeEdge)h.Tag;
            h.Capture = true;
        }

        private void ResizeHandle_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_resizing) return;
            var h = (Panel)sender;
            var cur = panelMain.PointToClient(h.PointToScreen(e.Location));
            int dx = cur.X - _resizeMouseStart.X;
            int dy = cur.Y - _resizeMouseStart.Y;

            int extraLeft = _resizeDrag.HasFlag(ResizeEdge.Left) ? -dx : 0;
            int extraRight = _resizeDrag.HasFlag(ResizeEdge.Right) ? dx : 0;
            int extraTop = _resizeDrag.HasFlag(ResizeEdge.Top) ? -dy : 0;
            int extraBottom = _resizeDrag.HasFlag(ResizeEdge.Bottom) ? dy : 0;

            int minPx = (int)Math.Ceiling(zoomFactor);
            int baseW = pictureBoxCanvas.Width, baseH = pictureBoxCanvas.Height;
            int newW = Math.Max(minPx, baseW + extraLeft + extraRight);
            int newH = Math.Max(minPx, baseH + extraTop + extraBottom);

            int left = pictureBoxCanvas.Left - (newW - baseW) * (extraLeft != 0 ? 1 : 0);
            int top = pictureBoxCanvas.Top - (newH - baseH) * (extraTop != 0 ? 1 : 0);

            _resizePreviewRect = new Rectangle(left, top, newW, newH);
            panelMain.Invalidate();
        }

        private void ResizeHandle_MouseUp(object sender, MouseEventArgs e)
        {
            if (!_resizing) return;
            _resizing = false;
            ((Panel)sender).Capture = false;

            if (_resizePreviewRect.HasValue)
            {
                int nw = Math.Max(1, (int)Math.Round(_resizePreviewRect.Value.Width / zoomFactor));
                int nh = Math.Max(1, (int)Math.Round(_resizePreviewRect.Value.Height / zoomFactor));

                int offX = _resizeDrag.HasFlag(ResizeEdge.Left) ? Math.Max(0, nw - canvasWidth) : 0;
                int offY = _resizeDrag.HasFlag(ResizeEdge.Top) ? Math.Max(0, nh - canvasHeight) : 0;

                _resizePreviewRect = null;
                panelMain.Invalidate();
                if (nw != canvasWidth || nh != canvasHeight)
                    CommitCanvasResize(nw, nh, offX, offY);
            }
        }

        private void CommitCanvasResize(int nw, int nh) => CommitCanvasResize(nw, nh, 0, 0);

        private void CommitCanvasResize(int nw, int nh, int offsetX, int offsetY)
        {
            var nb = new Bitmap(nw, nh, PixelFormat.Format32bppArgb);
            using (var g = Graphics.FromImage(nb))
            {
                g.Clear(canvasBackground);
                g.DrawImage(canvas, offsetX, offsetY);
            }
            canvasGfx?.Dispose();
            canvas?.Dispose();
            canvas = nb;
            canvasWidth = nw;
            canvasHeight = nh;
            canvasGfx = Graphics.FromImage(canvas);
            canvasGfx.SmoothingMode = SmoothingMode.AntiAlias;
            isModified = true;
            SyncPictureBoxSize();
            UpdateTitle();
        }

        private void PanelMain_Paint(object sender, PaintEventArgs e)
        {
            if (!_resizePreviewRect.HasValue) return;
            using (var pen = new Pen(Color.DodgerBlue, 2) { DashStyle = DashStyle.Dash })
                e.Graphics.DrawRectangle(pen, _resizePreviewRect.Value);
        }

        private void resizeHandlesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _handlesVisible = resizeHandlesToolStripMenuItem.Checked;
            UpdateResizeHandles();
        }

        private void CreateBlankCanvas(int w, int h)
        {
            canvasWidth = w;
            canvasHeight = h;

            canvasGfx?.Dispose();
            canvas?.Dispose();

            canvas = new Bitmap(w, h, PixelFormat.Format32bppArgb);
            canvasGfx = Graphics.FromImage(canvas);
            canvasGfx.SmoothingMode = SmoothingMode.AntiAlias;
            canvasGfx.Clear(canvasBackground);

            SyncPictureBoxSize();
        }

        private void SyncPictureBoxSize()
        {
            pictureBoxCanvas.Size = new Size(
                (int)(canvasWidth * zoomFactor),
                (int)(canvasHeight * zoomFactor));
            pictureBoxCanvas.Invalidate();
            CenterCanvas();
            RefreshStatusBar(Point.Empty, false);
        }

        private void pictureBoxCanvas_Paint(object sender, PaintEventArgs e)
        {
            if (canvas == null) return;
            e.Graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.Half;
            e.Graphics.DrawImage(canvas, 0, 0, pictureBoxCanvas.Width, pictureBoxCanvas.Height);

            if (_shapeInProgress)
            {
                var st = e.Graphics.Save();
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.ScaleTransform(zoomFactor, zoomFactor);
                RenderShape(e.Graphics, startPoint, _shapeEnd, _shapeColor);
                e.Graphics.Restore(st);
            }

            DrawRadiusIndicator(e.Graphics);
        }

        private void DrawRadiusIndicator(Graphics g)
        {
            if (!_cursorOnCanvas || !ToolHasRadius(currentTool)) return;

            float d = Math.Max(2f, brushSize * zoomFactor);
            float cx = (_cursorCanvasPt.X + 0.5f) * zoomFactor;
            float cy = (_cursorCanvasPt.Y + 0.5f) * zoomFactor;
            var rect = new RectangleF(cx - d / 2f, cy - d / 2f, d, d);

            var prev = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            bool square = currentTool == DrawingTool.Eraser;

            using (var white = new Pen(Color.White, 1.4f))
            using (var black = new Pen(Color.Black, 1f) { DashStyle = DashStyle.Dash })
            {
                if (square)
                {
                    g.DrawRectangle(white, rect.X, rect.Y, rect.Width, rect.Height);
                    g.DrawRectangle(black, rect.X, rect.Y, rect.Width, rect.Height);
                }
                else
                {
                    g.DrawEllipse(white, rect);
                    g.DrawEllipse(black, rect);
                }
            }
            g.SmoothingMode = prev;
        }

        private void pictureBoxCanvas_MouseDown(object sender, MouseEventArgs e)
        {
            if (currentTool == DrawingTool.Zoom)
            {
                float target = e.Button == MouseButtons.Left
                    ? Math.Min(zoomFactor * 2f, 8f)
                    : Math.Max(zoomFactor / 2f, 0.125f);
                if (target != zoomFactor) ZoomAtPoint(e.Location, target);
                return;
            }

            if (currentTool == DrawingTool.Fill)
            {
                Color fillColor = e.Button == MouseButtons.Left ? primaryColor : secondaryColor;
                FloodFill(ClampToCanvas(RawCanvasPoint(e.Location)), fillColor);
                isModified = true;
                UpdateTitle();
                return;
            }

            Point pt = RawCanvasPoint(e.Location);
            startPoint = pt;
            lastPoint = pt;
            isDrawing = true;
            pictureBoxCanvas.Capture = true;

            switch (currentTool)
            {
                case DrawingTool.Line:
                case DrawingTool.Rectangle:
                case DrawingTool.Circle:
                case DrawingTool.Triangle:
                case DrawingTool.Hexagon:
                    _shapeColor = e.Button == MouseButtons.Left ? primaryColor : secondaryColor;
                    _shapeEnd = pt;
                    _shapeInProgress = true;
                    break;

                case DrawingTool.Pen:
                case DrawingTool.Brush:
                case DrawingTool.Eraser:
                    ApplyStroke(pt, pt, e.Button);
                    pictureBoxCanvas.Invalidate(DirtyRect(pt, pt));
                    isModified = true;
                    break;
            }
        }

        private void pictureBoxCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            Point pt = RawCanvasPoint(e.Location);
            RefreshStatusBar(ClampToCanvas(pt), true);

            _cursorCanvasPt = pt;
            _cursorOnCanvas = true;

            if (!isDrawing)
            {
                if (ToolHasRadius(currentTool))
                {
                    Rectangle nr = IndicatorDirtyRect(pt);
                    pictureBoxCanvas.Invalidate(Rectangle.Union(_lastIndicatorRect, nr));
                    _lastIndicatorRect = nr;
                }
                return;
            }

            switch (currentTool)
            {
                case DrawingTool.Pen:
                case DrawingTool.Brush:
                case DrawingTool.Eraser:
                    ApplyStroke(lastPoint, pt, e.Button);
                    Rectangle inv = DirtyRect(lastPoint, pt);
                    lastPoint = pt;
                    pictureBoxCanvas.Invalidate(inv);
                    isModified = true;
                    break;

                case DrawingTool.Line:
                case DrawingTool.Rectangle:
                case DrawingTool.Circle:
                case DrawingTool.Triangle:
                case DrawingTool.Hexagon:
                    Rectangle oldR = DirtyRect(startPoint, _shapeEnd);
                    _shapeEnd = pt;
                    Rectangle newR = DirtyRect(startPoint, pt);
                    pictureBoxCanvas.Invalidate(Rectangle.Union(oldR, newR));
                    break;
            }
        }

        private void pictureBoxCanvas_MouseUp(object sender, MouseEventArgs e)
        {
            if (!isDrawing) return;
            isDrawing = false;
            pictureBoxCanvas.Capture = false;

            if (_shapeInProgress)
            {
                Point pt = RawCanvasPoint(e.Location);
                using (Graphics g = Graphics.FromImage(canvas))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    RenderShape(g, startPoint, pt, _shapeColor);
                }
                _shapeInProgress = false;
                isModified = true;
                pictureBoxCanvas.Invalidate();
            }
            UpdateTitle();
        }

        private void pictureBoxCanvas_MouseLeave(object sender, EventArgs e)
        {
            if (!isDrawing)
            {
                _cursorOnCanvas = false;
                pictureBoxCanvas.Invalidate(_lastIndicatorRect);
                RefreshStatusBar(Point.Empty, false);
            }
        }

        private static bool ToolHasRadius(DrawingTool t) =>
            t == DrawingTool.Pen || t == DrawingTool.Brush || t == DrawingTool.Eraser;

        private Point RawCanvasPoint(Point screen) =>
            new Point((int)Math.Floor(screen.X / zoomFactor),
                      (int)Math.Floor(screen.Y / zoomFactor));

        private Point ClampToCanvas(Point p) =>
            new Point(Clamp(p.X, 0, canvasWidth - 1), Clamp(p.Y, 0, canvasHeight - 1));

        private Rectangle DirtyRect(Point a, Point b)
        {
            int pad = brushSize + 3;
            int minX = Math.Min(a.X, b.X) - pad, minY = Math.Min(a.Y, b.Y) - pad;
            int maxX = Math.Max(a.X, b.X) + pad, maxY = Math.Max(a.Y, b.Y) + pad;
            int x = (int)(minX * zoomFactor) - 1;
            int y = (int)(minY * zoomFactor) - 1;
            int w = (int)Math.Ceiling((maxX - minX) * zoomFactor) + 2;
            int h = (int)Math.Ceiling((maxY - minY) * zoomFactor) + 2;
            return new Rectangle(x, y, w, h);
        }

        private Rectangle IndicatorDirtyRect(Point c)
        {
            float d = Math.Max(2f, brushSize * zoomFactor);
            const int pad = 3;
            int x = (int)((c.X + 0.5f) * zoomFactor - d / 2f) - pad;
            int y = (int)((c.Y + 0.5f) * zoomFactor - d / 2f) - pad;
            int s = (int)d + pad * 2;
            return new Rectangle(x, y, s, s);
        }


        private void ZoomAtPoint(Point mouseInPic, float newZoom)
        {
            float cpx = mouseInPic.X / zoomFactor;
            float cpy = mouseInPic.Y / zoomFactor;
            int vx = pictureBoxCanvas.Left + mouseInPic.X;
            int vy = pictureBoxCanvas.Top + mouseInPic.Y;

            zoomFactor = newZoom;
            pictureBoxCanvas.Size = new Size(
                (int)(canvasWidth * zoomFactor), (int)(canvasHeight * zoomFactor));

            panelMain.AutoScrollPosition = new Point(0, 0);
            int vpW = panelMain.ClientSize.Width, vpH = panelMain.ClientSize.Height;
            int newW = pictureBoxCanvas.Width, newH = pictureBoxCanvas.Height;

            bool scrollX = newW + 2 * CanvasMargin > vpW;
            bool scrollY = newH + 2 * CanvasMargin > vpH;
            int baseX = scrollX ? CanvasMargin : Math.Max(CanvasMargin, (vpW - newW) / 2);
            int baseY = scrollY ? CanvasMargin : Math.Max(CanvasMargin, (vpH - newH) / 2);
            pictureBoxCanvas.Location = new Point(baseX, baseY);

            int deltaX = scrollX ? (int)(baseX + cpx * zoomFactor - vx) : 0;
            int deltaY = scrollY ? (int)(baseY + cpy * zoomFactor - vy) : 0;
            deltaX = Math.Max(0, Math.Min(deltaX, Math.Max(0, pictureBoxCanvas.Right - vpW)));
            deltaY = Math.Max(0, Math.Min(deltaY, Math.Max(0, pictureBoxCanvas.Bottom - vpH)));
            if (deltaX != 0 || deltaY != 0)
                panelMain.AutoScrollPosition = new Point(deltaX, deltaY);

            UpdateResizeHandles();
            pictureBoxCanvas.Invalidate();
            RefreshStatusBar(Point.Empty, false);
        }

        private void ApplyStroke(Point from, Point to, MouseButtons btn)
        {

            if (currentTool == DrawingTool.Eraser)
            {
                StampSquareLine(from, to, brushSize, canvasBackground);
                return;
            }

            Color strokeColor = btn == MouseButtons.Left ? primaryColor : secondaryColor;
            using (var pen = new Pen(strokeColor, brushSize)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            })
            {
                canvasGfx.DrawLine(pen, from, to);
            }
        }

        private void StampSquareLine(Point a, Point b, int size, Color color)
        {
            if (size < 1) size = 1;
            float half = size / 2f;
            var prev = canvasGfx.SmoothingMode;
            canvasGfx.SmoothingMode = SmoothingMode.None;
            using (var br = new SolidBrush(color))
            {
                int dx = b.X - a.X, dy = b.Y - a.Y;
                int steps = Math.Max(Math.Abs(dx), Math.Abs(dy));
                if (steps == 0)
                {
                    canvasGfx.FillRectangle(br, a.X - half, a.Y - half, size, size);
                }
                else
                {
                    for (int i = 0; i <= steps; i++)
                    {
                        float x = a.X + (float)dx * i / steps;
                        float y = a.Y + (float)dy * i / steps;
                        canvasGfx.FillRectangle(br, x - half, y - half, size, size);
                    }
                }
            }
            canvasGfx.SmoothingMode = prev;
        }

        private void RenderShape(Graphics g, Point a, Point b, Color color)
        {
            Rectangle rect = MakeRect(a, b);
            using (var pen = new Pen(color, brushSize) { LineJoin = LineJoin.Round })
            {
                switch (currentTool)
                {
                    case DrawingTool.Line:
                        g.DrawLine(pen, a, b);
                        break;
                    case DrawingTool.Rectangle:
                        if (rect.Width > 0 && rect.Height > 0)
                            g.DrawRectangle(pen, rect);
                        break;
                    case DrawingTool.Circle:
                        if (rect.Width > 0 && rect.Height > 0)
                            g.DrawEllipse(pen, rect);
                        break;
                    case DrawingTool.Triangle:
                        if (rect.Width > 1 && rect.Height > 1)
                            g.DrawPolygon(pen, TrianglePts(rect));
                        break;
                    case DrawingTool.Hexagon:
                        if (rect.Width > 1 && rect.Height > 1)
                            g.DrawPolygon(pen, HexagonPts(rect));
                        break;
                }
            }
        }

        private static Rectangle MakeRect(Point a, Point b) =>
            new Rectangle(Math.Min(a.X, b.X), Math.Min(a.Y, b.Y),
                          Math.Abs(b.X - a.X), Math.Abs(b.Y - a.Y));

        private static PointF[] TrianglePts(Rectangle r) => new PointF[]
        {
            new PointF(r.Left + r.Width / 2f, r.Top),
            new PointF(r.Right,               r.Bottom),
            new PointF(r.Left,                r.Bottom)
        };

        private static PointF[] HexagonPts(Rectangle r)
        {
            float cx = r.Left + r.Width / 2f, cy = r.Top + r.Height / 2f;
            float rx = r.Width / 2f, ry = r.Height / 2f;
            var pts = new PointF[6];
            for (int i = 0; i < 6; i++)
            {
                double a = Math.PI / 180.0 * (60.0 * i - 30.0);
                pts[i] = new PointF(cx + (float)(rx * Math.Cos(a)),
                                    cy + (float)(ry * Math.Sin(a)));
            }
            return pts;
        }

        private void FloodFill(Point start, Color replacement)
        {
            int sx = Clamp(start.X, 0, canvasWidth - 1);
            int sy = Clamp(start.Y, 0, canvasHeight - 1);
            int w = canvasWidth, h = canvasHeight;
            canvasGfx?.Dispose();

            var data = canvas.LockBits(new Rectangle(0, 0, w, h),
                ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
            try
            {
                int stride = data.Stride;
                var buf = new int[w * h];
                for (int y = 0; y < h; y++)
                    Marshal.Copy(new IntPtr(data.Scan0.ToInt64() + y * stride),
                                 buf, y * w, w);

                int target = buf[sy * w + sx];
                int repl = replacement.ToArgb();
                if (target != repl)
                {
                    var stack = new Stack<int>();
                    stack.Push(sy * w + sx);
                    while (stack.Count > 0)
                    {
                        int idx = stack.Pop();
                        if (buf[idx] != target) continue;
                        buf[idx] = repl;
                        int x = idx % w, y = idx / w;
                        if (x > 0) stack.Push(idx - 1);
                        if (x < w - 1) stack.Push(idx + 1);
                        if (y > 0) stack.Push(idx - w);
                        if (y < h - 1) stack.Push(idx + w);
                    }
                    for (int y = 0; y < h; y++)
                        Marshal.Copy(buf, y * w,
                                     new IntPtr(data.Scan0.ToInt64() + y * stride), w);
                }
            }
            finally
            {
                canvas.UnlockBits(data);
                canvasGfx = Graphics.FromImage(canvas);
                canvasGfx.SmoothingMode = SmoothingMode.AntiAlias;
            }
            pictureBoxCanvas.Invalidate();
        }

        private static int Clamp(int v, int lo, int hi) => v < lo ? lo : (v > hi ? hi : v);

        private void RefreshStatusBar(Point pt, bool showPos)
        {
            string tool = currentTool.ToString();
            string zoom = $"{(int)(zoomFactor * 100)}%";
            string dim = $"{canvasWidth} x {canvasHeight}";

            statusLabel.Text = showPos
                ? $"Tool: {tool}  |  X: {pt.X}, Y: {pt.Y}  |  Canvas: {dim}  |  Zoom: {zoom}"
                : $"Tool: {tool}  |  Canvas: {dim}  |  Zoom: {zoom}";
        }

        private void UpdateTitle()
        {
            string name = currentFilePath != null
                ? Path.GetFileName(currentFilePath)
                : "untitled";
            Text = $"{name}{(isModified ? " *" : "")} - Paint";
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (isModified && !PromptSave()) return;
            using (var dlg = new CanvasSizeDialog(canvasWidth, canvasHeight))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                currentFilePath = null;
                isModified = false;
                zoomFactor = 1f;
                CreateBlankCanvas(dlg.CanvasWidth, dlg.CanvasHeight);
                UpdateTitle();
            }
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (isModified && !PromptSave()) return;
            using (var ofd = new OpenFileDialog
            {
                Filter = "Image Files|*.png;*.jpg;*.jpeg;*.bmp;*.gif|All Files|*.*",
                Title = "Open Image"
            })
            {
                if (ofd.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    using (var src = new Bitmap(ofd.FileName))
                    {
                        canvasGfx?.Dispose(); canvas?.Dispose();
                        canvas = new Bitmap(src);
                        canvasWidth = canvas.Width;
                        canvasHeight = canvas.Height;
                        canvasGfx = Graphics.FromImage(canvas);
                        canvasGfx.SmoothingMode = SmoothingMode.AntiAlias;
                    }
                    currentFilePath = ofd.FileName;
                    isModified = false;
                    zoomFactor = 1f;
                    SyncPictureBoxSize();
                    UpdateTitle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, $"Could not open file:\n{ex.Message}",
                        "Open Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (currentFilePath == null) ExecuteSaveAs(); else ExecuteSaveTo(currentFilePath);
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e) => ExecuteSaveAs();

        private void ExecuteSaveAs()
        {
            string def = currentFilePath != null
                ? Path.GetFileNameWithoutExtension(currentFilePath) : "untitled";
            using (var sfd = new SaveFileDialog
            {
                Filter = "PNG Image|*.png|JPEG Image|*.jpg|Bitmap Image|*.bmp",
                Title = "Save As",
                FileName = def
            })
            {
                if (sfd.ShowDialog(this) == DialogResult.OK) ExecuteSaveTo(sfd.FileName);
            }
        }

        private void ExecuteSaveTo(string path)
        {
            try
            {
                string ext = Path.GetExtension(path).ToLowerInvariant();
                var fmt = (ext == ".jpg" || ext == ".jpeg") ? ImageFormat.Jpeg
                        : (ext == ".bmp") ? ImageFormat.Bmp
                        : ImageFormat.Png;
                canvas.Save(path, fmt);
                currentFilePath = path;
                isModified = false;
                UpdateTitle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Could not save:\n{ex.Message}",
                    "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e) => Close();

        private void resizeCanvasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var dlg = new CanvasSizeDialog(canvasWidth, canvasHeight))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                CommitCanvasResize(dlg.CanvasWidth, dlg.CanvasHeight);
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (isModified && !PromptSave()) e.Cancel = true;
        }

        private bool PromptSave()
        {
            var r = MessageBox.Show(this,
                "The image has been modified.\nDo you want to save your changes?",
                "Paint", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
            if (r == DialogResult.Yes) { saveToolStripMenuItem_Click(null, null); return !isModified; }
            return r == DialogResult.No;
        }

        private void statusStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}