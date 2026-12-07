using gestion_abonnements.Models;
using Microsoft.EntityFrameworkCore;

namespace gestion_abonnements
{
    public partial class Form1 : Form
    {
        private int _selectedCatId = 0;
        private int _selectedAboId = 0;
        private int _selectedPaiementId = 0;

        public Form1()
        {
            InitializeComponent();
            StyliserInterface();
            this.Load += Form1_Load;

            // Événements Catégories
            btnAjouterCat.Click += BtnAjouterCat_Click;
            btnModifierCat.Click += BtnModifierCat_Click;
            btnSupprimerCat.Click += BtnSupprimerCat_Click;
            dgvCategories.CellClick += DgvCategories_CellClick;

            // Événements Abonnements
            btnAjouterAbo.Click += BtnAjouterAbo_Click;
            btnModifierAbo.Click += BtnModifierAbo_Click;
            btnSupprimerAbo.Click += BtnSupprimerAbo_Click;
            dgvAbonnements.CellClick += DgvAbonnements_CellClick;

            // Événements Paiements
            btnAjouterPaiement.Click += BtnAjouterPaiement_Click;
            btnModifierPaiement.Click += BtnModifierPaiement_Click;
            btnSupprimerPaiement.Click += BtnSupprimerPaiement_Click;
            dgvPaiements.CellClick += DgvPaiements_CellClick;
            cmbAbonnementPaiement.SelectedIndexChanged += CmbAbonnementPaiement_SelectedIndexChanged;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            using (var db = new AppDbContext())
            {
                db.Database.EnsureCreated();
            }

            ChargerCategories();
            ChargerAbonnements();
            ChargerPaiements();
            ActualiserDashboard();
        }

        // ==================== TABLEAU DE BORD ====================

        private void ActualiserDashboard()
        {
            using var db = new AppDbContext();
            var actifs = db.Abonnements.Where(a => a.Statut == "Actif").ToList();
            int nbActifs = actifs.Count;
            decimal budgetMensuel = actifs.Sum(a => a.Montant);
            decimal totalPaye = db.Paiements.Where(p => p.EstPaye).Sum(p => p.MontantPaye);

            lblTotalActifs.Text = $"Abonnements actifs\n{nbActifs}";
            lblBudgetMensuel.Text = $"Coût total actif\n{budgetMensuel:N2} DT";
            lblTotalPaye.Text = $"Total réglé\n{totalPaye:N2} DT";

            dgvProchainsRenouvellements.DataSource = db.Abonnements
                .Include(a => a.Categorie)
                .Where(a => a.Statut == "Actif")
                .OrderBy(a => a.DateProchainRenouvellement)
                .Select(a => new
                {
                    Service = a.NomService,
                    Categorie = a.Categorie != null ? a.Categorie.Nom : "",
                    Montant = a.Montant,
                    ProchainRenouvellement = a.DateProchainRenouvellement.ToShortDateString()
                })
                .ToList();
        }

        // ==================== GESTION DES CATÉGORIES ====================

        private void ChargerCategories()
        {
            using var db = new AppDbContext();
            dgvCategories.DataSource = db.Categories
                          .Select(c => new { c.Id, c.Nom })
                          .ToList();

            cmbCategorie.DataSource = db.Categories.ToList();
            cmbCategorie.DisplayMember = "Nom";
            cmbCategorie.ValueMember = "Id";
        }

        private void DgvCategories_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                _selectedCatId = Convert.ToInt32(dgvCategories.Rows[e.RowIndex].Cells["Id"].Value);
                txtNomCategorie.Text = dgvCategories.Rows[e.RowIndex].Cells["Nom"].Value?.ToString();
            }
        }

        private void BtnAjouterCat_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNomCategorie.Text))
            {
                MessageBox.Show("Veuillez saisir un nom de catégorie.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var db = new AppDbContext();
            db.Categories.Add(new Categorie { Nom = txtNomCategorie.Text.Trim() });
            db.SaveChanges();

            txtNomCategorie.Clear();
            ChargerCategories();
        }

        private void BtnModifierCat_Click(object? sender, EventArgs e)
        {
            if (_selectedCatId == 0 || string.IsNullOrWhiteSpace(txtNomCategorie.Text))
            {
                MessageBox.Show("Veuillez sélectionner une catégorie valide.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var db = new AppDbContext();
            var cat = db.Categories.Find(_selectedCatId);
            if (cat != null)
            {
                cat.Nom = txtNomCategorie.Text.Trim();
                db.SaveChanges();
            }

            _selectedCatId = 0;
            txtNomCategorie.Clear();
            ChargerCategories();
            ChargerAbonnements();
            ActualiserDashboard();
        }

        private void BtnSupprimerCat_Click(object? sender, EventArgs e)
        {
            if (_selectedCatId == 0)
            {
                MessageBox.Show("Veuillez sélectionner une catégorie à supprimer.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var db = new AppDbContext();
                var cat = db.Categories.Find(_selectedCatId);
                if (cat != null)
                {
                    db.Categories.Remove(cat);
                    db.SaveChanges();
                }

                _selectedCatId = 0;
                txtNomCategorie.Clear();
                ChargerCategories();
                ChargerAbonnements();
                ActualiserDashboard();
            }
            catch
            {
                MessageBox.Show("Impossible de supprimer cette catégorie car elle est associée à des abonnements.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== GESTION DES ABONNEMENTS ====================

        private void ChargerAbonnements()
        {
            using var db = new AppDbContext();
            dgvAbonnements.DataSource = db.Abonnements
                          .Include(a => a.Categorie)
                          .Select(a => new
                          {
                              a.Id,
                              a.NomService,
                              a.Montant,
                              a.Periodicite,
                              a.DateDebut,
                              a.DateProchainRenouvellement,
                              a.Statut,
                              Categorie = a.Categorie != null ? a.Categorie.Nom : "",
                              a.CategorieId
                          })
                          .ToList();

            if (dgvAbonnements.Columns["CategorieId"] != null)
                dgvAbonnements.Columns["CategorieId"].Visible = false;

            cmbAbonnementPaiement.DataSource = db.Abonnements.ToList();
            cmbAbonnementPaiement.DisplayMember = "NomService";
            cmbAbonnementPaiement.ValueMember = "Id";
        }

        private void DgvAbonnements_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvAbonnements.Rows[e.RowIndex];
                _selectedAboId = Convert.ToInt32(row.Cells["Id"].Value);
                txtNomService.Text = row.Cells["NomService"].Value?.ToString();
                numMontant.Value = Convert.ToDecimal(row.Cells["Montant"].Value);
                cmbPeriodicite.Text = row.Cells["Periodicite"].Value?.ToString();
                dtpDebut.Value = Convert.ToDateTime(row.Cells["DateDebut"].Value);
                dtpRenouvellement.Value = Convert.ToDateTime(row.Cells["DateProchainRenouvellement"].Value);
                cmbStatut.Text = row.Cells["Statut"].Value?.ToString();
                cmbCategorie.SelectedValue = Convert.ToInt32(row.Cells["CategorieId"].Value);
            }
        }

        private void BtnAjouterAbo_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNomService.Text) || cmbCategorie.SelectedValue == null)
            {
                MessageBox.Show("Veuillez remplir le nom du service et choisir une catégorie.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var db = new AppDbContext();
            db.Abonnements.Add(new Abonnement
            {
                NomService = txtNomService.Text.Trim(),
                Montant = numMontant.Value,
                Periodicite = cmbPeriodicite.Text,
                DateDebut = dtpDebut.Value,
                DateProchainRenouvellement = dtpRenouvellement.Value,
                Statut = cmbStatut.Text,
                CategorieId = (int)cmbCategorie.SelectedValue
            });

            db.SaveChanges();
            ChargerAbonnements();
            ActualiserDashboard();
        }

        private void BtnModifierAbo_Click(object? sender, EventArgs e)
        {
            if (_selectedAboId == 0 || cmbCategorie.SelectedValue == null)
            {
                MessageBox.Show("Veuillez sélectionner un abonnement à modifier.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var db = new AppDbContext();
            var abo = db.Abonnements.Find(_selectedAboId);
            if (abo != null)
            {
                abo.NomService = txtNomService.Text.Trim();
                abo.Montant = numMontant.Value;
                abo.Periodicite = cmbPeriodicite.Text;
                abo.DateDebut = dtpDebut.Value;
                abo.DateProchainRenouvellement = dtpRenouvellement.Value;
                abo.Statut = cmbStatut.Text;
                abo.CategorieId = (int)cmbCategorie.SelectedValue;
                db.SaveChanges();
            }

            _selectedAboId = 0;
            ChargerAbonnements();
            ChargerPaiements();
            ActualiserDashboard();
        }

        private void BtnSupprimerAbo_Click(object? sender, EventArgs e)
        {
            if (_selectedAboId == 0)
            {
                MessageBox.Show("Veuillez sélectionner un abonnement à supprimer.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var db = new AppDbContext();
            var abo = db.Abonnements.Find(_selectedAboId);
            if (abo != null)
            {
                db.Abonnements.Remove(abo);
                db.SaveChanges();
            }

            _selectedAboId = 0;
            ChargerAbonnements();
            ChargerPaiements();
            ActualiserDashboard();
        }

        // ==================== GESTION DES PAIEMENTS ====================

        private void ChargerPaiements()
        {
            using var db = new AppDbContext();
            dgvPaiements.DataSource = db.Paiements
                          .Include(p => p.Abonnement)
                          .Select(p => new
                          {
                              p.Id,
                              Abonnement = p.Abonnement != null ? p.Abonnement.NomService : "",
                              p.AbonnementId,
                              p.DatePaiement,
                              p.MontantPaye,
                              Statut = p.EstPaye ? "Payé" : "En attente",
                              p.EstPaye
                          })
                          .ToList();

            if (dgvPaiements.Columns["AbonnementId"] != null)
                dgvPaiements.Columns["AbonnementId"].Visible = false;
            if (dgvPaiements.Columns["EstPaye"] != null)
                dgvPaiements.Columns["EstPaye"].Visible = false;
        }

        private void CmbAbonnementPaiement_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbAbonnementPaiement.SelectedItem is Abonnement abo)
            {
                numMontantPaye.Value = abo.Montant;
            }
        }

        private void DgvPaiements_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvPaiements.Rows[e.RowIndex];
                _selectedPaiementId = Convert.ToInt32(row.Cells["Id"].Value);
                cmbAbonnementPaiement.SelectedValue = Convert.ToInt32(row.Cells["AbonnementId"].Value);
                dtpDatePaiement.Value = Convert.ToDateTime(row.Cells["DatePaiement"].Value);
                numMontantPaye.Value = Convert.ToDecimal(row.Cells["MontantPaye"].Value);
                chkEstPaye.Checked = Convert.ToBoolean(row.Cells["EstPaye"].Value);
            }
        }

        private void BtnAjouterPaiement_Click(object? sender, EventArgs e)
        {
            if (cmbAbonnementPaiement.SelectedValue == null)
            {
                MessageBox.Show("Veuillez sélectionner un abonnement.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var db = new AppDbContext();
            db.Paiements.Add(new Paiement
            {
                AbonnementId = (int)cmbAbonnementPaiement.SelectedValue,
                DatePaiement = dtpDatePaiement.Value,
                MontantPaye = numMontantPaye.Value,
                EstPaye = chkEstPaye.Checked
            });

            db.SaveChanges();
            ChargerPaiements();
            ActualiserDashboard();
        }

        private void BtnModifierPaiement_Click(object? sender, EventArgs e)
        {
            if (_selectedPaiementId == 0 || cmbAbonnementPaiement.SelectedValue == null)
            {
                MessageBox.Show("Veuillez sélectionner un paiement à modifier.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var db = new AppDbContext();
            var paiement = db.Paiements.Find(_selectedPaiementId);
            if (paiement != null)
            {
                paiement.AbonnementId = (int)cmbAbonnementPaiement.SelectedValue;
                paiement.DatePaiement = dtpDatePaiement.Value;
                paiement.MontantPaye = numMontantPaye.Value;
                paiement.EstPaye = chkEstPaye.Checked;
                db.SaveChanges();
            }

            _selectedPaiementId = 0;
            ChargerPaiements();
            ActualiserDashboard();
        }

        private void BtnSupprimerPaiement_Click(object? sender, EventArgs e)
        {
            if (_selectedPaiementId == 0)
            {
                MessageBox.Show("Veuillez sélectionner un paiement à supprimer.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var db = new AppDbContext();
            var paiement = db.Paiements.Find(_selectedPaiementId);
            if (paiement != null)
            {
                db.Paiements.Remove(paiement);
                db.SaveChanges();
            }

            _selectedPaiementId = 0;
            ChargerPaiements();
            ActualiserDashboard();
        }

        // ==================== MISE EN PAGE ET DESIGN ====================

        private void StyliserInterface()
        {
            this.Size = new Size(980, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.BackColor = Color.FromArgb(245, 247, 250);

            // 1. Onglet Tableau de bord
            tabDashboard.BackColor = Color.FromArgb(245, 247, 250);

            var lblTitreDash = new Label
            {
                Text = "Vue d'ensemble des abonnements",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(25, 20),
                AutoSize = true
            };
            tabDashboard.Controls.Add(lblTitreDash);

            ConfigurerCarteKPI(lblTotalActifs, new Point(25, 65), Color.FromArgb(37, 99, 235));
            ConfigurerCarteKPI(lblBudgetMensuel, new Point(335, 65), Color.FromArgb(16, 185, 129));
            ConfigurerCarteKPI(lblTotalPaye, new Point(645, 65), Color.FromArgb(245, 158, 11));

            var lblSousTitreDash = new Label
            {
                Text = "Prochains renouvellements (Abonnements actifs)",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85),
                Location = new Point(25, 165),
                AutoSize = true
            };
            tabDashboard.Controls.Add(lblSousTitreDash);

            dgvProchainsRenouvellements.Location = new Point(25, 198);
            dgvProchainsRenouvellements.Size = new Size(905, 310);
            StyliserDataGridView(dgvProchainsRenouvellements);

            // 2. Onglet Paiements
            tabPaiements.BackColor = Color.FromArgb(245, 247, 250);

            tabPaiements.Controls.Add(new Label { Text = "Abonnement :", Location = new Point(25, 25), AutoSize = true, ForeColor = Color.FromArgb(51, 65, 85) });
            tabPaiements.Controls.Add(new Label { Text = "Montant payé (DT) :", Location = new Point(310, 25), AutoSize = true, ForeColor = Color.FromArgb(51, 65, 85) });
            tabPaiements.Controls.Add(new Label { Text = "Date de paiement :", Location = new Point(510, 25), AutoSize = true, ForeColor = Color.FromArgb(51, 65, 85) });

            cmbAbonnementPaiement.Location = new Point(25, 50);
            cmbAbonnementPaiement.Size = new Size(255, 28);
            cmbAbonnementPaiement.DropDownStyle = ComboBoxStyle.DropDownList;

            numMontantPaye.Location = new Point(310, 50);
            numMontantPaye.Size = new Size(170, 28);

            dtpDatePaiement.Location = new Point(510, 50);
            dtpDatePaiement.Size = new Size(240, 28);

            chkEstPaye.Location = new Point(780, 53);
            chkEstPaye.AutoSize = true;
            chkEstPaye.Text = "Paiement réglé";

            btnAjouterPaiement.Location = new Point(25, 98);
            StyliserBouton(btnAjouterPaiement, Color.FromArgb(16, 185, 129));

            btnModifierPaiement.Location = new Point(155, 98);
            StyliserBouton(btnModifierPaiement, Color.FromArgb(37, 99, 235));

            btnSupprimerPaiement.Location = new Point(285, 98);
            StyliserBouton(btnSupprimerPaiement, Color.FromArgb(239, 68, 68));

            dgvPaiements.Location = new Point(25, 150);
            dgvPaiements.Size = new Size(905, 355);
            StyliserDataGridView(dgvPaiements);

            // 3. Harmonisation des tableaux Catégories et Abonnements
            StyliserDataGridView(dgvCategories);
            StyliserDataGridView(dgvAbonnements);
        }

        private void ConfigurerCarteKPI(Label lbl, Point position, Color couleurAccent)
        {
            lbl.Location = position;
            lbl.AutoSize = false;
            lbl.Size = new Size(285, 80);
            lbl.BackColor = Color.White;
            lbl.ForeColor = couleurAccent;
            lbl.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lbl.TextAlign = ContentAlignment.MiddleCenter;
            lbl.BorderStyle = BorderStyle.FixedSingle;
        }

        private void StyliserBouton(Button btn, Color couleurFond)
        {
            btn.Size = new Size(115, 34);
            btn.BackColor = couleurFond;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }

        private void StyliserDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AllowUserToAddRows = false;
            dgv.ReadOnly = true;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 35;
            dgv.RowTemplate.Height = 30;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        }

        // Méthodes vides conservées pour le Designer
        private void txtNomCategorie_TextChanged(object sender, EventArgs e) { }
        private void tabPage2_Click(object sender, EventArgs e) { }
        private void btnAjouterAbo_Click_1(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void tabDashboard_Click(object sender, EventArgs e) { }
    }
}