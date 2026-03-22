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
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace ImgViewer2
{
    public partial class Viewer : Form, IViewer
    {
        // Form level variables
        // _filePath holds the path and name of the document to be viewed
        private string _filePath;
        private string _ext;

        private PictureBox ViewerPictureBox = new PictureBox();

        private float ZoomFactor = 1.0f;
        private const float ZoomStep = 0.1f;
        //private float CurrentZoomSetting = 1.0f;

        // open file dialog variables
        private string imageFilter = "Image Files (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg|";
        private string vectorFilter = "Vector Files (*.wmf;*.emf;*.tif;*.tiff)|*.wmf;*.emf;*.tif;*.tiff|";
        private string gifFilter = "GIF Files (*.gif)|*.gif|";
        private string bitmapFilter = "Bitmap Files (*.bmp;*.ico)|*.bmp;*.ico|";
        private string allFilesFilter = "All Files (*.*)|*.*";

        private List<string> supportedExtensions = new List<string> { ".png", ".jpg", ".jpeg", ".bmp", ".tiff", ".tif", ".gif", ".wmf", ".emf", ".ico" };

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

            ViewerPanel.Controls.Add(ViewerPictureBox);
            ViewerPictureBox.SizeMode = PictureBoxSizeMode.AutoSize;

        }

        /// <summary>
        /// Handles the Load event of the Viewer control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void Viewer_Load(object sender, System.EventArgs e)
        {
            if (!string.IsNullOrEmpty(FileName))
            {
                _ext = Path.GetExtension(FileName).ToLower();

                // Load the image based on file extension
                if (!supportedExtensions.Contains(_ext))
                {
                    MessageBox.Show("Unsupported file format.");
                    ViewerStatusStripShowFileName.Text = string.Empty;
                    return;
                }
                else
                {
                    try
                    {
                        ViewerPictureBox.Load(FileName);
                        ViewerStatusStripShowFileName.Text = "Viewing: " + FileName;
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("File Open Error Encountered.", "File Open", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        FileName = string.Empty;
                        ViewerStatusStripShowFileName.Text = string.Empty;
                        return;
                    }
                }
            }
        }


        #region Menu Strip File Event Handlers

        /// <summary>
        /// Handles the Click event of the OpenFileMenuStripItem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void OpenFileMenuStripItem_Click(object sender, System.EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = imageFilter + vectorFilter + gifFilter + bitmapFilter + allFilesFilter;

            openFileDialog.RestoreDirectory = true;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                FileName = openFileDialog.FileName;
                _ext = Path.GetExtension(FileName).ToLower();

                // Load the image based on file extension
                if (!supportedExtensions.Contains(_ext))
                {
                    MessageBox.Show("Unsupported file format.");
                    ViewerStatusStripShowFileName.Text = string.Empty;
                    return;
                }
                else
                {
                    try
                    {
                        ViewerPictureBox.Load(FileName);
                        ViewerStatusStripShowFileName.Text = "Viewing: " + FileName;
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("File Open Error Encountered.", "File Open", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        FileName = string.Empty;
                        ViewerStatusStripShowFileName.Text = string.Empty;
                        return;
                    }
                }

                ViewerStatusStripShowFileName.Text = "Viewing: " + FileName;
            }
        }

        /// <summary>
        /// Handles the Click event of the CloseFileMenuStripItem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void CloseFileMenuStripItem_Click(object sender, System.EventArgs e)
        {
            ViewerPictureBox.Image = null;
            FileName = string.Empty;
            ViewerStatusStripShowFileName.Text = string.Empty;
        }

        /// <summary>
        /// Handles the Click event of the ExitMenuStripItem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void ExitMenuStripItem_Click(object sender, System.EventArgs e)
        {
            this.ViewerPictureBox.Dispose();
            this.CloseViewer();

        }

        #endregion Menu Strip File Event Handlers

        #region Menu Strip Zoom Event Handlers

        /// <summary>
        /// Handles the Click event of the zoomInToolStripMenuItem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void zoomInToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ZoomFactor += ZoomStep;
            ViewerPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            ViewerPictureBox.Width = (int)(ViewerPictureBox.Image.Width * ZoomFactor);
            ViewerPictureBox.Height = (int)(ViewerPictureBox.Image.Height * ZoomFactor);

        }

        /// <summary>
        /// Handles the Click event of the zoomOutToolStripMenuItem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void zoomOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ZoomFactor -= ZoomStep;
            ViewerPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            ViewerPictureBox.Width = (int)(ViewerPictureBox.Image.Width * ZoomFactor);
            ViewerPictureBox.Height = (int)(ViewerPictureBox.Image.Height * ZoomFactor);
        }

        /// <summary>
        /// Handles the Click event of the zoomFitToolStripMenuItem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void zoomFitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ZoomFactor = 1.0f;
            ViewerPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            ViewerPictureBox.Width = ViewerPanel.ClientSize.Width;
            ViewerPictureBox.Height = ViewerPanel.ClientSize.Height;
        }

        /// <summary>
        /// Handles the Click event of the zoomResetToolStripMenuItem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void zoomResetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ViewerPictureBox.SizeMode = PictureBoxSizeMode.AutoSize;
            ZoomFactor = 1.0f;

        }

        #endregion Menu Strip File Event Handlers
    }
}
