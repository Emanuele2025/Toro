using Microsoft.VisualBasic.ApplicationServices;
using static System.Resources.ResXFileRef;

namespace Toro
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void mniChiudi_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void convertitoriToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            using (FrmConvertitori convertitori = new FrmConvertitori())
            {
                convertitori.ShowDialog();
            }
 
            Cursor.Current = Cursors.Default;
        }

        private void mniVerifiche_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            FrmVerifichecs verifiche = new FrmVerifichecs();
            verifiche.ShowDialog();
            Cursor.Current = Cursors.Default;
        }

        private void informazioniPCToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            FrmInformazioniPC infoPc = new FrmInformazioniPC();
            infoPc.ShowDialog();
            Cursor.Current = Cursors.Default;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            //FARE:


            //Trovare anche icona del programma

            //Funzione generale per trasmoare i byte in gb e così via
            //Sito di icone gratuie https://freeicon.com/it/ vedere se utilizzarle
            //Strumento online per convertire i file https://www.freeconvert.com/it
            //Se creare form Varie e mettere varie funzionalità tra cui programmi che comunicatano esternamente, come questo https://emanuelemattei.blogspot.com/2025/09/c-rilevare-i-programmi-che-comunicano.html


        }

        private void mniInformazioni_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            FrmInfoToro info = new FrmInfoToro();
            info.ShowDialog();
            Cursor.Current = Cursors.Default;
        }

        private void gestioneFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            FrmFile fileForm = new FrmFile();
            fileForm.ShowDialog();
            Cursor.Current = Cursors.Default;

        }

        private void galleriaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            FrmGallery galleria = new FrmGallery();
            galleria.ShowDialog();
            Cursor.Current = Cursors.Default;
        }

        private void MniMicrosoft_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            FrmImmaginiMS frmImmaginiMS = new FrmImmaginiMS();
            frmImmaginiMS.ShowDialog();
            Cursor.Current = Cursors.Default;
        }

        private void MniVarie_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            using (FrmVarie varie = new FrmVarie())
            {
                varie.ShowDialog();
            }
            Cursor.Current = Cursors.Default;
        }
    }
}
