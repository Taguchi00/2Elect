using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ty1
{
    public partial class Form1 : Form
    {
        // MySQL connection string
        string connectionString = "server=localhost;database=schol_db;uid=root;pwd=;";

        private int editId = -1; // stores the ID if editing

        // Default constructor (for new applications)
        public Form1()
        {
            InitializeComponent();
            AttachEvents();
        }

        // Constructor for editing existing record
        public Form1(int id)
        {
            InitializeComponent();
            editId = id;

            AttachEvents();
            LoadDataForEdit(id);
        }

        private void AttachEvents()
        {
            // Enter-to-next-control
            txtFullName.KeyDown += MoveToNextControl;
            txtAge.KeyDown += MoveToNextControl;
            cmbGender.KeyDown += MoveToNextControl;
            txtAddress.KeyDown += MoveToNextControl;
            txtContact.KeyDown += MoveToNextControl;
            txtSchool.KeyDown += MoveToNextControl;
            cmbYearLevel.KeyDown += MoveToNextControl;
            cmbCourse.KeyDown += MoveToNextControl;
            txtGWA.KeyDown += MoveToNextControl;

            // Input restrictions
            txtAge.KeyPress += txtAge_KeyPress;
            txtContact.KeyPress += txtContact_KeyPress;
            txtGWA.KeyPress += txtGWA_KeyPress;
            txtGWA.Leave += txtGWA_Leave;
        }

        // Move to next field on Enter
        private void MoveToNextControl(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Control current = (Control)sender;

                if (current == txtGWA)
                {
                    SubmitApplication();
                }
                else
                {
                    this.SelectNextControl(current, true, true, true, true);
                }

                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        // Age: digits only, max 2 chars
        private void txtAge_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;

            if (char.IsDigit(e.KeyChar) && (sender as TextBox).Text.Length >= 2)
                e.Handled = true;
        }

        // Contact: numbers only, must start with 09, max 11 digits
        private void txtContact_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb = sender as TextBox;

            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                return;
            }

            if (char.IsDigit(e.KeyChar))
            {
                if (tb.Text.Length >= 11)
                {
                    e.Handled = true;
                    return;
                }

                if (tb.Text.Length == 0 && e.KeyChar != '0')
                {
                    e.Handled = true;
                    return;
                }

                if (tb.Text.Length == 1 && e.KeyChar != '9')
                {
                    e.Handled = true;
                    return;
                }
            }
        }

        // GWA: only numbers + 1 decimal point
        private void txtGWA_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            if (e.KeyChar == '.' && (sender as TextBox).Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        // GWA: auto-format to 2 decimal places on leave
        private void txtGWA_Leave(object sender, EventArgs e)
        {
            if (double.TryParse(txtGWA.Text, out double gwa))
            {
                txtGWA.Text = gwa.ToString("0.00");
            }
        }

        // Load record for editing
        private void LoadDataForEdit(int id)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM scholarship_applicants WHERE id=@id";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtFullName.Text = reader["full_name"].ToString();
                                txtAge.Text = reader["age"].ToString();
                                cmbGender.Text = reader["gender"].ToString();
                                txtAddress.Text = reader["address"].ToString();
                                txtContact.Text = reader["contact"].ToString();
                                txtSchool.Text = reader["school"].ToString();
                                cmbYearLevel.Text = reader["year_level"].ToString();
                                cmbCourse.Text = reader["course"].ToString();
                                txtGWA.Text = reader["gwa"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data for edit: " + ex.Message);
            }
        }

        // Submit or update application
        private void SubmitApplication()
        {
            string fullName = txtFullName.Text;
            string age = txtAge.Text;
            string gender = cmbGender.Text;
            string address = txtAddress.Text;
            string contact = txtContact.Text;
            string school = txtSchool.Text;
            string yearLevel = cmbYearLevel.Text;
            string course = cmbCourse.Text;
            string gwaText = txtGWA.Text.Trim();

            if (!double.TryParse(gwaText, out double gwa) || gwa < 1.00 || gwa > 5.00)
            {
                MessageBox.Show("Invalid GWA! Please enter a value between 1.00 and 5.00.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGWA.Focus();
                return;
            }

            string query;
            if (editId > 0)
            {
                query = @"UPDATE scholarship_applicants 
                          SET full_name=@FullName, age=@Age, gender=@Gender, address=@Address, 
                              contact=@Contact, school=@School, year_level=@YearLevel, course=@Course, gwa=@GWA
                          WHERE id=@Id";
            }
            else
            {
                query = @"INSERT INTO scholarship_applicants 
                          (full_name, age, gender, address, contact, school, year_level, course, gwa)
                          VALUES (@FullName,@Age,@Gender,@Address,@Contact,@School,@YearLevel,@Course,@GWA)";
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@FullName", fullName);
                        cmd.Parameters.AddWithValue("@Age", age);
                        cmd.Parameters.AddWithValue("@Gender", gender);
                        cmd.Parameters.AddWithValue("@Address", address);
                        cmd.Parameters.AddWithValue("@Contact", contact);
                        cmd.Parameters.AddWithValue("@School", school);
                        cmd.Parameters.AddWithValue("@YearLevel", yearLevel);
                        cmd.Parameters.AddWithValue("@Course", course);
                        cmd.Parameters.AddWithValue("@GWA", gwa);

                        if (editId > 0)
                            cmd.Parameters.AddWithValue("@Id", editId);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(editId > 0 ? "Record updated!" : "Application submitted!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            view v = new view();
            v.Show();
        }
    }
}
