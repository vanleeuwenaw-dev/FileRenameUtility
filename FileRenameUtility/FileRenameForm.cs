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
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using FileRenameUtility.Properties;

[assembly: CLSCompliant(true)]
namespace FileRenameUtility
{
    /// <summary>
    /// FileRenameForm is the main form in this application.  It allows the user to select a Source
    /// directory and a Target directory.  Source files are viewed one at a time, internal information
    /// examined and the user can enter the information onto the form to generate a new file name.  The
    /// new file will be copied with the new name in the target directory.  Data entered by the user is 
    /// recorded in an XML log file.
    /// </summary>
    public partial class FileRenameForm : Form
    {
        private string SourceDirectory;
        private string DestinationDirectory;
        private string LogFileDirectory;
        private string LogFileName;

        private string[] myDirs;

        private string SourceFullFileName;
        private string SourceShortFileName;
        private string SourceFileNameExtension;
        private string DestinationFileName;

        private string[] Files;
        private HashSet<string> FilesProcessed = new HashSet<string>();
        private Queue<string> FilesToProcess = new Queue<string>();
        private string FilesProcessedLog;

        // Create an XML document object to create the log file
        private XmlDocument xmlDoc = new XmlDocument();

        // Create a validation object to validate user input
        private Validation validation = new Validation();

        // Viewer objects
        private Viewers.DocxViewer.DocxViewer docxViewer;
        private Viewers.pdfViewer.PdfViewer pdfViewer;
        private Viewers.rtfViewer.RtfViewer rtfViewer;
        private Viewers.DocViewer.DocViewer docViewer;
        private Viewers.ImgViewer.ImageViewer imageViewer;

        /// <summary>
        /// Initializes a new instance of the FileRenameForm class.
        /// </summary>
        public FileRenameForm()
        {
            this.InitializeComponent();

            // Get the version from the executing assembly
            Version version = Assembly.GetExecutingAssembly().GetName().Version;

            // set labels in the status bar
            StatusStripSoftwareVersionLbl.Text = $"File Collection Utility - Version: {version}".PadLeft(80);
            StatusStripLicenseLbl.Text = "Licensed under Apache 2.0".PadLeft(50);
        }

        /// <summary>
        /// Form Load event for the FileRenameForm
        /// </summary>
        /// <param name="sender">Event Originator.</param>
        /// <param name="e">Event Arguments.</param>
        private void FileRenameForm_Load(object sender, EventArgs e)
        {
            if (Settings.Default.IsFirstRun)
            {
                Properties.Settings.Default.SourceDirectory = string.Empty;
                Properties.Settings.Default.TargetDirectory = string.Empty;
                Properties.Settings.Default.LogFileDirectory = string.Empty;
                Properties.Settings.Default.LogFileName = string.Empty;
                Properties.Settings.Default.IsFirstRun = false;
                Properties.Settings.Default.FilesProcessedLog = string.Empty;
                Properties.Settings.Default.Save();
            }

            // Get the version from the executing assembly
            Version version = Assembly.GetExecutingAssembly().GetName().Version;

            // Get Source and Target directory and log file settings
            CheckDirectorySettings();

            // Set the event date mask and validating type
            txtEventDate.Mask = "00/00/0000";
            txtEventDate.ValidatingType = typeof(DateTime);
            txtEventDate.TypeValidationCompleted += TxtEventDate_TypeValidationCompleted;

            // Load the list of processed files from the log file to the HashSet
            LoadProcessedFiles();

            // Get the files in the directory so the user can select the file
            Files = Directory.GetFiles(SourceDirectory, "*.*", SearchOption.AllDirectories);

            // Enqueue the files that have not been processed yet
            FilesToProcess = new Queue<string>();

            // Enqueue files that have not been processed yet if not listed in the FilesProcessed log
            foreach (string file in Files)
            {
                if (!FilesProcessed.Contains(file))
                {
                    FilesToProcess.Enqueue(file);
                }
            }

            // Set the file count label
            int fileCount = FilesToProcess.Count;

            // Clear textboxes and reset controls
            ClearControls();
        }

        /// <summary>
        /// Handles the TypeValidationCompleted event of the TxtEventDate control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="TypeValidationEventArgs"/> instance containing the event data.</param>
        private void TxtEventDate_TypeValidationCompleted(object sender, TypeValidationEventArgs e)
        {
            if (!e.IsValidInput)
            {
                MessageBox.Show("Invalid date format. Please enter a valid date in the format MM/DD/YYYY.", "FileRenameUtility: Invalid Date", MessageBoxButtons.OK);
                txtEventDate.Focus();
            }
            else
            {
                // Format the date to MMDDYYYY for the file name
                DateTime eventDate = (DateTime)e.ReturnValue;
                txtEventDate.Text = eventDate.ToString("MM/dd/yyyy");
            }
        }

        #region Settings

        /// <summary>
        /// Saves the settings programmatically.
        /// </summary>
        private void SaveSettings()
        {
            // Verify that directory names are valid
            if (string.IsNullOrEmpty(this.txtSourceDirectory.Text.Trim()) || string.IsNullOrEmpty(this.txtTargetDirectory.Text.Trim())
                || string.IsNullOrEmpty(this.txtLogFileDirectory.Text.Trim()) || string.IsNullOrEmpty(this.txtLogFileName.Text.Trim())
                || string.IsNullOrEmpty(this.txtProcessedFileLog.Text.Trim()))
            {
                MessageBox.Show("Please enter valid directory names and log file name before saving settings.", "FileRenameUtility: ", MessageBoxButtons.OK);
                return;
            }
            SourceDirectory = this.txtSourceDirectory.Text.Trim();
            DestinationDirectory = this.txtTargetDirectory.Text.Trim();
            LogFileDirectory = this.txtLogFileDirectory.Text.Trim();
            LogFileName = this.txtLogFileName.Text.Trim();
            FilesProcessedLog = this.txtProcessedFileLog.Text.Trim();

            // Save configuration settings into the settings file
            Properties.Settings.Default.SourceDirectory = SourceDirectory.ToString();
            Properties.Settings.Default.TargetDirectory = DestinationDirectory.ToString();
            Properties.Settings.Default.LogFileDirectory = LogFileDirectory.ToString();
            Properties.Settings.Default.LogFileName = LogFileName.ToString();
            Properties.Settings.Default.IsFirstRun = false;
            Properties.Settings.Default.FilesProcessedLog = FilesProcessedLog.ToString();
            Properties.Settings.Default.Save();
        }

        /// <summary>
        /// Checks the directory settings.
        /// </summary>
        private void CheckDirectorySettings()
        {
            // Retrieve configuration settings from the settings file
            SourceDirectory = Properties.Settings.Default.SourceDirectory.ToString();
            DestinationDirectory = Properties.Settings.Default.TargetDirectory.ToString();
            LogFileDirectory = Properties.Settings.Default.LogFileDirectory.ToString();
            LogFileName = Properties.Settings.Default.LogFileName.ToString();
            FilesProcessedLog = Properties.Settings.Default.FilesProcessedLog.ToString();

            // Check to make sure none of the values are empty.
            if (string.IsNullOrEmpty(SourceDirectory) || string.IsNullOrEmpty(DestinationDirectory) || string.IsNullOrEmpty(LogFileDirectory) || string.IsNullOrEmpty(LogFileName) || string.IsNullOrEmpty(FilesProcessedLog))
            {
                // Switch to Directory Tab
                this.tabControl1.SelectedTab = tabPage2;
                this.tabPage2.Show();

                // Show message to user to enter directory names
                string message = "Please set the source, destination, and log file directories.  Specify a logfile name and then press the Save Settings button!";
                MessageBox.Show(message, "FileRenameUtility: ", MessageBoxButtons.OK);
            }
            else
            {
                LoadDirectorySettings();
            }
        }

        /// <summary>
        /// Loads the directory settings.
        /// </summary>
        private void LoadDirectorySettings()
        {
            // Retrieve configuration settings from the settings file
            SourceDirectory = Properties.Settings.Default.SourceDirectory.ToString();
            DestinationDirectory = Properties.Settings.Default.TargetDirectory.ToString();
            LogFileDirectory = Properties.Settings.Default.LogFileDirectory.ToString();
            LogFileName = Properties.Settings.Default.LogFileName.ToString();
            FilesProcessedLog = Properties.Settings.Default.FilesProcessedLog.ToString();

            if (!string.IsNullOrEmpty(SourceDirectory))
            {
                txtSourceDirectory.Text = SourceDirectory;
                GetFileNamesFromDirectory(SourceDirectory);
            }

            if (!string.IsNullOrEmpty(DestinationDirectory))
            {
                txtTargetDirectory.Text = DestinationDirectory;
            }

            if (!string.IsNullOrEmpty(LogFileDirectory))
            {
                txtLogFileDirectory.Text = LogFileDirectory;
            }

            if (!string.IsNullOrEmpty(LogFileName))
            {
                txtLogFileName.Text = LogFileName;
            }

            if (!string.IsNullOrEmpty(FilesProcessedLog))
            {
                txtProcessedFileLog.Text = FilesProcessedLog;
            }
        }

        /// <summary>
        /// Handles the Click event of the btnSaveSettingsCmd control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void btnSaveSettingsCmd_Click(object sender, EventArgs e)
        {
            // Save configuration settings into the settings file
            SaveSettings();
        }


        #endregion Configuration Settings

        #region Source And Target

        /// <summary>
        /// Handles the click event for the btnSourceDirectory button.
        /// </summary>
        /// <param name="sender">Event Originator.</param>
        /// <param name="e">Event Arguments.</param>
        private void btnSourceDirectory_Click(object sender, EventArgs e)
        {
            SourceDirectory = string.Empty;

            FolderBrowserDialog fbd = new FolderBrowserDialog();
            fbd.RootFolder = Environment.SpecialFolder.MyComputer;
            fbd.Description = "Select Folder with Source Files:";
            fbd.ShowNewFolderButton = false;
            if (fbd.ShowDialog() == DialogResult.OK)
            {
                SourceDirectory = fbd.SelectedPath.ToString();
            }

            txtSourceDirectory.Text = SourceDirectory;

            if (!string.IsNullOrEmpty(SourceDirectory))
            {
                GetFileNamesFromDirectory(SourceDirectory);
            }
            else
            {
                MessageBox.Show("Invalid Directory Name Provided!", "FileRenameUtility: Directory Error", MessageBoxButtons.OK);
                SourceDirectory = string.Empty;
            }
        }

        /// <summary>
        /// Handles the click event for the btnTargetDirectory button.
        /// </summary>
        /// <param name="sender">Event Originator.</param>
        /// <param name="e">Event Arguments.</param>
        private void btnTargetDirectory_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();
            fbd.RootFolder = Environment.SpecialFolder.MyComputer;

            fbd.Description = "Select Folder To Deposit Renamed Files:";
            fbd.ShowNewFolderButton = true;
            if (fbd.ShowDialog() == DialogResult.OK)
            {
                DestinationDirectory = fbd.SelectedPath.ToString();
            }

            this.txtTargetDirectory.Text = this.DestinationDirectory;
        }

        // <summary>
        // btnGetFileName_Click handles the GetFileName button click event
        // </summary>
        // <param name="sender">Event Originator.</param>
        // <param name="e">Event Arguments.</param>
        private void btnGetFileName_Click(object sender, EventArgs e)
        {
            string myFilter = "txt files (*.txt)|*.txt|All Files (*.*)|*.*";
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.InitialDirectory = SourceDirectory;
            ofd.FilterIndex = 2;
            ofd.Filter = myFilter;
            ofd.CheckFileExists = true;

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                // get the full file path names
                SourceFullFileName = ofd.FileName.ToString();
                SourceShortFileName = GetShortFileName(SourceFullFileName.ToString());
                SourceFileNameExtension = GetFileExtension(SourceFullFileName.ToString());
                txtSourceFileName.Focus();
                txtSourceFileName.Text = SourceShortFileName;
            }
        }

        /// <summary>
        /// Handles the Click event of the btnLogFileDirectory control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void btnLogFileDirectory_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();
            fbd.RootFolder = Environment.SpecialFolder.MyComputer;

            fbd.Description = "Select Log File directory:";
            fbd.ShowNewFolderButton = true;
            if (fbd.ShowDialog() == DialogResult.OK)
            {
                LogFileDirectory = fbd.SelectedPath.ToString();
            }

            txtLogFileDirectory.Text = LogFileDirectory;
        }

        /// <summary>
        /// Handles the Click event of the btnGetLogFileName control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void btnGetLogFileName_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog()
            {
                Title = "Open or Create Log File:",
                Filter = "xml files (*.xml)|*.xml|txt files (*.txt)|*.txt|All Files (*.*)|*.*",
                InitialDirectory = LogFileDirectory,
                CheckFileExists = false, // allow creation of new file
                ValidateNames = true // ensure valid file names
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                // get the full file path names
                string filePath = ofd.FileName.ToString();

                try
                {
                    // Check if the file exists - create if it does not
                    if (!File.Exists(filePath))
                    {
                        // Create the log file
                        CreateLogFile(filePath);
                    }
                    LogFileName = ofd.FileName.ToString();
                    txtLogFileName.Text = LogFileName.ToString();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error creating log file: " + ex.Message, "FileRenameUtility: Log File Error", MessageBoxButtons.OK);
                    return;
                }
            }
        }

        /// <summary>
        /// Handles the Click event of the btnGetProcessedFileLog control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void btnGetProcessedFileLog_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog()
            {
                Title = "Open or Create Processed File Loge:",
                Filter = "txt files (*.txt)|*.txt|All Files (*.*)|*.*",
                InitialDirectory = LogFileDirectory,
                CheckFileExists = false, // allow creation of new file
                ValidateNames = true // ensure valid file names
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                // get the full file path names
                string filePath = ofd.FileName.ToString();

                try
                {
                    // Check if the file exists - create if it does not
                    if (!File.Exists(filePath))
                    {
                        // Create the log file
                        CreateFilesProcessedLogFile(filePath);
                    }
                    FilesProcessedLog = ofd.FileName.ToString();
                    txtProcessedFileLog.Text = FilesProcessedLog.ToString();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error creating Files Processed Log: " + ex.Message, "FileRenameUtility: Files Processed Log File Error", MessageBoxButtons.OK);
                    return;
                }
            }
        }

        private void txtLogFileName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSourceDirectory_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtTargetDirectory_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtLogFileDirectory_TextChanged(object sender, EventArgs e)
        {
        }

        #endregion Source And Target

        #region Form Controls

        /// <summary>
        /// Handles the CheckedChanged event of the rbtnBirthRecord control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void rbtnBirthRecord_CheckedChanged(object sender, EventArgs e)
        {
            lblPerson1.Text = "Child:";
            lblPerson2.Text = "Father";
            lblPerson3.Text = "Mother";
            lblPerson4.Text = "Witness 1:";
            lblPerson5.Text = "Witness 2:";
            lblPerson6.Text = "Witness 3:";
            lblPerson7.Text = "Witness 4";
        }

        /// <summary>
        /// Handles the CheckedChanged event of the rbtnBaptismRecord control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void rbtnBaptismRecord_CheckedChanged(object sender, EventArgs e)
        {
            lblPerson1.Text = "Child:";
            lblPerson2.Text = "Father";
            lblPerson3.Text = "Mother";
            lblPerson4.Text = "Witness 1:";
            lblPerson5.Text = "Witness 2:";
            lblPerson6.Text = "Witness 3:";
            lblPerson7.Text = "Witness 4";
        }

        /// <summary>
        /// Handles the CheckedChanged event of the rbtnMarriageRecord control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void rbtnMarriageRecord_CheckedChanged(object sender, EventArgs e)
        {
            lblPerson1.Text = "Groom:";
            lblPerson2.Text = "Bride";
            lblPerson3.Text = "Father/Groom:";
            lblPerson4.Text = "Mother/Groom:";
            lblPerson5.Text = "Father/Bride:";
            lblPerson6.Text = "Mother/Bride:";
            lblPerson7.Text = "Other:";
        }

        /// <summary>
        /// Handles the CheckedChanged event of the rbtnDeathRecord control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void rbtnDeathRecord_CheckedChanged(object sender, EventArgs e)
        {
            lblPerson1.Text = "Decedent:";
            lblPerson2.Text = "Spouse";
            lblPerson3.Text = "Father:";
            lblPerson4.Text = "Mother:";
            lblPerson5.Text = "Person 5:";
            lblPerson6.Text = "Person 6:";
            lblPerson7.Text = "Person 7:";
        }

        /// <summary>
        /// Handles the CheckedChanged event of the rbtnBurialRecord control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void rbtnBurialRecord_CheckedChanged(object sender, EventArgs e)
        {
            lblPerson1.Text = "Decedent:";
            lblPerson2.Text = "Spouse";
            lblPerson3.Text = "Father:";
            lblPerson4.Text = "Mother:";
            lblPerson5.Text = "Person 5:";
            lblPerson6.Text = "Person 6:";
            lblPerson7.Text = "Person 7:";
        }

        /// <summary>
        /// Handles the CheckedChanged event of the rbtnOtherRecord control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void rbtnOtherRecord_CheckedChanged(object sender, EventArgs e)
        {
            lblPerson1.Text = "Person 1:";
            lblPerson2.Text = "Person 2:";
            lblPerson3.Text = "Person 3:";
            lblPerson4.Text = "Person 4:";
            lblPerson5.Text = "Person 5:";
            lblPerson6.Text = "Person 6:";
            lblPerson7.Text = "Person 7:";
        }

        /// <summary>
        /// Handles the CheckedChanged event of the rbtnPhotoRecord control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void rbtnPhotoRecord_CheckedChanged(object sender, EventArgs e)
        {
            lblPerson1.Text = "Person 1:";
            lblPerson2.Text = "Person 2:";
            lblPerson3.Text = "Person 3:";
            lblPerson4.Text = "Person 4:";
            lblPerson5.Text = "Person 5:";
            lblPerson6.Text = "Person 6:";
            lblPerson7.Text = "Person 7:";
        }

        /// <summary>
        /// Handles the ViewFile button click event.
        /// </summary>
        /// <param name="sender">Event Originator.</param>
        /// <param name="e">Event Arguments.</param>
        private void btnViewFileCmd_Click(object sender, EventArgs e)
        {
            // verify a file extension exists
            if (string.IsNullOrEmpty(this.SourceFileNameExtension))
            {
                return;
            }

            string fileExtension = this.SourceFileNameExtension.ToUpperInvariant();

            switch (fileExtension)
            {
                case ".DOCX":
                case ".DOC":
                case ".XPS":
                    // docxViewer2
                    this.docxViewer = new Viewers.DocxViewer.DocxViewer();
                    this.docxViewer.FileName = this.SourceFullFileName;
                    this.docxViewer.Show();
                    break;
                case ".PDF":
                    // pdfViewer
                    this.pdfViewer = new Viewers.pdfViewer.PdfViewer();
                    this.pdfViewer.FileName = this.SourceFullFileName;
                    this.pdfViewer.Show();
                    break;
                case ".TXT":
                case ".RTF":
                case ".XML":
                    // rtfViewer
                    this.rtfViewer = new Viewers.rtfViewer.RtfViewer();
                    this.rtfViewer.FileName = this.SourceFullFileName;
                    this.rtfViewer.Show();
                    break;
                case ".HTM":
                case ".HTML":
                    // DocViewer
                    this.docViewer = new Viewers.DocViewer.DocViewer();
                    this.docViewer.FileName = this.SourceFullFileName;
                    this.docViewer.Show();
                    break;
                case ".TIFF":
                case ".TIF":
                case ".JFIF":
                case ".JPEG":
                case ".JPG":
                case ".WMF":
                case ".EMF":
                case ".PNG":
                case ".GIF":
                case ".ICO":
                case ".BMP":
                    // imageViewer
                    this.imageViewer = new Viewers.ImgViewer.ImageViewer();
                    this.imageViewer.FileName = this.SourceFullFileName;
                    this.imageViewer.Show();
                    break;
                default:
                    // just return
                    break;
            }
        }

        /// <summary>
        /// Handles NextFile button click event.
        /// </summary>
        /// <param name="sender">Event Originator.</param>
        /// <param name="e">Event Arguments.</param>
        private void btnNextFileCmd_Click(object sender, EventArgs e)
        {
            // Reset controls and textboxes to empty values for the next file
            this.ClearControls();

            if (FilesToProcess.Count > 0)
            {
                SourceFullFileName = FilesToProcess.Dequeue();
                SourceShortFileName = GetShortFileName(SourceFullFileName);
                SourceFileNameExtension = GetFileExtension(SourceFullFileName);
                txtSourceFileName.Focus();
                txtSourceFileName.Text = SourceShortFileName;
            }
            else
            {
                MessageBox.Show("No more files to process in the source directory.", "FileRenameUtility: No More Files", MessageBoxButtons.OK);
                txtSourceFileName.Text = string.Empty;
            }
        }

        /// <summary>
        /// GetRecordType() returns the record type indicated on the form.
        /// </summary>
        /// <returns>Returns a string consisting of the record type.</returns>
        private string GetRecordType()
        {
            string strRecordType = string.Empty;

            if (rbtnBirthRecord.Checked == true)
            {
                strRecordType = "BI";
            }
            else if (rbtnBaptismRecord.Checked == true)
            {
                strRecordType = "BP";
            }
            else if (rbtnBurialRecord.Checked == true)
            {
                strRecordType = "BR";
            }
            else if (rbtnDeathRecord.Checked == true)
            {
                strRecordType = "DR";
            }
            else if (rbtnMarriageRecord.Checked == true)
            {
                strRecordType = "MR";
            }
            else if (rbtnOtherRecord.Checked == true)
            {
                strRecordType = "OR";
            }
            else if (rbtnPhotoRecord.Checked == true)
            {
                strRecordType = "PH";
            }

            return strRecordType;
        }

        /// <summary>
        /// ClearControls() resets the controls on the form.
        /// </summary>
        private void ClearControls()
        {
            this.rbtnOtherRecord.Checked = true;
            this.txtEventDate.Text = string.Empty;

            this.txtPerson1FirstName.Text = string.Empty;
            this.txtPerson1MiddleName.Text = string.Empty;
            this.txtPerson1LastName.Text = string.Empty;
            this.txtPerson1Age.Text = string.Empty;
            this.txtPerson1BirthPlace.Text = string.Empty;
            this.txtPerson1Occupation.Text = string.Empty;

            this.txtPerson2FirstName.Text = string.Empty;
            this.txtPerson2MiddleName.Text = string.Empty;
            this.txtPerson2LastName.Text = string.Empty;
            this.txtPerson2Age.Text = string.Empty;
            this.txtPerson2BirthPlace.Text = string.Empty;
            this.txtPerson2Occupation.Text = string.Empty;

            this.txtPerson3FirstName.Text = string.Empty;
            this.txtPerson3MiddleName.Text = string.Empty;
            this.txtPerson3LastName.Text = string.Empty;
            this.txtPerson3Age.Text = string.Empty;
            this.txtPerson3BirthPlace.Text = string.Empty;
            this.txtPerson3Occupation.Text = string.Empty;

            this.txtPerson4FirstName.Text = string.Empty;
            this.txtPerson4MiddleName.Text = string.Empty;
            this.txtPerson4LastName.Text = string.Empty;
            this.txtPerson4Age.Text = string.Empty;
            this.txtPerson4BirthPlace.Text = string.Empty;
            this.txtPerson4Occupation.Text = string.Empty;

            this.txtPerson5FirstName.Text = string.Empty;
            this.txtPerson5MiddleName.Text = string.Empty;
            this.txtPerson5LastName.Text = string.Empty;
            this.txtPerson5Age.Text = string.Empty;
            this.txtPerson5BirthPlace.Text = string.Empty;
            this.txtPerson5Occupation.Text = string.Empty;

            this.txtPerson6FirstName.Text = string.Empty;
            this.txtPerson6MiddleName.Text = string.Empty;
            this.txtPerson6LastName.Text = string.Empty;
            this.txtPerson6Age.Text = string.Empty;
            this.txtPerson6BirthPlace.Text = string.Empty;
            this.txtPerson6Occupation.Text = string.Empty;

            this.txtPerson7FirstName.Text = string.Empty;
            this.txtPerson7MiddleName.Text = string.Empty;
            this.txtPerson7LastName.Text = string.Empty;
            this.txtPerson7Age.Text = string.Empty;
            this.txtPerson7BirthPlace.Text = string.Empty;
            this.txtPerson7Occupation.Text = string.Empty;
        }

        /// <summary>
        /// Handles the GenerateFileName button click event.
        /// </summary>
        /// <param name="sender">Event Originator.</param>
        /// <param name="e">Event Arguments.</param>
        /// <remarks>We need to change this code to provide a unique file name</remarks>
        private void btnGenerateFileName_Click(object sender, EventArgs e)
        {
            // Generate a unique file name
            this.MakeUniqueFileName();
            txtTargetFileName.Text = DestinationFileName;
        }

        /// <summary>
        /// Handles the CloseForm button event.
        /// </summary>
        /// <param name="sender">Event Originator.</param>
        /// <param name="e">Event Arguments.</param>
        private void btnCloseFormCmd_Click(object sender, EventArgs e)
        {
            // Save configuration settings into the settings file
            Properties.Settings.Default.SourceDirectory = SourceDirectory.ToString();
            Properties.Settings.Default.TargetDirectory = DestinationDirectory.ToString();
            Properties.Settings.Default.LogFileDirectory = LogFileDirectory.ToString();
            Properties.Settings.Default.LogFileName = LogFileName.ToString();
            Properties.Settings.Default.FilesProcessedLog = FilesProcessedLog.ToString();
            Properties.Settings.Default.Save();
            Properties.Settings.Default.Upgrade();

            this.Close();
        }

        #endregion Form Controls

        #region FileName Routines

        /// <summary>
        /// Generates the partial name of the file.
        /// </summary>
        /// <param name="pRecordType">Type of the p record.</param>
        /// <param name="pEventDate">The p event date.</param>
        /// <param name="pPerson1">The p person1.</param>
        /// <param name="pPerson2">The p person2.</param>
        /// <returns>Partial file name</returns>
        private string GeneratePartialFileName(string pRecordType, string pEventDate, string pPerson1, string pPerson2)
        {
            string firstPerson;
            string secondPerson;
            string eventDate;
            string recordType;

            firstPerson = pPerson1;
            secondPerson = pPerson2;
            eventDate = pEventDate;
            recordType = pRecordType;

            // Build the new filename
            StringBuilder newFileName = new StringBuilder();
            newFileName.Append(recordType.Trim());
            newFileName.Append("_");
            newFileName.Append(eventDate.Trim());
            newFileName.Append("_");
            newFileName.Append(firstPerson.Trim());

            // Obtain Spouse Name for marriage record
            if (recordType.Equals("MR") && !string.IsNullOrEmpty(secondPerson))
            {
                // insert a delimeter between first and second persons
                newFileName.Append("_&_");
                newFileName.Append(secondPerson.Trim());
            }

            return newFileName.ToString();
        }

        /// <summary>
        /// Makes the name of the unique file.
        /// </summary>
        private void MakeUniqueFileName()
        {
            string partialFileName;
            string fileExtension;

            string firstPerson;
            string secondPerson;
            string eventDate;
            string recordType;

            Person person1 = this.GetPerson1();
            Person person2 = this.GetPerson2();
            firstPerson = this.GetPersonName(person1);
            secondPerson = this.GetPersonName(person2);
            eventDate = this.GetEventDate();

            // the following code is not needed
            if (string.IsNullOrEmpty(eventDate))
            {
                // return if no valid event date
                return;
            }

            recordType = this.GetRecordType();

            // Get the partial file name
            partialFileName = this.GeneratePartialFileName(recordType, eventDate, firstPerson, secondPerson);

            // Get the file extension
            fileExtension = this.GetFileExtension(this.SourceShortFileName);

            string newFileName = partialFileName + fileExtension;

            DestinationFileName = Path.Combine(DestinationDirectory, newFileName);

            FileInfo fi = new FileInfo(DestinationFileName);
            string basename = fi.FullName.Substring(0, fi.FullName.Length - fi.Extension.Length);
            string extension = fi.Extension;

            int i = 1;

            while (fi.Exists)
            {
                fi = new FileInfo(string.Format(CultureInfo.CurrentCulture, "{0}({1}){2}", basename, i++, extension));
            }

            DestinationFileName = fi.FullName;

        }

        /// <summary>
        /// GetFilesFromDirectory method gets the files from the directory supplied in the argument.
        /// Files are placed in the myDirs string array.
        /// </summary>
        /// <param name="pDirectory">Name of directory from which to obtain files</param>
        private void GetFileNamesFromDirectory(string pDirectory)
        {
            int count;

            DirectoryInfo myDirInfo = new DirectoryInfo(pDirectory);

            if (myDirInfo.Exists == false)
            {
                MessageBox.Show("Cannot find directory. Re-enter.", "Directory Not Found", MessageBoxButtons.OK);
                this.txtSourceDirectory.Focus();
                return;
            }

            this.myDirs = Directory.GetFiles(pDirectory);
            count = this.myDirs.Length;

            // Report the number of files found in the status strip
            this.StatusStripRecordsLoadedLbl.Text = count.ToString(CultureInfo.CurrentCulture) + " Records Loaded";
        }

        /// <summary>
        /// CapitalizeNames will capitalize all first and middle names
        /// </summary>
        /// <param name="name">input name</param>
        /// <returns>A string with first letters capitalized.</returns>
        private string CapitalizeNames(string name)
        {
            return System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(name);
        }

        #endregion FileName Routines

        #region Person

        /// <summary>
        /// GetPersonName returns the persons complete name with blanks and underlines.
        /// </summary>
        /// <param name="myPerson">The person object is passed from which a persons name is assembled.</param>
        /// <returns>Returns a person's complete name.</returns>
        private string GetPersonName(Person myPerson)
        {
            // Get the different parts of the name
            string firstName = myPerson.FirstName;
            string middleName = myPerson.MiddleName;
            string lastName = myPerson.LastName;

            // Assemble the parts into person 1 name
            StringBuilder personName = new StringBuilder();
            if (firstName.Length > 0)
            {
                firstName = firstName.Replace(" ", "_");
            }
            else
            {
                firstName = "No_First_Name";
            }

            personName.Append(firstName);
            personName.Append("_");

            // 8/15/2010 AVL - assume multiple middlenames could occur.
            if (middleName.Length > 0)
            {
                middleName = middleName.Replace(" ", "_");
                personName.Append(middleName);
                personName.Append("_");
            }

            if (lastName.Length > 0)
            {
                lastName = lastName.Replace(" ", "_");
            }
            else
            {
                lastName = "No_Last_Name";
            }

            personName.Append(lastName.ToString());

            return personName.ToString();
        }

        /// <summary>
        /// Gets the person1.
        /// </summary>
        /// <returns></returns>
        private Person GetPerson1()
        {
            Person person1 = new Person();
            person1.FirstName = this.GetName(this.txtPerson1FirstName.Text.Trim());
            person1.MiddleName = this.GetName(this.txtPerson1MiddleName.Text.Trim());
            person1.LastName = this.GetName(this.txtPerson1LastName.Text.Trim());
            person1.BirthPlace = this.GetName(this.txtPerson1BirthPlace.Text.Trim());
            person1.Age = this.GetAge(this.txtPerson1Age.Text.Trim());
            person1.Occupation = this.GetName(this.txtPerson1Occupation.Text.Trim());
            person1.Role = this.lblPerson1.Text.Replace(":", string.Empty);
            return person1;
        }

        /// <summary>
        /// Gets the person2.
        /// </summary>
        /// <returns></returns>
        private Person GetPerson2()
        {
            Person person2 = new Person();
            person2.FirstName = this.GetName(this.txtPerson2FirstName.Text.Trim());
            person2.MiddleName = this.GetName(this.txtPerson2MiddleName.Text.Trim());
            person2.LastName = this.GetName(this.txtPerson2LastName.Text.Trim());
            person2.BirthPlace = this.GetName(this.txtPerson2BirthPlace.Text.Trim());
            person2.Age = this.GetAge(this.txtPerson2Age.Text.Trim());
            person2.Occupation = this.GetName(this.txtPerson2Occupation.Text.Trim());
            person2.Role = this.lblPerson2.Text.Replace(":", string.Empty);
            return person2;
        }

        /// <summary>
        /// Gets the person3.
        /// </summary>
        /// <returns></returns>
        private Person GetPerson3()
        {
            Person person3 = new Person();
            person3.FirstName = this.GetName(this.txtPerson3FirstName.Text.Trim());
            person3.MiddleName = this.GetName(this.txtPerson3MiddleName.Text.Trim());
            person3.LastName = this.GetName(this.txtPerson3LastName.Text.Trim());
            person3.BirthPlace = this.GetName(this.txtPerson3BirthPlace.Text.Trim());
            person3.Age = this.GetAge(this.txtPerson3Age.Text.Trim());
            person3.Occupation = this.GetName(this.txtPerson3Occupation.Text.Trim());
            person3.Role = this.lblPerson3.Text.Replace(":", string.Empty);
            return person3;
        }

        /// <summary>
        /// Gets the person4.
        /// </summary>
        /// <returns></returns>
        private Person GetPerson4()
        {
            Person person4 = new Person();
            person4.FirstName = this.GetName(this.txtPerson4FirstName.Text.Trim());
            person4.MiddleName = this.GetName(this.txtPerson4MiddleName.Text.Trim());
            person4.LastName = this.GetName(this.txtPerson4LastName.Text.Trim());
            person4.BirthPlace = this.GetName(this.txtPerson4BirthPlace.Text.Trim());
            person4.Age = this.GetAge(this.txtPerson4Age.Text.Trim());
            person4.Occupation = this.GetName(this.txtPerson4Occupation.Text.Trim());
            person4.Role = this.lblPerson4.Text.Replace(":", string.Empty);
            return person4;
        }

        /// <summary>
        /// Gets the person5.
        /// </summary>
        /// <returns></returns>
        private Person GetPerson5()
        {
            Person person5 = new Person();
            person5.FirstName = this.GetName(this.txtPerson5FirstName.Text.Trim());
            person5.MiddleName = this.GetName(this.txtPerson5MiddleName.Text.Trim());
            person5.LastName = this.GetName(this.txtPerson5LastName.Text.Trim());
            person5.BirthPlace = this.GetName(this.txtPerson5BirthPlace.Text.Trim());
            person5.Age = this.GetAge(this.txtPerson5Age.Text.Trim());
            person5.Occupation = this.GetName(this.txtPerson5Occupation.Text.Trim());
            person5.Role = this.lblPerson5.Text.Replace(":", string.Empty);
            return person5;
        }

        /// <summary>
        /// Gets the person6.
        /// </summary>
        /// <returns></returns>
        private Person GetPerson6()
        {
            Person person6 = new Person();
            person6.FirstName = this.GetName(this.txtPerson6FirstName.Text.Trim());
            person6.MiddleName = this.GetName(this.txtPerson6MiddleName.Text.Trim());
            person6.LastName = this.GetName(this.txtPerson6LastName.Text.Trim());
            person6.BirthPlace = this.GetName(this.txtPerson6BirthPlace.Text.Trim());
            person6.Age = this.GetAge(this.txtPerson6Age.Text.Trim());
            person6.Occupation = this.GetName(this.txtPerson6Occupation.Text.Trim());
            person6.Role = this.lblPerson6.Text.Replace(":", string.Empty);
            return person6;
        }

        /// <summary>
        /// Gets the person7.
        /// </summary>
        /// <returns></returns>
        private Person GetPerson7()
        {
            Person person7 = new Person();
            person7.FirstName = this.GetName(this.txtPerson7FirstName.Text.Trim());
            person7.MiddleName = this.GetName(this.txtPerson7MiddleName.Text.Trim());
            person7.LastName = this.GetName(this.txtPerson7LastName.Text.Trim());
            person7.BirthPlace = this.GetName(this.txtPerson7BirthPlace.Text.Trim());
            person7.Age = this.GetAge(this.txtPerson7Age.Text.Trim());
            person7.Occupation = this.GetName(this.txtPerson7Occupation.Text.Trim());
            person7.Role = this.lblPerson7.Text.Replace(":", string.Empty);
            return person7;
        }

        #endregion Person

        #region General Routines

        /// <summary>
        /// GetName is used to return the name for the person object.  Name is capitalized.
        /// </summary>
        /// <param name="pName">Name of person [usage: textbox.Text.Trim()]</param>
        /// <returns>Returns an empty string or a string with first letter capitalized.</returns>
        private string GetName(string pName)
        {
            if (string.IsNullOrEmpty(pName))
            {
                return string.Empty;
            }
            else
            {
                return this.CapitalizeNames(pName);
            }
        }

        /// <summary>
        /// GetAge gets the Age field for the person object and returns an empty string
        /// </summary>
        /// <param name="pAge">String containing the Age of the person</param>
        /// <returns>Returns a string representing the age of the person</returns>
        private string GetAge(string pAge)
        {
            int result;

            if (string.IsNullOrEmpty(pAge))
            {
                return string.Empty;
            }
            else
            {
                bool myResult = int.TryParse(pAge, out result);
                if (!myResult)
                {
                    return string.Empty;
                }
            }

            return pAge;
        }

        #endregion General Routines

        #region File Utility Routines

        /// <summary>
        /// GetFileExtension retrieves the file extension from the filename passed in as an argument.
        /// </summary>
        /// <param name="fileName">A parameter containing the filename.</param>
        /// <returns>Returns a string containing the file extension.</returns>
        private string GetFileExtension(string fileName)
        {
            // need to handle null argument
            if (string.IsNullOrEmpty(fileName))
            {
                return string.Empty;
            }
            else
            {
                FileInfo myFileInfo = new FileInfo(fileName);
                string extension = myFileInfo.Extension;
                return extension;
            }
        }

        /// <summary>
        /// GetShortFileName extracts the file name from the full file name
        /// </summary>
        /// <param name="fileName">A full file path name.</param>
        /// <returns>Returns the file name.</returns>
        private string GetShortFileName(string fileName)
        {
            FileInfo myFileInfo = new FileInfo(fileName);
            string shortFileName = myFileInfo.Name;
            return shortFileName;
        }

        #endregion File Utility Routines

        #region Event Date

        /// <summary>
        /// GetEventDate returns the event date.
        /// Note: Could not use a datetime variable because geneological dates go back to the 1600's.
        /// </summary>
        /// <returns>Returns a string containing the event date.</returns>
        private string GetEventDate()
        {
            string myDate;

            myDate = this.txtEventDate.Text;

            // Check for valid date value
            if (!this.validation.ValidateDate(myDate))
            {
                MessageBox.Show("Invalid Date Entered, Please Re-enter", "FileRenameUtility: Invalid Date Error.", MessageBoxButtons.OK);
            }

            return myDate.Replace("/", "_");
        }

        #endregion Event Date

        #region Copy, Rename, and Delete Actions


        /// <summary>
        /// btnRenameCopy_Click event copies the file to the target directory with the generated
        /// file name.  The original file remains intact.
        /// </summary>
        /// <param name="sender">Event Originator.</param>
        /// <param name="e">Event Arguments.</param>
        private void btnRenameCopy_Click(object sender, EventArgs e)
        {
            // Check if logfile name defined
            if (string.IsNullOrEmpty(LogFileName))
            {
                return;
            }

            // Check for valid target file name
            if (string.IsNullOrEmpty(DestinationFileName))
            {
                return;
            }

            try
            {
                // copy file checking to see if it already exists in the target directory.
                // If it does, then do not copy and alert the user.
                FileInfo targetFile = new FileInfo(this.DestinationFileName);
                if (!targetFile.Exists)
                {
                    FileInfo flMember = new FileInfo(this.SourceFullFileName);
                    flMember.CopyTo(this.DestinationFileName);
                }
                else
                {
                    MessageBox.Show("File exists in destination directory!", "FileRenameUtility: FileExists Error.", MessageBoxButtons.OK);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "File Save and Copy", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }

            // add SourceFullFileName to FilesProcessedLog
            AppendToProcessedFilesLog(SourceFullFileName);

            // write to log file
            this.WriteToLogFile();
        }

        /// <summary>
        /// Writes to log file.
        /// </summary>
        private void WriteToLogFile()
        {
            PersonCollection pc = new PersonCollection();
            Person person1 = new Person();
            person1 = this.GetPerson1();
            if (!person1.IsEmpty())
            {
                pc.AddPerson(person1);
            }

            Person person2 = new Person();
            person2 = this.GetPerson2();
            if (!person2.IsEmpty())
            {
                pc.AddPerson(person2);
            }

            Person person3 = new Person();
            person3 = this.GetPerson3();
            if (!person3.IsEmpty())
            {
                pc.AddPerson(person3);
            }

            Person person4 = new Person();
            person4 = this.GetPerson4();
            if (!person4.IsEmpty())
            {
                pc.AddPerson(person4);
            }

            Person person5 = new Person();
            person5 = this.GetPerson5();
            if (!person5.IsEmpty())
            {
                pc.AddPerson(person5);
            }

            Person person6 = new Person();
            person6 = this.GetPerson6();
            if (!person6.IsEmpty())
            {
                pc.AddPerson(person6);
            }

            Person person7 = new Person();
            person7 = this.GetPerson7();
            if (!person7.IsEmpty())
            {
                pc.AddPerson(person7);
            }

            string strRecordType = this.GetRecordType();
            string strEventDate = this.txtEventDate.Text;
            string strFileName = this.txtTargetFileName.Text.Trim();

            switch (strRecordType)
            {
                case "BI":
                    this.WriteRecordToLogFile("birth", strEventDate, pc, strFileName);
                    break;
                case "BP":
                    this.WriteRecordToLogFile("baptism", strEventDate, pc, strFileName);
                    break;
                case "BR":
                    this.WriteRecordToLogFile("burial", strEventDate, pc, strFileName);
                    break;
                case "DR":
                    this.WriteRecordToLogFile("death", strEventDate, pc, strFileName);
                    break;
                case "MR":
                    this.WriteRecordToLogFile("marriage", strEventDate, pc, strFileName);
                    break;
                case "OR":
                    this.WriteRecordToLogFile("other", strEventDate, pc, strFileName);
                    break;
                case "PH":
                    this.WriteRecordToLogFile("photo", strEventDate, pc, strFileName);
                    break;
                default:
                    Console.WriteLine("Invalid selection.");
                    break;
            }
        }

        #endregion Copy, Rename, and Delete Actions

        #region Textbox Change Events

        private void txtEventDate_TextChanged(object sender, EventArgs e)
        {
            this.txtTargetFileName.Text = string.Empty;
        }

        private void txtPerson1FirstName_TextChanged(object sender, EventArgs e)
        {
            this.txtTargetFileName.Text = string.Empty;
        }

        private void txtPerson1MiddleName_TextChanged(object sender, EventArgs e)
        {
            this.txtTargetFileName.Text = string.Empty;
        }

        private void txtPerson1LastName_TextChanged(object sender, EventArgs e)
        {
            this.txtTargetFileName.Text = string.Empty;
        }

        private void txtPerson2FirstName_TextChanged(object sender, EventArgs e)
        {
            this.txtTargetFileName.Text = string.Empty;
        }

        private void txtPerson2MiddleName_TextChanged(object sender, EventArgs e)
        {
            this.txtTargetFileName.Text = string.Empty;
        }

        private void txtPerson2LastName_TextChanged(object sender, EventArgs e)
        {
            this.txtTargetFileName.Text = string.Empty;
        }

        private void ntbSequenceNumber_ValueChanged(object sender, EventArgs e)
        {
            this.txtTargetFileName.Text = string.Empty;
        }

        #endregion Textbox Change Events

        #region XML and LogFile

        /// <summary>
        /// Creates the log file.
        /// </summary>
        /// <param name="logFileLocation">The log file location.</param>
        private void CreateLogFile(string logFileLocation)
        {
            XmlTextWriter writer = new XmlTextWriter(logFileLocation, null);
            writer.WriteStartElement("geneology-record");
            writer.Close();
        }

        /// <summary>
        /// Creates the files processed log file.
        /// </summary>
        /// <param name="logFileLocation">The log file location.</param>
        private void CreateFilesProcessedLogFile(string logFileLocation)
        {
            if (!File.Exists(logFileLocation))
            {
                File.Create(logFileLocation).Close();
            }
        }

        /// <summary>
        /// Writes the record to log file.
        /// </summary>
        /// <param name="recordType">Type of the record.</param>
        /// <param name="eventtxt">The eventtxt.</param>
        /// <param name="pc">The pc.</param>
        /// <param name="filename">The filename.</param>
        private void WriteRecordToLogFile(string recordType, string eventtxt, PersonCollection pc, string filename)
        {
            // check if logfile exists otherwise create the log file
            if (!File.Exists(this.LogFileName))
            {
                this.CreateLogFile(this.LogFileName);
            }

            this.xmlDoc.Load(this.LogFileName);
            XmlNode root = this.xmlDoc;

            // create subroot element and append event date
            XmlElement record = this.xmlDoc.CreateElement(recordType);
            XmlElement eventDate = this.xmlDoc.CreateElement("event-date");
            XmlText xmlEventDate = this.xmlDoc.CreateTextNode(eventtxt);
            eventDate.AppendChild(xmlEventDate);
            record.AppendChild(eventDate);

            foreach (Person p in pc)
            {
                // create person and append first, middle and last names
                XmlElement person = this.xmlDoc.CreateElement("person");
                person.SetAttribute("role", p.Role);
                XmlElement firstName = this.xmlDoc.CreateElement("first-name");
                XmlText xmlFirstName = this.xmlDoc.CreateTextNode(p.FirstName);
                firstName.AppendChild(xmlFirstName);
                person.AppendChild(firstName);
                XmlElement middleName = this.xmlDoc.CreateElement("middle-name");
                XmlText xmlMiddleName = this.xmlDoc.CreateTextNode(p.MiddleName);
                middleName.AppendChild(xmlMiddleName);
                person.AppendChild(middleName);
                XmlElement lastName = this.xmlDoc.CreateElement("last-name");
                XmlText xmlLastName = this.xmlDoc.CreateTextNode(p.LastName);
                lastName.AppendChild(xmlLastName);
                person.AppendChild(lastName);
                XmlElement birthPlace = this.xmlDoc.CreateElement("birth-place");
                XmlText xmlBirthPlace = this.xmlDoc.CreateTextNode(p.BirthPlace);
                birthPlace.AppendChild(xmlBirthPlace);
                person.AppendChild(birthPlace);
                XmlElement age = this.xmlDoc.CreateElement("age");
                XmlText xmlAge = this.xmlDoc.CreateTextNode(p.Age);
                age.AppendChild(xmlAge);
                person.AppendChild(age);
                XmlElement occupation = this.xmlDoc.CreateElement("occupation");
                XmlText xmlOccupation = this.xmlDoc.CreateTextNode(p.Occupation);
                occupation.AppendChild(xmlOccupation);
                person.AppendChild(occupation);
                record.AppendChild(person);
            }

            // create filename and append filename string
            XmlElement fileName = this.xmlDoc.CreateElement("file-name");
            XmlText xmlFileName = this.xmlDoc.CreateTextNode(filename);
            fileName.AppendChild(xmlFileName);
            record.AppendChild(fileName);

            // append subroot element to root and save
            this.xmlDoc.DocumentElement.AppendChild(record);
            // save the XML document
            this.xmlDoc.Save(this.LogFileName);
        }

        /// <summary>
        /// Loads the processed files.
        /// </summary>
        /// <returns>HashSet of files that were read from the FilesProcessLog file.</returns>
        private HashSet<string> LoadProcessedFiles()
        {
            string[] lines = File.ReadAllLines(this.FilesProcessedLog);
            foreach (string line in lines)
            {
                // Assuming each line in the log file contains a file name
                // Add the file name to the HashSet
                FilesProcessed.Add(line.Trim());
            }

            return FilesProcessed;
        }

        /// <summary>
        /// Appends to processed files log.
        /// </summary>
        /// <param name="fileName">Name of the file.</param>
        private void AppendToProcessedFilesLog(string fileName)
        {
            if (!FilesProcessed.Contains(fileName))
            {
                FilesProcessed.Add(fileName);
                System.IO.File.AppendAllText(this.FilesProcessedLog, fileName + Environment.NewLine);
            }
        }

        #endregion XML and LogFile
    }
}