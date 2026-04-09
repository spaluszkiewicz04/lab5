namespace lab3
{
    partial class Pracownicy
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            btnDodaj = new Button();
            btnUsun = new Button();
            btnZapisz = new Button();
            btnOdczytaj = new Button();
            btnZapiszXML = new Button();
            btnOdczytajXML = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ColumnHeadersHeight = 29;
            dataGridView1.Location = new Point(10, 10);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(543, 300);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // btnDodaj
            // 
            btnDodaj.Location = new Point(10, 316);
            btnDodaj.Name = "btnDodaj";
            btnDodaj.Size = new Size(90, 25);
            btnDodaj.TabIndex = 1;
            btnDodaj.Text = "Dodaj";
            btnDodaj.Click += BtnDodaj_Click;
            // 
            // btnUsun
            // 
            btnUsun.Location = new Point(10, 347);
            btnUsun.Name = "btnUsun";
            btnUsun.Size = new Size(90, 25);
            btnUsun.TabIndex = 2;
            btnUsun.Text = "Usuń";
            btnUsun.Click += BtnUsun_Click;
            // 
            // btnZapisz
            // 
            btnZapisz.Location = new Point(340, 316);
            btnZapisz.Name = "btnZapisz";
            btnZapisz.Size = new Size(96, 25);
            btnZapisz.TabIndex = 3;
            btnZapisz.Text = "Zapisz CSV";
            btnZapisz.Click += BtnZapisz_Click;
            // 
            // btnOdczytaj
            // 
            btnOdczytaj.Location = new Point(442, 316);
            btnOdczytaj.Name = "btnOdczytaj";
            btnOdczytaj.Size = new Size(111, 25);
            btnOdczytaj.TabIndex = 4;
            btnOdczytaj.Text = "Wczytaj CSV";
            btnOdczytaj.Click += BtnOdczytaj_Click;
            // 
            // btnZapiszXML
            // 
            btnZapiszXML.Location = new Point(340, 347);
            btnZapiszXML.Name = "btnZapiszXML";
            btnZapiszXML.Size = new Size(96, 25);
            btnZapiszXML.TabIndex = 5;
            btnZapiszXML.Text = "Zapisz XML";
            btnZapiszXML.UseVisualStyleBackColor = true;
            btnZapiszXML.Click += BtnZapiszXML_Click;
            // 
            // btnOdczytajXML
            // 
            btnOdczytajXML.Location = new Point(442, 347);
            btnOdczytajXML.Name = "btnOdczytajXML";
            btnOdczytajXML.Size = new Size(106, 25);
            btnOdczytajXML.TabIndex = 6;
            btnOdczytajXML.Text = "Wczytaj XML";
            btnOdczytajXML.UseVisualStyleBackColor = true;
            btnOdczytajXML.Click += BtnOdczytajXML_Click;
            // 
            // Pracownicy
            // 
            ClientSize = new Size(563, 383);
            Controls.Add(btnOdczytajXML);
            Controls.Add(btnZapiszXML);
            Controls.Add(dataGridView1);
            Controls.Add(btnDodaj);
            Controls.Add(btnUsun);
            Controls.Add(btnZapisz);
            Controls.Add(btnOdczytaj);
            Name = "Pracownicy";
            Text = "Zarządzanie pracownikami";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnDodaj;
        private System.Windows.Forms.Button btnUsun;
        private System.Windows.Forms.Button btnZapisz;
        private System.Windows.Forms.Button btnOdczytaj;
        private Button btnZapiszXML;
        private Button btnOdczytajXML;
    }
}