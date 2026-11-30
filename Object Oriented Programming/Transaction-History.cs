using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Security.Policy;
using System.Windows.Forms;

namespace Object_Oriented_Programming
{
    public sealed class TransactionHistoryForm : Form
    {
        private readonly DataGridView _gridHistory;
        private readonly Button _btnClose;

        public TransactionHistoryForm()
        {
            Text = $"Transaction History ({UserSessionContext.CurrentUsername})";
            ClientSize = new Size(820, 440);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;

            Label lblTitle = new Label
            {
                Text = $"Transaction History — {UserSessionContext.CurrentUsername}",
                Font = new Font("Georgia", 18F, FontStyle.Regular, GraphicsUnit.Point, 0),
                ForeColor = Color.DarkGreen,
                AutoSize = true,
                Location = new Point(24, 18)
            };

            _gridHistory = new DataGridView
            {
                Location = new Point(24, 68),
                Size = new Size(772, 305),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            _gridHistory.Columns.Add("UnitName", "Unit Name");
            _gridHistory.Columns.Add("Location", "Location");
            _gridHistory.Columns.Add("MonthlyRent", "Monthly Rent");
            _gridHistory.Columns.Add("TotalAmount", "Reserved Total");
            _gridHistory.Columns.Add("Status", "Status");
            _gridHistory.Columns.Add("ReservedAt", "Date Reserved");

            _btnClose = new Button
            {
                Text = "Close",
                Size = new Size(120, 34),
                Location = new Point(676, 386),
                BackColor = Color.DarkGreen,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold)
            };
            _btnClose.Click += (s, e) => Close();

            Controls.Add(lblTitle);
            Controls.Add(_gridHistory);
            Controls.Add(_btnClose);

            LoadTransactions();
        }

        private void LoadTransactions()
        {
            _gridHistory.Rows.Clear();
            IReadOnlyList<RentalTransactionRecord> rows = TransactionHistoryService.GetTransactionsForCurrentUser();

            foreach (RentalTransactionRecord item in rows)
            {
                _gridHistory.Rows.Add(
                    item.UnitName,
                    item.Location,
                    $"₱{item.MonthlyRent.ToString("N1", CultureInfo.InvariantCulture)}",
                    $"₱{item.TotalAmount.ToString("N2", CultureInfo.InvariantCulture)}",
                    item.Status,
                    item.ReservedAt.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture));
            }
        }
    }
}
