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


            }
            catch (Exception ex)
            {
                Utility.MessaggioErrore(Utility.Errore + ex.Message);
            }
        }
    }
}
