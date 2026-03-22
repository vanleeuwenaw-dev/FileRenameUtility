// --------------------------------
// Copyright 2023 Anthony van Leeuwen
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
//   You may obtain a copy of the License at

//       http://www.apache.org/licenses/LICENSE-2.0

//   Unless required by applicable law or agreed to in writing, software
//   distributed under the License is distributed on an "AS IS" BASIS,
//   WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
//   See the License for the specific language governing permissions and
//   limitations under the License.
// ---------------------------------
using System;
using System.Windows.Forms;

namespace RtfViewer
{
    /// <summary>
    /// The RTF Viewer is a Windows Forms application that allows users to open 
    /// and view RTF, TXT, and XML files.
    /// </summary>
    /// <seealso cref="System.Windows.Forms.Form" />
    /// <seealso cref="RtfViewer.IViewer" />
    public partial class Viewer : Form, IViewer
    {
        // Filter for OpenFileDialog
        private string xmlFilter = "XML Files (*.xml)|*.xml|";
        //private string docFilter = "Word Documents (*.doc;*.docx)|*.doc;*.docx|";
        private string allFilesFilter = "All Files (*.*)|*.*";
        private string textFilter = "Text Files (*.txt)|*.txt|";
        private string rtfFilter = "RTF Files (*.rtf)|*.rtf|";

        // Backing field for FileName property
        private string _filePath;
        private float _zoomFactor = 100;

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
        /// Closes the viewer.
        /// </summary>
        public void CloseViewer()
        {
            this.Close();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Viewer"/> class.
        /// </summary>
        public Viewer()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Handles the Load event of the Viewer control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void Viewer_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(FileName))
            {
                // Open file if the filename has been defined by the calling program
                if (FileName.EndsWith(".rtf", StringComparison.OrdinalIgnoreCase))
                {
                    ViewerRTFTxtBx.LoadFile(FileName, RichTextBoxStreamType.RichText);
                }
                else if (FileName.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
                {
                    ViewerRTFTxtBx.LoadFile(FileName, RichTextBoxStreamType.PlainText);
                }
                else if (FileName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
                {
                    ViewerRTFTxtBx.LoadFile(FileName, RichTextBoxStreamType.PlainText);
                }
                else
                {
                    MessageBox.Show("Unsupported file format.");
                    FileName = string.Empty;
                    ViewerStatusStripShowFileName.Text = string.Empty;
                    return;
                }

                ViewerStatusStripShowFileName.Text = "Viewing: " + FileName;
            }
        }

        /// <summary>
        /// Handles the Click event of the FileOpenMenuStripItem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void FileOpenMenuStripItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = rtfFilter + textFilter + xmlFilter + allFilesFilter;
                openFileDialog.Title = "Open File";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    FileName = openFileDialog.FileName;

                    if (FileName.EndsWith(".rtf", StringComparison.OrdinalIgnoreCase))
                    {
                        ViewerRTFTxtBx.LoadFile(FileName, RichTextBoxStreamType.RichText);
                    }
                    else if (FileName.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
                    {
                        ViewerRTFTxtBx.LoadFile(FileName, RichTextBoxStreamType.PlainText);
                    }
                    else if (FileName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
                    {
                        ViewerRTFTxtBx.LoadFile(FileName, RichTextBoxStreamType.PlainText);
                    }
                    else
                    {
                        MessageBox.Show("Unsupported file format.");
                        FileName = string.Empty;
                        ViewerStatusStripShowFileName.Text = string.Empty;
                        return;
                    }

                    ViewerStatusStripShowFileName.Text = "Viewing: " + FileName;
                }
                else
                {
                    FileName = string.Empty;
                    ViewerStatusStripShowFileName.Text = "No file selected.";
                }
            }
        }

        /// <summary>
        /// Handles the Click event of the CloseFileMenuStripItem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void CloseFileMenuStripItem_Click(object sender, EventArgs e)
        {
            ViewerRTFTxtBx.Clear();
            FileName = null;
            ViewerStatusStripShowFileName.Text = string.Empty;
        }

        /// <summary>
        /// Handles the Click event of the ExitMenuStripItem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void ExitMenuStripItem_Click(object sender, EventArgs e)
        {
            CloseViewer();
        }

        /// <summary>
        /// Handles the Click event of the ZoomInMenuStripItem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void ZoomInMenuStripItem_Click(object sender, EventArgs e)
        {
            _zoomFactor += 15f;
            ViewerRTFTxtBx.ZoomFactor = (float)_zoomFactor / 100f;
        }

        /// <summary>
        /// Handles the Click event of the ZoomOutMenuStripItem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void ZoomOutMenuStripItem_Click(object sender, EventArgs e)
        {
            _zoomFactor -= 15f;
            ViewerRTFTxtBx.ZoomFactor = (float)_zoomFactor / 100f;
        }

        /// <summary>
        /// Handles the Click event of the ZoomResetMenuStripItem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void ZoomResetMenuStripItem_Click(object sender, EventArgs e)
        {
            _zoomFactor = 100f;
            ViewerRTFTxtBx.ZoomFactor = (float)_zoomFactor / 100f;
        }
    }
}
