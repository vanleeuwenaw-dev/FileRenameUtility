// --------------------------------
// Copyright 2020 Anthony van Leeuwen
//Licensed under the Apache License, Version 2.0 (the "License");
//you may not use this file except in compliance with the License.
//   You may obtain a copy of the License at

//       http://www.apache.org/licenses/LICENSE-2.0

//   Unless required by applicable law or agreed to in writing, software
//   distributed under the License is distributed on an "AS IS" BASIS,
//   WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
//   See the License for the specific language governing permissions and
//   limitations under the License.
// ---------------------------------

using System;
using System.Drawing;
using System.Windows.Forms;

namespace imgViewer
{
    /// <summary>
    /// Creates an instance of the WaterMarkDialog form
    /// </summary>
    public partial class WatermarkDialog : Form
    {
        private string waterMarkText;
        private Font waterMarkFont;
        private Color waterMarkColor;
        private MyWatermarkPosition position;
        private int cboIndex;

        /// <summary>
        /// Enum identifying text position
        /// </summary>
        public enum MyWatermarkPosition
        {
            None = 0,
            TopLeft = 1,
            TopCenter = 2,
            TopRight = 3,
            MiddleLeft = 4,
            MiddleCenter = 5,
            MiddleRight = 6,
            BottomLeft = 7,
            BottomCenter = 8,
            BottomRight = 9,
            Custom = 10
        }

        /// <summary>
        /// Initializes a new instance of the WatermarkDialog class.
        /// </summary>
        public WatermarkDialog()
        {
            this.InitializeComponent();
        }

        #region Properties

        /// <summary>
        ///  Gets or Sets the WatermarkText property
        /// </summary>
        public string WatermarkText
        {
            get { return this.waterMarkText; }
            private set { this.waterMarkText = value; }
        }

        /// <summary>
        /// Gets or Sets the WatermarkFont property
        /// </summary>
        public Font WatermarkFont
        {
            get { return this.waterMarkFont; }
            private set { this.waterMarkFont = value; }
        }

        /// <summary>
        /// Gets or Sets the WaterMarkColor property
        /// </summary>
        public Color WatermarkColor
        {
            get { return this.waterMarkColor; }
            private set { this.waterMarkColor = value; }
        }

        /// <summary>
        /// Gets or Sets the WaterMarkPosition property
        /// </summary>
        public MyWatermarkPosition WatermarkPosition
        {
            get { return this.position; }
            private set { this.position = value; }
        }

        #endregion Properties

        /// <summary>
        /// btnFont_Click method handles the Font button click event and brings up
        /// the Font Dialog
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">eventargs e</param>
        private void FontBtn_Click(object sender, EventArgs e)
        {
            // Disable dialog color, effects, and help features
            this.fontDialog1.ShowColor = false;
            this.fontDialog1.ShowEffects = false;
            this.fontDialog1.ShowHelp = false;

            this.fontDialog1.Font = this.textBox1.Font;

            if (this.fontDialog1.ShowDialog() != DialogResult.Cancel)
            {
                this.textBox1.Font = this.fontDialog1.Font;
            }

            this.WatermarkFont = this.fontDialog1.Font;
            this.WatermarkText = this.textBox1.Text.Trim();
        }

        /// <summary>
        /// btnOK_Click handles the OK button click and places the text on the image.
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">EventArgs e</param>
        private void OKBtn_Click(object sender, EventArgs e)
        {
            // Need to add code to check font, color, and position is set
            this.WatermarkText = this.textBox1.Text.Trim();

            this.DialogResult = DialogResult.OK;

            return;
        }

        private void CancelBtn_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void WaterMarkDialog_Load(object sender, EventArgs e)
        {
            // Set initial value for watermark position combo
            this.CboTextPosition.SelectedIndex = 0;
            this.position = MyWatermarkPosition.TopLeft;
        }

        private void ColorBtn_Click(object sender, EventArgs e)
        {
            this.colorDialog1.AllowFullOpen = true;
            this.colorDialog1.FullOpen = true;
            this.colorDialog1.ShowHelp = false;

            this.WatermarkColor = this.textBox1.ForeColor;

            this.colorDialog1.Color = this.textBox1.ForeColor;

            if (this.colorDialog1.ShowDialog() == DialogResult.OK)
            {
                this.WatermarkColor = this.colorDialog1.Color;
                this.textBox1.ForeColor = this.WatermarkColor;
            }
        }

        private void TextPositionCbo_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.cboIndex = this.CboTextPosition.SelectedIndex;

            switch (this.cboIndex)
            {
                case 0:
                    this.position = MyWatermarkPosition.TopLeft;
                    break;
                case 1:
                    this.position = MyWatermarkPosition.TopCenter;
                    break;
                case 2:
                    this.position = MyWatermarkPosition.TopRight;
                    break;
                case 3:
                    this.position = MyWatermarkPosition.MiddleLeft;
                    break;
                case 4:
                    this.position = MyWatermarkPosition.MiddleCenter;
                    break;
                case 5:
                    this.position = MyWatermarkPosition.MiddleRight;
                    break;
                case 6:
                    this.position = MyWatermarkPosition.BottomLeft;
                    break;
                case 7:
                    this.position = MyWatermarkPosition.BottomCenter;
                    break;
                case 8:
                    this.position = MyWatermarkPosition.BottomRight;
                    break;
                case 9:
                    this.position = MyWatermarkPosition.Custom;
                    break;
                default:
                    this.position = MyWatermarkPosition.TopLeft;
                    break;
            }

            // should have a valid value here
        }
    }
}