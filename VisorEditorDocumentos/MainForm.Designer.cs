// ─────────────────────────────────────────────────────────────────────────────
// Archivo generado por el diseñador — MainForm.Designer.cs
// ─────────────────────────────────────────────────────────────────────────────
namespace VisorEditorDocumentos
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null!;

        // ── Controles declarados ──────────────────────────────────────────────
        private System.Windows.Forms.Panel       panelToolbar;
        private System.Windows.Forms.Panel       panelPdfNav;
        private System.Windows.Forms.Panel       panelContent;
        private System.Windows.Forms.Panel       panelStatus;

        // Botones de la barra de herramientas
        private System.Windows.Forms.Button      btnOpen;
        private System.Windows.Forms.Button      btnSave;
        private System.Windows.Forms.Button      btnSaveAs;
        private System.Windows.Forms.Label       lblFileName;
        private System.Windows.Forms.ToolTip     toolTip;

        // Navegación PDF
        private System.Windows.Forms.Button      btnFirst;
        private System.Windows.Forms.Button      btnPrev;
        private System.Windows.Forms.Button      btnNext;
        private System.Windows.Forms.Button      btnLast;
        private System.Windows.Forms.Button      btnZoomIn;
        private System.Windows.Forms.Button      btnZoomOut;
        private System.Windows.Forms.Label       lblPageInfo;
        private System.Windows.Forms.Label       lblZoomInfo;

        // Barra de estado
        private System.Windows.Forms.Label       lblStatus;

        // ── Dispose ───────────────────────────────────────────────────────────
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        // ── InitializeComponent ───────────────────────────────────────────────
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            toolTip = new ToolTip(components);
            btnOpen = new Button();
            btnSave = new Button();
            btnSaveAs = new Button();
            btnFirst = new Button();
            btnPrev = new Button();
            btnNext = new Button();
            btnLast = new Button();
            btnZoomOut = new Button();
            btnZoomIn = new Button();
            _pdfViewer = new VisorEditorDocumentos.Controls.PdfViewerControl();
            panelContent = new Panel();
            _wordEditor = new RichTextBox();
            panelToolbar = new Panel();
            lblFileName = new Label();
            panelPdfNav = new Panel();
            lblSep = new Label();
            lblPageInfo = new Label();
            lblZoomInfo = new Label();
            panelStatus = new Panel();
            lblStatus = new Label();
            panelContent.SuspendLayout();
            panelToolbar.SuspendLayout();
            panelPdfNav.SuspendLayout();
            panelStatus.SuspendLayout();
            SuspendLayout();
            // 
            // btnOpen
            // 
            btnOpen.BackColor = Color.White;
            btnOpen.Location = new Point(8, 9);
            btnOpen.Name = "btnOpen";
            btnOpen.Size = new Size(160, 34);
            btnOpen.TabIndex = 0;
            btnOpen.Text = "📂  Abrir Documento";
            toolTip.SetToolTip(btnOpen, "Abrir un archivo PDF o Word (.docx)");
            btnOpen.UseVisualStyleBackColor = false;
            btnOpen.Click += btnOpen_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.White;
            btnSave.Location = new Point(178, 9);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(110, 34);
            btnSave.TabIndex = 1;
            btnSave.Text = "💾  Guardar";
            toolTip.SetToolTip(btnSave, "Guardar cambios en el archivo actual");
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnSaveAs
            // 
            btnSaveAs.BackColor = Color.White;
            btnSaveAs.Location = new Point(298, 9);
            btnSaveAs.Name = "btnSaveAs";
            btnSaveAs.Size = new Size(140, 34);
            btnSaveAs.TabIndex = 2;
            btnSaveAs.Text = "📄  Guardar Como";
            toolTip.SetToolTip(btnSaveAs, "Guardar el documento como un nuevo archivo DOCX");
            btnSaveAs.UseVisualStyleBackColor = false;
            btnSaveAs.Click += btnSaveAs_Click;
            // 
            // btnFirst
            // 
            btnFirst.BackColor = Color.White;
            btnFirst.ForeColor = Color.Black;
            btnFirst.Location = new Point(12, 8);
            btnFirst.Name = "btnFirst";
            btnFirst.Size = new Size(43, 35);
            btnFirst.TabIndex = 0;
            btnFirst.Text = "⏮";
            toolTip.SetToolTip(btnFirst, "Primera página");
            btnFirst.UseVisualStyleBackColor = false;
            btnFirst.Click += btnFirst_Click;
            // 
            // btnPrev
            // 
            btnPrev.BackColor = Color.White;
            btnPrev.ForeColor = Color.Black;
            btnPrev.Location = new Point(63, 8);
            btnPrev.Name = "btnPrev";
            btnPrev.Size = new Size(43, 35);
            btnPrev.TabIndex = 1;
            btnPrev.Text = "◀";
            toolTip.SetToolTip(btnPrev, "Página anterior");
            btnPrev.UseVisualStyleBackColor = false;
            btnPrev.Click += btnPrev_Click;
            // 
            // btnNext
            // 
            btnNext.BackColor = Color.White;
            btnNext.Location = new Point(259, 8);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(43, 35);
            btnNext.TabIndex = 3;
            btnNext.Text = "▶";
            toolTip.SetToolTip(btnNext, "Siguiente página");
            btnNext.UseVisualStyleBackColor = false;
            btnNext.Click += btnNext_Click;
            // 
            // btnLast
            // 
            btnLast.BackColor = Color.White;
            btnLast.Location = new Point(310, 8);
            btnLast.Name = "btnLast";
            btnLast.Size = new Size(43, 35);
            btnLast.TabIndex = 4;
            btnLast.Text = "⏭";
            toolTip.SetToolTip(btnLast, "Última página");
            btnLast.UseVisualStyleBackColor = false;
            btnLast.Click += btnLast_Click;
            // 
            // btnZoomOut
            // 
            btnZoomOut.BackColor = Color.White;
            btnZoomOut.Location = new Point(361, 8);
            btnZoomOut.Name = "btnZoomOut";
            btnZoomOut.Size = new Size(67, 35);
            btnZoomOut.TabIndex = 6;
            btnZoomOut.Text = "🔍 −";
            toolTip.SetToolTip(btnZoomOut, "Reducir zoom");
            btnZoomOut.UseVisualStyleBackColor = false;
            btnZoomOut.Click += btnZoomOut_Click;
            // 
            // btnZoomIn
            // 
            btnZoomIn.BackColor = Color.White;
            btnZoomIn.Location = new Point(506, 8);
            btnZoomIn.Name = "btnZoomIn";
            btnZoomIn.Size = new Size(67, 35);
            btnZoomIn.TabIndex = 8;
            btnZoomIn.Text = "🔍 +";
            toolTip.SetToolTip(btnZoomIn, "Aumentar zoom");
            btnZoomIn.UseVisualStyleBackColor = false;
            btnZoomIn.Click += btnZoomIn_Click;
            // 
            // _pdfViewer
            // 
            _pdfViewer.AutoScroll = true;
            _pdfViewer.BackColor = Color.FromArgb(55, 55, 55);
            _pdfViewer.Dock = DockStyle.Fill;
            _pdfViewer.Location = new Point(0, 0);
            _pdfViewer.Name = "_pdfViewer";
            _pdfViewer.Size = new Size(1178, 583);
            _pdfViewer.TabIndex = 0;
            _pdfViewer.Visible = false;
            // 
            // panelContent
            // 
            panelContent.Controls.Add(_wordEditor);
            panelContent.Controls.Add(_pdfViewer);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(0, 115);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(1178, 583);
            panelContent.TabIndex = 0;
            // 
            // _wordEditor
            // 
            _wordEditor.BackColor = Color.FromArgb(30, 30, 30);
            _wordEditor.BorderStyle = BorderStyle.None;
            _wordEditor.Dock = DockStyle.Fill;
            _wordEditor.Font = new Font("Consolas", 11F);
            _wordEditor.ForeColor = Color.FromArgb(220, 220, 220);
            _wordEditor.Location = new Point(0, 0);
            _wordEditor.Name = "_wordEditor";
            _wordEditor.Size = new Size(1178, 583);
            _wordEditor.TabIndex = 1;
            _wordEditor.Text = "";
            _wordEditor.Visible = false;
            _wordEditor.WordWrap = false;
            // 
            // panelToolbar
            // 
            panelToolbar.Controls.Add(btnOpen);
            panelToolbar.Controls.Add(btnSave);
            panelToolbar.Controls.Add(btnSaveAs);
            panelToolbar.Controls.Add(lblFileName);
            panelToolbar.Dock = DockStyle.Top;
            panelToolbar.Location = new Point(0, 0);
            panelToolbar.Name = "panelToolbar";
            panelToolbar.Padding = new Padding(8, 8, 8, 4);
            panelToolbar.Size = new Size(1178, 52);
            panelToolbar.TabIndex = 2;
            // 
            // lblFileName
            // 
            lblFileName.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            lblFileName.ForeColor = Color.White;
            lblFileName.Location = new Point(450, 9);
            lblFileName.Name = "lblFileName";
            lblFileName.Size = new Size(700, 34);
            lblFileName.TabIndex = 3;
            lblFileName.Text = "Ningún archivo abierto";
            lblFileName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelPdfNav
            // 
            panelPdfNav.Controls.Add(lblSep);
            panelPdfNav.Controls.Add(btnFirst);
            panelPdfNav.Controls.Add(btnPrev);
            panelPdfNav.Controls.Add(lblPageInfo);
            panelPdfNav.Controls.Add(btnNext);
            panelPdfNav.Controls.Add(btnLast);
            panelPdfNav.Controls.Add(btnZoomOut);
            panelPdfNav.Controls.Add(lblZoomInfo);
            panelPdfNav.Controls.Add(btnZoomIn);
            panelPdfNav.Dock = DockStyle.Top;
            panelPdfNav.Location = new Point(0, 52);
            panelPdfNav.Name = "panelPdfNav";
            panelPdfNav.Padding = new Padding(8, 5, 8, 5);
            panelPdfNav.Size = new Size(1178, 63);
            panelPdfNav.TabIndex = 1;
            panelPdfNav.Visible = false;
            // 
            // lblSep
            // 
            lblSep.Location = new Point(650, 8);
            lblSep.Name = "lblSep";
            lblSep.Size = new Size(107, 28);
            lblSep.TabIndex = 5;
            // 
            // lblPageInfo
            // 
            lblPageInfo.Font = new Font("Segoe UI", 9F);
            lblPageInfo.ForeColor = Color.White;
            lblPageInfo.Location = new Point(114, 8);
            lblPageInfo.Name = "lblPageInfo";
            lblPageInfo.Size = new Size(137, 35);
            lblPageInfo.TabIndex = 2;
            lblPageInfo.Text = "Página 0 / 0";
            lblPageInfo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblZoomInfo
            // 
            lblZoomInfo.Font = new Font("Segoe UI", 9F);
            lblZoomInfo.ForeColor = Color.White;
            lblZoomInfo.Location = new Point(436, 8);
            lblZoomInfo.Name = "lblZoomInfo";
            lblZoomInfo.Size = new Size(62, 35);
            lblZoomInfo.TabIndex = 7;
            lblZoomInfo.Text = "100%";
            lblZoomInfo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelStatus
            // 
            panelStatus.BackColor = Color.FromArgb(20, 20, 20);
            panelStatus.Controls.Add(lblStatus);
            panelStatus.Dock = DockStyle.Bottom;
            panelStatus.Location = new Point(0, 698);
            panelStatus.Name = "panelStatus";
            panelStatus.Size = new Size(1178, 26);
            panelStatus.TabIndex = 3;
            // 
            // lblStatus
            // 
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.Font = new Font("Segoe UI", 8.5F);
            lblStatus.ForeColor = Color.FromArgb(160, 160, 160);
            lblStatus.Location = new Point(0, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Padding = new Padding(8, 0, 0, 0);
            lblStatus.Size = new Size(1178, 26);
            lblStatus.TabIndex = 0;
            lblStatus.Text = "Bienvenido. Haga clic en 'Abrir Documento' para comenzar.";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // MainForm
            // 
            AllowDrop = true;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 30, 30);
            ClientSize = new Size(1178, 724);
            Controls.Add(panelContent);
            Controls.Add(panelPdfNav);
            Controls.Add(panelToolbar);
            Controls.Add(panelStatus);
            MinimumSize = new Size(800, 500);
            Name = "MainForm";
            StartPosition = FormStartPosition.Manual;
            Text = "Visor y Editor de Documentos";
            WindowState = FormWindowState.Maximized;
            panelContent.ResumeLayout(false);
            panelToolbar.ResumeLayout(false);
            panelPdfNav.ResumeLayout(false);
            panelStatus.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Label lblSep;
    }
}
