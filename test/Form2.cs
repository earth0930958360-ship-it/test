/* * นี่คือโค้ดฉบับสมบูรณ์สำหรับหน้า Login (Loginform.cs หรือ Form2.cs)
 * ที่จะเด้งไปหน้า Form3.cs เมื่อสำเร็จ
 */

using System;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient; // สำหรับเชื่อมต่อ MySQL
using System.Security.Cryptography; // สำหรับ Hash รหัสผ่าน (SHA256)

namespace test // <-- ตรวจสอบว่า namespace นี้ตรงกับ Form1 และ Form3
{
    // (ถ้าไฟล์คุณชื่อ Form2.cs คลาสนี้อาจจะชื่อ Form2)
    public partial class Form2 : Form
    {
        // 1. Connection String (ต้องเหมือนกับหน้า Registerform)
        private string connectionString = "Server=localhost;Database=butter_earth_db;Uid=root;Pwd=;";

        public Form2()
        {
            InitializeComponent();
        }

        // 2. Event Form_Load (ทำงานตอนฟอร์มเปิด)
        // (ถ้าคลาสชื่อ Form2 ฟังก์ชันนี้อาจจะชื่อ Form2_Load)
        private void Loginform_Load(object sender, EventArgs e)
        {
            // สั่งให้ Cursor ไปรอที่ช่อง USER NAME (txtUsername) ทันที
            txtUsername.Focus();
        }

        // 3. ฟังก์ชันสำหรับ Hash รหัสผ่าน (ต้องเหมือนกับ Registerform เป๊ะๆ)
        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                byte[] hash = sha256.ComputeHash(bytes);
                StringBuilder result = new StringBuilder();
                for (int i = 0; i < hash.Length; i++)
                {
                    result.Append(hash[i].ToString("x2"));
                }
                return result.ToString();
            }
        }

        // 4. Event เมื่อกดปุ่ม "NEXT" (btnNext_Click)
        private void btnNext_Click(object sender, EventArgs e)
        {
            string usernameInput = txtUsername.Text; // นี่คือเบอร์โทรศัพท์
            string passwordInput = txtPassword.Text;

            // --- 4.1 ตรวจสอบว่ากรอกครบ ---
            if (string.IsNullOrWhiteSpace(usernameInput) || string.IsNullOrWhiteSpace(passwordInput))
            {
                MessageBox.Show("กรุณากรอกเบอร์โทรศัพท์และรหัสผ่าน", "ข้อมูลไม่ครบถ้วน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- 4.2 Hash รหัสผ่านที่รับมา เพื่อเอาไปเทียบ ---
            string hashedPasswordInput = HashPassword(passwordInput);

            // --- 4.3 เชื่อมต่อและค้นหาข้อมูล ---
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // ค้นหาแถวที่ 'phone_number' และ 'password' ตรงกัน
                    string sqlQuery = "SELECT * FROM users WHERE phone_number = @phone AND password = @hashedPass LIMIT 1";

                    using (MySqlCommand cmd = new MySqlCommand(sqlQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@phone", usernameInput);
                        cmd.Parameters.AddWithValue("@hashedPass", hashedPasswordInput);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // ==========================================
                                // ---- Login สำเร็จ! เด้งไปหน้า Form3 ----
                                // ==========================================

                                // (ทางเลือก) ดึงชื่อผู้ใช้มาเก็บไว้
                                string userNameDb = reader["name"].ToString();

                                // 1. สร้างหน้า Form3 (หน้าถัดไปที่คุณสร้างไว้)
                                Form3 mainAppPage = new Form3();

                                // 2. ซ่อนหน้า Login นี้
                                this.Hide();

                                // 3. แสดงหน้า Form3
                                mainAppPage.Show();

                                // 4. ตั้งค่าว่า "ถ้าหน้า Form3 ปิด ให้หน้า Login นี้ปิดตามไปด้วย"
                                // (เพื่อปิดโปรแกรมทั้งหมดอย่างสมบูรณ์)
                                mainAppPage.FormClosed += (s, args) => this.Close();
                            }
                            else
                            {
                                // ---- Login ล้มเหลว ----
                                MessageBox.Show("เบอร์โทรศัพท์ หรือ รหัสผ่านไม่ถูกต้อง", "เข้าสู่ระบบล้มเหลว", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        } // สิ้นสุด using (reader)
                    } // สิ้นสุด using (cmd)
                } // สิ้นสุด using (conn)
            }
            catch (Exception ex)
            {
                MessageBox.Show("เกิดข้อผิดพลาดในการเชื่อมต่อฐานข้อมูล: \n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        } // สิ้นสุด btnNext_Click

    } // สิ้นสุด Class
} // สิ้นสุด Namespace