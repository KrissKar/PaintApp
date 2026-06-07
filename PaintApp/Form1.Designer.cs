namespace PaintApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            newToolStripMenuItem = new ToolStripMenuItem();
            openToolStripMenuItem = new ToolStripMenuItem();
            saveToolStripMenuItem = new ToolStripMenuItem();
            saveAsToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            exitToolStripMenuItem = new ToolStripMenuItem();
            imageToolStripMenuItem = new ToolStripMenuItem();
            resizeCanvasToolStripMenuItem = new ToolStripMenuItem();
            resizeHandlesToolStripMenuItem = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            statusLabel = new ToolStripStatusLabel();
            panelLeft = new Panel();
            grpFreehand = new GroupBox();
            btnTool_Pen = new Button();
            btnTool_Brush = new Button();
            btnTool_Eraser = new Button();
            btnTool_Fill = new Button();
            btnTool_Zoom = new Button();
            btnTool_Line = new Button();
            btnTool_Rect = new Button();
            btnTool_Ellip = new Button();
            btnTool_Tri = new Button();
            btnTool_Hex = new Button();
            panelSecondary = new Panel();
            panelPrimary = new Panel();
            lblSizeTitle = new Label();
            lblBrushSizeValue = new Label();
            txtBrushSizeInput = new TextBox();
            btnSizeDown = new Button();
            btnSizeUp = new Button();
            panelBottom = new Panel();
            btnSetPalette = new Button();
            btnPaletteAdd = new Button();
            btnPaletteRemove = new Button();
            panelMain = new Panel();
            pictureBoxCanvas = new PictureBox();
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            panelLeft.SuspendLayout();
            grpFreehand.SuspendLayout();
            panelBottom.SuspendLayout();
            panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxCanvas).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, imageToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(7, 2, 0, 2);
            menuStrip1.Size = new Size(1044, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            menuStrip1.ItemClicked += menuStrip1_ItemClicked;
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { newToolStripMenuItem, openToolStripMenuItem, saveToolStripMenuItem, saveAsToolStripMenuItem, toolStripSeparator1, exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "&File";
            // 
            // newToolStripMenuItem
            // 
            newToolStripMenuItem.Name = "newToolStripMenuItem";
            newToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.N;
            newToolStripMenuItem.Size = new Size(195, 22);
            newToolStripMenuItem.Text = "&New";
            newToolStripMenuItem.Click += newToolStripMenuItem_Click;
            // 
            // openToolStripMenuItem
            // 
            openToolStripMenuItem.Name = "openToolStripMenuItem";
            openToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.O;
            openToolStripMenuItem.Size = new Size(195, 22);
            openToolStripMenuItem.Text = "&Open...";
            openToolStripMenuItem.Click += openToolStripMenuItem_Click;
            // 
            // saveToolStripMenuItem
            // 
            saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            saveToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.S;
            saveToolStripMenuItem.Size = new Size(195, 22);
            saveToolStripMenuItem.Text = "&Save";
            saveToolStripMenuItem.Click += saveToolStripMenuItem_Click;
            // 
            // saveAsToolStripMenuItem
            // 
            saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
            saveAsToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.S;
            saveAsToolStripMenuItem.Size = new Size(195, 22);
            saveAsToolStripMenuItem.Text = "Save &As...";
            saveAsToolStripMenuItem.Click += saveAsToolStripMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(192, 6);
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(195, 22);
            exitToolStripMenuItem.Text = "E&xit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // imageToolStripMenuItem
            // 
            imageToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { resizeCanvasToolStripMenuItem, resizeHandlesToolStripMenuItem });
            imageToolStripMenuItem.Name = "imageToolStripMenuItem";
            imageToolStripMenuItem.Size = new Size(52, 20);
            imageToolStripMenuItem.Text = "&Image";
            // 
            // resizeCanvasToolStripMenuItem
            // 
            resizeCanvasToolStripMenuItem.Name = "resizeCanvasToolStripMenuItem";
            resizeCanvasToolStripMenuItem.Size = new Size(184, 22);
            resizeCanvasToolStripMenuItem.Text = "&Resize Canvas...";
            resizeCanvasToolStripMenuItem.Click += resizeCanvasToolStripMenuItem_Click;
            // 
            // resizeHandlesToolStripMenuItem
            // 
            resizeHandlesToolStripMenuItem.Checked = true;
            resizeHandlesToolStripMenuItem.CheckOnClick = true;
            resizeHandlesToolStripMenuItem.CheckState = CheckState.Checked;
            resizeHandlesToolStripMenuItem.Name = "resizeHandlesToolStripMenuItem";
            resizeHandlesToolStripMenuItem.Size = new Size(184, 22);
            resizeHandlesToolStripMenuItem.Text = "Show Resize &Handles";
            resizeHandlesToolStripMenuItem.Click += resizeHandlesToolStripMenuItem_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { statusLabel });
            statusStrip1.Location = new Point(0, 818);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Padding = new Padding(1, 0, 16, 0);
            statusStrip1.Size = new Size(1044, 22);
            statusStrip1.TabIndex = 5;
            statusStrip1.ItemClicked += statusStrip1_ItemClicked;
            // 
            // statusLabel
            // 
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(243, 17);
            statusLabel.Text = "Tool: Pen  |  Canvas: 800 x 600  |  Zoom: 100%";
            // 
            // panelLeft
            // 
            panelLeft.BackColor = SystemColors.Control;
            panelLeft.BorderStyle = BorderStyle.Fixed3D;
            panelLeft.Controls.Add(grpFreehand);
            panelLeft.Controls.Add(btnTool_Fill);
            panelLeft.Controls.Add(btnTool_Zoom);
            panelLeft.Controls.Add(btnTool_Line);
            panelLeft.Controls.Add(btnTool_Rect);
            panelLeft.Controls.Add(btnTool_Ellip);
            panelLeft.Controls.Add(btnTool_Tri);
            panelLeft.Controls.Add(btnTool_Hex);
            panelLeft.Controls.Add(panelSecondary);
            panelLeft.Controls.Add(panelPrimary);
            panelLeft.Controls.Add(lblSizeTitle);
            panelLeft.Controls.Add(lblBrushSizeValue);
            panelLeft.Controls.Add(txtBrushSizeInput);
            panelLeft.Controls.Add(btnSizeDown);
            panelLeft.Controls.Add(btnSizeUp);
            panelLeft.Dock = DockStyle.Left;
            panelLeft.Location = new Point(0, 24);
            panelLeft.Margin = new Padding(4, 3, 4, 3);
            panelLeft.Name = "panelLeft";
            panelLeft.Size = new Size(74, 735);
            panelLeft.TabIndex = 1;
            // 
            // grpFreehand
            // 
            grpFreehand.Controls.Add(btnTool_Pen);
            grpFreehand.Controls.Add(btnTool_Brush);
            grpFreehand.Controls.Add(btnTool_Eraser);
            grpFreehand.Font = new Font("Arial", 6.5F);
            grpFreehand.Location = new Point(1, 5);
            grpFreehand.Margin = new Padding(4, 3, 4, 3);
            grpFreehand.Name = "grpFreehand";
            grpFreehand.Padding = new Padding(4, 3, 4, 3);
            grpFreehand.Size = new Size(70, 74);
            grpFreehand.TabIndex = 0;
            grpFreehand.TabStop = false;
            grpFreehand.Text = "Draw";
            // 
            // btnTool_Pen
            // 
            btnTool_Pen.Font = new Font("Arial", 7F);
            btnTool_Pen.Location = new Point(2, 16);
            btnTool_Pen.Margin = new Padding(4, 3, 4, 3);
            btnTool_Pen.Name = "btnTool_Pen";
            btnTool_Pen.Size = new Size(28, 23);
            btnTool_Pen.TabIndex = 0;
            btnTool_Pen.TabStop = false;
            btnTool_Pen.Text = "Pen";
            btnTool_Pen.Click += ToolButton_Click;
            // 
            // btnTool_Brush
            // 
            btnTool_Brush.Font = new Font("Arial", 7F);
            btnTool_Brush.Location = new Point(37, 16);
            btnTool_Brush.Margin = new Padding(4, 3, 4, 3);
            btnTool_Brush.Name = "btnTool_Brush";
            btnTool_Brush.Size = new Size(28, 23);
            btnTool_Brush.TabIndex = 1;
            btnTool_Brush.TabStop = false;
            btnTool_Brush.Text = "Br";
            btnTool_Brush.Click += ToolButton_Click;
            // 
            // btnTool_Eraser
            // 
            btnTool_Eraser.Font = new Font("Arial", 7F);
            btnTool_Eraser.Location = new Point(2, 44);
            btnTool_Eraser.Margin = new Padding(4, 3, 4, 3);
            btnTool_Eraser.Name = "btnTool_Eraser";
            btnTool_Eraser.Size = new Size(28, 23);
            btnTool_Eraser.TabIndex = 2;
            btnTool_Eraser.TabStop = false;
            btnTool_Eraser.Text = "Er";
            btnTool_Eraser.Click += ToolButton_Click;
            // 
            // btnTool_Fill
            // 
            btnTool_Fill.Font = new Font("Arial", 7F);
            btnTool_Fill.Location = new Point(5, 83);
            btnTool_Fill.Margin = new Padding(4, 3, 4, 3);
            btnTool_Fill.Name = "btnTool_Fill";
            btnTool_Fill.Size = new Size(28, 23);
            btnTool_Fill.TabIndex = 1;
            btnTool_Fill.TabStop = false;
            btnTool_Fill.Text = "Fill";
            btnTool_Fill.Click += ToolButton_Click;
            // 
            // btnTool_Zoom
            // 
            btnTool_Zoom.Font = new Font("Arial", 7F);
            btnTool_Zoom.Location = new Point(37, 83);
            btnTool_Zoom.Margin = new Padding(4, 3, 4, 3);
            btnTool_Zoom.Name = "btnTool_Zoom";
            btnTool_Zoom.Size = new Size(28, 23);
            btnTool_Zoom.TabIndex = 2;
            btnTool_Zoom.TabStop = false;
            btnTool_Zoom.Text = "Zo";
            btnTool_Zoom.Click += ToolButton_Click;
            // 
            // btnTool_Line
            // 
            btnTool_Line.Font = new Font("Arial", 7F);
            btnTool_Line.Location = new Point(5, 110);
            btnTool_Line.Margin = new Padding(4, 3, 4, 3);
            btnTool_Line.Name = "btnTool_Line";
            btnTool_Line.Size = new Size(28, 23);
            btnTool_Line.TabIndex = 3;
            btnTool_Line.TabStop = false;
            btnTool_Line.Text = "Lin";
            btnTool_Line.Click += ToolButton_Click;
            // 
            // btnTool_Rect
            // 
            btnTool_Rect.Font = new Font("Arial", 7F);
            btnTool_Rect.Location = new Point(37, 110);
            btnTool_Rect.Margin = new Padding(4, 3, 4, 3);
            btnTool_Rect.Name = "btnTool_Rect";
            btnTool_Rect.Size = new Size(28, 23);
            btnTool_Rect.TabIndex = 4;
            btnTool_Rect.TabStop = false;
            btnTool_Rect.Text = "Re";
            btnTool_Rect.Click += ToolButton_Click;
            // 
            // btnTool_Ellip
            // 
            btnTool_Ellip.Font = new Font("Arial", 7F);
            btnTool_Ellip.Location = new Point(5, 136);
            btnTool_Ellip.Margin = new Padding(4, 3, 4, 3);
            btnTool_Ellip.Name = "btnTool_Ellip";
            btnTool_Ellip.Size = new Size(28, 23);
            btnTool_Ellip.TabIndex = 5;
            btnTool_Ellip.TabStop = false;
            btnTool_Ellip.Text = "Elli";
            btnTool_Ellip.Click += ToolButton_Click;
            // 
            // btnTool_Tri
            // 
            btnTool_Tri.Font = new Font("Arial", 7F);
            btnTool_Tri.Location = new Point(37, 136);
            btnTool_Tri.Margin = new Padding(4, 3, 4, 3);
            btnTool_Tri.Name = "btnTool_Tri";
            btnTool_Tri.Size = new Size(28, 23);
            btnTool_Tri.TabIndex = 6;
            btnTool_Tri.TabStop = false;
            btnTool_Tri.Text = "Tri";
            btnTool_Tri.Click += ToolButton_Click;
            // 
            // btnTool_Hex
            // 
            btnTool_Hex.Font = new Font("Arial", 7F);
            btnTool_Hex.Location = new Point(5, 163);
            btnTool_Hex.Margin = new Padding(4, 3, 4, 3);
            btnTool_Hex.Name = "btnTool_Hex";
            btnTool_Hex.Size = new Size(28, 23);
            btnTool_Hex.TabIndex = 7;
            btnTool_Hex.TabStop = false;
            btnTool_Hex.Text = "He";
            btnTool_Hex.Click += ToolButton_Click;
            // 
            // panelSecondary
            // 
            panelSecondary.BackColor = Color.White;
            panelSecondary.BorderStyle = BorderStyle.FixedSingle;
            panelSecondary.Cursor = Cursors.Hand;
            panelSecondary.Location = new Point(28, 485);
            panelSecondary.Margin = new Padding(4, 3, 4, 3);
            panelSecondary.Name = "panelSecondary";
            panelSecondary.Size = new Size(28, 27);
            panelSecondary.TabIndex = 8;
            panelSecondary.Click += PanelSecondary_Click;
            // 
            // panelPrimary
            // 
            panelPrimary.BackColor = Color.Black;
            panelPrimary.BorderStyle = BorderStyle.FixedSingle;
            panelPrimary.Cursor = Cursors.Hand;
            panelPrimary.Location = new Point(9, 468);
            panelPrimary.Margin = new Padding(4, 3, 4, 3);
            panelPrimary.Name = "panelPrimary";
            panelPrimary.Size = new Size(28, 27);
            panelPrimary.TabIndex = 9;
            panelPrimary.Click += PanelPrimary_Click;
            // 
            // lblSizeTitle
            // 
            lblSizeTitle.Font = new Font("Arial", 7F);
            lblSizeTitle.Location = new Point(2, 522);
            lblSizeTitle.Margin = new Padding(4, 0, 4, 0);
            lblSizeTitle.Name = "lblSizeTitle";
            lblSizeTitle.Size = new Size(68, 16);
            lblSizeTitle.TabIndex = 10;
            lblSizeTitle.Text = "Size:";
            lblSizeTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblBrushSizeValue
            // 
            lblBrushSizeValue.BorderStyle = BorderStyle.FixedSingle;
            lblBrushSizeValue.Cursor = Cursors.IBeam;
            lblBrushSizeValue.Font = new Font("Arial", 8F, FontStyle.Bold);
            lblBrushSizeValue.Location = new Point(24, 540);
            lblBrushSizeValue.Margin = new Padding(4, 0, 4, 0);
            lblBrushSizeValue.Name = "lblBrushSizeValue";
            lblBrushSizeValue.Size = new Size(21, 20);
            lblBrushSizeValue.TabIndex = 11;
            lblBrushSizeValue.Text = "3";
            lblBrushSizeValue.TextAlign = ContentAlignment.MiddleCenter;
            lblBrushSizeValue.Click += LblBrushSizeValue_Click;
            // 
            // txtBrushSizeInput
            // 
            txtBrushSizeInput.Font = new Font("Arial", 8F);
            txtBrushSizeInput.Location = new Point(24, 540);
            txtBrushSizeInput.Margin = new Padding(4, 3, 4, 3);
            txtBrushSizeInput.MaxLength = 3;
            txtBrushSizeInput.Name = "txtBrushSizeInput";
            txtBrushSizeInput.Size = new Size(20, 20);
            txtBrushSizeInput.TabIndex = 12;
            txtBrushSizeInput.Visible = false;
            txtBrushSizeInput.KeyDown += TxtBrushSizeInput_KeyDown;
            txtBrushSizeInput.Leave += TxtBrushSizeInput_Leave;
            // 
            // btnSizeDown
            // 
            btnSizeDown.FlatStyle = FlatStyle.Flat;
            btnSizeDown.Font = new Font("Arial", 8F, FontStyle.Bold);
            btnSizeDown.Location = new Point(4, 540);
            btnSizeDown.Margin = new Padding(4, 3, 4, 3);
            btnSizeDown.Name = "btnSizeDown";
            btnSizeDown.Size = new Size(19, 21);
            btnSizeDown.TabIndex = 13;
            btnSizeDown.TabStop = false;
            btnSizeDown.Text = "−";
            btnSizeDown.Click += BtnSizeDown_Click;
            // 
            // btnSizeUp
            // 
            btnSizeUp.FlatStyle = FlatStyle.Flat;
            btnSizeUp.Font = new Font("Arial", 8F, FontStyle.Bold);
            btnSizeUp.Location = new Point(48, 540);
            btnSizeUp.Margin = new Padding(4, 3, 4, 3);
            btnSizeUp.Name = "btnSizeUp";
            btnSizeUp.Size = new Size(19, 21);
            btnSizeUp.TabIndex = 14;
            btnSizeUp.TabStop = false;
            btnSizeUp.Text = "+";
            btnSizeUp.Click += BtnSizeUp_Click;
            // 
            // panelBottom
            // 
            panelBottom.BackColor = SystemColors.Control;
            panelBottom.BorderStyle = BorderStyle.Fixed3D;
            panelBottom.Controls.Add(btnSetPalette);
            panelBottom.Controls.Add(btnPaletteAdd);
            panelBottom.Controls.Add(btnPaletteRemove);
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.Location = new Point(0, 759);
            panelBottom.Margin = new Padding(4, 3, 4, 3);
            panelBottom.Name = "panelBottom";
            panelBottom.Size = new Size(1044, 59);
            panelBottom.TabIndex = 3;
            // 
            // btnSetPalette
            // 
            btnSetPalette.FlatStyle = FlatStyle.Flat;
            btnSetPalette.Font = new Font("Arial", 7F);
            btnSetPalette.Location = new Point(7, 9);
            btnSetPalette.Margin = new Padding(4, 3, 4, 3);
            btnSetPalette.Name = "btnSetPalette";
            btnSetPalette.Size = new Size(40, 42);
            btnSetPalette.TabIndex = 0;
            btnSetPalette.TabStop = false;
            btnSetPalette.Text = "Set";
            btnSetPalette.Click += BtnSetPalette_Click;
            // 
            // btnPaletteAdd
            // 
            btnPaletteAdd.FlatStyle = FlatStyle.Flat;
            btnPaletteAdd.Font = new Font("Arial", 8F, FontStyle.Bold);
            btnPaletteAdd.Location = new Point(51, 9);
            btnPaletteAdd.Margin = new Padding(4, 3, 4, 3);
            btnPaletteAdd.Name = "btnPaletteAdd";
            btnPaletteAdd.Size = new Size(23, 21);
            btnPaletteAdd.TabIndex = 1;
            btnPaletteAdd.TabStop = false;
            btnPaletteAdd.Text = "+";
            btnPaletteAdd.Click += BtnPaletteAdd_Click;
            // 
            // btnPaletteRemove
            // 
            btnPaletteRemove.FlatStyle = FlatStyle.Flat;
            btnPaletteRemove.Font = new Font("Arial", 8F, FontStyle.Bold);
            btnPaletteRemove.Location = new Point(51, 32);
            btnPaletteRemove.Margin = new Padding(4, 3, 4, 3);
            btnPaletteRemove.Name = "btnPaletteRemove";
            btnPaletteRemove.Size = new Size(23, 21);
            btnPaletteRemove.TabIndex = 2;
            btnPaletteRemove.TabStop = false;
            btnPaletteRemove.Text = "−";
            btnPaletteRemove.Click += BtnPaletteRemove_Click;
            // 
            // panelMain
            // 
            panelMain.AutoScroll = true;
            panelMain.BackColor = Color.FromArgb(128, 128, 128);
            panelMain.Controls.Add(pictureBoxCanvas);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(74, 24);
            panelMain.Margin = new Padding(4, 3, 4, 3);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(970, 735);
            panelMain.TabIndex = 2;
            // 
            // pictureBoxCanvas
            // 
            pictureBoxCanvas.BackColor = Color.White;
            pictureBoxCanvas.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxCanvas.Cursor = Cursors.Cross;
            pictureBoxCanvas.Location = new Point(12, 12);
            pictureBoxCanvas.Margin = new Padding(4, 3, 4, 3);
            pictureBoxCanvas.Name = "pictureBoxCanvas";
            pictureBoxCanvas.Size = new Size(933, 692);
            pictureBoxCanvas.TabIndex = 0;
            pictureBoxCanvas.TabStop = false;
            pictureBoxCanvas.Paint += pictureBoxCanvas_Paint;
            pictureBoxCanvas.MouseDown += pictureBoxCanvas_MouseDown;
            pictureBoxCanvas.MouseLeave += pictureBoxCanvas_MouseLeave;
            pictureBoxCanvas.MouseMove += pictureBoxCanvas_MouseMove;
            pictureBoxCanvas.MouseUp += pictureBoxCanvas_MouseUp;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1044, 840);
            Controls.Add(panelMain);
            Controls.Add(panelLeft);
            Controls.Add(panelBottom);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(4, 3, 4, 3);
            MinimumSize = new Size(744, 548);
            Name = "Form1";
            Text = "untitled - Paint";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            panelLeft.ResumeLayout(false);
            panelLeft.PerformLayout();
            grpFreehand.ResumeLayout(false);
            panelBottom.ResumeLayout(false);
            panelMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxCanvas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem newToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveAsToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem imageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem resizeCanvasToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem resizeHandlesToolStripMenuItem;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.PictureBox pictureBoxCanvas;

        private System.Windows.Forms.GroupBox grpFreehand;
        private System.Windows.Forms.Button btnTool_Pen;
        private System.Windows.Forms.Button btnTool_Brush;
        private System.Windows.Forms.Button btnTool_Eraser;
        private System.Windows.Forms.Button btnTool_Fill;
        private System.Windows.Forms.Button btnTool_Zoom;
        private System.Windows.Forms.Button btnTool_Line;
        private System.Windows.Forms.Button btnTool_Rect;
        private System.Windows.Forms.Button btnTool_Ellip;
        private System.Windows.Forms.Button btnTool_Tri;
        private System.Windows.Forms.Button btnTool_Hex;
        private System.Windows.Forms.Panel panelPrimary;
        private System.Windows.Forms.Panel panelSecondary;
        private System.Windows.Forms.Label lblSizeTitle;
        private System.Windows.Forms.Label lblBrushSizeValue;
        private System.Windows.Forms.TextBox txtBrushSizeInput;
        private System.Windows.Forms.Button btnSizeDown;
        private System.Windows.Forms.Button btnSizeUp;

        private System.Windows.Forms.Button btnSetPalette;
        private System.Windows.Forms.Button btnPaletteAdd;
        private System.Windows.Forms.Button btnPaletteRemove;

        // NOTE: colorPickerPanel1 is created in code (see Form1.cs CreateColorPicker).
        // It is intentionally NOT a designer-managed control because the WinForms
        // designer cannot serialize the custom control and was dropping it.
    }
}
