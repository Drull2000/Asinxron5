namespace Asinxron5
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtPath = new TextBox();
            progressBar1 = new ProgressBar();
            listBox1 = new ListBox();
            btnStart = new Button();
            SuspendLayout();
            // 
            // txtPath
            // 
            txtPath.Location = new Point(32, 126);
            txtPath.Name = "txtPath";
            txtPath.Size = new Size(734, 23);
            txtPath.TabIndex = 0;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(32, 175);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(734, 23);
            progressBar1.TabIndex = 1;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(32, 289);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(734, 94);
            listBox1.TabIndex = 2;
            // 
            // btnStart
            // 
            btnStart.Location = new Point(32, 215);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(734, 55);
            btnStart.TabIndex = 3;
            btnStart.Text = "button1";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnStart);
            Controls.Add(listBox1);
            Controls.Add(progressBar1);
            Controls.Add(txtPath);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtPath;
        private ProgressBar progressBar1;
        private ListBox listBox1;
        private Button btnStart;
    }
}
