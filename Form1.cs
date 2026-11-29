namespace MakiUniformManager
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            KeyPreview = true;
            KeyDown += Form1_KeyDown;

            CaricaDipendenti();
        }

        private void Form1_KeyDown(object? sender, KeyEventArgs e) //serve per deselezionare
        {
            if (e.KeyCode == Keys.D && dgvDipendenti.ContainsFocus)
            {
                dgvDipendenti.ClearSelection();
                dgvDipendenti.CurrentCell = null;

                e.SuppressKeyPress = true;
            }
        }


        private void btnNuovoDipendente_Click(object sender, EventArgs e) //che suz quando clicco il +
        {
            using var form = new FrmNuovoDipendente(); //apre il form

            if (form.ShowDialog(this) == DialogResult.OK) //showdialog impedisce di fare altro
            {                                             //dialogresult.ok fa progredire solo se clicchi salva
                CaricaDipendenti();
            }
        }

        private void btnModificaDipendente_Click(object sender, EventArgs e)
        {
            if (dgvDipendenti.SelectedRows.Count != 1)
            {
                MessageBox.Show("seleziona ALMENO un dipendente!", "ma tu guarda che errori...");
                return;
            }

            var riga = dgvDipendenti.SelectedRows[0];

            long id = Convert.ToInt64(riga.Cells["Id"].Value);

            string nome = riga.Cells["Nome"].Value!.ToString()!;
            string cognome = riga.Cells["Cognome"].Value!.ToString()!;
            bool attivo = Convert.ToInt64(riga.Cells["Attivo"].Value) == 1;

            using var form = new FrmNuovoDipendente(id, nome, cognome, attivo);

            if (form.ShowDialog(this) == DialogResult.OK) 
            {                                             
                CaricaDipendenti();
            }
        }

        private void btnEliminaDipendente_Click(object sender, EventArgs e)
        {
            if (dgvDipendenti.SelectedRows.Count != 1)
            {
                MessageBox.Show("seleziona ALMENO un dipendente!", "ma tu guarda che errori...");
                return;
            }

            var riga = dgvDipendenti.SelectedRows[0];

            long id = Convert.ToInt64(riga.Cells["Id"].Value);

            string nome = riga.Cells["Nome"].Value!.ToString()!;
            string cognome = riga.Cells["Cognome"].Value!.ToString()!;

            var risposta = MessageBox.Show(
                $"Vuoi eliminare {nome} {cognome} (ID: {id})?",
                "Conferma eliminazione",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2
            );

            if (risposta == DialogResult.No)
                return;

            if (Database.DelDipendente(id))
            {
                CaricaDipendenti();
            }
            else
            {
                MessageBox.Show("Dipendente non trovato.");
            }
        }

        private void CaricaDipendenti()
        {

            var dipendenti = Database.GetDipendenti();
            dgvDipendenti.DataSource = dipendenti;

            var opzioni = dipendenti.Copy(); //qui facciamo una copia, da poter manipolare tranquillamente, senza rischiare

            opzioni.Columns.Add("NomeCompleto", typeof(string), "Nome + ' ' + Cognome");

            cmbDipendenti.DisplayMember = "NomeCompleto"; //cosa vediamo nella combo box
            cmbDipendenti.ValueMember = "Id"; //valore dell'opzione
            cmbDipendenti.DataSource = opzioni; //da dove prendiamo i dati

            cmbDipendenti.SelectedIndex = -1; //deve partire SENZA selezione

            dgvDipendenti.ClearSelection();
        }

    }
}