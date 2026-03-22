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
using System.IO;
using System.Windows.Forms;
using DocumentFormat.OpenXml.Packaging;
using OpenXmlPowerTools;

namespace FileRenameUtility.Viewers.DocxViewer
{
    public partial class DocxViewer : Form, IViewer
    {
        // _filePath holds the path and name of the document to be viewed
        private string _filePath;
        //private string _ext;
        private string _outputPath;

        private string docxFilter = "Word Documents (*.docx)|*.docx|";
        private string htmlFilter = "HTML Files (*.htm;*.html)|*.htm;*.html|";
        private string xpsFilter = "XPS Files (*.xps)|*.xps|";
        private string allFilesFilter = "All Files (*.*)|*.*";

        private List<string> supportedExtensions = new List<string> { ".docx", ".html", ".htm", ".xps" };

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
        /// Initializes a new instance of the <see cref="DocxViewer"/> class.
        /// </summary>
        public DocxViewer()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Handles the Load event of the DocxViewer control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void DocxViewer_Load(object sender, EventArgs e)
        {
            if (!String.IsNullOrEmpty(FileName))
            {
                string _ext = Path.GetExtension(FileName).ToLower();

                if (_ext == ".docx")
                {
                    ConvertDocxToHtml(FileName);
                    //ConvertDocxToXps(FileName);
                    ViewerWebBrowser.Navigate(_outputPath);
                }
                else if (!supportedExtensions.Contains(_ext))
                {
                    MessageBox.Show("Unsupported file format.");
                    FileName = string.Empty;
                    StatusStripShowFileName.Text = string.Empty;
                }
                else
                {
                    ViewerWebBrowser.Url = new Uri(FileName);
                    StatusStripShowFileName.Text = $"Viewing: {Path.GetFileName(FileName)}";
                }
                StatusStripShowFileName.Text = $"Viewing: {Path.GetFileName(FileName)}";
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
            openFileDialog.Filter = docxFilter + htmlFilter + xpsFilter + allFilesFilter;
            openFileDialog.Title = "Open Document File";
            openFileDialog.RestoreDirectory = true;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                FileName = openFileDialog.FileName;
                string _ext = Path.GetExtension(FileName).ToLower();

                if (_ext == ".docx")
                {
                    ConvertDocxToHtml(FileName);
                    ViewerWebBrowser.Navigate(_outputPath);
                }
                else if (!supportedExtensions.Contains(_ext))
                {
                    MessageBox.Show("Unsupported file format.");
                    FileName = string.Empty;
                    StatusStripShowFileName.Text = string.Empty;
                }
                else
                {
                    ViewerWebBrowser.Url = new Uri(FileName);
                    StatusStripShowFileName.Text = FileName.ToString();
                }
            }
            StatusStripShowFileName.Text = FileName.ToString(); // not needed
        }

        /// <summary>
        /// Handles the Click event of the closeToolStripMenuItem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void closeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ViewerWebBrowser.Navigate("about:blank");
            _outputPath = string.Empty;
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
        /// Closes the viewer.
        /// </summary>
        public void CloseViewer()
        {
            this.Close();
        }

        /// <summary>
        /// Converts the docx to HTML.
        /// </summary>
        /// <param name="docxFilePath">The docx file path.</param>
        private void ConvertDocxToHtml(string docxFilePath)
        {
            using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(docxFilePath, true))
            {
                HtmlConverterSettings settings = new HtmlConverterSettings()
                {
                    PageTitle = Path.GetFileNameWithoutExtension(docxFilePath),
                    FabricateCssClasses = true,
                    CssClassPrefix = "docx-",
                    RestrictToSupportedLanguages = false,
                    RestrictToSupportedNumberingFormats = false,
                };

                var htmlElement = HtmlConverter.ConvertToHtml(wordDoc, settings);

                string htmlString = htmlElement.ToString(System.Xml.Linq.SaveOptions.DisableFormatting);
                _outputPath = Path.ChangeExtension(docxFilePath, ".html");
                File.WriteAllText(_outputPath, htmlString, System.Text.Encoding.UTF8);
            }
        }
    }
}
