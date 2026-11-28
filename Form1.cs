namespace MakiUniformManager
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            //dgvDipendenti.DataSource = Database.GetDipendenti(); //datasource è la tabella da usa
            CaricaDipendenti();
        }

        private void btnNuovoDipendente_Click(object sender, EventArgs e) //che suz quando clicco il +
        {
            using var form = new FrmNuovoDipendente(); //apre il form

            if (form.ShowDialog(this) == DialogResult.OK) //showdialog impedisce di fare altro
            {                                             //dialogresult.ok fa progredire solo se clicchi salva
                CaricaDipendenti();
            }
        }

        public void CaricaDipendenti()
        {

            var dipendenti = Database.GetDipendenti(); //vedi sotto
            dgvDipendenti.DataSource = dipendenti; //praticamente è un AddDipendenti();

            var opzioni = dipendenti.Copy(); //qui facciamo una copia, da poter manipolare tranquillamente, senza rischiare

            opzioni.Columns.Add("NomeCompleto", typeof(string), "Nome + ' ' + Cognome");

            cmbDipendenti.DisplayMember = "NomeCompleto"; //cosa vediamo nella combo box
            cmbDipendenti.ValueMember = "Id"; //valore dell'opzione
            cmbDipendenti.DataSource = opzioni; //da dove prendiamo i dati

            cmbDipendenti.SelectedIndex = -1; //deve partire SENZA selezione
        }
    }
}