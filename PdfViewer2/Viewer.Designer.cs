namespace PdfViewer2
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
            this.FileViewerMenuStripHeading = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.FileOpenViewerMenuStripItem = new System.Windows.Forms.ToolStripMenuItem();
            this.FileCloseViewerMenuStripItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ExitViewerMenuStripItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ViewerStatusStrip = new System.Windows.Forms.StatusStrip();
            this.ViewerStatusLabelShowFileName = new System.Windows.Forms.ToolStripStatusLabel();
            this.WebViewer = new Microsoft.Web.WebView2.WinForms.WebView2();
            this.ViewerMenuStrip.SuspendLayout();
            this.ViewerStatusStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.WebViewer)).BeginInit();
            this.SuspendLayout();
            // 
            // ViewerMenuStrip
            // 
            this.ViewerMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.FileViewerMenuStripHeading});
            this.ViewerMenuStrip.Location = new System.Drawing.Point(0, 0);
            this.ViewerMenuStrip.Name = "ViewerMenuStrip";
            this.ViewerMenuStrip.Size = new System.Drawing.Size(800, 24);
            this.ViewerMenuStrip.TabIndex = 0;
            this.ViewerMenuStrip.Text = "menuStrip1";
            // 
            // FileViewerMenuStripHeading
            // 
            this.FileViewerMenuStripHeading.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.FileOpenViewerMenuStripItem,
            this.FileCloseViewerMenuStripItem,
            this.toolStripSeparator1,
            this.ExitViewerMenuStripItem});
            this.FileViewerMenuStripHeading.Name = "FileViewerMenuStripHeading";
            this.FileViewerMenuStripHeading.Size = new System.Drawing.Size(37, 20);
            this.FileViewerMenuStripHeading.Text = "File";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(177, 6);
            // 
            // FileOpenViewerMenuStripItem
            // 
            this.FileOpenViewerMenuStripItem.Image = global::PdfViewer2.Properties.Resources.OpenFolder;
            this.FileOpenViewerMenuStripItem.Name = "FileOpenViewerMenuStripItem";
            this.FileOpenViewerMenuStripItem.Size = new System.Drawing.Size(180, 22);
            this.FileOpenViewerMenuStripItem.Text = "Open";
            this.FileOpenViewerMenuStripItem.Click += new System.EventHandler(this.FileOpenViewerMenuStripItem_Click);
            // 
            // FileCloseViewerMenuStripItem
            // 
            this.FileCloseViewerMenuStripItem.Image = global::PdfViewer2.Properties.Resources.Close;
            this.FileCloseViewerMenuStripItem.Name = "FileCloseViewerMenuStripItem";
            this.FileCloseViewerMenuStripItem.Size = new System.Drawing.Size(180, 22);
            this.FileCloseViewerMenuStripItem.Text = "Close";
            this.FileCloseViewerMenuStripItem.Click += new System.EventHandler(this.FileCloseViewerMenuStripItem_Click);
            // 
            // ExitViewerMenuStripItem
            // 
            this.ExitViewerMenuStripItem.Image = global::PdfViewer2.Properties.Resources.Exit;
            this.ExitViewerMenuStripItem.Name = "ExitViewerMenuStripItem";
            this.ExitViewerMenuStripItem.Size = new System.Drawing.Size(180, 22);
            this.ExitViewerMenuStripItem.Text = "Exit";
            this.ExitViewerMenuStripItem.Click += new System.EventHandler(this.ExitViewerMenuStripItem_Click);
            // 
            // ViewerStatusStrip
            // 
            this.ViewerStatusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ViewerStatusLabelShowFileName});
            this.ViewerStatusStrip.Location = new System.Drawing.Point(0, 428);
            this.ViewerStatusStrip.Name = "ViewerStatusStrip";
            this.ViewerStatusStrip.Size = new System.Drawing.Size(800, 22);
            this.ViewerStatusStrip.TabIndex = 1;
            this.ViewerStatusStrip.Text = "statusStrip1";
            // 
            // ViewerStatusLabelShowFileName
            // 
            this.ViewerStatusLabelShowFileName.Name = "ViewerStatusLabelShowFileName";
            this.ViewerStatusLabelShowFileName.Size = new System.Drawing.Size(37, 17);
            this.ViewerStatusLabelShowFileName.Text = "          ";
            // 
            // WebViewer
            // 
            this.WebViewer.AllowExternalDrop = true;
            this.WebViewer.CreationProperties = null;
            this.WebViewer.DefaultBackgroundColor = System.Drawing.Color.White;
            this.WebViewer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.WebViewer.Location = new System.Drawing.Point(0, 24);
            this.WebViewer.Name = "WebViewer";
            this.WebViewer.Size = new System.Drawing.Size(800, 404);
            this.WebViewer.TabIndex = 2;
            this.WebViewer.ZoomFactor = 1D;
            // 
            // Viewer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.WebViewer);
            this.Controls.Add(this.ViewerStatusStrip);
            this.Controls.Add(this.ViewerMenuStrip);
            this.MainMenuStrip = this.ViewerMenuStrip;
            this.Name = "Viewer";
            this.Text = "Pdf Viewer";
            this.Load += new System.EventHandler(this.Viewer_Load);
            this.ViewerMenuStrip.ResumeLayout(false);
            this.ViewerMenuStrip.PerformLayout();
            this.ViewerStatusStrip.ResumeLayout(false);
            this.ViewerStatusStrip.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.WebViewer)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip ViewerMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem FileViewerMenuStripHeading;
        private System.Windows.Forms.ToolStripMenuItem FileOpenViewerMenuStripItem;
        private System.Windows.Forms.ToolStripMenuItem FileCloseViewerMenuStripItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem ExitViewerMenuStripItem;
        private System.Windows.Forms.StatusStrip ViewerStatusStrip;
        private System.Windows.Forms.ToolStripStatusLabel ViewerStatusLabelShowFileName;
        private Microsoft.Web.WebView2.WinForms.WebView2 WebViewer;
    }
}

