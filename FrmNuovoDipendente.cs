using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MakiUniformManager
{
    public partial class FrmNuovoDipendente : Form
    {
        private long idDipendente;
        private int mode;


        public FrmNuovoDipendente()
        {
            InitializeComponent();
            mode = 1;
        }

        public FrmNuovoDipendente(long id, string nome, string cognome, bool attivo) : this()
        {
            idDipendente = id;

            txtNome.Text = nome;
            txtCognome.Text = cognome;
            chkAttivo.Checked = attivo;

            Text = "MUM - Aggiorna anagrafica di...";
            btnSalva.Text = "Aggiorna";
            mode = 2;
        }

        private void btnSalva_Click(object sender, EventArgs e)
        {
            string nome = txtNome.Text.Trim();
            string cognome = txtCognome.Text.Trim();
            bool attivo = chkAttivo.Checked;

            if (nome == "" ||  cognome == "") //check degli spazi vuoti
            {
                MessageBox.Show("inserisci un nome e un cognome valido!", "ops, you did it again!");
                return;
            }

            long? idDaIgnorare = mode == 2 ? idDipendente : null;

            if (Database.DipendenteEsiste(nome, cognome, idDaIgnorare)) //check degli omonimi
            {
                var risposta = MessageBox.Show(
                    "Esiste già un dipendente con questo nome e cognome.\n" +
                    "Vuoi inserirlo comunque?",
                    "Possibile CLONE?!?",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (risposta == DialogResult.No)
                {
                    return;
                }
            }

            if (mode == 1)
            {
                Database.AddDipendente(nome, cognome, attivo);

            }

            if (mode == 2)
            {
                bool aggiornato = Database.UpdDipendente(idDipendente, nome, cognome, attivo);
                
                if (!aggiornato)
                {
                    MessageBox.Show("Impossibile aggiornare l'anagrafica", "Oh che hai sbagliato?");
                    return;
                }
            }

            DialogResult = DialogResult.OK;
        }
    }
}
