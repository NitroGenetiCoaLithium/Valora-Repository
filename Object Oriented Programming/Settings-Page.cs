using System;
using System.Drawing;
using System.Windows.Forms;

namespace Object_Oriented_Programming
{
    public partial class Setting : Form
    {
        // REMEMBER THE SELECTED THEME
        public static bool IsDarkMode = false;

        public Setting()
        {
            InitializeComponent();

            // CONNECT RADIO BUTTON EVENTS
            rdoLightMode.CheckedChanged += rdoLightMode_CheckedChanged;
            rdoDarkMode.CheckedChanged += rdoDarkMode_CheckedChanged;

            // CONNECT LOG OUT BUTTON
            btnLogOut.Click += btnLogOut_Click;

            // DISPLAY PREVIOUSLY SELECTED THEME
            rdoLightMode.Checked = !IsDarkMode;
            rdoDarkMode.Checked = IsDarkMode;

            // APPLY CURRENT THEME
            ApplyTheme(this);
            ApplyThemeToAllForms();
        }

        // LIGHT MODE
        private void rdoLightMode_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoLightMode.Checked)
            {
                IsDarkMode = false;
                ApplyThemeToAllForms();
            }
        }

        // DARK MODE
        private void rdoDarkMode_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoDarkMode.Checked)
            {
                IsDarkMode = true;
                ApplyThemeToAllForms();
            }
        }

        // APPLY THEME TO ALL OPEN FORMS
        public static void ApplyThemeToAllForms()
        {
            foreach (Form form in Application.OpenForms)
            {
                ApplyTheme(form);
                form.Refresh();
            }
        }

        // APPLY COLORS TO CONTROLS
        private static void ApplyTheme(Control parent)
        {
            Color formColor;
            Color panelColor;
            Color textColor;
            Color buttonColor;
            Color textBoxColor;
            Color controlColor;

            if (IsDarkMode)
            {
                // SOFT FOREST GREEN DARK MODE
                formColor = ColorTranslator.FromHtml("#263D32");
                panelColor = ColorTranslator.FromHtml("#354F41");
                textColor = ColorTranslator.FromHtml("#F7F5ED");
                buttonColor = ColorTranslator.FromHtml("#496755");
                textBoxColor = ColorTranslator.FromHtml("#405B4B");
                controlColor = ColorTranslator.FromHtml("#354F41");
            }
            else
            {
                // ORIGINAL LIGHT MODE
                formColor = Color.White;
                panelColor = ColorTranslator.FromHtml("#F0F0F0");
                textColor = ColorTranslator.FromHtml("#006400");
                buttonColor = ColorTranslator.FromHtml("#006400");
                textBoxColor = Color.White;
                controlColor = ColorTranslator.FromHtml("#F0F0F0");
            }

            // FORM BACKGROUND
            if (parent is Form)
            {
                parent.BackColor = formColor;
            }

            // PANELS
            else if (parent is Panel)
            {
                parent.BackColor = panelColor;
                parent.ForeColor = textColor;
            }

            // GROUP BOX
            else if (parent is GroupBox)
            {
                parent.BackColor = panelColor;
                parent.ForeColor = textColor;
            }

            // LABELS
            else if (parent is Label)
            {
                parent.ForeColor = textColor;
            }

            // BUTTONS
            else if (parent is Button)
            {
                parent.BackColor = buttonColor;
                parent.ForeColor = Color.White;
            }

            // TEXTBOXES
            else if (parent is TextBox || parent is RichTextBox)
            {
                parent.BackColor = textBoxColor;
                parent.ForeColor = textColor;
            }

            // RADIO BUTTONS
            else if (parent is RadioButton)
            {
                parent.ForeColor = textColor;
            }

            // CHECKBOXES
            else if (parent is CheckBox)
            {
                parent.ForeColor = textColor;
            }

            // OTHER CONTROLS
            else
            {
                parent.BackColor = controlColor;
                parent.ForeColor = textColor;
            }

            // APPLY TO CHILD CONTROLS
            foreach (Control child in parent.Controls)
            {
                ApplyTheme(child);
            }
        }

        // HOME ICON
        private void pctHomeIcon_Click(object sender, EventArgs e)
        {
            Form3 homeForm =
                Application.OpenForms["Form3"] as Form3;

            if (homeForm != null)
            {
                ApplyThemeToAllForms();

                homeForm.Show();
                homeForm.BringToFront();

                this.Close();
            }
        }

        // LOG OUT BUTTON
        private void btnLogOut_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm Log Out",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                DatabaseInitializer.LogoutUser();
                RecordHistoryRepository.SyncActiveStatusWithLogInfos();

                // FIND LOGIN FORM
                Form1 loginForm =
                    Application.OpenForms["Form1"] as Form1;

                // CREATE LOGIN FORM IF IT DOES NOT EXIST
                if (loginForm == null)
                {
                    loginForm = new Form1();
                }

                // SHOW LOGIN PAGE
                loginForm.Show();
                loginForm.BringToFront();

                // APPLY CURRENT THEME
                ApplyThemeToAllForms();

                // HIDE HOME FORM
                Form3 homeForm =
                    Application.OpenForms["Form3"] as Form3;

                if (homeForm != null)
                {
                    homeForm.Hide();
                }

                // CLOSE SETTINGS
                this.Close();
            }
        }

        private void btnEditProfile_Click(object sender, EventArgs e)
        {
            Edit_Profile_Page editProfilePage =
                new Edit_Profile_Page();

            editProfilePage.Show();
            this.Hide();
        }
    }
}