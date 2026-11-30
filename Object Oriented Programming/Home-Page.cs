using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Object_Oriented_Programming
{
    public partial class Form3 : Form
    {
        private readonly HomePageSessionRepository _sessionRepository;
        private readonly RentalPriceSorter _priceSorter;
        private readonly UnitRepository _unitRepository;
        private readonly List<RentalUnitBase> _units;

        public Form3()
        {
            InitializeComponent();
            _sessionRepository = new HomePageSessionRepository();
            _priceSorter = new RentalPriceSorter();
            _unitRepository = new UnitRepository();
            _units = new List<RentalUnitBase>();

            cmbSortPrice.SelectedIndex = 0;
            cmbSortPrice.SelectedIndexChanged += cmbSortPrice_SelectedIndexChanged;
            btnAddUnit.Click += btnAddUnit_Click;
            btnTransactionHistory.Click += btnTransactionHistory_Click;
            this.VisibleChanged += Form3_VisibleChanged;

            ReloadUnitsFromDatabase();
        }

        private void Form3_VisibleChanged(object? sender, EventArgs e)
        {
            if (this.Visible)
            {
                ReloadUnitsFromDatabase();
            }
        }

        public void RemoveReservedUnit(int unitId, string unitName, string location)
        {
            _units.RemoveAll(u =>
                (unitId > 0 && u.UnitId == unitId) ||
                (string.Equals(u.UnitName, unitName, StringComparison.OrdinalIgnoreCase) &&
                 string.Equals(u.Location, location, StringComparison.OrdinalIgnoreCase)));

            RenderUnitsList();
        }

        private void ReloadUnitsFromDatabase()
        {
            _units.Clear();

            try
            {
                _units.AddRange(_unitRepository.GetAvailableUnits());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load rental units from tbl_Units: " + ex.Message,
                    "Database Notice",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            RenderUnitsList();
        }

        private void cmbSortPrice_SelectedIndexChanged(object? sender, EventArgs e)
        {
            RenderUnitsList();
        }

        private PriceSortOption GetSelectedSortOption()
        {
            return cmbSortPrice.SelectedIndex switch
            {
                1 => PriceSortOption.LowestToHighest,
                2 => PriceSortOption.HighestToLowest,
                _ => PriceSortOption.Default
            };
        }

        private void RenderUnitsList()
        {
            IReadOnlyList<RentalUnitBase> orderedUnits = _priceSorter.Sort(_units, GetSelectedSortOption());

            flpUnitsList.SuspendLayout();
            flpUnitsList.Controls.Clear();

            foreach (RentalUnitBase unit in orderedUnits)
            {
                flpUnitsList.Controls.Add(CreateHomeUnitCard(unit));
            }

            flpUnitsList.ResumeLayout(true);
            RepositionLowerSections();
        }

        private void RepositionLowerSections()
        {
            int listBottom = flpUnitsList.Top + flpUnitsList.Height;
            int gapAfterList = _units.Count > 0 ? 32 : 24;

            int quickAccessTop = listBottom + gapAfterList;
            lblQuickAccess.Top = quickAccessTop;
            lblAccess.Top = quickAccessTop;

            panel1.Top = quickAccessTop + 55;
            btnLogOut.Top = panel1.Top + panel1.Height + 21;
            pnl1HomePage.Top = btnLogOut.Top + btnLogOut.Height + 24;
        }

        private Panel CreateHomeUnitCard(RentalUnitBase unit)
        {
            bool hasDescription = unit.HasDescription;
            int cardHeight = hasDescription ? 108 : 86;

            Panel card = new Panel
            {
                Size = new Size(1038, cardHeight),
                BackColor = Color.White,
                Margin = new Padding(0, 0, 0, 14),
                Tag = unit
            };

            Label lblName = new Label
            {
                Text = unit.UnitName,
                Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = true,
                Location = new Point(32, 12)
            };

            Label lblLocation = new Label
            {
                Text = unit.GetCategorySummary(),
                Font = new Font("Segoe UI", 9.75F),
                ForeColor = Color.DarkGreen,
                AutoSize = true,
                Location = new Point(32, 39)
            };

            Label lblOwner = new Label
            {
                Text = unit.GetOwnerDisplayText(),
                Font = new Font("Segoe UI", 8.75F, FontStyle.Regular),
                ForeColor = Color.DimGray,
                AutoSize = true,
                Location = new Point(32, 60)
            };

            card.Controls.Add(lblName);
            card.Controls.Add(lblLocation);
            card.Controls.Add(lblOwner);

            if (hasDescription)
            {
                Label lblDescription = new Label
                {
                    Text = unit.GetDescriptionDisplayText(),
                    Font = new Font("Segoe UI", 8.75F, FontStyle.Italic),
                    ForeColor = Color.Gray,
                    AutoSize = true,
                    MaximumSize = new Size(660, 0),
                    Location = new Point(32, 81)
                };

                card.Controls.Add(lblDescription);
            }

            int centerY = (cardHeight - 31) / 2;

            Label lblRent = new Label
            {
                Text = unit.GetPriceBadgeText(),
                Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold),
                ForeColor = Color.DarkGreen,
                AutoSize = true,
                Location = new Point(725, centerY + 4)
            };

            Button btnRent = new Button
            {
                Text = "Rent",
                Size = new Size(106, 31),
                Location = new Point(906, centerY),
                BackColor = Color.DarkGreen,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0),
                UseVisualStyleBackColor = false,
                Cursor = Cursors.Hand
            };
            btnRent.FlatAppearance.BorderSize = 0;
            btnRent.Click += (s, args) =>
            {
                Computation_Page computationForm = new Computation_Page(
                    unit.UnitName,
                    unit.Location,
                    unit.MonthlyRent);

                computationForm.Show();
                this.Hide();
            };

            card.Controls.Add(lblRent);
            card.Controls.Add(btnRent);

            return card;
        }

        private void btnAddUnit_Click(object? sender, EventArgs e)
        {
            using Add_Units addUnitForm = new Add_Units(new AddUnitValidator(), _unitRepository);
            DialogResult result = addUnitForm.ShowDialog(this);

            if (result == DialogResult.OK)
            {
                ReloadUnitsFromDatabase();
            }
        }

        private void btnTransactionHistory_Click(object? sender, EventArgs e)
        {
            using TransactionHistoryForm historyForm = new TransactionHistoryForm();
            historyForm.ShowDialog(this);
        }

        private void btnLogOut_Click_1(object? sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm Log Out",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _sessionRepository.SignOutAndSyncRecords();
                UserSessionContext.SignOut();

                Form1 loginForm = new Form1();
                loginForm.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to complete log out: " + ex.Message,
                    "Log Out Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}