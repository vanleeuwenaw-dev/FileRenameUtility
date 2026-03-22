// --------------------------------
// <copyright file="ImageViewer.Designer.cs" company="Anthony van Leeuwen">
//     Copyright (c) 2011, Anthony van Leeuwen. All rights reserved.
//     Released under Code Project Open License (CPOL) 1.02 (http://www.codeproject.com/info/cpol10.aspx).
// </copyright>
// <author>Anthony van Leeuwen</author>
// ---------------------------------

namespace imgViewer
{
    partial class ImageViewer
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.toolStripContainer1 = new System.Windows.Forms.ToolStripContainer();
            this.imgViewerStatusBar = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblOriginalWidth = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblOriginalHeight = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel3 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblPictureBoxViewMode = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel4 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblZoomFactor = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel5 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblFileName = new System.Windows.Forms.ToolStripStatusLabel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.picBox = new System.Windows.Forms.PictureBox();
            this.imgViewerMenu = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemFileOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemFileClose = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.MenuItemFileSave = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemSaveAs = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.MenuItemExit = new System.Windows.Forms.ToolStripMenuItem();
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemAdjustContrast = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemInsertText = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemSetLine = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemCropImage = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.MenuItemClearImage = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemRestoreOriginalImage = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.MenuItemUndo = new System.Windows.Forms.ToolStripMenuItem();
            this.viewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemImageInfo = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            this.MenuItemSetViewMode = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemSetViewModeNormal = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemSetViewModeAutoSize = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemSetViewModeStretch = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemSetViewModeCenter = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemSetViewModeZoom = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemRotate = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemRotate90Degrees = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemRotate180Degrees = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemRotate270Degrees = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemZoom = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemZoomFit = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemZoom50 = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemZoom75 = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemZoom100 = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemZoom125 = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemZoom150 = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemZoom175 = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemZoom200 = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemZoom250 = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemZoom300 = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ContextMenuItemCropImage = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
            this.ContextMenuItemRestoreImage = new System.Windows.Forms.ToolStripMenuItem();
            this.ContextMenuUndo = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.ContextMenuItemDrawBox = new System.Windows.Forms.ToolStripMenuItem();
            this.ContextMenuItemInsertText = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripContainer1.BottomToolStripPanel.SuspendLayout();
            this.toolStripContainer1.ContentPanel.SuspendLayout();
            this.toolStripContainer1.TopToolStripPanel.SuspendLayout();
            this.toolStripContainer1.SuspendLayout();
            this.imgViewerStatusBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBox)).BeginInit();
            this.imgViewerMenu.SuspendLayout();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStripContainer1
            // 
            // 
            // toolStripContainer1.BottomToolStripPanel
            // 
            this.toolStripContainer1.BottomToolStripPanel.Controls.Add(this.imgViewerStatusBar);
            // 
            // toolStripContainer1.ContentPanel
            // 
            this.toolStripContainer1.ContentPanel.Controls.Add(this.panel1);
            this.toolStripContainer1.ContentPanel.Controls.Add(this.picBox);
            this.toolStripContainer1.ContentPanel.Size = new System.Drawing.Size(789, 568);
            this.toolStripContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolStripContainer1.Location = new System.Drawing.Point(0, 0);
            this.toolStripContainer1.Name = "toolStripContainer1";
            this.toolStripContainer1.RightToolStripPanelVisible = false;
            this.toolStripContainer1.Size = new System.Drawing.Size(789, 614);
            this.toolStripContainer1.TabIndex = 0;
            this.toolStripContainer1.Text = "toolStripContainer1";
            // 
            // toolStripContainer1.TopToolStripPanel
            // 
            this.toolStripContainer1.TopToolStripPanel.Controls.Add(this.imgViewerMenu);
            // 
            // imgViewerStatusBar
            // 
            this.imgViewerStatusBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this.lblOriginalWidth,
            this.toolStripStatusLabel2,
            this.lblOriginalHeight,
            this.toolStripStatusLabel3,
            this.lblPictureBoxViewMode,
            this.toolStripStatusLabel4,
            this.lblZoomFactor,
            this.toolStripStatusLabel5,
            this.lblFileName});
            this.imgViewerStatusBar.Location = new System.Drawing.Point(0, 0);
            this.imgViewerStatusBar.Name = "imgViewerStatusBar";
            this.imgViewerStatusBar.Size = new System.Drawing.Size(789, 22);
            this.imgViewerStatusBar.TabIndex = 0;
            this.imgViewerStatusBar.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.imgViewerStatusBar_ItemClicked);
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(71, 17);
            this.toolStripStatusLabel1.Text = "Image Size:";
            // 
            // lblOriginalWidth
            // 
            this.lblOriginalWidth.Name = "lblOriginalWidth";
            this.lblOriginalWidth.Size = new System.Drawing.Size(13, 17);
            this.lblOriginalWidth.Text = "0";
            // 
            // toolStripStatusLabel2
            // 
            this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            this.toolStripStatusLabel2.Size = new System.Drawing.Size(10, 17);
            this.toolStripStatusLabel2.Text = ",";
            // 
            // lblOriginalHeight
            // 
            this.lblOriginalHeight.Name = "lblOriginalHeight";
            this.lblOriginalHeight.Size = new System.Drawing.Size(13, 17);
            this.lblOriginalHeight.Text = "0";
            // 
            // toolStripStatusLabel3
            // 
            this.toolStripStatusLabel3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.toolStripStatusLabel3.Name = "toolStripStatusLabel3";
            this.toolStripStatusLabel3.Size = new System.Drawing.Size(73, 17);
            this.toolStripStatusLabel3.Text = "View Mode:";
            // 
            // lblPictureBoxViewMode
            // 
            this.lblPictureBoxViewMode.Name = "lblPictureBoxViewMode";
            this.lblPictureBoxViewMode.Size = new System.Drawing.Size(47, 17);
            this.lblPictureBoxViewMode.Text = "Normal";
            // 
            // toolStripStatusLabel4
            // 
            this.toolStripStatusLabel4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.toolStripStatusLabel4.Name = "toolStripStatusLabel4";
            this.toolStripStatusLabel4.Size = new System.Drawing.Size(42, 17);
            this.toolStripStatusLabel4.Text = "Zoom:";
            // 
            // lblZoomFactor
            // 
            this.lblZoomFactor.Name = "lblZoomFactor";
            this.lblZoomFactor.Size = new System.Drawing.Size(35, 17);
            this.lblZoomFactor.Text = "100%";
            // 
            // toolStripStatusLabel5
            // 
            this.toolStripStatusLabel5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.toolStripStatusLabel5.Name = "toolStripStatusLabel5";
            this.toolStripStatusLabel5.Size = new System.Drawing.Size(65, 17);
            this.toolStripStatusLabel5.Text = "File Name:";
            // 
            // lblFileName
            // 
            this.lblFileName.Name = "lblFileName";
            this.lblFileName.Size = new System.Drawing.Size(103, 17);
            this.lblFileName.Text = "Current File Name";
            // 
            // panel1
            // 
            this.panel1.AutoScroll = true;
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(789, 568);
            this.panel1.TabIndex = 1;
            this.panel1.Visible = false;
            // 
            // picBox
            // 
            this.picBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picBox.Location = new System.Drawing.Point(0, 0);
            this.picBox.Name = "picBox";
            this.picBox.Size = new System.Drawing.Size(789, 568);
            this.picBox.TabIndex = 0;
            this.picBox.TabStop = false;
            this.picBox.SizeModeChanged += new System.EventHandler(this.picBox_SizeModeChanged);
            this.picBox.Paint += new System.Windows.Forms.PaintEventHandler(this.picBox_Paint);
            this.picBox.MouseDown += new System.Windows.Forms.MouseEventHandler(this.picBox_MouseDown);
            this.picBox.MouseMove += new System.Windows.Forms.MouseEventHandler(this.picBox_MouseMove);
            this.picBox.MouseUp += new System.Windows.Forms.MouseEventHandler(this.picBox_MouseUp);
            // 
            // imgViewerMenu
            // 
            this.imgViewerMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.editToolStripMenuItem,
            this.viewToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.imgViewerMenu.Location = new System.Drawing.Point(0, 0);
            this.imgViewerMenu.Name = "imgViewerMenu";
            this.imgViewerMenu.Size = new System.Drawing.Size(789, 24);
            this.imgViewerMenu.TabIndex = 0;
            this.imgViewerMenu.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuItemFileOpen,
            this.MenuItemFileClose,
            this.toolStripSeparator1,
            this.MenuItemFileSave,
            this.MenuItemSaveAs,
            this.toolStripSeparator2,
            this.MenuItemExit});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // MenuItemFileOpen
            // 
            this.MenuItemFileOpen.Name = "MenuItemFileOpen";
            this.MenuItemFileOpen.Size = new System.Drawing.Size(114, 22);
            this.MenuItemFileOpen.Text = "Open";
            this.MenuItemFileOpen.Click += new System.EventHandler(this.MenuItemFileOpen_Click);
            // 
            // MenuItemFileClose
            // 
            this.MenuItemFileClose.Name = "MenuItemFileClose";
            this.MenuItemFileClose.Size = new System.Drawing.Size(114, 22);
            this.MenuItemFileClose.Text = "Close";
            this.MenuItemFileClose.Click += new System.EventHandler(this.MenuItemFileClose_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(111, 6);
            // 
            // MenuItemFileSave
            // 
            this.MenuItemFileSave.Name = "MenuItemFileSave";
            this.MenuItemFileSave.Size = new System.Drawing.Size(114, 22);
            this.MenuItemFileSave.Text = "Save";
            this.MenuItemFileSave.Click += new System.EventHandler(this.MenuItemFileSave_Click);
            // 
            // MenuItemSaveAs
            // 
            this.MenuItemSaveAs.Name = "MenuItemSaveAs";
            this.MenuItemSaveAs.Size = new System.Drawing.Size(114, 22);
            this.MenuItemSaveAs.Text = "Save As";
            this.MenuItemSaveAs.Click += new System.EventHandler(this.MenuItemSaveAs_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(111, 6);
            // 
            // MenuItemExit
            // 
            this.MenuItemExit.Name = "MenuItemExit";
            this.MenuItemExit.Size = new System.Drawing.Size(114, 22);
            this.MenuItemExit.Text = "Exit";
            this.MenuItemExit.Click += new System.EventHandler(this.MenuItemExit_Click);
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuItemAdjustContrast,
            this.MenuItemInsertText,
            this.MenuItemSetLine,
            this.MenuItemCropImage,
            this.toolStripSeparator5,
            this.MenuItemClearImage,
            this.MenuItemRestoreOriginalImage,
            this.toolStripSeparator4,
            this.MenuItemUndo});
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            this.editToolStripMenuItem.Size = new System.Drawing.Size(39, 20);
            this.editToolStripMenuItem.Text = "Edit";
            // 
            // MenuItemAdjustContrast
            // 
            this.MenuItemAdjustContrast.Name = "MenuItemAdjustContrast";
            this.MenuItemAdjustContrast.Size = new System.Drawing.Size(156, 22);
            this.MenuItemAdjustContrast.Text = "Adjust Contrast";
            this.MenuItemAdjustContrast.Click += new System.EventHandler(this.MenuItemAdjustContrast_Click);
            // 
            // MenuItemInsertText
            // 
            this.MenuItemInsertText.Name = "MenuItemInsertText";
            this.MenuItemInsertText.Size = new System.Drawing.Size(156, 22);
            this.MenuItemInsertText.Text = "Insert Text";
            this.MenuItemInsertText.Click += new System.EventHandler(this.MenuItemInsertText_Click);
            // 
            // MenuItemSetLine
            // 
            this.MenuItemSetLine.Name = "MenuItemSetLine";
            this.MenuItemSetLine.Size = new System.Drawing.Size(156, 22);
            this.MenuItemSetLine.Text = "Set Line";
            this.MenuItemSetLine.Click += new System.EventHandler(this.MenuItemSetLine_Click);
            // 
            // MenuItemCropImage
            // 
            this.MenuItemCropImage.Name = "MenuItemCropImage";
            this.MenuItemCropImage.Size = new System.Drawing.Size(156, 22);
            this.MenuItemCropImage.Text = "Crop Image";
            this.MenuItemCropImage.Click += new System.EventHandler(this.MenuItemCropImage_Click);
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(153, 6);
            // 
            // MenuItemClearImage
            // 
            this.MenuItemClearImage.Name = "MenuItemClearImage";
            this.MenuItemClearImage.Size = new System.Drawing.Size(156, 22);
            this.MenuItemClearImage.Text = "Clear Image";
            this.MenuItemClearImage.Click += new System.EventHandler(this.MenuItemClearImage_Click);
            // 
            // MenuItemRestoreOriginalImage
            // 
            this.MenuItemRestoreOriginalImage.Name = "MenuItemRestoreOriginalImage";
            this.MenuItemRestoreOriginalImage.Size = new System.Drawing.Size(156, 22);
            this.MenuItemRestoreOriginalImage.Text = "Restore Image";
            this.MenuItemRestoreOriginalImage.Click += new System.EventHandler(this.MenuItemRestoreOriginalImage_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(153, 6);
            // 
            // MenuItemUndo
            // 
            this.MenuItemUndo.Name = "MenuItemUndo";
            this.MenuItemUndo.Size = new System.Drawing.Size(156, 22);
            this.MenuItemUndo.Text = "Undo";
            this.MenuItemUndo.Click += new System.EventHandler(this.MenuItemUndo_Click);
            // 
            // viewToolStripMenuItem
            // 
            this.viewToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuItemImageInfo,
            this.toolStripSeparator6,
            this.MenuItemSetViewMode,
            this.MenuItemRotate,
            this.MenuItemZoom});
            this.viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            this.viewToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.viewToolStripMenuItem.Text = "View";
            // 
            // MenuItemImageInfo
            // 
            this.MenuItemImageInfo.Name = "MenuItemImageInfo";
            this.MenuItemImageInfo.Size = new System.Drawing.Size(152, 22);
            this.MenuItemImageInfo.Text = "Image Info";
            this.MenuItemImageInfo.Click += new System.EventHandler(this.MenuItemImageInfo_Click);
            // 
            // toolStripSeparator6
            // 
            this.toolStripSeparator6.Name = "toolStripSeparator6";
            this.toolStripSeparator6.Size = new System.Drawing.Size(149, 6);
            // 
            // MenuItemSetViewMode
            // 
            this.MenuItemSetViewMode.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuItemSetViewModeNormal,
            this.MenuItemSetViewModeAutoSize,
            this.MenuItemSetViewModeStretch,
            this.MenuItemSetViewModeCenter,
            this.MenuItemSetViewModeZoom});
            this.MenuItemSetViewMode.Name = "MenuItemSetViewMode";
            this.MenuItemSetViewMode.Size = new System.Drawing.Size(152, 22);
            this.MenuItemSetViewMode.Text = "Set View Mode";
            this.MenuItemSetViewMode.Click += new System.EventHandler(this.MenuItemSetViewMode_Click);
            // 
            // MenuItemSetViewModeNormal
            // 
            this.MenuItemSetViewModeNormal.Name = "MenuItemSetViewModeNormal";
            this.MenuItemSetViewModeNormal.Size = new System.Drawing.Size(123, 22);
            this.MenuItemSetViewModeNormal.Text = "Normal";
            this.MenuItemSetViewModeNormal.Click += new System.EventHandler(this.MenuItemSetViewModeNormal_Click);
            // 
            // MenuItemSetViewModeAutoSize
            // 
            this.MenuItemSetViewModeAutoSize.Name = "MenuItemSetViewModeAutoSize";
            this.MenuItemSetViewModeAutoSize.Size = new System.Drawing.Size(123, 22);
            this.MenuItemSetViewModeAutoSize.Text = "Auto Size";
            this.MenuItemSetViewModeAutoSize.Click += new System.EventHandler(this.MenuItemSetViewModeAutoSize_Click);
            // 
            // MenuItemSetViewModeStretch
            // 
            this.MenuItemSetViewModeStretch.Name = "MenuItemSetViewModeStretch";
            this.MenuItemSetViewModeStretch.Size = new System.Drawing.Size(123, 22);
            this.MenuItemSetViewModeStretch.Text = "Stretch";
            this.MenuItemSetViewModeStretch.Click += new System.EventHandler(this.MenuItemSetViewModeStretch_Click);
            // 
            // MenuItemSetViewModeCenter
            // 
            this.MenuItemSetViewModeCenter.Name = "MenuItemSetViewModeCenter";
            this.MenuItemSetViewModeCenter.Size = new System.Drawing.Size(123, 22);
            this.MenuItemSetViewModeCenter.Text = "Center";
            this.MenuItemSetViewModeCenter.Click += new System.EventHandler(this.MenuItemSetViewModeCenter_Click);
            // 
            // MenuItemSetViewModeZoom
            // 
            this.MenuItemSetViewModeZoom.Name = "MenuItemSetViewModeZoom";
            this.MenuItemSetViewModeZoom.Size = new System.Drawing.Size(123, 22);
            this.MenuItemSetViewModeZoom.Text = "Zoom";
            this.MenuItemSetViewModeZoom.Click += new System.EventHandler(this.MenuItemSetViewModeZoom_Click);
            // 
            // MenuItemRotate
            // 
            this.MenuItemRotate.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuItemRotate90Degrees,
            this.MenuItemRotate180Degrees,
            this.MenuItemRotate270Degrees});
            this.MenuItemRotate.Name = "MenuItemRotate";
            this.MenuItemRotate.Size = new System.Drawing.Size(152, 22);
            this.MenuItemRotate.Text = "Rotate";
            // 
            // MenuItemRotate90Degrees
            // 
            this.MenuItemRotate90Degrees.Name = "MenuItemRotate90Degrees";
            this.MenuItemRotate90Degrees.Size = new System.Drawing.Size(137, 22);
            this.MenuItemRotate90Degrees.Text = "90 Degrees";
            this.MenuItemRotate90Degrees.Click += new System.EventHandler(this.MenuItemRotate90Degrees_Click);
            // 
            // MenuItemRotate180Degrees
            // 
            this.MenuItemRotate180Degrees.Name = "MenuItemRotate180Degrees";
            this.MenuItemRotate180Degrees.Size = new System.Drawing.Size(137, 22);
            this.MenuItemRotate180Degrees.Text = "180 Degrees";
            this.MenuItemRotate180Degrees.Click += new System.EventHandler(this.MenuItemRotate180Degrees_Click);
            // 
            // MenuItemRotate270Degrees
            // 
            this.MenuItemRotate270Degrees.Name = "MenuItemRotate270Degrees";
            this.MenuItemRotate270Degrees.Size = new System.Drawing.Size(137, 22);
            this.MenuItemRotate270Degrees.Text = "270 Degrees";
            this.MenuItemRotate270Degrees.Click += new System.EventHandler(this.MenuItemRotate270Degrees_Click);
            // 
            // MenuItemZoom
            // 
            this.MenuItemZoom.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuItemZoomFit,
            this.MenuItemZoom50,
            this.MenuItemZoom75,
            this.MenuItemZoom100,
            this.MenuItemZoom125,
            this.MenuItemZoom150,
            this.MenuItemZoom175,
            this.MenuItemZoom200,
            this.MenuItemZoom250,
            this.MenuItemZoom300});
            this.MenuItemZoom.Name = "MenuItemZoom";
            this.MenuItemZoom.Size = new System.Drawing.Size(152, 22);
            this.MenuItemZoom.Text = "Zoom";
            // 
            // MenuItemZoomFit
            // 
            this.MenuItemZoomFit.Name = "MenuItemZoomFit";
            this.MenuItemZoomFit.Size = new System.Drawing.Size(102, 22);
            this.MenuItemZoomFit.Text = "Fit";
            this.MenuItemZoomFit.Click += new System.EventHandler(this.MenuItemZoomFit_Click);
            // 
            // MenuItemZoom50
            // 
            this.MenuItemZoom50.Name = "MenuItemZoom50";
            this.MenuItemZoom50.Size = new System.Drawing.Size(102, 22);
            this.MenuItemZoom50.Text = "50%";
            this.MenuItemZoom50.Click += new System.EventHandler(this.MenuItemZoom50_Click);
            // 
            // MenuItemZoom75
            // 
            this.MenuItemZoom75.Name = "MenuItemZoom75";
            this.MenuItemZoom75.Size = new System.Drawing.Size(102, 22);
            this.MenuItemZoom75.Text = "75%";
            this.MenuItemZoom75.Click += new System.EventHandler(this.MenuItemZoom75_Click);
            // 
            // MenuItemZoom100
            // 
            this.MenuItemZoom100.Name = "MenuItemZoom100";
            this.MenuItemZoom100.Size = new System.Drawing.Size(102, 22);
            this.MenuItemZoom100.Text = "100%";
            this.MenuItemZoom100.Click += new System.EventHandler(this.MenuItemZoom100_Click);
            // 
            // MenuItemZoom125
            // 
            this.MenuItemZoom125.Name = "MenuItemZoom125";
            this.MenuItemZoom125.Size = new System.Drawing.Size(102, 22);
            this.MenuItemZoom125.Text = "125%";
            this.MenuItemZoom125.Click += new System.EventHandler(this.MenuItemZoom125_Click);
            // 
            // MenuItemZoom150
            // 
            this.MenuItemZoom150.Name = "MenuItemZoom150";
            this.MenuItemZoom150.Size = new System.Drawing.Size(102, 22);
            this.MenuItemZoom150.Text = "150%";
            this.MenuItemZoom150.Click += new System.EventHandler(this.MenuItemZoom150_Click);
            // 
            // MenuItemZoom175
            // 
            this.MenuItemZoom175.Name = "MenuItemZoom175";
            this.MenuItemZoom175.Size = new System.Drawing.Size(102, 22);
            this.MenuItemZoom175.Text = "175%";
            this.MenuItemZoom175.Click += new System.EventHandler(this.MenuItemZoom175_Click);
            // 
            // MenuItemZoom200
            // 
            this.MenuItemZoom200.Name = "MenuItemZoom200";
            this.MenuItemZoom200.Size = new System.Drawing.Size(102, 22);
            this.MenuItemZoom200.Text = "200%";
            this.MenuItemZoom200.Click += new System.EventHandler(this.MenuItemZoom200_Click);
            // 
            // MenuItemZoom250
            // 
            this.MenuItemZoom250.Name = "MenuItemZoom250";
            this.MenuItemZoom250.Size = new System.Drawing.Size(102, 22);
            this.MenuItemZoom250.Text = "250%";
            this.MenuItemZoom250.Click += new System.EventHandler(this.MenuItemZoom250_Click);
            // 
            // MenuItemZoom300
            // 
            this.MenuItemZoom300.Name = "MenuItemZoom300";
            this.MenuItemZoom300.Size = new System.Drawing.Size(102, 22);
            this.MenuItemZoom300.Text = "300%";
            this.MenuItemZoom300.Click += new System.EventHandler(this.MenuItemZoom300_Click);
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuItemHelp,
            this.MenuItemAbout});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.helpToolStripMenuItem.Text = "Help";
            // 
            // MenuItemHelp
            // 
            this.MenuItemHelp.Name = "MenuItemHelp";
            this.MenuItemHelp.Size = new System.Drawing.Size(107, 22);
            this.MenuItemHelp.Text = "Help";
            this.MenuItemHelp.Click += new System.EventHandler(this.MenuItemHelp_Click);
            // 
            // MenuItemAbout
            // 
            this.MenuItemAbout.Name = "MenuItemAbout";
            this.MenuItemAbout.Size = new System.Drawing.Size(107, 22);
            this.MenuItemAbout.Text = "About";
            this.MenuItemAbout.Click += new System.EventHandler(this.MenuItemAbout_Click);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ContextMenuItemCropImage,
            this.toolStripSeparator7,
            this.ContextMenuItemRestoreImage,
            this.ContextMenuUndo,
            this.toolStripSeparator3,
            this.ContextMenuItemDrawBox,
            this.ContextMenuItemInsertText});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
            this.contextMenuStrip1.Size = new System.Drawing.Size(150, 126);
            // 
            // ContextMenuItemCropImage
            // 
            this.ContextMenuItemCropImage.AutoToolTip = true;
            this.ContextMenuItemCropImage.Name = "ContextMenuItemCropImage";
            this.ContextMenuItemCropImage.Size = new System.Drawing.Size(149, 22);
            this.ContextMenuItemCropImage.Text = "Crop Image";
            this.ContextMenuItemCropImage.Click += new System.EventHandler(this.ContextMenuItemCropImage_Click);
            // 
            // toolStripSeparator7
            // 
            this.toolStripSeparator7.Name = "toolStripSeparator7";
            this.toolStripSeparator7.Size = new System.Drawing.Size(146, 6);
            // 
            // ContextMenuItemRestoreImage
            // 
            this.ContextMenuItemRestoreImage.Name = "ContextMenuItemRestoreImage";
            this.ContextMenuItemRestoreImage.Size = new System.Drawing.Size(149, 22);
            this.ContextMenuItemRestoreImage.Text = "Restore Image";
            this.ContextMenuItemRestoreImage.Click += new System.EventHandler(this.ContextMenuItemRestoreImage_Click);
            // 
            // ContextMenuUndo
            // 
            this.ContextMenuUndo.Name = "ContextMenuUndo";
            this.ContextMenuUndo.Size = new System.Drawing.Size(149, 22);
            this.ContextMenuUndo.Text = "Undo";
            this.ContextMenuUndo.Click += new System.EventHandler(this.ContextMenuUndo_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(146, 6);
            // 
            // ContextMenuItemDrawBox
            // 
            this.ContextMenuItemDrawBox.Name = "ContextMenuItemDrawBox";
            this.ContextMenuItemDrawBox.Size = new System.Drawing.Size(149, 22);
            this.ContextMenuItemDrawBox.Text = "Draw Box";
            this.ContextMenuItemDrawBox.Click += new System.EventHandler(this.ContextMenuItemDrawBox_Click);
            // 
            // ContextMenuItemInsertText
            // 
            this.ContextMenuItemInsertText.Name = "ContextMenuItemInsertText";
            this.ContextMenuItemInsertText.Size = new System.Drawing.Size(149, 22);
            this.ContextMenuItemInsertText.Text = "Insert Text";
            this.ContextMenuItemInsertText.Click += new System.EventHandler(this.ContextMenuItemInsertText_Click);
            // 
            // ImageViewer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(789, 614);
            this.Controls.Add(this.toolStripContainer1);
            this.Name = "ImageViewer";
            this.Text = "Image Viewer";
            this.Load += new System.EventHandler(this.ImageViewer_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.picBox_Paint);
            this.toolStripContainer1.BottomToolStripPanel.ResumeLayout(false);
            this.toolStripContainer1.BottomToolStripPanel.PerformLayout();
            this.toolStripContainer1.ContentPanel.ResumeLayout(false);
            this.toolStripContainer1.TopToolStripPanel.ResumeLayout(false);
            this.toolStripContainer1.TopToolStripPanel.PerformLayout();
            this.toolStripContainer1.ResumeLayout(false);
            this.toolStripContainer1.PerformLayout();
            this.imgViewerStatusBar.ResumeLayout(false);
            this.imgViewerStatusBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBox)).EndInit();
            this.imgViewerMenu.ResumeLayout(false);
            this.imgViewerMenu.PerformLayout();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ToolStripContainer toolStripContainer1;
        private System.Windows.Forms.StatusStrip imgViewerStatusBar;
        private System.Windows.Forms.MenuStrip imgViewerMenu;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem MenuItemFileOpen;
        private System.Windows.Forms.ToolStripMenuItem MenuItemFileClose;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem MenuItemFileSave;
        private System.Windows.Forms.ToolStripMenuItem MenuItemSaveAs;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem MenuItemExit;
        private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem MenuItemSetViewMode;
        private System.Windows.Forms.ToolStripMenuItem MenuItemSetViewModeNormal;
        private System.Windows.Forms.ToolStripMenuItem MenuItemSetViewModeAutoSize;
        private System.Windows.Forms.ToolStripMenuItem MenuItemSetViewModeStretch;
        private System.Windows.Forms.ToolStripMenuItem MenuItemSetViewModeCenter;
        private System.Windows.Forms.ToolStripMenuItem MenuItemSetViewModeZoom;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.PictureBox picBox;
        private System.Windows.Forms.ToolStripMenuItem MenuItemHelp;
        private System.Windows.Forms.ToolStripMenuItem MenuItemAbout;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem ContextMenuItemCropImage;
        private System.Windows.Forms.ToolStripMenuItem ContextMenuItemRestoreImage;
        private System.Windows.Forms.ToolStripMenuItem MenuItemZoom;
        private System.Windows.Forms.ToolStripMenuItem MenuItemRotate;
        private System.Windows.Forms.ToolStripMenuItem MenuItemInsertText;
        private System.Windows.Forms.ToolStripMenuItem MenuItemAdjustContrast;
        private System.Windows.Forms.ToolStripMenuItem MenuItemClearImage;
        private System.Windows.Forms.ToolStripMenuItem MenuItemUndo;
        private System.Windows.Forms.ToolStripMenuItem MenuItemCropImage;
        private System.Windows.Forms.ToolStripMenuItem MenuItemImageInfo;
        private System.Windows.Forms.ToolStripMenuItem MenuItemRotate90Degrees;
        private System.Windows.Forms.ToolStripMenuItem MenuItemRotate180Degrees;
        private System.Windows.Forms.ToolStripMenuItem MenuItemRotate270Degrees;
        private System.Windows.Forms.ToolStripMenuItem MenuItemZoom50;
        private System.Windows.Forms.ToolStripMenuItem MenuItemZoom75;
        private System.Windows.Forms.ToolStripMenuItem MenuItemZoom100;
        private System.Windows.Forms.ToolStripMenuItem MenuItemZoom125;
        private System.Windows.Forms.ToolStripMenuItem MenuItemZoom150;
        private System.Windows.Forms.ToolStripMenuItem MenuItemZoom175;
        private System.Windows.Forms.ToolStripMenuItem MenuItemZoom200;
        private System.Windows.Forms.ToolStripMenuItem MenuItemZoom250;
        private System.Windows.Forms.ToolStripMenuItem MenuItemZoom300;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel lblOriginalWidth;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;
        private System.Windows.Forms.ToolStripStatusLabel lblOriginalHeight;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel3;
        private System.Windows.Forms.ToolStripStatusLabel lblPictureBoxViewMode;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel4;
        private System.Windows.Forms.ToolStripStatusLabel lblZoomFactor;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem ContextMenuItemDrawBox;
        private System.Windows.Forms.ToolStripMenuItem ContextMenuItemInsertText;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripMenuItem MenuItemRestoreOriginalImage;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
        private System.Windows.Forms.ToolStripMenuItem MenuItemZoomFit;
        private System.Windows.Forms.ToolStripMenuItem MenuItemSetLine;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel5;
        private System.Windows.Forms.ToolStripStatusLabel lblFileName;
        private System.Windows.Forms.ToolStripMenuItem ContextMenuUndo;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator7;

    }
}

