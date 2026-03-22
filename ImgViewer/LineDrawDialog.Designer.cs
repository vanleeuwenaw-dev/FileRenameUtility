namespace imgViewer
{
    partial class LineDrawDialog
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
            this.OKBtn = new System.Windows.Forms.Button();
            this.CancelBtn = new System.Windows.Forms.Button();
            this.ColorDialog1 = new System.Windows.Forms.ColorDialog();
            this.ColorBtn = new System.Windows.Forms.Button();
            this.LineThicknessCbo = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.DefaultLineColorLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // OKBtn
            // 
            this.OKBtn.Location = new System.Drawing.Point(186, 223);
            this.OKBtn.Name = "OKBtn";
            this.OKBtn.Size = new System.Drawing.Size(75, 23);
            this.OKBtn.TabIndex = 0;
            this.OKBtn.Text = "OK";
            this.OKBtn.UseVisualStyleBackColor = true;
            this.OKBtn.Click += new System.EventHandler(this.OKBtn_Click);
            // 
            // CancelBtn
            // 
            this.CancelBtn.Location = new System.Drawing.Point(267, 223);
            this.CancelBtn.Name = "CancelBtn";
            this.CancelBtn.Size = new System.Drawing.Size(75, 23);
            this.CancelBtn.TabIndex = 1;
            this.CancelBtn.Text = "Cancel";
            this.CancelBtn.UseVisualStyleBackColor = true;
            this.CancelBtn.Click += new System.EventHandler(this.CancelBtn_Click);
            // 
            // ColorBtn
            // 
            this.ColorBtn.Location = new System.Drawing.Point(267, 55);
            this.ColorBtn.Name = "ColorBtn";
            this.ColorBtn.Size = new System.Drawing.Size(75, 23);
            this.ColorBtn.TabIndex = 2;
            this.ColorBtn.Text = "Line Color";
            this.ColorBtn.UseVisualStyleBackColor = true;
            this.ColorBtn.Click += new System.EventHandler(this.ColorBtn_Click);
            // 
            // LineThicknessCbo
            // 
            this.LineThicknessCbo.FormattingEnabled = true;
            this.LineThicknessCbo.Items.AddRange(new object[] {
            "1 Point",
            "2 Points",
            "3 Points",
            "4 Points",
            "5 Points",
            "6 points",
            "8 Points"});
            this.LineThicknessCbo.Location = new System.Drawing.Point(112, 57);
            this.LineThicknessCbo.Name = "LineThicknessCbo";
            this.LineThicknessCbo.Size = new System.Drawing.Size(82, 21);
            this.LineThicknessCbo.TabIndex = 3;
            this.LineThicknessCbo.SelectedIndexChanged += new System.EventHandler(this.LineThicknessCbo_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 60);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Line Thickness:";
            // 
            // DefaultLineColorLabel
            // 
            this.DefaultLineColorLabel.AutoSize = true;
            this.DefaultLineColorLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DefaultLineColorLabel.Location = new System.Drawing.Point(112, 132);
            this.DefaultLineColorLabel.Name = "DefaultLineColorLabel";
            this.DefaultLineColorLabel.Size = new System.Drawing.Size(159, 20);
            this.DefaultLineColorLabel.TabIndex = 5;
            this.DefaultLineColorLabel.Text = "Default Line Color:";
            // 
            // LineDrawDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(367, 262);
            this.Controls.Add(this.DefaultLineColorLabel);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.LineThicknessCbo);
            this.Controls.Add(this.ColorBtn);
            this.Controls.Add(this.CancelBtn);
            this.Controls.Add(this.OKBtn);
            this.Name = "LineDrawDialog";
            this.Text = "LineDrawDialog";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button OKBtn;
        private System.Windows.Forms.Button CancelBtn;
        private System.Windows.Forms.ColorDialog ColorDialog1;
        private System.Windows.Forms.Button ColorBtn;
        private System.Windows.Forms.ComboBox LineThicknessCbo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label DefaultLineColorLabel;
    }
}