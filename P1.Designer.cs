namespace Forms
{
    partial class P1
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
            this.btnred = new System.Windows.Forms.Button();
            this.btnblue = new System.Windows.Forms.Button();
            this.btngreen = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnred
            // 
            this.btnred.Location = new System.Drawing.Point(181, 189);
            this.btnred.Name = "btnred";
            this.btnred.Size = new System.Drawing.Size(105, 72);
            this.btnred.TabIndex = 0;
            this.btnred.Text = "Red";
            this.btnred.UseVisualStyleBackColor = true;
            this.btnred.Click += new System.EventHandler(this.btnred_Click);
            // 
            // btnblue
            // 
            this.btnblue.Location = new System.Drawing.Point(336, 190);
            this.btnblue.Name = "btnblue";
            this.btnblue.Size = new System.Drawing.Size(105, 71);
            this.btnblue.TabIndex = 1;
            this.btnblue.Text = "Blue";
            this.btnblue.UseVisualStyleBackColor = true;
            this.btnblue.Click += new System.EventHandler(this.btnblue_Click);
            // 
            // btngreen
            // 
            this.btngreen.Location = new System.Drawing.Point(491, 190);
            this.btngreen.Name = "btngreen";
            this.btngreen.Size = new System.Drawing.Size(105, 71);
            this.btngreen.TabIndex = 2;
            this.btngreen.Text = "Green";
            this.btngreen.UseVisualStyleBackColor = true;
            this.btngreen.Click += new System.EventHandler(this.btngreen_Click);
            // 
            // P1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btngreen);
            this.Controls.Add(this.btnblue);
            this.Controls.Add(this.btnred);
            this.Name = "P1";
            this.Text = "P1";
            this.Load += new System.EventHandler(this.P1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnred;
        private System.Windows.Forms.Button btnblue;
        private System.Windows.Forms.Button btngreen;
    }
}