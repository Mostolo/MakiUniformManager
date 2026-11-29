namespace MakiUniformManager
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
            dgvDipendenti = new DataGridView();
            cmbDipendenti = new ComboBox();
            btnNuovoDipendente = new Button();
            btnEliminaDipendente = new Button();
            btnModificaDipendente = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDipendenti).BeginInit();
            SuspendLayout();
            // 
            // dgvDipendenti
            // 
            dgvDipendenti.AllowUserToAddRows = false;
            dgvDipendenti.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDipendenti.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDipendenti.ColumnHeadersHeight = 34;
            dgvDipendenti.Location = new Point(12, 12);
            dgvDipendenti.MultiSelect = false;
            dgvDipendenti.Name = "dgvDipendenti";
            dgvDipendenti.ReadOnly = true;
            dgvDipendenti.RowHeadersWidth = 62;
            dgvDipendenti.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDipendenti.Size = new Size(776, 381);
            dgvDipendenti.TabIndex = 0;
            // 
            // cmbDipendenti
            // 
            cmbDipendenti.FormattingEnabled = true;
            cmbDipendenti.Location = new Point(12, 400);
            cmbDipendenti.Name = "cmbDipendenti";
            cmbDipendenti.RightToLeft = RightToLeft.No;
            cmbDipendenti.Size = new Size(602, 33);
            cmbDipendenti.TabIndex = 1;
            // 
            // btnNuovoDipendente
            // 
            btnNuovoDipendente.Location = new Point(620, 399);
            btnNuovoDipendente.Name = "btnNuovoDipendente";
            btnNuovoDipendente.Size = new Size(52, 34);
            btnNuovoDipendente.TabIndex = 2;
            btnNuovoDipendente.Text = "+";
            btnNuovoDipendente.UseVisualStyleBackColor = true;
            btnNuovoDipendente.Click += btnNuovoDipendente_Click;
            // 
            // btnEliminaDipendente
            // 
            btnEliminaDipendente.Location = new Point(736, 399);
            btnEliminaDipendente.Name = "btnEliminaDipendente";
            btnEliminaDipendente.Size = new Size(52, 34);
            btnEliminaDipendente.TabIndex = 3;
            btnEliminaDipendente.Text = "-";
            btnEliminaDipendente.UseVisualStyleBackColor = true;
            btnEliminaDipendente.Click += btnEliminaDipendente_Click;
            // 
            // btnModificaDipendente
            // 
            btnModificaDipendente.Location = new Point(678, 400);
            btnModificaDipendente.Name = "btnModificaDipendente";
            btnModificaDipendente.Size = new Size(52, 34);
            btnModificaDipendente.TabIndex = 4;
            btnModificaDipendente.Text = "M";
            btnModificaDipendente.UseVisualStyleBackColor = true;
            btnModificaDipendente.Click += btnModificaDipendente_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnModificaDipendente);
            Controls.Add(btnEliminaDipendente);
            Controls.Add(btnNuovoDipendente);
            Controls.Add(cmbDipendenti);
            Controls.Add(dgvDipendenti);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MUM - Gestione dipendenti";
            ((System.ComponentModel.ISupportInitialize)dgvDipendenti).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvDipendenti;
        private ComboBox cmbDipendenti;
        private Button btnNuovoDipendente;
        private Button btnEliminaDipendente;
        private Button btnModificaDipendente;
    }
}
