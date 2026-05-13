using System;

namespace WinFormLoginApp;

partial class FormMain
{
    private Label lblWelcome;
    private Button btnPrint;

    private void InitializeComponent()
    {
        this.lblWelcome = new Label();
        this.btnPrint = new Button();

        this.lblWelcome.Text = "ยินดีต้อนรับ";
        this.lblWelcome.Location = new System.Drawing.Point(20, 20);
        this.lblWelcome.AutoSize = true;

        this.btnPrint.Text = "พิมพ์";
        this.btnPrint.Location = new System.Drawing.Point(20, 60);
        this.btnPrint.Click += new EventHandler(btnPrint_Click);

        this.Controls.Add(lblWelcome);
        this.Controls.Add(btnPrint);

        this.Text = "หน้าหลัก";
        this.Size = new System.Drawing.Size(300, 150);
    }
}
