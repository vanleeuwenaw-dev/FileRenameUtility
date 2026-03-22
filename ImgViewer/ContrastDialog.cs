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
using System.Globalization;
using System.Windows.Forms;

namespace imgViewer
{
    public partial class ContrastDialog : Form
    {
        private double contrastValue;
        private string contrastVal;

        public ContrastDialog()
        {
            this.InitializeComponent();
        }

        public double Contrast
        {
            get { return this.contrastValue; }
            set { this.contrastValue = value; }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            // Assume the control's value is safe
            this.contrastVal = this.numericUpDown1.Value.ToString(CultureInfo.CurrentCulture);
            this.contrastValue = double.Parse(this.contrastVal, CultureInfo.CurrentCulture);
            this.DialogResult = DialogResult.OK;
            return;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
        }

        private void ContrastDialog_Load(object sender, EventArgs e)
        {
            this.numericUpDown1.Value = 0;
            this.numericUpDown1.Maximum = 100;
            this.numericUpDown1.Minimum = -100;
        }
    }
}