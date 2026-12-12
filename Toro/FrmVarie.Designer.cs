namespace Toro
{
    partial class FrmVarie
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            TbcVarieFunzionalita = new TabControl();
            TbpReteEsterna = new TabPage();
            DgvComunicazioneInternet = new DataGridView();
            tabPage2 = new TabPage();
            BtnChiudi = new Button();
            TbcVarieFunzionalita.SuspendLayout();
            TbpReteEsterna.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DgvComunicazioneInternet).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = SystemColors.Highlight;
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(800, 22);
            label1.TabIndex = 4;
            label1.Text = "Toro- Varie funzionalità";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // TbcVarieFunzionalita
            // 
            TbcVarieFunzionalita.Controls.Add(TbpReteEsterna);
            TbcVarieFunzionalita.Controls.Add(tabPage2);
            TbcVarieFunzionalita.Dock = DockStyle.Top;
            TbcVarieFunzionalita.Location = new Point(0, 22);
            TbcVarieFunzionalita.Name = "TbcVarieFunzionalita";
            TbcVarieFunzionalita.SelectedIndex = 0;
            TbcVarieFunzionalita.Size = new Size(800, 303);
            TbcVarieFunzionalita.TabIndex = 5;
            // 
            // TbpReteEsterna
            // 
            TbpReteEsterna.Controls.Add(DgvComunicazioneInternet);
            TbpReteEsterna.Location = new Point(4, 24);
            TbpReteEsterna.Name = "TbpReteEsterna";
            TbpReteEsterna.Padding = new Padding(3);
            TbpReteEsterna.Size = new Size(792, 275);
            TbpReteEsterna.TabIndex = 0;
            TbpReteEsterna.Text = "Comuniazione esterna";
            TbpReteEsterna.UseVisualStyleBackColor = true;
            // 
            // DgvComunicazioneInternet
            // 
            DgvComunicazioneInternet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            DgvComunicazioneInternet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvComunicazioneInternet.Dock = DockStyle.Fill;
            DgvComunicazioneInternet.Location = new Point(3, 3);
            DgvComunicazioneInternet.Name = "DgvComunicazioneInternet";
            DgvComunicazioneInternet.Size = new Size(786, 269);
            DgvComunicazioneInternet.TabIndex = 0;
            DgvComunicazioneInternet.CellContentClick += DgvComunicazioneInternet_CellContentClick;
            // 
            // tabPage2
            // 
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(792, 275);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "tabPage2";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // BtnChiudi
            // 
            BtnChiudi.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnChiudi.Image = Properties.Resources.chiudi_16;
            BtnChiudi.ImageAlign = ContentAlignment.MiddleRight;
            BtnChiudi.Location = new Point(699, 418);
            BtnChiudi.Name = "BtnChiudi";
            BtnChiudi.Size = new Size(75, 23);
            BtnChiudi.TabIndex = 7;
            BtnChiudi.Text = "Chiudi";
            BtnChiudi.UseVisualStyleBackColor = true;
            BtnChiudi.Click += BtnChiudi_Click;
            // 
            // FrmVarie
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 464);
            Controls.Add(BtnChiudi);
            Controls.Add(TbcVarieFunzionalita);
            Controls.Add(label1);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmVarie";
            Text = "FrmVarie";
            Load += FrmVarie_Load;
            TbcVarieFunzionalita.ResumeLayout(false);
            TbpReteEsterna.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DgvComunicazioneInternet).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private TabControl TbcVarieFunzionalita;
        private TabPage TbpReteEsterna;
        private TabPage tabPage2;
        private Button BtnChiudi;
        private DataGridView DgvComunicazioneInternet;
    }
}