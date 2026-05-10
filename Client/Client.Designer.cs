namespace Client
{
    partial class Client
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Client));
            lblAnswer = new Label();
            btnDisconnect = new Button();
            btnRequest = new Button();
            btnConnect = new Button();
            txtAnswer = new TextBox();
            SuspendLayout();
            // 
            // lblAnswer
            // 
            lblAnswer.AutoSize = true;
            lblAnswer.BackColor = Color.Transparent;
            lblAnswer.Font = new Font("Tempus Sans ITC", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAnswer.ForeColor = Color.Lime;
            lblAnswer.Location = new Point(62, 119);
            lblAnswer.Name = "lblAnswer";
            lblAnswer.Size = new Size(71, 23);
            lblAnswer.TabIndex = 1;
            lblAnswer.Text = "Answer:";
            // 
            // btnDisconnect
            // 
            btnDisconnect.BackColor = Color.Black;
            btnDisconnect.Cursor = Cursors.Hand;
            btnDisconnect.Enabled = false;
            btnDisconnect.Font = new Font("Tempus Sans ITC", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDisconnect.ForeColor = Color.Lime;
            btnDisconnect.Location = new Point(341, 199);
            btnDisconnect.Name = "btnDisconnect";
            btnDisconnect.Size = new Size(103, 29);
            btnDisconnect.TabIndex = 2;
            btnDisconnect.Text = "Disconnect";
            btnDisconnect.UseVisualStyleBackColor = false;
            btnDisconnect.Click += btnDisconnect_Click;
            // 
            // btnRequest
            // 
            btnRequest.BackColor = Color.Black;
            btnRequest.Cursor = Cursors.Hand;
            btnRequest.Enabled = false;
            btnRequest.Font = new Font("Tempus Sans ITC", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRequest.ForeColor = Color.Lime;
            btnRequest.Location = new Point(341, 164);
            btnRequest.Name = "btnRequest";
            btnRequest.Size = new Size(103, 29);
            btnRequest.TabIndex = 3;
            btnRequest.Text = "Request";
            btnRequest.UseVisualStyleBackColor = false;
            btnRequest.Click += btnRequest_Click;
            // 
            // btnConnect
            // 
            btnConnect.BackColor = Color.Black;
            btnConnect.Cursor = Cursors.Hand;
            btnConnect.Font = new Font("Tempus Sans ITC", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnConnect.ForeColor = Color.Lime;
            btnConnect.Location = new Point(341, 129);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(103, 29);
            btnConnect.TabIndex = 4;
            btnConnect.Text = "Connect";
            btnConnect.UseVisualStyleBackColor = false;
            btnConnect.Click += btnConnect_Click;
            // 
            // txtAnswer
            // 
            txtAnswer.BackColor = Color.Black;
            txtAnswer.Enabled = false;
            txtAnswer.Font = new Font("Tempus Sans ITC", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAnswer.ForeColor = Color.Lime;
            txtAnswer.Location = new Point(62, 152);
            txtAnswer.Multiline = true;
            txtAnswer.Name = "txtAnswer";
            txtAnswer.ReadOnly = true;
            txtAnswer.Size = new Size(262, 74);
            txtAnswer.TabIndex = 6;
            // 
            // Client
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.InfoText;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(897, 539);
            Controls.Add(txtAnswer);
            Controls.Add(btnConnect);
            Controls.Add(btnRequest);
            Controls.Add(btnDisconnect);
            Controls.Add(lblAnswer);
            Name = "Client";
            Text = "Form1";
            FormClosing += Client_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMessage;
        private Label lblAnswer;
        private Button btnDisconnect;
        private Button btnRequest;
        private Button btnConnect;
        private TextBox txtMessage;
        private TextBox txtAnswer;
    }
}
