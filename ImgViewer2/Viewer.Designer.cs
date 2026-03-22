namespace ImgViewer2
{
    partial class Viewer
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
            this.ViewerMenuStrip = new System.Windows.Forms.MenuStrip();
            this.FileMenuStripHeading = new System.Windows.Forms.ToolStripMenuItem();
            this.OpenFileMenuStripItem = new System.Windows.Forms.ToolStripMenuItem();
            this.CloseFileMenuStripItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.ExitMenuStripItem = new System.Windows.Forms.ToolStripMenuItem();
            this.zoomToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.zoomInToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.zoomOutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.zoomFitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.zoomResetToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ViewerStatusStrip = new System.Windows.Forms.StatusStrip();
            this.ViewerStatusStripShowFileName = new System.Windows.Forms.ToolStripStatusLabel();
            this.ViewerPanel = new System.Windows.Forms.Panel();
            this.ViewerMenuStrip.SuspendLayout();
            this.ViewerStatusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // ViewerMenuStrip
            // 
            this.ViewerMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.FileMenuStripHeading,
            this.zoomToolStripMenuItem});
            this.ViewerMenuStrip.Location = new System.Drawing.Point(0, 0);
            this.ViewerMenuStrip.Name = "ViewerMenuStrip";
            this.ViewerMenuStrip.Size = new System.Drawing.Size(800, 24);
            this.ViewerMenuStrip.TabIndex = 0;
            this.ViewerMenuStrip.Text = "menuStrip1";
            // 
            // FileMenuStripHeading
            // 
            this.FileMenuStripHeading.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.OpenFileMenuStripItem,
            this.CloseFileMenuStripItem,
            this.toolStripSeparator1,
            this.ExitMenuStripItem});
            this.FileMenuStripHeading.Name = "FileMenuStripHeading";
            this.FileMenuStripHeading.Size = new System.Drawing.Size(37, 20);
            this.FileMenuStripHeading.Text = "File";
            // 
            // OpenFileMenuStripItem
            // 
            this.OpenFileMenuStripItem.Image = global::ImgViewer2.Properties.Resources.OpenFolder;
            this.OpenFileMenuStripItem.Name = "OpenFileMenuStripItem";
            this.OpenFileMenuStripItem.Size = new System.Drawing.Size(180, 22);
            this.OpenFileMenuStripItem.Text = "Open";
            this.OpenFileMenuStripItem.Click += new System.EventHandler(this.OpenFileMenuStripItem_Click);
            // 
            // CloseFileMenuStripItem
            // 
            this.CloseFileMenuStripItem.Image = global::ImgViewer2.Properties.Resources.Close;
            this.CloseFileMenuStripItem.Name = "CloseFileMenuStripItem";
            this.CloseFileMenuStripItem.Size = new System.Drawing.Size(180, 22);
            this.CloseFileMenuStripItem.Text = "Close";
            this.CloseFileMenuStripItem.Click += new System.EventHandler(this.CloseFileMenuStripItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(177, 6);
            // 
            // ExitMenuStripItem
            // 
            this.ExitMenuStripItem.Image = global::ImgViewer2.Properties.Resources.Exit;
            this.ExitMenuStripItem.Name = "ExitMenuStripItem";
            this.ExitMenuStripItem.Size = new System.Drawing.Size(180, 22);
            this.ExitMenuStripItem.Text = "Exit";
            this.ExitMenuStripItem.Click += new System.EventHandler(this.ExitMenuStripItem_Click);
            // 
            // zoomToolStripMenuItem
            // 
            this.zoomToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.zoomInToolStripMenuItem,
            this.zoomOutToolStripMenuItem,
            this.zoomFitToolStripMenuItem,
            this.toolStripSeparator2,
            this.zoomResetToolStripMenuItem});
            this.zoomToolStripMenuItem.Name = "zoomToolStripMenuItem";
            this.zoomToolStripMenuItem.Size = new System.Drawing.Size(51, 20);
            this.zoomToolStripMenuItem.Text = "Zoom";
            // 
            // zoomInToolStripMenuItem
            // 
            this.zoomInToolStripMenuItem.Image = global::ImgViewer2.Properties.Resources.ZoomIn;
            this.zoomInToolStripMenuItem.Name = "zoomInToolStripMenuItem";
            this.zoomInToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.zoomInToolStripMenuItem.Text = "Zoom In";
            this.zoomInToolStripMenuItem.Click += new System.EventHandler(this.zoomInToolStripMenuItem_Click);
            // 
            // zoomOutToolStripMenuItem
            // 
            this.zoomOutToolStripMenuItem.Image = global::ImgViewer2.Properties.Resources.ZoomOut;
            this.zoomOutToolStripMenuItem.Name = "zoomOutToolStripMenuItem";
            this.zoomOutToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.zoomOutToolStripMenuItem.Text = "Zoom Out";
            this.zoomOutToolStripMenuItem.Click += new System.EventHandler(this.zoomOutToolStripMenuItem_Click);
            // 
            // zoomFitToolStripMenuItem
            // 
            this.zoomFitToolStripMenuItem.Image = global::ImgViewer2.Properties.Resources.ZoomToFit;
            this.zoomFitToolStripMenuItem.Name = "zoomFitToolStripMenuItem";
            this.zoomFitToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.zoomFitToolStripMenuItem.Text = "Zoom Fit";
            this.zoomFitToolStripMenuItem.Click += new System.EventHandler(this.zoomFitToolStripMenuItem_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(177, 6);
            // 
            // zoomResetToolStripMenuItem
            // 
            this.zoomResetToolStripMenuItem.Image = global::ImgViewer2.Properties.Resources.ZoomOriginalSize;
            this.zoomResetToolStripMenuItem.Name = "zoomResetToolStripMenuItem";
            this.zoomResetToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.zoomResetToolStripMenuItem.Text = "Zoom Reset";
            this.zoomResetToolStripMenuItem.Click += new System.EventHandler(this.zoomResetToolStripMenuItem_Click);
            // 
            // ViewerStatusStrip
            // 
            this.ViewerStatusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ViewerStatusStripShowFileName});
            this.ViewerStatusStrip.Location = new System.Drawing.Point(0, 459);
            this.ViewerStatusStrip.Name = "ViewerStatusStrip";
            this.ViewerStatusStrip.Size = new System.Drawing.Size(800, 22);
            this.ViewerStatusStrip.TabIndex = 1;
            this.ViewerStatusStrip.Text = "statusStrip1";
            // 
            // ViewerStatusStripShowFileName
            // 
            this.ViewerStatusStripShowFileName.Name = "ViewerStatusStripShowFileName";
            this.ViewerStatusStripShowFileName.Size = new System.Drawing.Size(37, 17);
            this.ViewerStatusStripShowFileName.Text = "          ";
            // 
            // ViewerPanel
            // 
            this.ViewerPanel.AutoScroll = true;
            this.ViewerPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ViewerPanel.Location = new System.Drawing.Point(0, 24);
            this.ViewerPanel.Name = "ViewerPanel";
            this.ViewerPanel.Size = new System.Drawing.Size(800, 435);
            this.ViewerPanel.TabIndex = 2;
            // 
            // Viewer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 481);
            this.Controls.Add(this.ViewerPanel);
            this.Controls.Add(this.ViewerStatusStrip);
            this.Controls.Add(this.ViewerMenuStrip);
            this.MainMenuStrip = this.ViewerMenuStrip;
            this.Name = "Viewer";
            this.Text = "Image Viewer";
            this.Load += new System.EventHandler(this.Viewer_Load);
            this.ViewerMenuStrip.ResumeLayout(false);
            this.ViewerMenuStrip.PerformLayout();
            this.ViewerStatusStrip.ResumeLayout(false);
            this.ViewerStatusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip ViewerMenuStrip;
        private System.Windows.Forms.StatusStrip ViewerStatusStrip;
        private System.Windows.Forms.ToolStripMenuItem FileMenuStripHeading;
        private System.Windows.Forms.ToolStripMenuItem OpenFileMenuStripItem;
        private System.Windows.Forms.ToolStripMenuItem CloseFileMenuStripItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem ExitMenuStripItem;
        private System.Windows.Forms.Panel ViewerPanel;
        private System.Windows.Forms.ToolStripMenuItem zoomToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem zoomInToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem zoomOutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem zoomFitToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem zoomResetToolStripMenuItem;
        private System.Windows.Forms.ToolStripStatusLabel ViewerStatusStripShowFileName;
    }
}

