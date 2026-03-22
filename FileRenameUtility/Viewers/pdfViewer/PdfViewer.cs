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
using System.Collections.Generic;
using System.Windows.Forms;

namespace FileRenameUtility.Viewers.pdfViewer
{
    public partial class PdfViewer : Form, IViewer
    {
        // Form level variables
        // _filePath holds the path and name of the document to be viewed
        private string _filePath;

        /// <summary>
        /// The HTML filter
        /// </summary>
        private string pdfFilter = "PDF Files (*.pdf)|*.pdf|";
        //private string htmlFilter = "HTML Files (*.htm;*.html)|*.htm;*.html|";
        private string allFilesFilter = "All Files (*.*)|*.*";

        private List<string> supportedExtensions = new List<string> { ".pdf", ".htm", ".html", ".xml", ".txt", ".png", ".jpg" };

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
        /// Initializes a new instance of the <see cref="PdfViewer"/> class.
        /// </summary>
        public PdfViewer()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Handles the Load event of the PdfViewer control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void PdfViewer_Load(object sender, EventArgs e)
        {
            // Open file if the filename has been defined by the calling program
            try
            {
                if (!string.IsNullOrEmpty(FileName) && FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                {
                    WebViewer.Source = new Uri(FileName);
                    ViewerStatusLabelShowFileName.Text = "Viewing: " + FileName;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error opening file: " + FileName);
                ViewerStatusLabelShowFileName.Text = string.Empty;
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
            openFileDialog.Filter = pdfFilter + allFilesFilter;
            openFileDialog.Title = "Open Document File";
            openFileDialog.RestoreDirectory = true;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                FileName = openFileDialog.FileName;
                string _ext = System.IO.Path.GetExtension(FileName).ToLower();
                if (!supportedExtensions.Contains(_ext))
                {
                    MessageBox.Show("Unsupported file format: " + _ext);
                    return;
                }
                else
                {
                    WebViewer.Source = new Uri(FileName);
                }

                ViewerStatusLabelShowFileName.Text = "Viewing: " + FileName;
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
    }
}
