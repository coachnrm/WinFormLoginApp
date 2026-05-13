using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Windows.Forms;

namespace WinFormLoginApp
{
    public partial class FormMain : Form
    {
        private string _token;

        public FormMain(string token)
        {
            InitializeComponent();
            _token = token;
            LoadUserInfoFromToken();
        }

        private void LoadUserInfoFromToken()
        {
            try
            {
                var handler = new JwtSecurityTokenHandler();
                var jwtToken = handler.ReadJwtToken(_token);

                var firstName = jwtToken.Claims.FirstOrDefault(c => c.Type == "FirstName")?.Value;
                var lastName = jwtToken.Claims.FirstOrDefault(c => c.Type == "LastName")?.Value;

                lblWelcome.Text = $"ยินดีต้อนรับ: {firstName} {lastName}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("ไม่สามารถอ่านข้อมูลจาก Token: " + ex.Message);
                lblWelcome.Text = "ยินดีต้อนรับ";
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            MessageBox.Show("ฟังก์ชันพิมพ์ (ตัวอย่าง)");
        }
    }
}
