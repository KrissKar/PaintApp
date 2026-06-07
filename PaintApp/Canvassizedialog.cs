using System;
using System.Drawing;
using System.Windows.Forms;

namespace PaintApp
{
    public class CanvasSizeDialog : Form
    {
        private Label lblWidth;
        private Label lblHeight;
        private NumericUpDown numWidth;
        private NumericUpDown numHeight;
        private Button btnOk;
        private Button btnCancel;
        private GroupBox grpSize;

        public int CanvasWidth => (int)numWidth.Value;
        public int CanvasHeight => (int)numHeight.Value;

        public CanvasSizeDialog(int currentWidth, int currentHeight)
        {
            Text = "Canvas Size";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(270, 170);
            Font = new Font("Segoe UI", 9f);

            grpSize = new GroupBox
            {
                Text = "New Canvas Dimensions",
                Location = new Point(10, 10),
                Size = new Size(248, 108),
                Font = new Font("Segoe UI", 9f)
            };

            lblWidth = new Label
            {
                Text = "Width (pixels):",
                Location = new Point(14, 28),
                Size = new Size(110, 20),
                TextAlign = ContentAlignment.MiddleLeft
            };

            numWidth = new NumericUpDown
            {
                Minimum = 1,
                Maximum = 10000,
                Value = currentWidth,
                Location = new Point(134, 26),
                Size = new Size(98, 23)
            };

            lblHeight = new Label
            {
                Text = "Height (pixels):",
                Location = new Point(14, 62),
                Size = new Size(110, 20),
                TextAlign = ContentAlignment.MiddleLeft
            };

            numHeight = new NumericUpDown
            {
                Minimum = 1,
                Maximum = 10000,
                Value = currentHeight,
                Location = new Point(134, 60),
                Size = new Size(98, 23)
            };

            grpSize.Controls.AddRange(new Control[] { lblWidth, numWidth, lblHeight, numHeight });

            btnOk = new Button
            {
                Text = "OK",
                DialogResult = DialogResult.OK,
                Location = new Point(75, 128),
                Size = new Size(82, 28)
            };

            btnCancel = new Button
            {
                Text = "Cancel",
                DialogResult = DialogResult.Cancel,
                Location = new Point(172, 128),
                Size = new Size(82, 28)
            };

            Controls.AddRange(new Control[] { grpSize, btnOk, btnCancel });
            AcceptButton = btnOk;
            CancelButton = btnCancel;
        }
    }
}