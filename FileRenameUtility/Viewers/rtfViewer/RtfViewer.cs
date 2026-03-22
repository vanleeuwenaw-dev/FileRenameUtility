// --------------------------------
// Copyright 2026 Anthony van Leeuwen
//Licensed under the Apache License, Version 2.0 (the "License");
//you may not use this file except in compliance with the License.
//   You may obtain a copy of the License at
//
//       http://www.apache.org/licenses/LICENSE-2.0
//
//   Unless required by applicable law or agreed to in writing, software
//   distributed under the License is distributed on an "AS IS" BASIS,
//   WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
//   See the License for the specific language governing permissions and
//   limitations under the License.
// ---------------------------------
using System;
using System.Windows.Forms;

namespace FileRenameUtility.Viewers.rtfViewer
{
    public partial class RtfViewer : Form, IViewer
    {
        // Filter for OpenFileDialog
        private string xmlFilter = "XML Files (*.xml)|*.xml|";
        private string allFilesFilter = "All Files (*.*)|*.*";
        private string textFilter = "Text Files (*.txt)|*.txt|";
        private string rtfFilter = "RTF Files (*.rtf)|*.rtf|";

        // Backing field for FileName property
        private string _filePath;
        private float _zoomFactor = 100;
        private const float ZoomStep = 15f;

        // Supported file formats: .rtf, .txt, .xml
        private readonly string[] supportedExtensions = { ".rtf", ".txt", ".xml" };

        /// <summary>
        /// Gets or sets the name of the file.
        /// </summary>
        /// <value>
        /// The name of the file.
        /// </value>
        public string FileName
        {
            get { return _filePath; }
            set { _filePath = value; }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RtfViewer"/> class.
        /// </summary>
        public RtfViewer()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Handles the Load event of the RtfViewer control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void RtfViewer_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(FileName))
            {
                string _ext = System.IO.Path.GetExtension(FileName).ToLower();
                if (FileName.EndsWith(".rtf", StringComparison.OrdinalIgnoreCase))
                {
                    ViewerRTFTxtBx.LoadFile(FileName, RichTextBoxStreamType.RichText);
                    StatusStripShowFileName.Text = "Viewing: " + FileName;
                }
                else if (Array.IndexOf(supportedExtensions, _ext) < 0)
                {
                    MessageBox.Show("Unsupported file format.");
                    FileName = string.Empty;
                    StatusStripShowFileName.Text = string.Empty;
                    return;
                }
                else
                {
                    ViewerRTFTxtBx.LoadFile(FileName, RichTextBoxStreamType.PlainText);
                    StatusStripShowFileName.Text = "Viewing: " + FileName;
                }
            }
        }

        /// <summary>
        /// Handles the Click event of the openToolStripMenuItem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = rtfFilter + textFilter + xmlFilter + allFilesFilter;
                openFileDialog.Title = "Open File";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    FileName = openFileDialog.FileName;
                    string _ext = System.IO.Path.GetExtension(FileName).ToLower();

                    if (FileName.EndsWith(".rtf", StringComparison.OrdinalIgnoreCase))
                    {
                        ViewerRTFTxtBx.LoadFile(FileName, RichTextBoxStreamType.RichText);
                    }
                    else if (Array.IndexOf(supportedExtensions, _ext) < 0)
                    {
                        MessageBox.Show("Unsupported file format.");
                        FileName = string.Empty;
                        StatusStripShowFileName.Text = string.Empty;
                        return;
                    }
                    else
                    {
                        ViewerRTFTxtBx.LoadFile(FileName, RichTextBoxStreamType.PlainText);
                        StatusStripShowFileName.Text = "Viewing: " + FileName;
                    }
                }
                else
                {
                    FileName = string.Empty;
                    StatusStripShowFileName.Text = "No file selected.";
                }
            }
        }

        /// <summary>
        /// Handles the Click event of the closeToolStripMenuItem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void closeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ViewerRTFTxtBx.Clear();
            FileName = null;
            StatusStripShowFileName.Text = string.Empty;
        }

        /// <summary>
        /// Handles the Click event of the exitToolStripMenuItem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CloseViewer();
        }

        /// <summary>
        /// Handles the Click event of the zoomInToolStripMenuItem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void zoomInToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _zoomFactor += ZoomStep;
            ViewerRTFTxtBx.ZoomFactor = (float)_zoomFactor / 100f;
        }

        /// <summary>
        /// Handles the Click event of the zoomOutToolStripMenuItem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void zoomOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _zoomFactor -= ZoomStep;
            ViewerRTFTxtBx.ZoomFactor = (float)_zoomFactor / 100f;
        }

        /// <summary>
        /// Handles the Click event of the zoomResetToolStripMenuItem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void zoomResetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _zoomFactor = 100f;
            ViewerRTFTxtBx.ZoomFactor = (float)_zoomFactor / 100f;
        }

        /// <summary>
        /// Closes the viewer.
        /// </summary>
        public void CloseViewer()
        {
            Close();
        }
    }
}
