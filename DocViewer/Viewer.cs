// --------------------------------
// Copyright 2026 Anthony van Leeuwen
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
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
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace DocViewer
{
    /// <summary>
    /// The DocViewer uses the WebView2 control to display HTML, XML, and PDF documents.  In addition, 
    /// it can also display text and image files.
    /// </summary>
    /// <seealso cref="System.Windows.Forms.Form" />
    /// <seealso cref="DocViewer.IViewer" />
    public partial class Viewer : Form, IViewer

    {
        // Form level variables
        // _filePath holds the path and name of the document to be viewed
        private string _filePath;

        private float _zoomFactor = 1.0f;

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
        /// Initializes a new instance of the <see cref="Viewer"/> class.
        /// </summary>
        public Viewer()
        {
            InitializeComponent();
            InitializeAsync();
        }

        /// <summary>
        /// Initializes the asynchronous.
        /// </summary>
        async void InitializeAsync()
        {
            await WebViewer.EnsureCoreWebView2Async(null);
        }

        /// <summary>
        /// Handles the Load event of the Viewer control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void Viewer_Load(object sender, EventArgs e)
        {
            // Open file if the filename has been defined by the calling program
            if (!string.IsNullOrEmpty(FileName))
            {
                string _ext = Path.GetExtension(FileName);
                if (!supportedExtensions.Contains(_ext.ToLower()))
                {
                    MessageBox.Show("Unsupported file format.");
                    FileNameTextSL.Text = string.Empty;
                    return;
                }
                else
                {
                    WebViewer.Source = new Uri(FileName);
                }
            }
        }

        /// <summary>
        /// Handles the Click event of the FileOpenMenuStripItem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void FileOpenMenuStripItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            //openFileDialog.Filter = "HTML Files (*.htm;*.html)|*.htm;*.html|PDF Files (*.pdf)|*.pdf|All Files (*.*)|*.*";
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
                    FileNameTextSL.Text = string.Empty;
                    return;
                }
                else
                {
                    WebViewer.Source = new Uri(FileName);
                }

                // Display File Name in Status Bar
                FileNameTextSL.Text = "Viewing: " + FileName;
            }
        }

        /// <summary>
        /// Handles the Click event of the CloseFileMenuStripItem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void CloseFileMenuStripItem_Click(object sender, EventArgs e)
        {
            WebViewer.Source = new Uri("about:blank");
            FileName = null;
        }

        /// <summary>
        /// Handles the Click event of the ExitMenuStripItem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void ExitMenuStripItem_Click(object sender, EventArgs e)
        {
            this.CloseViewer();
        }

        /// <summary>
        /// Handles the Click event of the ZoomInMenuStripItem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void ZoomInMenuStripItem_Click(object sender, EventArgs e)
        {
            _zoomFactor += 0.15f;
            WebViewer.ZoomFactor = _zoomFactor;
        }

        /// <summary>
        /// Handles the Click event of the ZoomOutMenuStripItem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void ZoomOutMenuStripItem_Click(object sender, EventArgs e)
        {
            _zoomFactor -= 0.15f;
            WebViewer.ZoomFactor = _zoomFactor;

        }

        /// <summary>
        /// Handles the Click event of the ZoomResetMenuStripItem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void ZoomResetMenuStripItem_Click(object sender, EventArgs e)
        {
            _zoomFactor = 1.0f;
            WebViewer.ZoomFactor = _zoomFactor;
        }
    }
}
