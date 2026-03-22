// --------------------------------
// Copyright 2026 Anthony van Leeuwen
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
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace FileRenameUtility.Viewers.DocViewer
{
    public partial class DocViewer : Form, IViewer
    {
        // Form level variables
        // _filePath holds the path and name of the document to be viewed
        private string _filePath;

        private float _zoomFactor = 1.0f;
        private const float ZoomStep = 0.15f;

        // open file dialog variables
        private string htmlFilter = "HTML Files (*.htm;*.html)|*.htm;*.html|";
        private string xmlFilter = "XML Files (*.xml)|*.xml|";
        private string textFilter = "Text Files (*.txt)|*.txt|";
        private string imageFilter = "Image Files (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg|";
        private string allFilesFilter = "All Files (*.*)|*.*";

        private List<string> supportedExtensions = new List<string> { ".htm", ".html", ".xml", ".txt", ".png", ".jpg", ".jpeg" };

        #region Properties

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

        #endregion Properties

        /// <summary>
        /// Initializes a new instance of the <see cref="DocViewer"/> class.
        /// </summary>
        public DocViewer()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Handles the Load event of the DocViewer control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void DocViewer_Load(object sender, EventArgs e)
        {
            // Open file if the filename has been defined by the calling program
            if (!string.IsNullOrEmpty(FileName))
            {
                string _ext = Path.GetExtension(FileName);
                if (!supportedExtensions.Contains(_ext.ToLower()))
                {
                    MessageBox.Show("Unsupported file format.");
                    StatusStripShowFileName.Text = string.Empty;
                    return;
                }
                else
                {
                    WebViewer.Source = new Uri(FileName);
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
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = htmlFilter + xmlFilter + textFilter + imageFilter + allFilesFilter;
            openFileDialog.Title = "Open Document File";
            openFileDialog.RestoreDirectory = true;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                FileName = openFileDialog.FileName;
                string _ext = Path.GetExtension(FileName);
                if (!supportedExtensions.Contains(_ext.ToLower()))
                {
                    MessageBox.Show("Unsupported file format.");
                    StatusStripShowFileName.Text = string.Empty;
                    return;
                }
                else
                {
                    WebViewer.Source = new Uri(FileName);
                }

                // Display File Name in Status Bar
                StatusStripShowFileName.Text = "Viewing: " + FileName;
            }
        }

        /// <summary>
        /// Handles the Click event of the closeToolStripMenuItem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void closeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WebViewer.Source = new Uri("about:blank");
            FileName = null;
        }

        /// <summary>
        /// Handles the Click event of the exitToolStripMenuItem1 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void exitToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            this.CloseViewer();
        }

        /// <summary>
        /// Handles the Click event of the zoomInToolStripMenuItem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void zoomInToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _zoomFactor += ZoomStep;
            WebViewer.ZoomFactor = _zoomFactor;
        }

        /// <summary>
        /// Handles the Click event of the zoomOutToolStripMenuItem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void zoomOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _zoomFactor -= ZoomStep;
            WebViewer.ZoomFactor = _zoomFactor;
        }

        /// <summary>
        /// Handles the Click event of the zoomResetToolStripMenuItem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void zoomResetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _zoomFactor = 1.0f;
            WebViewer.ZoomFactor = _zoomFactor;
        }
    }
}
