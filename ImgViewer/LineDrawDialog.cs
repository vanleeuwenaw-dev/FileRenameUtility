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
    public partial class LineDrawDialog : Form
    {
        private int mLineThickness;
        private Color mLineColor;

        /// <summary>
        ///  Initializes a new instance of the LineDrawDialog class.
        /// </summary>
        public LineDrawDialog()
        {
            this.InitializeComponent();
            this.DefaultLineColorLabel.ForeColor = this.mLineColor;

            // Set default line thickness to 2 points
            this.LineThicknessCbo.SelectedIndex = this.mLineThickness;
        }

        #region Properties

        /// <summary>
        /// Gets or sets the LineThickness Property
        /// </summary>
        public int LineThickness
        {
            get 
            { 
                return this.mLineThickness; 
            }

            set 
            { 
                this.mLineThickness = value;
                this.LineThicknessCbo.SelectedIndex = this.mLineThickness - 1;
            }
        }

        /// <summary>
        /// Gets or sets the LineColor Property
        /// </summary>
        public Color LineColor
        {
            get 
            { 
                return this.mLineColor;
            }

            set 
            {
                this.mLineColor = value;
                this.DefaultLineColorLabel.ForeColor = this.mLineColor;
            }
        }

        #endregion Properties

        /// <summary>
        /// Handles the Color Button click event
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">EventArgs e</param>
        private void ColorBtn_Click(object sender, EventArgs e)
        {
            this.ColorDialog1.AllowFullOpen = true;
            this.ColorDialog1.FullOpen = true;
            this.ColorDialog1.ShowHelp = false;
            this.ColorDialog1.Color = this.mLineColor;

            if (this.ColorDialog1.ShowDialog() == DialogResult.OK)
            {
                this.mLineColor = this.ColorDialog1.Color;
                this.DefaultLineColorLabel.ForeColor = this.mLineColor;
            }
        }

        /// <summary>
        /// Handles the OK Button click event
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">EventArgs e</param>
        private void OKBtn_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;

            return;
        }

        /// <summary>
        /// Handles the Cancel Button click event
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">EventArgs e</param>
        private void CancelBtn_Click(object sender, EventArgs e)
        {
            Close();
        }

        /// <summary>
        /// Retrieves the selected index when the combobox index is changed.
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">EventArgs e</param>
        private void LineThicknessCbo_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.mLineThickness = this.LineThicknessCbo.SelectedIndex + 1;
        }
    }
}