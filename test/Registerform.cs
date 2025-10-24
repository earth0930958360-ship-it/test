using System;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient; // สำหรับเชื่อมต่อ MySQL
using System.Security.Cryptography; // สำหรับ Hash รหัสผ่าน

namespace test
{
    public partial class Registerform : Form
    {
        public Registerform()
        {
            InitializeComponent();
        }
        // 1. Connection String (แก้ตาม XAMPP ของคุณ ถ้าจำเป็น)
        // โดยปกติ XAMPP จะใช้ user 'root' และไม่มีรหัสผ่าน
        private string connectionString = "Server=localhost;Database=butter_earth_db;Uid=root;Pwd=;";
        // 2. ฟังก์ชันสำหรับ Hash รหัสผ่าน (เพื่อความปลอดภัย)
        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                // แปลงรหัสผ่านเป็น bytes
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                // ทำการ Hash
                byte[] hash = sha256.ComputeHash(bytes);
                // แปลงกลับเป็น String (เก็บในรูปแบบ Hex)
                StringBuilder result = new StringBuilder();
                for (int i = 0; i < hash.Length; i++)
                {
                    result.Append(hash[i].ToString("x2"));
                }
                return result.ToString();
            }
        }

        // 3. Event เมื่อกดปุ่ม "บันทึก" (btnSave)
        // (กลับไปหน้า Designer, ดับเบิลคลิกที่ปุ่ม "บันทึก" เพื่อให้ VS สร้างฟังก์ชันนี้ให้)
        private void btnSave_Click(object sender, EventArgs e)
        {
            // --- 3.1 ตรวจสอบข้อมูลเบื้องต้น ---
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text) ||
                string.IsNullOrWhiteSpace(txtAddress.Text) ||
                string.IsNullOrWhiteSpace(txtZipCode.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("กรุณากรอกข้อมูลให้ครบทุกช่อง", "ข้อมูลไม่ครบถ้วน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // หยุดทำงานต่อ
            }

            // --- 3.2 เตรียมข้อมูล ---
            string name = txtName.Text;
            string phone = txtPhone.Text;
            string address = txtAddress.Text;
            string zipCode = txtZipCode.Text;
            // Hash รหัสผ่านก่อนเก็บ
            string hashedPassword = HashPassword(txtPassword.Text);

            // --- 3.3 บันทึกลง Database ---
            try
            {
                // ใช้ using เพื่อให้ connection ปิดตัวเองอัตโนมัติ
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open(); // เปิดการเชื่อมต่อ

                    // คำสั่ง SQL แบบ Parameterized (ป้องกัน SQL Injection)
                    string sqlQuery = "INSERT INTO users (name, phone_number, address, zip_code, password) " +
                                      "VALUES (@name, @phone, @address, @zip, @pass)";

                    using (MySqlCommand cmd = new MySqlCommand(sqlQuery, conn))
                    {
                        // ส่งค่า Parameter เข้าไปใน @...
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@phone", phone);
                        cmd.Parameters.AddWithValue("@address", address);
                        cmd.Parameters.AddWithValue("@zip", zipCode);
                        cmd.Parameters.AddWithValue("@pass", hashedPassword);

                        // สั่งให้ทำงาน (Execute)
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("สมัครสมาชิกสำเร็จ!", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            // เมื่อสำเร็จ อาจจะปิดหน้านี้
                            this.Close();
                            // (เดี๋ยวเราต้องไปแก้ Form1 ให้กลับมา Show ด้วย)
                        }
                        else
                        {
                            MessageBox.Show("สมัครสมาชิกล้มเหลว (ไม่ทราบสาเหตุ)", "ผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // หากเกิดข้อผิดพลาด (เช่น เชื่อมต่อ DB ไม่ได้, SQL ผิด)
                MessageBox.Show("เกิดข้อผิดพลาดในการเชื่อมต่อฐานข้อมูล: \n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Registerform_Load(object sender, EventArgs e)
        {

        }
    }
}
