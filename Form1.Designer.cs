namespace gestion_abonnements
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;

        // Onglet 1 : Catégories
        private Label lblNomCategorie;
        private TextBox txtNomCategorie;
        private Button btnAjouterCat;
        private Button btnModifierCat;
        private Button btnSupprimerCat;
        private DataGridView dgvCategories;

        // Onglet 2 : Abonnements
        private Label lblNomService;
        private TextBox txtNomService;
        private Label lblMontant;
        private NumericUpDown numMontant;
        private Label lblPeriodicite;
        private ComboBox cmbPeriodicite;
        private Label lblDebut;
        private DateTimePicker dtpDebut;
        private Label lblRenouvellement;
        private DateTimePicker dtpRenouvellement;
        private Label lblStatut;
        private ComboBox cmbStatut;
        private Label lblCategorie;
        private ComboBox cmbCategorie;
        private Button btnAjouterAbo;
        private Button btnModifierAbo;
        private Button btnSupprimerAbo;
        private DataGridView dgvAbonnements;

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
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            lblNomCategorie = new Label();
            txtNomCategorie = new TextBox();
            btnAjouterCat = new Button();
            btnModifierCat = new Button();
            btnSupprimerCat = new Button();
            dgvCategories = new DataGridView();
            tabPage2 = new TabPage();
            lblNomService = new Label();
            txtNomService = new TextBox();
            lblMontant = new Label();
            numMontant = new NumericUpDown();
            lblPeriodicite = new Label();
            cmbPeriodicite = new ComboBox();
            lblDebut = new Label();
            dtpDebut = new DateTimePicker();
            lblRenouvellement = new Label();
            dtpRenouvellement = new DateTimePicker();
            lblStatut = new Label();
            cmbStatut = new ComboBox();
            lblCategorie = new Label();
            cmbCategorie = new ComboBox();
            btnAjouterAbo = new Button();
            btnModifierAbo = new Button();
            btnSupprimerAbo = new Button();
            dgvAbonnements = new DataGridView();
            tabDashboard = new TabPage();
            lblTotalActifs = new Label();
            lblBudgetMensuel = new Label();
            lblTotalPaye = new Label();
            dgvProchainsRenouvellements = new DataGridView();
            tabPaiements = new TabPage();
            cmbAbonnementPaiement = new ComboBox();
            dtpDatePaiement = new DateTimePicker();
            numMontantPaye = new NumericUpDown();
            chkEstPaye = new CheckBox();
            btnAjouterPaiement = new Button();
            btnModifierPaiement = new Button();
            btnSupprimerPaiement = new Button();
            dgvPaiements = new DataGridView();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numMontant).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAbonnements).BeginInit();
            tabDashboard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProchainsRenouvellements).BeginInit();
            tabPaiements.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numMontantPaye).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPaiements).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabDashboard);
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPaiements);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(920, 560);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(lblNomCategorie);
            tabPage1.Controls.Add(txtNomCategorie);
            tabPage1.Controls.Add(btnAjouterCat);
            tabPage1.Controls.Add(btnModifierCat);
            tabPage1.Controls.Add(btnSupprimerCat);
            tabPage1.Controls.Add(dgvCategories);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(912, 527);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Gestion des Catégories";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // lblNomCategorie
            // 
            lblNomCategorie.AutoSize = true;
            lblNomCategorie.Location = new Point(25, 28);
            lblNomCategorie.Name = "lblNomCategorie";
            lblNomCategorie.Size = new Size(153, 20);
            lblNomCategorie.TabIndex = 0;
            lblNomCategorie.Text = "Nom de la catégorie :";
            // 
            // txtNomCategorie
            // 
            txtNomCategorie.Location = new Point(170, 25);
            txtNomCategorie.Name = "txtNomCategorie";
            txtNomCategorie.Size = new Size(250, 27);
            txtNomCategorie.TabIndex = 0;
            // 
            // btnAjouterCat
            // 
            btnAjouterCat.Location = new Point(445, 23);
            btnAjouterCat.Name = "btnAjouterCat";
            btnAjouterCat.Size = new Size(110, 30);
            btnAjouterCat.TabIndex = 1;
            btnAjouterCat.Text = "Ajouter";
            btnAjouterCat.UseVisualStyleBackColor = true;
            // 
            // btnModifierCat
            // 
            btnModifierCat.Location = new Point(570, 23);
            btnModifierCat.Name = "btnModifierCat";
            btnModifierCat.Size = new Size(110, 30);
            btnModifierCat.TabIndex = 2;
            btnModifierCat.Text = "Modifier";
            btnModifierCat.UseVisualStyleBackColor = true;
            // 
            // btnSupprimerCat
            // 
            btnSupprimerCat.Location = new Point(695, 23);
            btnSupprimerCat.Name = "btnSupprimerCat";
            btnSupprimerCat.Size = new Size(110, 30);
            btnSupprimerCat.TabIndex = 3;
            btnSupprimerCat.Text = "Supprimer";
            btnSupprimerCat.UseVisualStyleBackColor = true;
            // 
            // dgvCategories
            // 
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCategories.Location = new Point(25, 75);
            dgvCategories.Name = "dgvCategories";
            dgvCategories.ReadOnly = true;
            dgvCategories.RowHeadersWidth = 51;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.Size = new Size(860, 425);
            dgvCategories.TabIndex = 4;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(lblNomService);
            tabPage2.Controls.Add(txtNomService);
            tabPage2.Controls.Add(lblMontant);
            tabPage2.Controls.Add(numMontant);
            tabPage2.Controls.Add(lblPeriodicite);
            tabPage2.Controls.Add(cmbPeriodicite);
            tabPage2.Controls.Add(lblDebut);
            tabPage2.Controls.Add(dtpDebut);
            tabPage2.Controls.Add(lblRenouvellement);
            tabPage2.Controls.Add(dtpRenouvellement);
            tabPage2.Controls.Add(lblStatut);
            tabPage2.Controls.Add(cmbStatut);
            tabPage2.Controls.Add(lblCategorie);
            tabPage2.Controls.Add(cmbCategorie);
            tabPage2.Controls.Add(btnAjouterAbo);
            tabPage2.Controls.Add(btnModifierAbo);
            tabPage2.Controls.Add(btnSupprimerAbo);
            tabPage2.Controls.Add(dgvAbonnements);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(912, 527);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Gestion des Abonnements";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // lblNomService
            // 
            lblNomService.AutoSize = true;
            lblNomService.Location = new Point(20, 22);
            lblNomService.Name = "lblNomService";
            lblNomService.Size = new Size(63, 20);
            lblNomService.TabIndex = 0;
            lblNomService.Text = "Service :";
            // 
            // txtNomService
            // 
            txtNomService.Location = new Point(100, 19);
            txtNomService.Name = "txtNomService";
            txtNomService.Size = new Size(180, 27);
            txtNomService.TabIndex = 0;
            // 
            // lblMontant
            // 
            lblMontant.AutoSize = true;
            lblMontant.Location = new Point(305, 22);
            lblMontant.Name = "lblMontant";
            lblMontant.Size = new Size(72, 20);
            lblMontant.TabIndex = 1;
            lblMontant.Text = "Montant :";
            // 
            // numMontant
            // 
            numMontant.DecimalPlaces = 3;
            numMontant.Location = new Point(385, 19);
            numMontant.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numMontant.Name = "numMontant";
            numMontant.Size = new Size(120, 27);
            numMontant.TabIndex = 1;
            // 
            // lblPeriodicite
            // 
            lblPeriodicite.AutoSize = true;
            lblPeriodicite.Location = new Point(530, 22);
            lblPeriodicite.Name = "lblPeriodicite";
            lblPeriodicite.Size = new Size(86, 20);
            lblPeriodicite.TabIndex = 2;
            lblPeriodicite.Text = "Périodicité :";
            // 
            // cmbPeriodicite
            // 
            cmbPeriodicite.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPeriodicite.FormattingEnabled = true;
            cmbPeriodicite.Items.AddRange(new object[] { "Mensuel", "Annuel", "Trimestriel" });
            cmbPeriodicite.Location = new Point(625, 19);
            cmbPeriodicite.Name = "cmbPeriodicite";
            cmbPeriodicite.Size = new Size(160, 28);
            cmbPeriodicite.TabIndex = 2;
            // 
            // lblDebut
            // 
            lblDebut.AutoSize = true;
            lblDebut.Location = new Point(20, 62);
            lblDebut.Name = "lblDebut";
            lblDebut.Size = new Size(91, 20);
            lblDebut.TabIndex = 3;
            lblDebut.Text = "Date début :";
            // 
            // dtpDebut
            // 
            dtpDebut.Format = DateTimePickerFormat.Short;
            dtpDebut.Location = new Point(110, 59);
            dtpDebut.Name = "dtpDebut";
            dtpDebut.Size = new Size(140, 27);
            dtpDebut.TabIndex = 3;
            // 
            // lblRenouvellement
            // 
            lblRenouvellement.AutoSize = true;
            lblRenouvellement.Location = new Point(275, 62);
            lblRenouvellement.Name = "lblRenouvellement";
            lblRenouvellement.Size = new Size(180, 20);
            lblRenouvellement.TabIndex = 4;
            lblRenouvellement.Text = "Prochain renouvellement :";
            // 
            // dtpRenouvellement
            // 
            dtpRenouvellement.Format = DateTimePickerFormat.Short;
            dtpRenouvellement.Location = new Point(455, 59);
            dtpRenouvellement.Name = "dtpRenouvellement";
            dtpRenouvellement.Size = new Size(140, 27);
            dtpRenouvellement.TabIndex = 4;
            // 
            // lblStatut
            // 
            lblStatut.AutoSize = true;
            lblStatut.Location = new Point(20, 102);
            lblStatut.Name = "lblStatut";
            lblStatut.Size = new Size(55, 20);
            lblStatut.TabIndex = 5;
            lblStatut.Text = "Statut :";
            // 
            // cmbStatut
            // 
            cmbStatut.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatut.FormattingEnabled = true;
            cmbStatut.Items.AddRange(new object[] { "Actif", "Résilié", "En pause" });
            cmbStatut.Location = new Point(100, 99);
            cmbStatut.Name = "cmbStatut";
            cmbStatut.Size = new Size(150, 28);
            cmbStatut.TabIndex = 5;
            // 
            // lblCategorie
            // 
            lblCategorie.AutoSize = true;
            lblCategorie.Location = new Point(275, 102);
            lblCategorie.Name = "lblCategorie";
            lblCategorie.Size = new Size(81, 20);
            lblCategorie.TabIndex = 6;
            lblCategorie.Text = "Catégorie :";
            // 
            // cmbCategorie
            // 
            cmbCategorie.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategorie.FormattingEnabled = true;
            cmbCategorie.Location = new Point(365, 99);
            cmbCategorie.Name = "cmbCategorie";
            cmbCategorie.Size = new Size(200, 28);
            cmbCategorie.TabIndex = 6;
            // 
            // btnAjouterAbo
            // 
            btnAjouterAbo.Location = new Point(20, 142);
            btnAjouterAbo.Name = "btnAjouterAbo";
            btnAjouterAbo.Size = new Size(120, 30);
            btnAjouterAbo.TabIndex = 7;
            btnAjouterAbo.Text = "Ajouter";
            btnAjouterAbo.UseVisualStyleBackColor = true;
            // 
            // btnModifierAbo
            // 
            btnModifierAbo.Location = new Point(155, 142);
            btnModifierAbo.Name = "btnModifierAbo";
            btnModifierAbo.Size = new Size(120, 30);
            btnModifierAbo.TabIndex = 8;
            btnModifierAbo.Text = "Modifier";
            btnModifierAbo.UseVisualStyleBackColor = true;
            // 
            // btnSupprimerAbo
            // 
            btnSupprimerAbo.Location = new Point(290, 142);
            btnSupprimerAbo.Name = "btnSupprimerAbo";
            btnSupprimerAbo.Size = new Size(120, 30);
            btnSupprimerAbo.TabIndex = 9;
            btnSupprimerAbo.Text = "Supprimer";
            btnSupprimerAbo.UseVisualStyleBackColor = true;
            // 
            // dgvAbonnements
            // 
            dgvAbonnements.AllowUserToAddRows = false;
            dgvAbonnements.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAbonnements.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAbonnements.Location = new Point(20, 185);
            dgvAbonnements.Name = "dgvAbonnements";
            dgvAbonnements.ReadOnly = true;
            dgvAbonnements.RowHeadersWidth = 51;
            dgvAbonnements.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAbonnements.Size = new Size(870, 320);
            dgvAbonnements.TabIndex = 10;
            // 
            // tabDashboard
            // 
            tabDashboard.Controls.Add(dgvProchainsRenouvellements);
            tabDashboard.Controls.Add(lblTotalPaye);
            tabDashboard.Controls.Add(lblBudgetMensuel);
            tabDashboard.Controls.Add(lblTotalActifs);
            tabDashboard.Location = new Point(4, 29);
            tabDashboard.Name = "tabDashboard";
            tabDashboard.Size = new Size(912, 527);
            tabDashboard.TabIndex = 2;
            tabDashboard.Text = "Tableau de bord";
            tabDashboard.UseVisualStyleBackColor = true;
            // 
            // lblTotalActifs
            // 
            lblTotalActifs.AutoSize = true;
            lblTotalActifs.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalActifs.Location = new Point(262, 131);
            lblTotalActifs.Name = "lblTotalActifs";
            lblTotalActifs.Size = new Size(230, 28);
            lblTotalActifs.TabIndex = 6;
            lblTotalActifs.Text = "Abonnements actifs : 0";
            // 
            // lblBudgetMensuel
            // 
            lblBudgetMensuel.AutoSize = true;
            lblBudgetMensuel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBudgetMensuel.Location = new Point(243, 249);
            lblBudgetMensuel.Name = "lblBudgetMensuel";
            lblBudgetMensuel.Size = new Size(427, 28);
            lblBudgetMensuel.TabIndex = 7;
            lblBudgetMensuel.Text = "Coût total des abonnements actifs : 0,00 DT";
            // 
            // lblTotalPaye
            // 
            lblTotalPaye.AutoSize = true;
            lblTotalPaye.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalPaye.Location = new Point(262, 195);
            lblTotalPaye.Name = "lblTotalPaye";
            lblTotalPaye.Size = new Size(354, 28);
            lblTotalPaye.TabIndex = 8;
            lblTotalPaye.Text = "Total des paiements réglés : 0,00 DT";
            // 
            // dgvProchainsRenouvellements
            // 
            dgvProchainsRenouvellements.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProchainsRenouvellements.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProchainsRenouvellements.Location = new Point(298, 299);
            dgvProchainsRenouvellements.Name = "dgvProchainsRenouvellements";
            dgvProchainsRenouvellements.ReadOnly = true;
            dgvProchainsRenouvellements.RowHeadersWidth = 51;
            dgvProchainsRenouvellements.Size = new Size(300, 188);
            dgvProchainsRenouvellements.TabIndex = 9;
            // 
            // tabPaiements
            // 
            tabPaiements.Controls.Add(dgvPaiements);
            tabPaiements.Controls.Add(btnSupprimerPaiement);
            tabPaiements.Controls.Add(btnModifierPaiement);
            tabPaiements.Controls.Add(btnAjouterPaiement);
            tabPaiements.Controls.Add(chkEstPaye);
            tabPaiements.Controls.Add(numMontantPaye);
            tabPaiements.Controls.Add(dtpDatePaiement);
            tabPaiements.Controls.Add(cmbAbonnementPaiement);
            tabPaiements.Location = new Point(4, 29);
            tabPaiements.Name = "tabPaiements";
            tabPaiements.Size = new Size(912, 527);
            tabPaiements.TabIndex = 3;
            tabPaiements.Text = "Gestion des Paiements";
            tabPaiements.UseVisualStyleBackColor = true;
            // 
            // cmbAbonnementPaiement
            // 
            cmbAbonnementPaiement.FormattingEnabled = true;
            cmbAbonnementPaiement.Location = new Point(407, 142);
            cmbAbonnementPaiement.Name = "cmbAbonnementPaiement";
            cmbAbonnementPaiement.Size = new Size(151, 28);
            cmbAbonnementPaiement.TabIndex = 0;
            // 
            // dtpDatePaiement
            // 
            dtpDatePaiement.Location = new Point(373, 282);
            dtpDatePaiement.Name = "dtpDatePaiement";
            dtpDatePaiement.Size = new Size(250, 27);
            dtpDatePaiement.TabIndex = 1;
            // 
            // numMontantPaye
            // 
            numMontantPaye.DecimalPlaces = 3;
            numMontantPaye.Location = new Point(451, 76);
            numMontantPaye.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numMontantPaye.Name = "numMontantPaye";
            numMontantPaye.Size = new Size(150, 27);
            numMontantPaye.TabIndex = 2;
            // 
            // chkEstPaye
            // 
            chkEstPaye.AutoSize = true;
            chkEstPaye.Location = new Point(418, 224);
            chkEstPaye.Name = "chkEstPaye";
            chkEstPaye.Size = new Size(61, 24);
            chkEstPaye.TabIndex = 3;
            chkEstPaye.Text = "Payé";
            chkEstPaye.UseVisualStyleBackColor = true;
            // 
            // btnAjouterPaiement
            // 
            btnAjouterPaiement.Location = new Point(304, 105);
            btnAjouterPaiement.Name = "btnAjouterPaiement";
            btnAjouterPaiement.Size = new Size(94, 29);
            btnAjouterPaiement.TabIndex = 4;
            btnAjouterPaiement.Text = "Ajouter";
            btnAjouterPaiement.UseVisualStyleBackColor = true;
            // 
            // btnModifierPaiement
            // 
            btnModifierPaiement.Location = new Point(204, 225);
            btnModifierPaiement.Name = "btnModifierPaiement";
            btnModifierPaiement.Size = new Size(94, 29);
            btnModifierPaiement.TabIndex = 5;
            btnModifierPaiement.Text = "Modifier";
            btnModifierPaiement.UseVisualStyleBackColor = true;
            // 
            // btnSupprimerPaiement
            // 
            btnSupprimerPaiement.Location = new Point(63, 203);
            btnSupprimerPaiement.Name = "btnSupprimerPaiement";
            btnSupprimerPaiement.Size = new Size(94, 29);
            btnSupprimerPaiement.TabIndex = 6;
            btnSupprimerPaiement.Text = "Supprimer";
            btnSupprimerPaiement.UseVisualStyleBackColor = true;
            // 
            // dgvPaiements
            // 
            dgvPaiements.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPaiements.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPaiements.Location = new Point(167, 331);
            dgvPaiements.Name = "dgvPaiements";
            dgvPaiements.ReadOnly = true;
            dgvPaiements.RowHeadersWidth = 51;
            dgvPaiements.Size = new Size(300, 188);
            dgvPaiements.TabIndex = 7;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(920, 560);
            Controls.Add(tabControl1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestion des Abonnements";
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numMontant).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAbonnements).EndInit();
            tabDashboard.ResumeLayout(false);
            tabDashboard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProchainsRenouvellements).EndInit();
            tabPaiements.ResumeLayout(false);
            tabPaiements.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numMontantPaye).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPaiements).EndInit();
            ResumeLayout(false);
        }
        private TabPage tabDashboard;
        private Label lblBudgetMensuel;
        private Label lblTotalActifs;
        private DataGridView dgvProchainsRenouvellements;
        private Label lblTotalPaye;
        private TabPage tabPaiements;
        private ComboBox cmbAbonnementPaiement;
        private Button btnSupprimerPaiement;
        private Button btnModifierPaiement;
        private Button btnAjouterPaiement;
        private CheckBox chkEstPaye;
        private NumericUpDown numMontantPaye;
        private DateTimePicker dtpDatePaiement;
        private DataGridView dgvPaiements;
    }
}
