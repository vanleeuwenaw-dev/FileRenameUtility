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
// <summary>Code for this project was derived from projects identified below:
//      Farooq Azam       "Image Viewer Application using C#"
//      Gunther M Foidl   "Cropping Images" published in The Code Project
//      Suprotim Argarwal "Emulate Image Zooming in a Picturebox Control at Runtime"  published on DotNetCurry.com
//      Albin Abel        "Hava an Image fit to Picturebox, Zoom, and Move" published in The Code Project
//  </summary)
// ---------------------------------

using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

[assembly: CLSCompliant(true)]

namespace imgViewer
{
    public partial class ImageViewer : Form
    {
        // Form level variables
        private string _fileName;
        private string _shortFileName;
        private string _folderName;

        private string _waterMarkText;
        private Image _originalImage;
        private Size _originalImageSize;
        private Image _undoImage;
        private Image _temp;

        private Point _selectionStart;
        private PictureBoxSizeMode _defaultPicBoxSizeMode = PictureBoxSizeMode.Normal;
        private Font _waterMarkFont;
        private Color _waterMarkColor;
        private WatermarkDialog.MyWatermarkPosition _position;

        private ToolStripMenuItem cZoom;
        private double _zoomFactor;
        private double _currentZoomSetting;
        private double _newZoomSetting;
        private ToolStripMenuItem cSetViewMode;

        private SelectionArea _selection;
        private SelectionArea _cropSelection;
        private SelectionArea _drawBoxSelection;

        private Color _defaultLineColor;
        private int _defaultLineThickness;

        private enum ImageOrientation
        {
            portrait,
            landscape
        }

        // debug variables
        private int _mPanelHeight;
        private int _mPanelWidth;
        private int _mPicBoxHeight;
        private int _mPicBoxWidth;

        /// <summary>
        /// Initializes a new instance of the ImageViewer class.
        /// </summary>
        public ImageViewer()
        {
            this.InitializeComponent();
        }

        /// <summary>
        /// ImageViewer_Load event initializes variables at application start
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">eventargs e</param>
        private void ImageViewer_Load(object sender, EventArgs e)
        {
            // set selection area
            this._selection = new SelectionArea();
            this._cropSelection = new SelectionArea();

            // set default picture box sizemode
            this.panel1.Controls.Add(picBox);
            panel1.AutoScroll = true;
            picBox.Visible = true;

            // debug
            this._mPanelHeight = panel1.Height;
            this._mPanelWidth = panel1.Width;
            this._mPicBoxHeight = picBox.Height;
            this._mPicBoxWidth = picBox.Width;

            // default sizemode is normal - following statement not needed
            picBox.SizeMode = this._defaultPicBoxSizeMode;

            this.cZoom = MenuItemZoom100;
            this.cZoom.Checked = true;
            this.cSetViewMode = MenuItemSetViewModeNormal;
            this.cSetViewMode.Checked = true;
            this._currentZoomSetting = 1.0;
            this._newZoomSetting = 1.0;
            this._zoomFactor = 1.0;

            // set default line color and line thickness
            this._defaultLineColor = Color.Blue;
            this._defaultLineThickness = 2;

            this.LoadImage();
        }

        #region Properties

        /// <summary>
        /// Gets or sets the FileName Property
        /// </summary>
        public string FileName
        {
            get { return this._fileName; }
            set { this._fileName = value; }
        }

        #endregion Properties

        #region Mouse Events

        /// <summary>
        /// picBox_MouseDown function checks if the left mouse button was pressed denoting
        /// the start of a mouse selection area or the right mouse button to show the
        /// context menu.
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">MouseEventArgs e</param>
        private void picBox_MouseDown(object sender, MouseEventArgs e)
        {
            // Starting point of the selection
            if (e.Button == MouseButtons.Left)
            {
                this._selection.Selecting = true;
                Rectangle _select = new Rectangle(new Point(e.X, e.Y), new Size());
                this._selection.Selection = _select;
                this._selectionStart = new Point(e.X, e.Y);
            }
            else if (e.Button == MouseButtons.Right)
            {
                contextMenuStrip1.Show(this, e.X, e.Y);
            }
        }

        /// <summary>
        /// picBox_MouseMove function creates the selection area regardless of the
        /// direction of mouse travel while the left mouse button is depressed.  The picBox
        /// is continuously refreshed while dragging the mouse.
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">MouseEventArgs e</param>
        private void picBox_MouseMove(object sender, MouseEventArgs e)
        {
            // Update the actual size of the selection
            // Correct for dragging right-to-left and down-to-up
            if (this._selection.Selecting)
            {
                if (e.X < this._selection.X)
                {
                    this._selection.Width = this._selectionStart.X - e.X;
                    this._selection.X = e.X;
                }
                else
                {
                    this._selection.Width = e.X - this._selection.X;
                }

                if (e.Y < this._selection.Y)
                {
                    this._selection.Height = this._selectionStart.Y - e.Y;
                    this._selection.Y = e.Y;
                }
                else
                {
                    this._selection.Height = e.Y - this._selection.Y;
                }

                // Redraw the picturebox
                this.picBox.Refresh();
            }
        }

        /// <summary>
        /// picBox_MouseUp function sets the selecting variable to false.
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">MouseEventArgs e</param>
        private void picBox_MouseUp(object sender, MouseEventArgs e)
        {
            this._selection.Selecting = false;
        }

        #endregion Mouse Events

        #region Context Menu Items

        /// <summary>
        /// ContextMenuItemCropImage_Click implements the crop image funtion.
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">eventargs e</param>
        private void ContextMenuItemCropImage_Click(object sender, EventArgs e)
        {
            if (this._selection.IsValid())
            {
                this.CropImage();
            }
        }

        /// <summary>
        /// ContextMenuUndo_Click is the context menu undo command.
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">EventArgs e</param>
        private void ContextMenuUndo_Click(object sender, EventArgs e)
        {
            this.UndoImageChanges();
        }

        /// <summary>
        /// ContextMenuItemRestoreImage_Click implements the restore image function
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">eventargs e</param>
        private void ContextMenuItemRestoreImage_Click(object sender, EventArgs e)
        {
            // restore command
            this.RestoreImage();

            // reset zoom menu and zoom settings
            this._currentZoomSetting = 1.0;
            this.cZoom.Checked = false;
            MenuItemZoom100.Checked = true;
        }

        /// <summary>
        /// ContextMenuItemDrawBox_Click draws a box around selection rectangle
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">eventargs e</param>
        private void ContextMenuItemDrawBox_Click(object sender, EventArgs e)
        {
            // Check to determine a selection area has been defined before drawing box.
            if (this._selection.IsValid())
            {
                this.DrawBox(this._selection, this._defaultLineColor, this._defaultLineThickness);
            }
        }

        /// <summary>
        /// ContextMenuItemInsertText_Click inserts text into image
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">eventargs e</param>
        private void ContextMenuItemInsertText_Click(object sender, EventArgs e)
        {
            // Check to determine a selection area has been defined before inserting text.
            if (this._selection.IsValid())
            {
                this.AddTextToImage();
            }
        }

        #endregion Context Menu Items

        #region Context Menu Support Operations

        /// <summary>
        /// DrawBox draws the box identified by the selection area and line color and thickness.
        /// </summary>
        /// <param name="pSelection">Selection Area</param>
        /// <param name="pColor">Line Color</param>
        /// <param name="pLineThickness">Line Thickness</param>
        private void DrawBox(SelectionArea pSelection, Color pColor, int pLineThickness)
        {
            // Make an Undo Image
            this.MakeUndoImage();

            // Define a new selection area
            this._drawBoxSelection = new SelectionArea();

            // Adjust Rectangle coordinates based upon picturebox viewmode
            this._drawBoxSelection = this.AdjustRectangleForViewMode(this.picBox.Size, this.picBox.Image.Size, pSelection, this.picBox.SizeMode);

            Bitmap bMap = new Bitmap(this.picBox.Image);
            Graphics g = Graphics.FromImage(bMap);

            Pen pen = new Pen(pColor, (float)pLineThickness);
            g.DrawRectangle(pen, this._drawBoxSelection.Selection);
            Point pt = new Point(0, 0);
            g.DrawImage(bMap, pt);
            picBox.Image = bMap;

            // dispose of the graphics object
            g.Dispose();
        }

        /// <summary>
        /// AddTextToImage brings up a dialog to enter text, set the font, font color, and position
        /// the text will be placed on the bitmap image.
        /// </summary>
        private void AddTextToImage()
        {
            // Make an Undo Image
            this.MakeUndoImage();

            WatermarkDialog wmDlg = new WatermarkDialog();
            bool customPosition = false;
            int imgWidth;
            int imgHeight;

            if (wmDlg.ShowDialog() == DialogResult.OK)
            {
                this._waterMarkText = wmDlg.WatermarkText.ToString();
                this._waterMarkColor = wmDlg.WatermarkColor;
                this._waterMarkFont = wmDlg.WatermarkFont;
                this._position = wmDlg.WatermarkPosition;

                StringFormat sf = new StringFormat();

                switch (this._position)
                {
                    case WatermarkDialog.MyWatermarkPosition.TopLeft:
                        sf.Alignment = StringAlignment.Near;
                        sf.LineAlignment = StringAlignment.Near;
                        break;
                    case WatermarkDialog.MyWatermarkPosition.MiddleLeft:
                        sf.Alignment = StringAlignment.Near;
                        sf.LineAlignment = StringAlignment.Center;
                        break;
                    case WatermarkDialog.MyWatermarkPosition.BottomLeft:
                        sf.Alignment = StringAlignment.Near;
                        sf.LineAlignment = StringAlignment.Far;
                        break;
                    case WatermarkDialog.MyWatermarkPosition.TopCenter:
                        sf.Alignment = StringAlignment.Center;
                        sf.LineAlignment = StringAlignment.Near;
                        break;
                    case WatermarkDialog.MyWatermarkPosition.MiddleCenter:
                        sf.Alignment = StringAlignment.Center;
                        sf.LineAlignment = StringAlignment.Center;
                        break;
                    case WatermarkDialog.MyWatermarkPosition.BottomCenter:
                        sf.Alignment = StringAlignment.Center;
                        sf.LineAlignment = StringAlignment.Far;
                        break;
                    case WatermarkDialog.MyWatermarkPosition.TopRight:
                        sf.Alignment = StringAlignment.Far;
                        sf.LineAlignment = StringAlignment.Near;
                        break;
                    case WatermarkDialog.MyWatermarkPosition.MiddleRight:
                        sf.Alignment = StringAlignment.Far;
                        sf.LineAlignment = StringAlignment.Center;
                        break;
                    case WatermarkDialog.MyWatermarkPosition.BottomRight:
                        sf.Alignment = StringAlignment.Far;
                        sf.LineAlignment = StringAlignment.Far;
                        break;
                    case WatermarkDialog.MyWatermarkPosition.Custom:
                        // Custom requires Center string alignment
                        sf.Alignment = StringAlignment.Center;
                        sf.LineAlignment = StringAlignment.Center;
                        customPosition = true;
                        break;
                    default:
                        sf.Alignment = StringAlignment.Center;
                        sf.LineAlignment = StringAlignment.Center;
                        break;
                }

                // If custom position is selected then need to check if the
                // selection area is valid.  If not use the image size in the
                // picture box control.
                if (customPosition == true && this._selection.IsValid())
                {
                    imgWidth = this._selection.Width;
                    imgHeight = this._selection.Height;
                }
                else
                {
                    imgWidth = this.picBox.Image.Width;
                    imgHeight = this.picBox.Image.Height;
                }

                Bitmap bMap = new Bitmap(this.picBox.Image);

                SolidBrush sb = new SolidBrush(this._waterMarkColor);

                Graphics g = Graphics.FromImage(bMap);

                if (customPosition == false)
                {
                    g.DrawString(this._waterMarkText, this._waterMarkFont, sb, new RectangleF(0, 0, imgWidth, imgHeight), sf);
                }
                else
                {
                    g.DrawString(this._waterMarkText, this._waterMarkFont, sb, new RectangleF(this._selection.X, this._selection.Y, imgWidth, imgHeight));
                }

                this.picBox.Image = bMap;

                // dispose of graphics object and brush
                sb.Dispose();
                g.Dispose();
            }
        }

        /// <summary>
        /// SetLineColorAndThickness retrieves the line thickness and color using the dialog.
        /// </summary>
        private void SetLineColorAndThickness()
        {
            LineDrawDialog ldDlg = new LineDrawDialog();
            ldDlg.LineColor = this._defaultLineColor;
            ldDlg.LineThickness = this._defaultLineThickness;

            if (ldDlg.ShowDialog() == DialogResult.OK)
            {
                this._defaultLineThickness = ldDlg.LineThickness;
                this._defaultLineColor = ldDlg.LineColor;
            }
        }

        #endregion Context Menu Support Operations

        #region PictureBox Items

        /// <summary>
        /// picBox_Paint paints a selection rectangle over the image.
        /// </summary>
        /// <param name="sender">Event Originator.</param>
        /// <param name="e">Event Arguments.</param>
        private void picBox_Paint(object sender, PaintEventArgs e)
        {
            if (this._selection.Selecting)
            {
                // Draw a rectangle displaying the current selection
                Pen pen = Pens.Red;
                e.Graphics.DrawRectangle(pen, this._selection.Selection);
            }
        }

        /// <summary>
        /// picBox_SizeModeChanged invalidates the picturebox to redraw the picture.
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">EventArgs e</param>
        private void picBox_SizeModeChanged(object sender, EventArgs e)
        {
            picBox.Invalidate();
        }

        #endregion PictureBox Items

        #region FileMenu Operations

        /// <summary>
        /// MenuItemFileOpen_Click command brings up the file open dialog to select a graphics file.
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">EventArgs e</param>
        private void MenuItemFileOpen_Click(object sender, EventArgs e)
        {
            // Add code to open file dialog
            string myFilter = "jpeg files (*.jpg)|*.jpg|bmp files (*.bmp)|*.bmp|png files (*.png)|*.png|Tiff files (*.Tiff)|*.Tiff|All Files (*.*)|*.*";

            try
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.FilterIndex = 5;
                ofd.Filter = myFilter;

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    this._fileName = ofd.FileName.ToString();
                }
                else
                {
                    this._fileName = string.Empty;
                    return;
                }

                if (!this.LoadImage())
                {
                    picBox.Image = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Could not load image");
                return;
            }
        }

        /// <summary>
        /// MenuItemFileClose_Click clears the picturebox and clears the loaded file name.
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">EventArgs e</param>
        private void MenuItemFileClose_Click(object sender, EventArgs e)
        {
            // Add code to close the file - check to be sure file is saved
            this.ClearImageInPictureBox();
            this._fileName = string.Empty;
            this._shortFileName = string.Empty;
            this.UpdateStatusstrip();
        }

        /// <summary>
        /// MenuItemFileSave_Click saves the current file.
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">EventArgs e</param>
        private void MenuItemFileSave_Click(object sender, EventArgs e)
        {
            try
            {
                string ext = System.IO.Path.GetExtension(this._fileName);
                this.SaveImage(this._fileName, ext);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Could not save file");
            }
        }

        /// <summary>
        /// MenuItemSaveAs_Click saves the current file with a new filename/filepath.
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">EventArgs e</param>
        private void MenuItemSaveAs_Click(object sender, EventArgs e)
        {
            // Create a save file dialog, set initial directory, and filter
            SaveFileDialog saveDlg = new SaveFileDialog();

            if (!string.IsNullOrEmpty(this._folderName))
            {
                saveDlg.InitialDirectory = this._folderName;
            }
            else
            {
                // if no foldername defined then get MyDocuments folder path
                saveDlg.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            }

            saveDlg.Filter = "jpeg files (*.jpg)|*.jpg|bmp files (*.bmp)|*.bmp|png files (*.png)|*.png|Tiff files (*.Tiff)|*.Tiff|All Files (*.*)|*.*";

            try
            {
                DialogResult res = saveDlg.ShowDialog();
                if (res == DialogResult.OK)
                {
                    string ext = System.IO.Path.GetExtension(saveDlg.FileName);
                    ext = ext.ToLower(CultureInfo.CurrentCulture);

                    this.SaveImage(saveDlg.FileName, ext);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Could not save file");
            }
        }

        /// <summary>
        /// MenuItemExit_Click will close the Image Viewer.
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">EventArgs e</param>
        private void MenuItemExit_Click(object sender, EventArgs e)
        {
            // need to verify objects are disposed
            this.Close();
        }

        #endregion FileMenu Operations

        #region FileMenu Support Routines

        /// <summary>
        /// Routine to save image in the desired format
        /// </summary>
        /// <param name="saveFileName">Full Path FileName of file to save.</param>
        /// <param name="ext">Extension of the file to be saved.</param>
        private void SaveImage(string saveFileName, string ext)
        {
            ImageFormat format = null;

            if (ext == ".gif")
            {
                format = ImageFormat.Gif;
            }
            else if (ext == ".jpg" || ext == "jpeg")
            {
                format = ImageFormat.Jpeg;
            }
            else if (ext == ".png")
            {
                format = ImageFormat.Png;
            }
            else if (ext == ".bmp")
            {
                format = ImageFormat.Bmp;
            }
            else if (ext == ".tiff")
            {
                format = ImageFormat.Tiff;
            }

            picBox.Image.Save(saveFileName, format);
            FileInfo myFileInfo = new FileInfo(this._fileName);
            this._shortFileName = myFileInfo.Name;
        }

        /// <summary>
        /// Routine to LoadImage into the picturebox
        /// </summary>
        /// <returns>Returns true if image successfully loaded; false, otherwise.</returns>
        private bool LoadImage()
        {
            // This code needs to be modified
            if (string.IsNullOrEmpty(this._fileName))
            {
                // close form if no filename
                return false;
            }

            // Check that file exists and return if not
            FileInfo myFileInfo = new FileInfo(this._fileName);
            if (!myFileInfo.Exists)
            {
                MessageBox.Show("File Does Not Exist!", "ImageViewer: ImageViewer Load Image Method", MessageBoxButtons.OK);
                return false;
            }

            // Generate short name and folder name
            this._shortFileName = myFileInfo.Name;
            this._folderName = this.GetFileFolderName(this._fileName);

            FileStream fs = new FileStream(this._fileName, FileMode.Open, FileAccess.Read);
            Image img = Image.FromStream(fs);
            picBox.Image = img;
            fs.Close();

            // Save a copy of the image and image size
            this._originalImage = this.picBox.Image.Clone() as Image;
            this._originalImageSize = this._originalImage.Size;
            picBox.BackgroundImageLayout = ImageLayout.Stretch;
            this.UpdateStatusstrip();

            panel1.Visible = true;
            panel1.AutoScrollMinSize = new Size(picBox.Image.Size.Width, picBox.Image.Size.Height);
            this.Invalidate();

            return true;
        }

        /// <summary>
        /// GetFileFolderName extracts the path name from the file name.
        /// </summary>
        /// <param name="fileName">A full file path name.</param>
        /// <returns>Returns the pathname or folder name for the file.</returns>
        private string GetFileFolderName(string fileName)
        {
            FileInfo myFileInfo = new FileInfo(fileName);
            string folderName = myFileInfo.DirectoryName;
            return folderName;
        }

        #endregion FileMenu Support Routines

        #region EditMenu Operations

        /// <summary>
        /// MenuItemInsertText_Click adds text to image.
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">EventArgs e</param>
        private void MenuItemInsertText_Click(object sender, EventArgs e)
        {
            this.AddTextToImage();
        }

        /// <summary>
        /// MenuItemSetLine_Click brings up the dialog to set line thickness and color.
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">EventArgs e</param>
        private void MenuItemSetLine_Click(object sender, EventArgs e)
        {
            this.SetLineColorAndThickness();
        }

        /// <summary>
        /// MenuItemAdjustContrast_Click brings up a dialog to adjust contrast of the image.
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">EventArgs e</param>
        private void MenuItemAdjustContrast_Click(object sender, EventArgs e)
        {
            this.SetImageContrast();
        }

        /// <summary>
        /// MenuItemClearImage_Click clears the image in the picture box.
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">EventArgs e</param>
        private void MenuItemClearImage_Click(object sender, EventArgs e)
        {
            this.ClearImageInPictureBox();
        }

        /// <summary>
        /// MenuItemUndo_Click undoes the last changes to the image.
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">EventArgs e</param>
        private void MenuItemUndo_Click(object sender, EventArgs e)
        {
            this.UndoImageChanges();
        }

        /// <summary>
        /// MenuItemCropImage_Click crops the image to the current selection area. 
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">EventArgs e</param>
        private void MenuItemCropImage_Click(object sender, EventArgs e)
        {
            if (this._selection.IsValid())
            {
                this.CropImage();
            }
        }

        /// <summary>
        /// MenuItemRestoreOriginalImage_Click restores the original image.
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">EventArgs e</param>
        private void MenuItemRestoreOriginalImage_Click(object sender, EventArgs e)
        {
            this.picBox.Image = this._originalImage.Clone() as Image;
            this.UpdateStatusstrip();
            this._currentZoomSetting = 1.0;
            this.cZoom.Checked = false;
            MenuItemZoom100.Checked = true;
        }

        #endregion EditMenu Operations

        #region EditMenu Support Routines

        /// <summary>
        /// btnCropCmd handles the click event for the Crop button.
        /// </summary>
        private void CropImage()
        {
            Size clientSize;

            // need to check we have a crop rectangle defined
            if (this._selection.IsEmpty)
            {
                return;
            }

            this.MakeUndoImage();

            // Get size of client rectangle
            clientSize = this.picBox.ClientSize;

            // copy selection rectangle
            this._cropSelection = this._selection;

            this._cropSelection = this.AdjustRectangleForViewMode(clientSize, this.picBox.Image.Size, this._selection, this.picBox.SizeMode);

            // validate the rectangle - this sets the CropSelection rectangle
            this._cropSelection.Validate(picBox.Image.Size);

            Image mImage = ImageExtension.CropImage(this.picBox.Image, this._cropSelection.Selection);

            // Fit image to the picturebox:
            this.picBox.Image = mImage.Fit2PictureBox(this.picBox);
            this.UpdateStatusstrip();
        }

        /// <summary>
        /// AdjustRectangleForViewMode is a routine that adjusts the rectangle coordinates to compensate for the
        /// picturebox sizemode.
        /// </summary>
        /// <param name="pPictureBoxSize">Size of the picturebox client area.</param>
        /// <param name="pImageSize">Size of the image loaded in the picturebox.</param>
        /// <param name="pSelectionRectangle">This is the selection rectangle drawn by the mouse before adjustment.</param>
        /// <param name="pSizeMode">This is the size mode of the picturebox.</param>
        /// <returns>Returns a SelectionArea object</returns>
        private SelectionArea AdjustRectangleForViewMode(Size pPictureBoxSize, Size pImageSize, SelectionArea pSelectionRectangle, PictureBoxSizeMode pSizeMode)
        {
            double scaleX;
            double scaleY;
            double scale;
            int verticalSize = 0;
            int horizontalSize = 0;
            int verticalOffset = 0;
            int horizontalOffset = 0;
            SelectionArea sr = new SelectionArea();

            if (pSizeMode == PictureBoxSizeMode.Zoom)
            {
                // Calculate the scale of each axis and select the greatest
                scaleX = (double)pImageSize.Width / pPictureBoxSize.Width;
                scaleY = (double)pImageSize.Height / pPictureBoxSize.Height;
                scale = scaleY < scaleX ? scaleX : scaleY;

                // Calculate the axis size and offset
                if (scaleX > scaleY)
                {
                    verticalSize = (int)((double)pImageSize.Height / scaleX);
                    verticalOffset = (int)((pPictureBoxSize.Height - verticalSize) / 2);
                }
                else if (scaleY > scaleX)
                {
                    horizontalSize = (int)((double)pImageSize.Width / scaleY);
                    horizontalOffset = (int)((pPictureBoxSize.Width - horizontalSize) / 2);
                }

                if (verticalOffset > 0)
                {
                    // Apply vertical offset to Y axis to offset image
                    pSelectionRectangle.Y -= verticalOffset;
                    if (pSelectionRectangle.Y < 0)
                    {
                        pSelectionRectangle.Y = 0;
                    }
                }
                else if (horizontalOffset > 0)
                {
                    // Apply horizontal offset to X axis to offset image
                    pSelectionRectangle.X -= horizontalOffset;
                    if (pSelectionRectangle.X < 0)
                    {
                        pSelectionRectangle.X = 0;
                    }
                }

                // Apply scale factor to selection rectangle
                sr.Y = (int)((double)pSelectionRectangle.Y * scale);
                sr.X = (int)((double)pSelectionRectangle.X * scale);
                sr.Width = (int)((double)pSelectionRectangle.Width * scale);
                sr.Height = (int)((double)pSelectionRectangle.Height * scale);
                return sr;
            }
            else if (pSizeMode == PictureBoxSizeMode.CenterImage)
            {
                // Calculate the scale of each axis and select the greatest
                scaleX = (double)pImageSize.Width / pPictureBoxSize.Width;
                scaleY = (double)pImageSize.Height / pPictureBoxSize.Height;
                scale = scaleY < scaleX ? scaleX : scaleY;

                verticalSize = (int)((double)pImageSize.Height / scale);
                verticalOffset = (int)((pPictureBoxSize.Height - verticalSize) / 2);

                horizontalSize = (int)((double)pImageSize.Width / scale);
                horizontalOffset = (int)((pPictureBoxSize.Width - horizontalSize) / 2);

                pSelectionRectangle.Y -= verticalOffset;
                if (pSelectionRectangle.Y < 0)
                {
                    pSelectionRectangle.Y = 0;
                }

                // Apply horizontal offset to X axis to offset image
                pSelectionRectangle.X -= horizontalOffset;
                if (pSelectionRectangle.X < 0)
                {
                    pSelectionRectangle.X = 0;
                }

                // Apply scale factor to selection rectangle
                sr.Y = (int)((double)pSelectionRectangle.Y * scale);
                sr.X = (int)((double)pSelectionRectangle.X * scale);
                sr.Width = (int)((double)pSelectionRectangle.Width * scale);
                sr.Height = (int)((double)pSelectionRectangle.Height * scale);
                return sr;
            }
            else if (pSizeMode == PictureBoxSizeMode.Normal)
            {
                return pSelectionRectangle;
            }
            else if (pSizeMode == PictureBoxSizeMode.AutoSize)
            {
                return pSelectionRectangle;
            }
            else if (pSizeMode == PictureBoxSizeMode.StretchImage)
            {
                // if the original image is bigger in both axis, then return the selection area
                if (this._originalImageSize.Height >= this.picBox.Height && this._originalImageSize.Width >= this.picBox.Width)
                {
                    return pSelectionRectangle;
                }

                // If you get here, the image has been stretched in one or both axis.
                scaleX = (double)pImageSize.Width / pPictureBoxSize.Width;
                scaleY = (double)pImageSize.Height / pPictureBoxSize.Height;

                // Adjust selection area
                sr.Y = (int)((double)pSelectionRectangle.Y * scaleY);
                sr.X = (int)((double)pSelectionRectangle.X * scaleX);
                sr.Width = (int)((double)pSelectionRectangle.Width * scaleX);
                sr.Height = (int)((double)pSelectionRectangle.Height * scaleY);

                return sr;
            }

            // Default
            return pSelectionRectangle;
        }

        /// <summary>
        /// UpdateStatusstrip() updates the forms status bar.
        /// </summary>
        private void UpdateStatusstrip()
        {
            // this routine updates image size attributes
            this.lblOriginalWidth.Text = this._originalImageSize.Width.ToString(CultureInfo.CurrentCulture);
            this.lblOriginalHeight.Text = this._originalImageSize.Height.ToString(CultureInfo.CurrentCulture);
            this.lblPictureBoxViewMode.Text = this.GetPictureBoxViewModeAsString(this.picBox.SizeMode);
            this.lblZoomFactor.Text = this._currentZoomSetting.ToString("P", CultureInfo.CurrentCulture);
            if (!string.IsNullOrEmpty(this._shortFileName))
            {
                this.lblFileName.Text = this._shortFileName.ToString();
            }
            else
            {
                this.lblFileName.Text = string.Empty;
            }
        }

        /// <summary>
        /// GetPictureBoxViewModeAsString() function returns a string identifying the picturebox sizemode.
        /// </summary>
        /// <param name="pSizeMode">Picture Box SizeMode value.</param>
        /// <returns>returns a string representing the sizemode of the textbox.</returns>
        private string GetPictureBoxViewModeAsString(PictureBoxSizeMode pSizeMode)
        {
            string strSizeMode;
            switch (pSizeMode)
            {
                case PictureBoxSizeMode.AutoSize:
                    strSizeMode = "Auto";
                    break;
                case PictureBoxSizeMode.CenterImage:
                    strSizeMode = "Center";
                    break;
                case PictureBoxSizeMode.Normal:
                    strSizeMode = "Normal";
                    break;
                case PictureBoxSizeMode.StretchImage:
                    strSizeMode = "Stretch";
                    break;
                case PictureBoxSizeMode.Zoom:
                    strSizeMode = "Zoom";
                    break;
                default:
                    strSizeMode = "Normal";
                    break;
            }

            return strSizeMode;
        }

        /// <summary>
        /// RestoreImage handles the click event for the Restore button.
        /// </summary>
        private void RestoreImage()
        {
            // Dispose existing image before assigning new image
            if (this.picBox.Image != null)
            {
                this.picBox.Image.Dispose();
                this.picBox.Image = null;
            }

            this.picBox.Image = this._originalImage.Clone() as Image;
            this.UpdateStatusstrip();
        }

        /// <summary>
        /// MakeUndoImage() makes a copy of the current picturebox image for an undo operation.
        /// </summary>
        private void MakeUndoImage()
        {
            // check to make sure an image is present
            if (picBox.Image != null)
            {
                this._undoImage = this.picBox.Image.Clone() as Bitmap;
            }
        }

        /// <summary>
        /// UndoImageChanges undoes the last changes to the image.
        /// </summary>
        private void UndoImageChanges()
        {
            if (this._undoImage != null)
            {
                if (this.picBox.Image != null)
                {
                    this.picBox.Image.Dispose();
                    this.picBox.Image = null;
                }

                this.picBox.Image = this._undoImage.Clone() as Bitmap;
                this.UpdateStatusstrip();
            }
        }

        /// <summary>
        /// SetImageContrast() calls the contrast dialog and then sets the image contrast.
        /// </summary>
        private void SetImageContrast()
        {
            ContrastDialog contrastDlg = new ContrastDialog();
            double contrast;

            if (contrastDlg.ShowDialog() == DialogResult.OK)
            {
                contrast = contrastDlg.Contrast;
            }
            else
            {
                contrast = 0.0;
            }

            // close dialog
            contrastDlg.Close();

            // Need to check that an image is loaded.
            if (this._originalImage == null)
            {
                return;
            }

            this.Cursor = Cursors.WaitCursor;

            this.MakeUndoImage();
            Bitmap temp = new Bitmap(picBox.Image);
            contrast = (100.0 + contrast) / 100.0;
            contrast *= contrast;
            Color c;

            for (int i = 0; i < temp.Width; i++)
            {
                for (int j = 0; j < temp.Height; j++)
                {
                    c = temp.GetPixel(i, j);
                    double pR = c.R / 255.0;
                    pR -= 0.5;
                    pR *= contrast;
                    pR += 0.5;
                    pR *= 255;
                    if (pR < 0)
                    {
                        pR = 0;
                    }

                    if (pR > 255)
                    {
                        pR = 255;
                    }

                    double pG = c.G / 255.0;
                    pG -= 0.5;
                    pG *= contrast;
                    pG += 0.5;
                    pG *= 255;
                    if (pG < 0)
                    {
                        pG = 0;
                    }

                    if (pG > 255)
                    {
                        pG = 255;
                    }

                    double pB = c.B / 255.0;
                    pB -= 0.5;
                    pB *= contrast;
                    pB += 0.5;
                    pB *= 255;
                    if (pB < 0)
                    {
                        pB = 0;
                    }

                    if (pB > 255)
                    {
                        pB = 255;
                    }

                    temp.SetPixel(i, j, Color.FromArgb((byte)pR, (byte)pG, (byte)pB));
                }
            }

            // not sure if we need to clone?
            this.Cursor = Cursors.Default;

            if (this.picBox.Image != null)
            {
                this.picBox.Image.Dispose();
                this.picBox.Image = null;
            }

            this.picBox.Image = temp;
        }

        /// <summary>
        /// ClearImageInPictureBox() clears the image in the picturebox and resets zoom and viewmodes.
        /// </summary>
        private void ClearImageInPictureBox()
        {
            // Dispose existing image before assigning new image
            if (this.picBox.Image != null)
            {
                this.picBox.Image.Dispose();
                this.picBox.Image = null;
            }

            // set picturebox to normal view mode
            picBox.SizeMode = this._defaultPicBoxSizeMode;

            // reset zoom to 100%
            this.cZoom.Checked = false;
            MenuItemZoom100.Checked = true;
            this.cZoom.Checked = true;

            // set menu view mode to normal
            this.cSetViewMode.Checked = false;
            this.cSetViewMode = MenuItemSetViewModeNormal;
            this.cSetViewMode.Checked = true;

            // set variables
            this._currentZoomSetting = 1.0;
            this._newZoomSetting = 1.0;
            this._zoomFactor = 1.0;
        }

        #endregion EditMenu Support Routines

        #region ViewMenu Operations

        /// <summary>
        /// MenuItemImageInfo_Click - Reserved for future use
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">EventArgs e</param>
        private void MenuItemImageInfo_Click(object sender, EventArgs e)
        {
            // keep this code section
        }

        #region ViewMode MenuItems

        /// <summary>
        /// MenuItemSetViewMode_Click - Reserved for future use
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">EventArgs e</param>
        private void MenuItemSetViewMode_Click(object sender, EventArgs e)
        {
            // keep this code section
        }

        /// <summary>
        /// MenuItemSetViewModeNormal_Click sets the viewmode to normal
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">EventArgs e</param>
        private void MenuItemSetViewModeNormal_Click(object sender, EventArgs e)
        {
            this.cSetViewMode.Checked = false;
            picBox.SizeMode = PictureBoxSizeMode.Normal;
            MenuItemSetViewModeNormal.Checked = true;
            this.cSetViewMode = MenuItemSetViewModeNormal;
            this.UpdateStatusstrip();
        }

        /// <summary>
        /// MenuItemSetViewModeAutoSize_Click sets the viewmode to autosize
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">EventArgs e</param>
        private void MenuItemSetViewModeAutoSize_Click(object sender, EventArgs e)
        {
            this.cSetViewMode.Checked = false;
            picBox.SizeMode = PictureBoxSizeMode.AutoSize;
            MenuItemSetViewModeAutoSize.Checked = true;
            this.cSetViewMode = MenuItemSetViewModeAutoSize;
            this.UpdateStatusstrip();
        }

        /// <summary>
        /// MenuItemSetViewModeStretch_Click sets the viewmode to Stretch
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">EventArgs e</param>
        private void MenuItemSetViewModeStretch_Click(object sender, EventArgs e)
        {
            this.cSetViewMode.Checked = false;
            picBox.SizeMode = PictureBoxSizeMode.StretchImage;
            MenuItemSetViewModeStretch.Checked = true;
            this.cSetViewMode = MenuItemSetViewModeStretch;
            this.UpdateStatusstrip();
        }

        /// <summary>
        /// MenuItemSetViewModeCenter_Click sets the viewmode to center
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">EventArgs e</param>
        private void MenuItemSetViewModeCenter_Click(object sender, EventArgs e)
        {
            this.cSetViewMode.Checked = false;
            picBox.SizeMode = PictureBoxSizeMode.CenterImage;
            MenuItemSetViewModeCenter.Checked = true;
            this.cSetViewMode = MenuItemSetViewModeCenter;
            this.UpdateStatusstrip();
        }

        /// <summary>
        /// MenuItemSetViewModeZoom_Click sets the viewmode to Zoom
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">EventArgs e</param>
        private void MenuItemSetViewModeZoom_Click(object sender, EventArgs e)
        {
            this.cSetViewMode.Checked = false;
            picBox.SizeMode = PictureBoxSizeMode.Zoom;
            MenuItemSetViewModeZoom.Checked = true;
            this.cSetViewMode = MenuItemSetViewModeZoom;
            this.UpdateStatusstrip();
        }

        #endregion ViewMode MenuItems

        #region Rotate MenuItems

        /// <summary>
        /// MenuItemRotate90Degrees_Click rotates image clockwise by 90 degrees
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">EventArgs e</param>
        private void MenuItemRotate90Degrees_Click(object sender, EventArgs e)
        {
            Bitmap myBitmap = new Bitmap(picBox.Image);
            if (myBitmap != null)
            {
                myBitmap.RotateFlip(RotateFlipType.Rotate90FlipNone);
                picBox.Image = myBitmap;
                panel1.AutoScrollMinSize = new Size(picBox.Image.Width, picBox.Image.Height);
                this.panel1.Invalidate();
            }
        }

        /// <summary>
        /// MenuItemRotate180Degrees_Click rotates image clockwise by 180 degrees
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">EventArgs e</param>
        private void MenuItemRotate180Degrees_Click(object sender, EventArgs e)
        {
            Bitmap myBitmap = new Bitmap(picBox.Image);
            if (myBitmap != null)
            {
                myBitmap.RotateFlip(RotateFlipType.Rotate180FlipNone);
                picBox.Image = myBitmap;
                panel1.AutoScrollMinSize = new Size(picBox.Image.Width, picBox.Image.Height);
                this.Invalidate();
            }
        }

        /// <summary>
        /// MenuItemRotate270Degrees_Click rotates image clockwise by 270 degrees
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">EventArgs e</param>
        private void MenuItemRotate270Degrees_Click(object sender, EventArgs e)
        {
            Bitmap myBitmap = new Bitmap(picBox.Image);
            if (myBitmap != null)
            {
                myBitmap.RotateFlip(RotateFlipType.Rotate270FlipNone);
                picBox.Image = myBitmap;
                panel1.AutoScrollMinSize = new Size(picBox.Image.Width, picBox.Image.Height);
                this.Invalidate();
            }
        }

        #endregion Rotate MenuItems

        #region Zoom MenuItems

        /// <summary>
        /// MenuItemZoomFit_Click implements a method to fit the image to the picture box client area.
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">EventArgs e</param>
        private void MenuItemZoomFit_Click(object sender, EventArgs e)
        {
            // Zoom Factor is calculated to show entire image in picturebox client area
            this.cZoom.Checked = false;
            MenuItemZoomFit.Checked = true;
            this.cZoom = MenuItemZoomFit;
            double mult = this.ImageMultiplier(picBox.Image.Width, picBox.Image.Height, 789, 568);
            this._newZoomSetting = mult;
            this._currentZoomSetting = this._newZoomSetting;
            this._zoomFactor = mult;
            this.ZoomImage(this._zoomFactor);
            panel1.AutoScrollMinSize = new Size(picBox.Width, picBox.Height);
            this.Invalidate();
        }

        /// <summary>
        /// MenuItemZoom50_Click sets zoom to 50 percent
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">EventArgs e</param>
        private void MenuItemZoom50_Click(object sender, EventArgs e)
        {
            // _zoomFactor = 0.5;
            this._newZoomSetting = 0.5;
            this.DoZoom(MenuItemZoom50);
        }

        /// <summary>
        /// MenuItemZoom75_Click sets zoom to 75 percent
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">EventArgs e</param>
        private void MenuItemZoom75_Click(object sender, EventArgs e)
        {
            // _zoomFactor = 0.75;
            this._newZoomSetting = 0.75;
            this.DoZoom(MenuItemZoom75);
        }

        /// <summary>
        /// MenuItemZoom100_Click sets zoom to 100 percent
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">EventArgs e</param>
        private void MenuItemZoom100_Click(object sender, EventArgs e)
        {
            // _zoomFactor = 1.00;
            this._newZoomSetting = 1.00;
            this.DoZoom(MenuItemZoom100);
        }

        /// <summary>
        /// MenuItemZoom125_Click sets zoom to 125 percent
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">EventArgs e</param>
        private void MenuItemZoom125_Click(object sender, EventArgs e)
        {
            // _zoomFactor = 1.25;
            this._newZoomSetting = 1.25;
            this.DoZoom(MenuItemZoom125);
        }

        /// <summary>
        /// MenuItemZoom150_Click sets image zoom to 150 percent
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">EventArgs e</param>
        private void MenuItemZoom150_Click(object sender, EventArgs e)
        {
            // _zoomFactor = 1.50;
            this._newZoomSetting = 1.50;
            this.DoZoom(MenuItemZoom150);
        }

        /// <summary>
        /// MenuItemZoom175_Click sets image zoom to 175 percent
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">EventArgs e</param>
        private void MenuItemZoom175_Click(object sender, EventArgs e)
        {
            // _zoomFactor = 1.75;
            this._newZoomSetting = 1.75;
            this.DoZoom(MenuItemZoom175);
        }

        /// <summary>
        /// MenuItemZoom200_Click sets image zoom to 200 percent
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">EventArgs e</param>
        private void MenuItemZoom200_Click(object sender, EventArgs e)
        {
            // _zoomFactor = 2.00;
            this._newZoomSetting = 2.00;
            this.DoZoom(MenuItemZoom200);
        }

        /// <summary>
        /// MenuItemZoom250_Click sets image zoom to 250 percent
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">EventArgs e</param>
        private void MenuItemZoom250_Click(object sender, EventArgs e)
        {
            // _zoomFactor = 2.50;
            this._newZoomSetting = 2.50;
            this.DoZoom(MenuItemZoom250);
        }

        /// <summary>
        /// MenuItemZoom300_Click sets image zoom to 300 percent
        /// </summary>
        /// <param name="sender">object sender</param>
        /// <param name="e">EventArgs e</param>
        private void MenuItemZoom300_Click(object sender, EventArgs e)
        {
            // _zoomFactor = 3.00;
            this._newZoomSetting = 3.00;
            this.DoZoom(MenuItemZoom300);
        }

        #endregion Zoom MenuItems

        #endregion ViewMenu Operations

        #region ViewMenu Support Routines

        /// <summary>
        /// DoZoom performs the zoom operation
        /// </summary>
        /// <param name="menuItem">MenuItem that was clicked.</param>
        private void DoZoom(ToolStripMenuItem menuItem)
        {
            // this._newZoomSetting = newZoomSetting;
            this._zoomFactor = this.ComputeZoomFactor(this._currentZoomSetting, this._newZoomSetting);
            this._currentZoomSetting = this._newZoomSetting;

            this.cZoom.Checked = false;
            menuItem.Checked = true;
            this.cZoom = menuItem;

            this.ZoomImage(this._zoomFactor);
            this.panel1.Visible = true;
            Size scrollSize = new Size(Convert.ToInt32(this.picBox.Image.Width * this._zoomFactor), Convert.ToInt32(this.picBox.Image.Height * this._zoomFactor));
            this.panel1.AutoScrollMinSize = scrollSize;
            this.Invalidate();
            this.UpdateStatusstrip();
        }

        /// <summary>
        /// ZoomImage resizes the image for zooming and puts the image into the picture box.
        /// </summary>
        /// <param name="pZoomFactor">Zoom Factor to shrink or enlarge the image.</param>
        private void ZoomImage(double pZoomFactor)
        {
            this.MakeUndoImage();
            this._temp = this.picBox.Image.Clone() as Image;

            Size newImageSize = new Size(Convert.ToInt32(this._temp.Width * pZoomFactor), Convert.ToInt32(this._temp.Height * pZoomFactor));
            Rectangle r = new Rectangle(0, 0, newImageSize.Width, newImageSize.Height);
            Bitmap bm = new Bitmap(this._temp, newImageSize);
            Graphics g = Graphics.FromImage(bm);
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.Bicubic;
            g.DrawImage(bm, r);
            this.picBox.Image = bm;
            g.Dispose();
        }

        /// <summary>
        /// ComputeZoomFactor computes the zoom factor from the current and new settings.
        /// </summary>
        /// <param name="pCurrentZoomFactor">Zoom setting for current image.</param>
        /// <param name="pNewZoomFactor">Desired zoom setting for current image.</param>
        /// <returns>Returns a value to zoom the image to the desired zoom setting.</returns>
        private double ComputeZoomFactor(double pCurrentZoomFactor, double pNewZoomFactor)
        {
            double zoomFactor = pNewZoomFactor / pCurrentZoomFactor;
            return zoomFactor;
        }

        /// <summary>
        /// ImageMultiplier returns a double representing a multiplier for either the Width or Height
        /// </summary>
        /// <param name="currW">Current Width</param>
        /// <param name="currH">Current Height</param>
        /// <param name="destW">Destination Width</param>
        /// <param name="destH">Destination Height</param>
        /// <returns>returns a double representing a multiplier for either the Width or Height</returns>
        private double ImageMultiplier(int currW, int currH, int destW, int destH)
        {
            double multiplier;

            if (destH > destW)
            {
                multiplier = (double)destW / (double)currW;
            }
            else
            {
                multiplier = (double)destH / (double)currH;
            }

            return multiplier;
        }

        //// The following is not used
        ////
        //// private Size GenerateImageDimensions(int currW, int currH, double multiplier)
        //// {
        ////    return new Size((int)(currW * multiplier), (int)(currH * multiplier));
        //// }

        #endregion ViewMenu Support Routines

        #region HelpMenu Operations

        private void MenuItemHelp_Click(object sender, EventArgs e)
        {
        }

        private void MenuItemAbout_Click(object sender, EventArgs e)
        {
            AboutForm aboutForm = new AboutForm();
            if (aboutForm.ShowDialog(this) == DialogResult.OK)
            {
                // nothing to do
            }

            aboutForm.Dispose();
        }

        #endregion HelpMenu Operations

        private void imgViewerStatusBar_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}