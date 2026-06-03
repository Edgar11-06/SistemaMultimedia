using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using VisorEditorDocumentos.Controls;
using VisorEditorDocumentos.Services;

namespace VisorEditorDocumentos
{
    public partial class MainForm : Form
    {
        private readonly WordService _wordService = new();
        private readonly PdfService _pdfService = new();

        private enum DocumentType { None, Pdf, Word }
        private DocumentType _currentDocType = DocumentType.None;

        private PdfViewerControl _pdfViewer = null!;
        private RichTextBox _wordEditor = null!;

        public MainForm()
        {
            InitializeComponent();
            UpdateUiState();
        }

        public void OpenDocument(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
            {
                MessageBox.Show("No se encontró el archivo indicado.", "Archivo no encontrado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            OpenFile(filePath);
        }





        // -----------------------------------------------------------------------
        // Eventos de botones — Abrir / Guardar
        // -----------------------------------------------------------------------

        private void btnOpen_Click(object sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog
            {
                Title = "Abrir documento",
                Filter = "Documentos soportados|*.pdf;*.docx|PDF (*.pdf)|*.pdf|Word (*.docx)|*.docx",
                RestoreDirectory = true
            };

            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            OpenFile(dlg.FileName);
        }

        private void OpenFile(string filePath)
        {
            try
            {
                var ext = Path.GetExtension(filePath).ToLower();

                switch (ext)
                {
                    case ".pdf":
                        OpenPdf(filePath);
                        break;

                    case ".docx":
                        OpenWord(filePath);
                        break;

                    default:
                        MessageBox.Show(
                            "Formato de archivo no soportado.\nSolo se admiten archivos PDF y DOCX.",
                            "Formato no soportado",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"No se pudo abrir el archivo:\n{ex.Message}",
                    "Error al abrir",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        /// <summary>Guarda el documento Word actualmente en edición.</summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_currentDocType != DocumentType.Word)
            {
                MessageBox.Show("Solo se puede guardar documentos Word.",
                    "Acción no disponible", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                _wordService.SaveDocument(_wordEditor.Text);
                lblStatus.Text = "Cambios guardados correctamente.";
                lblFileName.Text = Path.GetFileName(_wordService.CurrentFilePath ?? "");
                this.Text = $"Visor y Editor — {Path.GetFileName(_wordService.CurrentFilePath ?? "")}";
                ClearModifiedFlag();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>Guarda el documento Word como un nuevo archivo.</summary>
        private void btnSaveAs_Click(object sender, EventArgs e)
        {
            if (_currentDocType != DocumentType.Word)
            {
                MessageBox.Show("Solo se puede guardar documentos Word.",
                    "Acción no disponible", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dlg = new SaveFileDialog
            {
                Title = "Guardar documento como",
                Filter = "Word (*.docx)|*.docx|PDF (*.pdf)|*.pdf",
                DefaultExt = "docx",
                FileName = Path.GetFileName(_wordService.CurrentFilePath ?? "nuevo_documento.docx")
            };

            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                var dest = dlg.FileName;
                var ext = Path.GetExtension(dest).ToLower();

                if (ext == ".pdf")
                {
                    // Guardar temporalmente el .docx y convertir a PDF
                    var tempDocx = Path.Combine(Path.GetTempPath(), Path.GetFileNameWithoutExtension(dest) + "_tmp.docx");
                    _wordService.SaveDocumentAs(_wordEditor.Text, tempDocx, updateCurrentFilePath: false);
                    _wordService.ConvertDocxToPdf(tempDocx, dest);
                    try { File.Delete(tempDocx); } catch { }

                    lblStatus.Text = "Documento exportado a PDF correctamente.";
                    lblFileName.Text = Path.GetFileName(dest);
                    this.Text = $"Visor y Editor — {Path.GetFileName(dest)}";
                    ClearModifiedFlag();
                }
                else
                {
                    _wordService.SaveDocumentAs(_wordEditor.Text, dest);
                    lblStatus.Text = "Documento guardado como nuevo archivo.";
                    lblFileName.Text = Path.GetFileName(dest);
                    this.Text = $"Visor y Editor — {Path.GetFileName(dest)}";
                    ClearModifiedFlag();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // -----------------------------------------------------------------------
        // Carga de PDF
        // -----------------------------------------------------------------------

        private void OpenPdf(string filePath)
        {
            // Descargar Word si había uno cargado
            _wordService.UnloadDocument();
            _wordEditor.Clear();

            _pdfService.LoadDocument(filePath);
            _currentDocType = DocumentType.Pdf;

            // Conectar servicio al visor
            _pdfViewer.SetPdfService(_pdfService);

            SetVisiblePanel(DocumentType.Pdf);
            UpdateFileLabel(filePath);
            UpdatePdfNav();
            UpdateUiState();

            lblStatus.Text = $"PDF cargado: {_pdfService.PageCount} página(s).";
        }

        // -----------------------------------------------------------------------
        // Carga de Word
        // -----------------------------------------------------------------------

        private void OpenWord(string filePath)
        {
            // Descargar PDF si había uno cargado
            _pdfService.UnloadDocument();
            _pdfViewer.ClearPage();

            var text = _wordService.LoadDocument(filePath);
            _currentDocType = DocumentType.Word;

            // Suprimir el evento TextChanged mientras cargamos
            _wordEditor.TextChanged -= WordEditor_TextChanged_Internal;
            _wordEditor.Text = text;
            _wordEditor.TextChanged += WordEditor_TextChanged_Internal;

            SetVisiblePanel(DocumentType.Word);
            UpdateFileLabel(filePath);
            UpdateUiState();
            ClearModifiedFlag();

            lblStatus.Text = "Documento Word cargado. Puede editar el texto.";
        }

        /// <summary>Manejador separado para evitar duplicados al re-suscribir.</summary>
        private void WordEditor_TextChanged_Internal(object? sender, EventArgs e) => MarkAsModified();

        // -----------------------------------------------------------------------
        // Navegación PDF
        // -----------------------------------------------------------------------

        private void btnFirst_Click(object sender, EventArgs e)
        {
            _pdfService.GoToFirstPage();
            _pdfViewer.RefreshPage();
            UpdatePdfNav();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (_pdfService.PreviousPage())
            {
                _pdfViewer.RefreshPage();
                UpdatePdfNav();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (_pdfService.NextPage())
            {
                _pdfViewer.RefreshPage();
                UpdatePdfNav();
            }
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
            _pdfService.GoToLastPage();
            _pdfViewer.RefreshPage();
            UpdatePdfNav();
        }

        private void btnZoomIn_Click(object sender, EventArgs e)
        {
            if (!_pdfService.IsLoaded) return;
            _pdfService.ZoomIn();
            _pdfViewer.RefreshPage();
            UpdatePdfNav();
        }

        private void btnZoomOut_Click(object sender, EventArgs e)
        {
            if (!_pdfService.IsLoaded) return;
            _pdfService.ZoomOut();
            _pdfViewer.RefreshPage();
            UpdatePdfNav();
        }

        // -----------------------------------------------------------------------
        // Helpers de UI
        // -----------------------------------------------------------------------

        /// <summary>Muestra el panel correcto (PDF o Word) y oculta el otro.</summary>
        private void SetVisiblePanel(DocumentType type)
        {
            _pdfViewer.Visible = type == DocumentType.Pdf;
            _wordEditor.Visible = type == DocumentType.Word;
        }

        /// <summary>Actualiza la etiqueta de nombre de archivo y título de ventana.</summary>
        private void UpdateFileLabel(string filePath)
        {
            var name = Path.GetFileName(filePath);
            lblFileName.Text = name;
            this.Text = $"Visor y Editor — {name}";
        }

        /// <summary>Actualiza la información de página y zoom del PDF.</summary>
        private void UpdatePdfNav()
        {
            if (!_pdfService.IsLoaded)
            {
                lblPageInfo.Text = "";
                lblZoomInfo.Text = "";
                return;
            }

            lblPageInfo.Text = $"Página {_pdfService.CurrentPage + 1} / {_pdfService.PageCount}";
            lblZoomInfo.Text = _pdfService.ZoomText;

            // Habilitar/deshabilitar botones de navegación
            btnFirst.Enabled = btnPrev.Enabled = _pdfService.CurrentPage > 0;
            btnLast.Enabled = btnNext.Enabled = _pdfService.CurrentPage < _pdfService.PageCount - 1;
            btnZoomOut.Enabled = _pdfService.Zoom > PdfService.MinZoom;
            btnZoomIn.Enabled = _pdfService.Zoom < PdfService.MaxZoom;
        }

        /// <summary>
        /// Actualiza la habilitación de los controles según el estado actual.
        /// </summary>
        private void UpdateUiState()
        {
            bool isPdf = _currentDocType == DocumentType.Pdf;
            bool isWord = _currentDocType == DocumentType.Word;

            // Guardar disponible solo para Word
            btnSave.Enabled = isWord;
            btnSaveAs.Enabled = isWord;

            // Panel de navegación visible solo para PDF
            panelPdfNav.Visible = isPdf;

            if (!isPdf)
            {
                lblPageInfo.Text = "";
                lblZoomInfo.Text = "";
            }

            // Estado vacío
            if (_currentDocType == DocumentType.None)
            {
                lblFileName.Text = "Ningún archivo abierto";
                lblStatus.Text = "Bienvenido. Haga clic en 'Abrir Documento' para comenzar.";
                this.Text = "Visor y Editor de Documentos";
            }
        }

        private bool _isModified = false;

        private void MarkAsModified()
        {
            if (!_isModified)
            {
                _isModified = true;
                if (!this.Text.EndsWith(" *"))
                    this.Text += " *";
                lblStatus.Text = "Documento modificado. Guarda los cambios.";
            }
        }

        private void ClearModifiedFlag()
        {
            _isModified = false;
            if (this.Text.EndsWith(" *"))
                this.Text = this.Text[..^2];
        }

        // -----------------------------------------------------------------------
        // Cierre de la ventana
        // -----------------------------------------------------------------------

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_isModified && _currentDocType == DocumentType.Word)
            {
                var result = MessageBox.Show(
                    "Hay cambios sin guardar. ¿Desea guardar antes de salir?",
                    "Cambios sin guardar",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Cancel)
                {
                    e.Cancel = true;
                    return;
                }

                if (result == DialogResult.Yes)
                {
                    try { _wordService.SaveDocument(_wordEditor.Text); }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al guardar: {ex.Message}",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        e.Cancel = true;
                        return;
                    }
                }
            }

            _pdfService.Dispose();
            base.OnFormClosing(e);
        }

        // -----------------------------------------------------------------------
        // Drag & Drop
        // -----------------------------------------------------------------------

        protected override void OnDragEnter(DragEventArgs drgevent)
        {
            if (drgevent.Data?.GetDataPresent(DataFormats.FileDrop) == true)
                drgevent.Effect = DragDropEffects.Copy;
            else
                drgevent.Effect = DragDropEffects.None;
        }

        protected override void OnDragDrop(DragEventArgs drgevent)
        {
            var files = drgevent.Data?.GetData(DataFormats.FileDrop) as string[];
            if (files?.Length > 0)
                OpenFile(files[0]);
        }
    }
}
