namespace DocViewer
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
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.ZoomMenuStripHeading = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.ZoomResetMenuStripItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ViewerStatusStrip = new System.Windows.Forms.StatusStrip();
            this.FileNameTextSL = new System.Windows.Forms.ToolStripStatusLabel();
            this.WebViewer = new Microsoft.Web.WebView2.WinForms.WebView2();
            this.FileOpenMenuStripItem = new System.Windows.Forms.ToolStripMenuItem();
            this.CloseFileMenuStripItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ExitMenuStripItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ZoomInMenuStripItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ZoomOutMenuStripItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ViewerMenuStrip.SuspendLayout();
            this.ViewerStatusStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.WebViewer)).BeginInit();
            this.SuspendLayout();
            // 
            // ViewerMenuStrip
            // 
            this.ViewerMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.FileMenuStripHeading,
            this.ZoomMenuStripHeading});
            this.ViewerMenuStrip.Location = new System.Drawing.Point(0, 0);
            this.ViewerMenuStrip.Name = "ViewerMenuStrip";
            this.ViewerMenuStrip.Size = new System.Drawing.Size(832, 24);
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
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(103, 6);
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
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(177, 6);
            // 
            // ZoomResetMenuStripItem
            // 
            this.ZoomResetMenuStripItem.Image = global::DocViewer.Properties.Resources.ZoomOriginalSize;
            this.ZoomResetMenuStripItem.Name = "ZoomResetMenuStripItem";
            this.ZoomResetMenuStripItem.Size = new System.Drawing.Size(180, 22);
            this.ZoomResetMenuStripItem.Text = "Zoom Reset";
            this.ZoomResetMenuStripItem.Click += new System.EventHandler(this.ZoomResetMenuStripItem_Click);
            // 
            // ViewerStatusStrip
            // 
            this.ViewerStatusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.FileNameTextSL});
            this.ViewerStatusStrip.Location = new System.Drawing.Point(0, 451);
            this.ViewerStatusStrip.Name = "ViewerStatusStrip";
            this.ViewerStatusStrip.Size = new System.Drawing.Size(832, 22);
            this.ViewerStatusStrip.TabIndex = 1;
            this.ViewerStatusStrip.Text = "statusStrip1";
            // 
            // FileNameTextSL
            // 
            this.FileNameTextSL.Name = "FileNameTextSL";
            this.FileNameTextSL.Size = new System.Drawing.Size(46, 17);
            this.FileNameTextSL.Text = "             ";
            // 
            // WebViewer
            // 
            this.WebViewer.AllowExternalDrop = true;
            this.WebViewer.CreationProperties = null;
            this.WebViewer.DefaultBackgroundColor = System.Drawing.Color.White;
            this.WebViewer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.WebViewer.Location = new System.Drawing.Point(0, 24);
            this.WebViewer.Name = "WebViewer";
            this.WebViewer.Size = new System.Drawing.Size(832, 427);
            this.WebViewer.TabIndex = 3;
            this.WebViewer.ZoomFactor = 1D;
            // 
            // FileOpenMenuStripItem
            // 
            this.FileOpenMenuStripItem.Image = global::DocViewer.Properties.Resources.OpenFolder;
            this.FileOpenMenuStripItem.Name = "FileOpenMenuStripItem";
            this.FileOpenMenuStripItem.Size = new System.Drawing.Size(106, 22);
            this.FileOpenMenuStripItem.Text = "Open";
            this.FileOpenMenuStripItem.Click += new System.EventHandler(this.FileOpenMenuStripItem_Click);
            // 
            // CloseFileMenuStripItem
            // 
            this.CloseFileMenuStripItem.Image = global::DocViewer.Properties.Resources.Close;
            this.CloseFileMenuStripItem.Name = "CloseFileMenuStripItem";
            this.CloseFileMenuStripItem.Size = new System.Drawing.Size(106, 22);
            this.CloseFileMenuStripItem.Text = "Close ";
            this.CloseFileMenuStripItem.Click += new System.EventHandler(this.CloseFileMenuStripItem_Click);
            // 
            // ExitMenuStripItem
            // 
            this.ExitMenuStripItem.Image = global::DocViewer.Properties.Resources.Exit;
            this.ExitMenuStripItem.Name = "ExitMenuStripItem";
            this.ExitMenuStripItem.Size = new System.Drawing.Size(106, 22);
            this.ExitMenuStripItem.Text = "Exit";
            this.ExitMenuStripItem.Click += new System.EventHandler(this.ExitMenuStripItem_Click);
            // 
            // ZoomInMenuStripItem
            // 
            this.ZoomInMenuStripItem.Image = global::DocViewer.Properties.Resources.ZoomIn;
            this.ZoomInMenuStripItem.Name = "ZoomInMenuStripItem";
            this.ZoomInMenuStripItem.Size = new System.Drawing.Size(180, 22);
            this.ZoomInMenuStripItem.Text = "Zoom In";
            this.ZoomInMenuStripItem.Click += new System.EventHandler(this.ZoomInMenuStripItem_Click);
            // 
            // ZoomOutMenuStripItem
            // 
            this.ZoomOutMenuStripItem.Image = global::DocViewer.Properties.Resources.ZoomOut;
            this.ZoomOutMenuStripItem.Name = "ZoomOutMenuStripItem";
            this.ZoomOutMenuStripItem.Size = new System.Drawing.Size(180, 22);
            this.ZoomOutMenuStripItem.Text = "Zoom Out";
            this.ZoomOutMenuStripItem.Click += new System.EventHandler(this.ZoomOutMenuStripItem_Click);
            // 
            // Viewer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(832, 473);
            this.Controls.Add(this.WebViewer);
            this.Controls.Add(this.ViewerStatusStrip);
            this.Controls.Add(this.ViewerMenuStrip);
            this.MainMenuStrip = this.ViewerMenuStrip;
            this.Name = "Viewer";
            this.Text = "Document Viewer";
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
        private System.Windows.Forms.ToolStripMenuItem FileMenuStripHeading;
        private System.Windows.Forms.ToolStripMenuItem FileOpenMenuStripItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem ExitMenuStripItem;
        private System.Windows.Forms.StatusStrip ViewerStatusStrip;
        private System.Windows.Forms.ToolStripStatusLabel FileNameTextSL;
        private Microsoft.Web.WebView2.WinForms.WebView2 WebViewer;
        private System.Windows.Forms.ToolStripMenuItem ZoomMenuStripHeading;
        private System.Windows.Forms.ToolStripMenuItem ZoomInMenuStripItem;
        private System.Windows.Forms.ToolStripMenuItem ZoomOutMenuStripItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem ZoomResetMenuStripItem;
        private System.Windows.Forms.ToolStripMenuItem CloseFileMenuStripItem;
    }
}

