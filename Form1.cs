using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.IO;

namespace Registration
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(btnSave, "save");
            toolTip1.SetToolTip(btnSubmit, "submit");
            toolTip1.SetToolTip(btnReset, "reset");
            toolTip1.SetToolTip(btnLoad, "load");
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {

            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();
            string gender = rbMale.Checked ? "Male" : "Female";
            string birthday = dtBirth.Value.ToShortDateString();
            string country = cbCountry.Text;
            string emailPattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";

         
            bool valid = true;

            // Name (حروف فقط)
            if (string.IsNullOrWhiteSpace(name))
            {
                lblNameError.Text = "الاسم مطلوب";
                valid = false;
            }
            else if (!Regex.IsMatch(name, @"^[a-zA-Zأ-ي]+$"))
            {
                lblNameError.Text = "الاسم لازم يكون حروف فقط";
                valid = false;
            }
            else
            {
                lblNameError.Text = "";
            }
            // Email
            if (string.IsNullOrWhiteSpace(email))
            {
                lblEmailError.Text = "الإيميل مطلوب";
                valid = false;
            }
            else if (!Regex.Match(email, emailPattern).Success)
            {
                lblEmailError.Text = "صيغة الإيميل غير صحيحة";
                valid = false;
            }
            else
            {
                lblEmailError.Text = "";
            }

            // Password (8 أحرف + حرف كبير + رقم)
            string passwordPattern = @"^(?=.*[A-Z])(?=.*\d).{8,}$";

            if (string.IsNullOrWhiteSpace(password))
            {
                lblPasswordError.Text = "كلمة المرور مطلوبة";
                valid = false;
            }
            else if (!Regex.Match(password, passwordPattern).Success)
            {
                lblPasswordError.Text = " أحرف + حرف كبير +8 احرف المرور ضعيفة";
                valid = false;
            }
            else
            {
                lblPasswordError.Text = "";
            }

            if (valid)
            {
                lblResult.Text =
                    "Name: " + name + "\n" +
                    "Email: " + email + "\n" +
                    "Password: " + password + "\n" +
                    "Gender: " + gender + "\n" +
                    "Birhday: " + birthday + "\n" +
                    "Country:" + country;

            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(lblResult.Text))
            {
                MessageBox.Show("لا توجد بيانات للحفظ");
                return;
            }

            string record =
               lblResult.Text+
                "\n----------------------------\n\n";

            File.AppendAllText("data.txt", record);
            MessageBox.Show("تم حفظ البيانات");
        }


        private void btnLoad_Click(object sender, EventArgs e)
        {
            if (File.Exists("data.txt"))
                lblResult.Text = File.ReadAllText("data.txt");
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            txtEmail.Clear();
            txtPassword.Clear();

            lblNameError.Text = "";
            lblEmailError.Text = "";
            lblPasswordError.Text = "";
            lblResult.Text = "";
        }

        private void btnSave_MouseEnter(object sender, EventArgs e)
        {
            btnSave.BackColor = Color.LightGreen;
        }

        private void btnSubmit_MouseEnter(object sender, EventArgs e)
        {
            btnSubmit.BackColor = Color.LightBlue;
        }

        private void btnSubmit_MouseLeave(object sender, EventArgs e)
        {
            btnSubmit.BackColor = SystemColors.Control;
        }

        private void btnSave_MouseLeave(object sender, EventArgs e)
        {
            btnSave.BackColor = SystemColors.Control;
        }

        private void btnLoad_MouseEnter(object sender, EventArgs e)
        {
            btnLoad.BackColor = Color.LightYellow;
        }

        private void btnLoad_MouseLeave(object sender, EventArgs e)
        {
            btnLoad.BackColor = SystemColors.Control;
        }

        private void btnReset_MouseEnter(object sender, EventArgs e)
        {
            btnReset.BackColor = Color.White;
        }

        private void btnReset_MouseLeave(object sender, EventArgs e)
        {
            btnReset.BackColor = SystemColors.Control;

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();

            if (cd.ShowDialog() == DialogResult.OK)
            {
                this.BackColor = cd.Color;
            }
        }
    }
}

