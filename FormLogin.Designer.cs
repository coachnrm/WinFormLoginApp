using System;

namespace WinFormLoginApp;

partial class FormLogin
{
    private System.ComponentModel.IContainer components = null;
    private TextBox txtLoginName;
    private TextBox txtPassword;
    private Button btnLogin;
    private Label lblStatus;
    private Label lblLoginName;
    private Label lblPassword;

    private void InitializeComponent()
    {
        this.lblLoginName = new Label();
        this.txtLoginName = new TextBox();
        this.lblPassword = new Label();
        this.txtPassword = new TextBox();
        this.btnLogin = new Button();
        this.lblStatus = new Label();

        this.lblLoginName.Text = "Login Name:";
        this.lblLoginName.Location = new System.Drawing.Point(20, 20);
        this.txtLoginName.Location = new System.Drawing.Point(120, 17);

        this.lblPassword.Text = "Password:";
        this.lblPassword.Location = new System.Drawing.Point(20, 60);
        this.txtPassword.Location = new System.Drawing.Point(120, 57);
        this.txtPassword.PasswordChar = '*';

        this.btnLogin.Text = "Login";
        this.btnLogin.Location = new System.Drawing.Point(120, 100);
        this.btnLogin.Click += new EventHandler(btnLogin_Click);

        this.lblStatus.AutoSize = true;
        this.lblStatus.Location = new System.Drawing.Point(20, 140);

        this.Controls.Add(lblLoginName);
        this.Controls.Add(txtLoginName);
        this.Controls.Add(lblPassword);
        this.Controls.Add(txtPassword);
        this.Controls.Add(btnLogin);
        this.Controls.Add(lblStatus);

        this.Text = "Login";
        this.Size = new System.Drawing.Size(300, 200);
    }
}
