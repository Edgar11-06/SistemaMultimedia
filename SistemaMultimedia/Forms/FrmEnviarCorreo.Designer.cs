namespace SistemaMultimedia.Forms
{
    partial class FrmEnviarCorreo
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
            txtTo = new TextBox();
            txtSubject = new TextBox();
            txtBody = new RichTextBox();
            lblTo = new Label();
            lblSubject = new Label();
            lblMessage = new Label();
            lblAttachment = new Label();
            btnSend = new Button();
            btnCancel = new Button();
            progressBar = new ProgressBar();
            panelHeader = new Panel();
            lblHeader = new Label();
            pbStatus = new PictureBox();
            panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbStatus).BeginInit();
            SuspendLayout();
            // 
            // txtTo
            // 
            txtTo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTo.Location = new Point(101, 72);
            txtTo.Margin = new Padding(3, 4, 3, 4);
            txtTo.Name = "txtTo";
            txtTo.Size = new Size(548, 27);
            txtTo.TabIndex = 0;
            // 
            // txtSubject
            // 
            txtSubject.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSubject.Location = new Point(101, 112);
            txtSubject.Margin = new Padding(3, 4, 3, 4);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(548, 27);
            txtSubject.TabIndex = 1;
            // 
            // txtBody
            // 
            txtBody.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtBody.Location = new Point(14, 152);
            txtBody.Margin = new Padding(3, 4, 3, 4);
            txtBody.Name = "txtBody";
            txtBody.Size = new Size(635, 170);
            txtBody.TabIndex = 2;
            txtBody.Text = "";
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Location = new Point(14, 75);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(91, 20);
            lblTo.TabIndex = 3;
            lblTo.Text = "Para (email):";
            // 
            // lblSubject
            // 
            lblSubject.AutoSize = true;
            lblSubject.Location = new Point(14, 114);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(58, 20);
            lblSubject.TabIndex = 4;
            lblSubject.Text = "Asunto:";
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.Location = new Point(14, 134);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(67, 20);
            lblMessage.TabIndex = 5;
            lblMessage.Text = "Mensaje:";
            // 
            // lblAttachment
            // 
            lblAttachment.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblAttachment.Location = new Point(14, 330);
            lblAttachment.Name = "lblAttachment";
            lblAttachment.Size = new Size(635, 31);
            lblAttachment.TabIndex = 6;
            lblAttachment.Text = "(archivo adjunto)";
            lblAttachment.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnSend
            // 
            btnSend.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSend.BackColor = Color.FromArgb(39, 174, 96);
            btnSend.FlatStyle = FlatStyle.Flat;
            btnSend.ForeColor = Color.White;
            btnSend.ImageAlign = ContentAlignment.MiddleLeft;
            btnSend.Location = new Point(448, 364);
            btnSend.Margin = new Padding(3, 4, 3, 4);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(97, 36);
            btnSend.TabIndex = 7;
            btnSend.Text = "Enviar";
            btnSend.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSend.UseVisualStyleBackColor = false;
            btnSend.Click += btnSend_Click;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.BackColor = Color.FromArgb(127, 140, 141);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(552, 364);
            btnCancel.Margin = new Padding(3, 4, 3, 4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(97, 36);
            btnCancel.TabIndex = 8;
            btnCancel.Text = "Cancelar";
            btnCancel.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // progressBar
            // 
            progressBar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            progressBar.Location = new Point(14, 364);
            progressBar.Margin = new Padding(3, 4, 3, 4);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(423, 36);
            progressBar.TabIndex = 9;
            // 
            // panelHeader
            // 
            panelHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelHeader.BackColor = Color.FromArgb(45, 45, 48);
            panelHeader.Controls.Add(lblHeader);
            panelHeader.Controls.Add(pbStatus);
            panelHeader.Location = new Point(0, 0);
            panelHeader.Margin = new Padding(3, 4, 3, 4);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(663, 71);
            panelHeader.TabIndex = 10;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.Location = new Point(14, 28);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(238, 25);
            lblHeader.TabIndex = 11;
            lblHeader.Text = "Enviar archivo por correo";
            // 
            // pbStatus
            // 
            pbStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pbStatus.Location = new Point(594, 13);
            pbStatus.Margin = new Padding(3, 4, 3, 4);
            pbStatus.Name = "pbStatus";
            pbStatus.Size = new Size(55, 53);
            pbStatus.SizeMode = PictureBoxSizeMode.CenterImage;
            pbStatus.TabIndex = 12;
            pbStatus.TabStop = false;
            // 
            // FrmEnviarCorreo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(663, 430);
            Controls.Add(panelHeader);
            Controls.Add(progressBar);
            Controls.Add(btnCancel);
            Controls.Add(btnSend);
            Controls.Add(lblAttachment);
            Controls.Add(lblMessage);
            Controls.Add(lblSubject);
            Controls.Add(lblTo);
            Controls.Add(txtBody);
            Controls.Add(txtSubject);
            Controls.Add(txtTo);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmEnviarCorreo";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Enviar archivo por correo";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbStatus).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox txtTo;
        private System.Windows.Forms.TextBox txtSubject;
        private System.Windows.Forms.RichTextBox txtBody;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.Label lblSubject;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.Label lblAttachment;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.PictureBox pbStatus;
    }
}
