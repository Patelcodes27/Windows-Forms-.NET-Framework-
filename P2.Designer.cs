namespace Forms
{
    partial class P2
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
            this.labelMessage = new System.Windows.Forms.Label();
            this.btnshow = new System.Windows.Forms.Button();
            this.btnenable = new System.Windows.Forms.TextBox();
            this.btndisable = new System.Windows.Forms.Button();
            this.btnhide = new System.Windows.Forms.Button();
            this.textBoxInput = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // labelMessage
            // 
            this.labelMessage.AutoSize = true;
            this.labelMessage.Location = new System.Drawing.Point(90, 62);
            this.labelMessage.Name = "labelMessage";
            this.labelMessage.Size = new System.Drawing.Size(78, 16);
            this.labelMessage.TabIndex = 0;
            this.labelMessage.Text = "Hello World";
            // 
            // btnshow
            // 
            this.btnshow.Location = new System.Drawing.Point(82, 98);
            this.btnshow.Name = "btnshow";
            this.btnshow.Size = new System.Drawing.Size(125, 23);
            this.btnshow.TabIndex = 1;
            this.btnshow.Text = "Show Label";
            this.btnshow.UseVisualStyleBackColor = true;
            this.btnshow.Click += new System.EventHandler(this.btnshow_Click);
            // 
            // btnenable
            // 
            this.btnenable.Location = new System.Drawing.Point(82, 156);
            this.btnenable.Name = "btnenable";
            this.btnenable.Size = new System.Drawing.Size(125, 22);
            this.btnenable.TabIndex = 2;
            this.btnenable.Text = "Enable TextBox";
            this.btnenable.TextChanged += new System.EventHandler(this.btnenable_TextChanged);
            // 
            // btndisable
            // 
            this.btndisable.Location = new System.Drawing.Point(82, 184);
            this.btndisable.Name = "btndisable";
            this.btndisable.Size = new System.Drawing.Size(125, 23);
            this.btndisable.TabIndex = 3;
            this.btndisable.Text = "Disable TextBox";
            this.btndisable.UseVisualStyleBackColor = true;
            this.btndisable.Click += new System.EventHandler(this.btndisable_Click);
            // 
            // btnhide
            // 
            this.btnhide.Location = new System.Drawing.Point(82, 127);
            this.btnhide.Name = "btnhide";
            this.btnhide.Size = new System.Drawing.Size(125, 23);
            this.btnhide.TabIndex = 5;
            this.btnhide.Text = "Hide Label ";
            this.btnhide.UseVisualStyleBackColor = true;
            this.btnhide.Click += new System.EventHandler(this.btnhide_Click);
            // 
            // textBoxInput
            // 
            this.textBoxInput.Location = new System.Drawing.Point(232, 59);
            this.textBoxInput.Name = "textBoxInput";
            this.textBoxInput.Size = new System.Drawing.Size(203, 22);
            this.textBoxInput.TabIndex = 6;
            // 
            // P2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.textBoxInput);
            this.Controls.Add(this.btnhide);
            this.Controls.Add(this.btndisable);
            this.Controls.Add(this.btnenable);
            this.Controls.Add(this.btnshow);
            this.Controls.Add(this.labelMessage);
            this.Name = "P2";
            this.Text = "P2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelMessage;
        private System.Windows.Forms.Button btnshow;
        private System.Windows.Forms.TextBox btnenable;
        private System.Windows.Forms.Button btndisable;
        private System.Windows.Forms.Button btnhide;
        private System.Windows.Forms.TextBox textBoxInput;
    }
}