using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Toro
{
    public partial class FrmVarie : Form
    {
        public FrmVarie()
        {
            InitializeComponent();
        }

        private void FrmVarie_Load(object sender, EventArgs e)
        {
            //TODO: mettere label del titolo + titolo finestra + controllo tabulatore
            try
            {

                RilevaComunicazioniInternet();
            }
            catch (Exception ex)
            {
                Utility.MessaggioErrore(Utility.Errore + ex.Message);
            }
        }

        private void DgvComunicazioneInternet_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        #region Funzioni


        private void RilevaComunicazioniInternet()
        {
            try
            {
                //  DgvComunicazioneInternet.DataSource = 
            }
            catch (Exception ex)
            {
                Utility.MessaggioErrore(Utility.Errore + ex.Message);
            }




        }


        #endregion




        private void BtnChiudi_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
