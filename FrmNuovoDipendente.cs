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
        public FrmNuovoDipendente()
        {
            InitializeComponent();
        }

        private void btnSalva_Click(object sender, EventArgs e)
        {
            string nome = txtNome.Text.Trim();
            string cognome = txtCognome.Text.Trim();

            if (nome == "" ||  cognome == "") //check degli spazi vuoti
            {
                MessageBox.Show("inserisci un nome e un cognome valido!", "ops, you did it again!");
                return;
            }

            if (Database.DipendenteEsiste(nome, cognome)) //check degli omonimi
            {
                var risposta = MessageBox.Show(
                    "Esiste già un dipendente con questo nome e cognome.\n" +
                    "Vuoi inserirlo comunque?",
                    "Possibile duplicato",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (risposta == DialogResult.No)
                {
                    return;
                }
            }

            Database.AddDipendente(nome, cognome);

            DialogResult = DialogResult.OK;
        }
    }
}
