namespace RtfViewer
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
            this.FileOpenMenuStripItem = new System.Windows.Forms.ToolStripMenuItem();
            this.CloseFileMenuStripItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.ExitMenuStripItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ZoomMenuStripHeading = new System.Windows.Forms.ToolStripMenuItem();
            this.ZoomInMenuStripItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ZoomOutMenuStripItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.ZoomResetMenuStripItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ViewerStatusStrip = new System.Windows.Forms.StatusStrip();
            this.ViewerStatusStripShowFileName = new System.Windows.Forms.ToolStripStatusLabel();
            this.ViewerRTFTxtBx = new System.Windows.Forms.RichTextBox();
            this.ViewerMenuStrip.SuspendLayout();
            this.ViewerStatusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // ViewerMenuStrip
            // 
            this.ViewerMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.FileMenuStripHeading,
            this.ZoomMenuStripHeading});
            this.ViewerMenuStrip.Location = new System.Drawing.Point(0, 0);
            this.ViewerMenuStrip.Name = "ViewerMenuStrip";
            this.ViewerMenuStrip.Size = new System.Drawing.Size(800, 24);
            this.ViewerMenuStrip.TabIndex = 0;
            this.ViewerMenuStrip.Text = "menuStrip1";
            // 
            // FileMenuStripHeading
            // 
            this.FileMenuStripHeading.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.FileOpenMenuStripItem,
            this.CloseFileMenuStripItem,
            this.toolStripSeparator1,
            this.ExitMenuStripItem});
            this.FileMenuStripHeading.Name = "FileMenuStripHeading";
            this.FileMenuStripHeading.Size = new System.Drawing.Size(37, 20);
            this.FileMenuStripHeading.Text = "File";
            // 
            // FileOpenMenuStripItem
            // 
            this.FileOpenMenuStripItem.Image = global::RtfViewer.Properties.Resources.OpenFolder;
            this.FileOpenMenuStripItem.Name = "FileOpenMenuStripItem";
            this.FileOpenMenuStripItem.Size = new System.Drawing.Size(180, 22);
            this.FileOpenMenuStripItem.Text = "Open";
            this.FileOpenMenuStripItem.Click += new System.EventHandler(this.FileOpenMenuStripItem_Click);
            // 
            // CloseFileMenuStripItem
            // 
            this.CloseFileMenuStripItem.Image = global::RtfViewer.Properties.Resources.Close;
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
            this.ExitMenuStripItem.Image = global::RtfViewer.Properties.Resources.Exit;
            this.ExitMenuStripItem.Name = "ExitMenuStripItem";
            this.ExitMenuStripItem.Size = new System.Drawing.Size(180, 22);
            this.ExitMenuStripItem.Text = "Exit";
            this.ExitMenuStripItem.Click += new System.EventHandler(this.ExitMenuStripItem_Click);
            // 
            // ZoomMenuStripHeading
            // 
            this.ZoomMenuStripHeading.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ZoomInMenuStripItem,
            this.ZoomOutMenuStripItem,
            this.toolStripSeparator2,
            this.ZoomResetMenuStripItem});
            this.ZoomMenuStripHeading.Name = "ZoomMenuStripHeading";
            this.ZoomMenuStripHeading.Size = new System.Drawing.Size(51, 20);
            this.ZoomMenuStripHeading.Text = "Zoom";
            // 
            // ZoomInMenuStripItem
            // 
            this.ZoomInMenuStripItem.Image = global::RtfViewer.Properties.Resources.ZoomIn;
            this.ZoomInMenuStripItem.Name = "ZoomInMenuStripItem";
            this.ZoomInMenuStripItem.Size = new System.Drawing.Size(137, 22);
            this.ZoomInMenuStripItem.Text = "Zoom In";
            this.ZoomInMenuStripItem.Click += new System.EventHandler(this.ZoomInMenuStripItem_Click);
            // 
            // ZoomOutMenuStripItem
            // 
            this.ZoomOutMenuStripItem.Image = global::RtfViewer.Properties.Resources.ZoomOut;
            this.ZoomOutMenuStripItem.Name = "ZoomOutMenuStripItem";
            this.ZoomOutMenuStripItem.Size = new System.Drawing.Size(137, 22);
            this.ZoomOutMenuStripItem.Text = "Zoom Out";
            this.ZoomOutMenuStripItem.Click += new System.EventHandler(this.ZoomOutMenuStripItem_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(134, 6);
            // 
            // ZoomResetMenuStripItem
            // 
            this.ZoomResetMenuStripItem.Image = global::RtfViewer.Properties.Resources.ZoomOriginalSize;
            this.ZoomResetMenuStripItem.Name = "ZoomResetMenuStripItem";
            this.ZoomResetMenuStripItem.Size = new System.Drawing.Size(137, 22);
            this.ZoomResetMenuStripItem.Text = "Zoom Reset";
            this.ZoomResetMenuStripItem.Click += new System.EventHandler(this.ZoomResetMenuStripItem_Click);
            // 
            // ViewerStatusStrip
            // 
            this.ViewerStatusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ViewerStatusStripShowFileName});
            this.ViewerStatusStrip.Location = new System.Drawing.Point(0, 428);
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
            // ViewerRTFTxtBx
            // 
            this.ViewerRTFTxtBx.AcceptsTab = true;
            this.ViewerRTFTxtBx.AutoWordSelection = true;
            this.ViewerRTFTxtBx.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ViewerRTFTxtBx.Location = new System.Drawing.Point(0, 24);
            this.ViewerRTFTxtBx.Name = "ViewerRTFTxtBx";
            this.ViewerRTFTxtBx.Size = new System.Drawing.Size(800, 404);
            this.ViewerRTFTxtBx.TabIndex = 2;
            this.ViewerRTFTxtBx.Text = "";
            // 
            // Viewer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ViewerRTFTxtBx);
            this.Controls.Add(this.ViewerStatusStrip);
            this.Controls.Add(this.ViewerMenuStrip);
            this.MainMenuStrip = this.ViewerMenuStrip;
            this.Name = "Viewer";
            this.Text = "Rtf Viewer";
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
        private System.Windows.Forms.ToolStripMenuItem FileMenuStripHeading;
        private System.Windows.Forms.ToolStripMenuItem FileOpenMenuStripItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.StatusStrip ViewerStatusStrip;
        private System.Windows.Forms.ToolStripMenuItem ExitMenuStripItem;
        private System.Windows.Forms.RichTextBox ViewerRTFTxtBx;
        private System.Windows.Forms.ToolStripStatusLabel ViewerStatusStripShowFileName;
        private System.Windows.Forms.ToolStripMenuItem ZoomMenuStripHeading;
        private System.Windows.Forms.ToolStripMenuItem ZoomInMenuStripItem;
        private System.Windows.Forms.ToolStripMenuItem ZoomOutMenuStripItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem ZoomResetMenuStripItem;
        private System.Windows.Forms.ToolStripMenuItem CloseFileMenuStripItem;
    }
}

