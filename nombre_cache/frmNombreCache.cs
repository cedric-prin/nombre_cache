using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace nombre_cache
{
    public partial class frmNombreCache : Form
    {

        private int NbEssai;
        private int NbCache;
        private int MaxEssai;

        public frmNombreCache()
        {
            InitializeComponent();
        }
        
        private void frmNombreCache_Load(object sender, EventArgs e)
        {
            txtValeur.Text = "Saisir un nombre entre 1 et 100";

            NbEssai = 0;
            txtValeur.Text = "";
            txtValeur.Focus();
            grpReponse.Visible = false;
            btnValider.Enabled = true;
            Random aleatoire = new Random();
            NbCache = aleatoire.Next(1,100);
            MaxEssai = 5;
            effacer();
        }

        private void effacer()
        {
            txtValeur.Clear();
            txtValeur.Focus();
        }

        private void txtValeur_TextChanged(object sender, EventArgs e)
        {
            if (txtValeur.Text == NbCache.ToString())
            {
                txtValeur.Enabled = false;
            }
        }

        private void lblMessage_Click(object sender, EventArgs e)
        {

        }

        private void btnValider_Click(object sender, EventArgs e)
        {
            grpReponse.Visible = true;
            int valeur = int.Parse(txtValeur.Text);

            
            if (valeur < 0 || valeur > 100)
            {
                lblMessage.Text = " Veuillez saisir une valeur comprise entre 1 et 100";
                effacer();
            }
            else
            {
                NbEssai++;
                grpReponse.Text = " Essai n° " + NbEssai;

                if (NbEssai == MaxEssai)
                {
                    txtValeur.Enabled = false;
                    btnValider.Enabled = false;
                    grpReponse.Text = (" Vous avez saisi trop de valeurs");
                    lblMessage.Text = NbCache.ToString() + " est la valeur cherchée";
                    effacer();
                }
                else
                {
                    if (valeur == NbCache)
                    {
                        lblMessage.Text = " Félicitation, la réponse était bien : " + NbCache;
                        txtValeur.Enabled = false;
                    }
                    else
                    {
                        if (valeur > NbCache)
                        {
                            lblMessage.Text = valeur + " est trop grand";
                        }
                        else
                        {
                            lblMessage.Text = valeur + " est trop petit";
                        }
                    }
                }
            }
        }

        private void btnRejouer_Click(object sender, EventArgs e)
        {
            effacer();
        }

        private void btnQuitter_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}