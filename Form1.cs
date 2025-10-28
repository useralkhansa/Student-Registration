using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Student_Registration
{
    public partial class frmRegistration : Form
    {
        public frmRegistration()
        {
            InitializeComponent();
        }

        private void frmRegistration_Load(object sender, EventArgs e)
        {
        }

 
        private void btnSubmit_Click_1(object sender, EventArgs e)
        {
            // التحقق من صحة البيانات
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Name is required!");
                return;
            }

            if (!Regex.IsMatch(txtEmail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Enter a valid email!");
                return;
            }

            if (txtPassword.Text.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters!");
                return;
            }

            if (!rdoMale.Checked && !rdoFemale.Checked && !rdoOther.Checked)
            {
                MessageBox.Show("Please select a gender!");
                return;
            }

            if (cmbCountry.SelectedItem == null)
            {
                MessageBox.Show("Please select a country!");
                return;
            }

            if (lblSelectedColor.Text == "No Color Selected")
            {
                MessageBox.Show("Please choose a color!");
                return;
            }

            // جمع البيانات
            string name = txtName.Text;
            string email = txtEmail.Text;
            string gender = rdoMale.Checked ? "Male" : rdoFemale.Checked ? "Female" : "Other";
            string birthdate = dtpBirthdate.Value.ToShortDateString();
            string country = cmbCountry.SelectedItem.ToString();
            string color = lblSelectedColor.Text.Replace("Selected Color: ", "");

            lblResult.Text = $"Name: {name}\nEmail: {email}\nGender: {gender}\nBirthdate: {birthdate}\nCountry: {country}\nFavorite Color: {color}";
        }

        private void btnPickColor_Click_1(object sender, EventArgs e)
        {
            ColorDialog colorDialog = new ColorDialog();
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                lblSelectedColor.Text = $"Selected Color: {colorDialog.Color.Name}";
            }
        }
            private void btnReset_Click_1(object sender, EventArgs e)
            {
                txtName.Text = "";
                txtEmail.Text = "";
                txtPassword.Text = "";
                rdoMale.Checked = false;
                rdoFemale.Checked = false;
                rdoOther.Checked = false;
                cmbCountry.SelectedIndex = -1;
                dtpBirthdate.Value = DateTime.Now;
                lblSelectedColor.Text = "No Color Selected";
                lblResult.Text = "";

            }

            private void btnUpload_Click_1(object sender, EventArgs e)
        {

            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                picStudent.Image = Image.FromFile(openFileDialog.FileName);
            }

        }
        private void btReset_Click(object sender, EventArgs e)
        {

            {
                txtName.Text = "";
                txtEmail.Text = "";
                txtPassword.Text = "";
                rdoMale.Checked = false;
                rdoFemale.Checked = false;
                rdoOther.Checked = false;
                cmbCountry.SelectedIndex = -1;
                dtpBirthdate.Value = DateTime.Now;
                lblSelectedColor.Text = "No Color Selected";
                lblResult.Text = "";
                picStudent.Image = null;
                txtName.Focus();
            }



        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Please fill in Name and Email!");
                return;
            }

            string data = $"{txtName.Text}\n{txtEmail.Text}\n{txtPassword.Text}\n" +
                          $"{(rdoMale.Checked ? "Male" : rdoFemale.Checked ? "Female" : "Other")}\n" +
                          $"{dtpBirthdate.Value.ToShortDateString()}\n" +
                          $"{cmbCountry.SelectedItem?.ToString()}\n" +
                          $"{lblSelectedColor.Text.Replace("Selected Color: ", "")}\n" +
                          $"{(picStudent.Image != null ? "student_picture.jpg" : "NoImage")}\n";

            File.WriteAllText("student_data.txt", data);
            if (picStudent.Image != null)
                picStudent.Image.Save("student_picture.jpg");

            MessageBox.Show("Data saved successfully!");

        }

        private void btnLoad_Click_1(object sender, EventArgs e)
        {
            if (!File.Exists("student_data.txt"))
            {
                MessageBox.Show("No saved data found!");
                return;
            }

            string[] lines = File.ReadAllLines("student_data.txt");
            if (lines.Length < 8)
            {
                MessageBox.Show("Data file is incomplete!");
                return;
            }

            txtName.Text = lines[0];
            txtEmail.Text = lines[1];
            txtPassword.Text = lines[2];

            if (lines[3] == "Male") rdoMale.Checked = true;
            else if (lines[3] == "Female") rdoFemale.Checked = true;
            else rdoOther.Checked = true;

            dtpBirthdate.Value = DateTime.Parse(lines[4]);
            cmbCountry.SelectedItem = lines[5];
            lblSelectedColor.Text = "Selected Color: " + lines[6];

            if (lines[7] != "NoImage" && File.Exists("student_picture.jpg"))
            {
                picStudent.Image = Image.FromFile("student_picture.jpg");
            }

            MessageBox.Show("Data loaded successfully!");

        }

       

        }
    }






    

