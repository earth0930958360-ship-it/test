using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace test
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void btnRegister_Click(object sender, EventArgs e)
        {
            // สร้าง instance ของ Registerform
            Registerform registerPage = new Registerform();

            // ซ่อนหน้าปัจจุบัน (Form1)
            this.Hide();

            // แสดงหน้า Registerform (แบบ ShowDialog จะบังคับให้ปิดก่อน)
            // ใช้ Show() จะดีกว่าถ้าเราจะวนกลับมา
            registerPage.Show();

            // (สำคัญ) เพิ่ม Event เมื่อหน้า Register ปิด
            // เพื่อให้ Form1 กลับมาแสดงผล
            registerPage.FormClosed += (s, args) => this.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // สร้าง instance ของ Loginform
            Form2 loginPage = new Form2();

            // ซ่อนหน้าปัจจุบัน (Form1)
            this.Hide();

            // แสดงหน้า Loginform
            loginPage.Show();

            // เมื่อหน้า Login ปิด ให้ Form1 กลับมาแสดง
            loginPage.FormClosed += (s, args) => this.Show();
        }
    }
}
