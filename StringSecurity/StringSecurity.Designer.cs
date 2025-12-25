namespace StringSecurity
{
    partial class StringSecurity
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
            this.btnEncrypt = new System.Windows.Forms.Button();
            this.btndecrypt = new System.Windows.Forms.Button();
            this.txtBxWorkingString = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtBxResults = new System.Windows.Forms.TextBox();
            this.btnExit = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnCopyToClipBoard = new System.Windows.Forms.Button();
            this.btnDecrypeSQS = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnEncrypt
            // 
            this.btnEncrypt.Location = new System.Drawing.Point(152, 331);
            this.btnEncrypt.Name = "btnEncrypt";
            this.btnEncrypt.Size = new System.Drawing.Size(96, 23);
            this.btnEncrypt.TabIndex = 168;
            this.btnEncrypt.TabStop = false;
            this.btnEncrypt.Text = "Encrypt DbConn";
            this.btnEncrypt.UseVisualStyleBackColor = true;
            this.btnEncrypt.Click += new System.EventHandler(this.btnEncrypt_Click);
            // 
            // btndecrypt
            // 
            this.btndecrypt.Location = new System.Drawing.Point(21, 331);
            this.btndecrypt.Name = "btndecrypt";
            this.btndecrypt.Size = new System.Drawing.Size(95, 23);
            this.btndecrypt.TabIndex = 167;
            this.btndecrypt.TabStop = false;
            this.btndecrypt.Text = "Decrypt DbConn";
            this.btndecrypt.UseVisualStyleBackColor = true;
            this.btndecrypt.Click += new System.EventHandler(this.btndecrypt_Click);
            // 
            // txtBxWorkingString
            // 
            this.txtBxWorkingString.Location = new System.Drawing.Point(34, 23);
            this.txtBxWorkingString.Multiline = true;
            this.txtBxWorkingString.Name = "txtBxWorkingString";
            this.txtBxWorkingString.Size = new System.Drawing.Size(423, 123);
            this.txtBxWorkingString.TabIndex = 166;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(31, 186);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(147, 13);
            this.label1.TabIndex = 165;
            this.label1.Text = "Results Encrypted/Decrypted";
            // 
            // txtBxResults
            // 
            this.txtBxResults.Location = new System.Drawing.Point(34, 202);
            this.txtBxResults.Multiline = true;
            this.txtBxResults.Name = "txtBxResults";
            this.txtBxResults.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtBxResults.Size = new System.Drawing.Size(423, 123);
            this.txtBxResults.TabIndex = 164;
            this.txtBxResults.TabStop = false;
            this.txtBxResults.Text = "Value";
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(395, 331);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(65, 23);
            this.btnExit.TabIndex = 169;
            this.btnExit.TabStop = false;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(31, 5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(134, 13);
            this.label2.TabIndex = 170;
            this.label2.Text = "String To Encrypt/Decrypt:";
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(285, 331);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 23);
            this.btnClear.TabIndex = 171;
            this.btnClear.TabStop = false;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnCopyToClipBoard
            // 
            this.btnCopyToClipBoard.Location = new System.Drawing.Point(341, 173);
            this.btnCopyToClipBoard.Name = "btnCopyToClipBoard";
            this.btnCopyToClipBoard.Size = new System.Drawing.Size(116, 23);
            this.btnCopyToClipBoard.TabIndex = 172;
            this.btnCopyToClipBoard.TabStop = false;
            this.btnCopyToClipBoard.Text = "Copy To Clipboard";
            this.btnCopyToClipBoard.UseVisualStyleBackColor = true;
            this.btnCopyToClipBoard.Click += new System.EventHandler(this.btnCopyToClipBoard_Click);
            // 
            // btnDecrypeSQS
            // 
            this.btnDecrypeSQS.Location = new System.Drawing.Point(21, 369);
            this.btnDecrypeSQS.Name = "btnDecrypeSQS";
            this.btnDecrypeSQS.Size = new System.Drawing.Size(95, 23);
            this.btnDecrypeSQS.TabIndex = 173;
            this.btnDecrypeSQS.TabStop = false;
            this.btnDecrypeSQS.Text = "Decrypt SQS";
            this.btnDecrypeSQS.UseVisualStyleBackColor = true;
            this.btnDecrypeSQS.Click += new System.EventHandler(this.btnDecrypeSQS_Click);
            // 
            // StringSecurity
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(476, 404);
            this.Controls.Add(this.btnDecrypeSQS);
            this.Controls.Add(this.btnCopyToClipBoard);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnEncrypt);
            this.Controls.Add(this.btndecrypt);
            this.Controls.Add(this.txtBxWorkingString);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtBxResults);
            this.Name = "StringSecurity";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnEncrypt;
        private System.Windows.Forms.Button btndecrypt;
        private System.Windows.Forms.TextBox txtBxWorkingString;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtBxResults;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnCopyToClipBoard;
        private System.Windows.Forms.Button btnDecrypeSQS;
    }
}

