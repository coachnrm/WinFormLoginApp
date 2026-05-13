using System;
using System.Net.Http;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;

namespace WinFormLoginApp
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string loginName = txtLoginName.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(loginName) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("กรุณากรอกชื่อผู้ใช้และรหัสผ่าน");
                return;
            }

            btnLogin.Enabled = false;
            lblStatus.Text = "กำลังเข้าสู่ระบบ...";

            using (var client = new HttpClient())
            {
                var payload = new { loginName, password };
                var json = Newtonsoft.Json.JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                try
                {
                    var response = await client.PostAsync("http://172.16.200.202:8090/api/User/login", content);
                    var responseString = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        var result = JObject.Parse(responseString);
                        string accessToken = result["accessToken"]?.ToString();

                        if (!string.IsNullOrEmpty(accessToken))
                        {
                            // แสดงหน้าหลักพร้อม token
                            FormMain mainForm = new FormMain(accessToken);
                            mainForm.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("ไม่ได้รับ accessToken");
                        }
                    }
                    else
                    {
                        MessageBox.Show("ล็อกอินล้มเหลว: " + responseString);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("เกิดข้อผิดพลาด: " + ex.Message);
                }
                finally
                {
                    btnLogin.Enabled = true;
                    lblStatus.Text = "";
                }
            }
        }
    }
}
