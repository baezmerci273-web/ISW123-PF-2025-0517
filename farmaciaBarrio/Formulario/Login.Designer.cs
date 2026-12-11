namespace farmaciaBarrio
{
    partial class Login
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            Logo = new ImageList(components);
            pictureBox1 = new PictureBox();
            txtUsuario = new TextBox();
            lblUsuario = new Label();
            lblcontrasena = new Label();
            txtcontrasena = new TextBox();
            btnIngresar = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // Logo
            // 
            Logo.ColorDepth = ColorDepth.Depth32Bit;
            Logo.ImageStream = (ImageListStreamer)resources.GetObject("Logo.ImageStream");
            Logo.TransparentColor = Color.Transparent;
            Logo.Images.SetKeyName(0, "Gemini_Generated_Image_6p47sc6p47sc6p47.png");
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(192, 44);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(145, 112);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(153, 209);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.PlaceholderText = "admin";
            txtUsuario.Size = new Size(184, 27);
            txtUsuario.TabIndex = 1;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsuario.Location = new Point(153, 186);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(63, 20);
            lblUsuario.TabIndex = 2;
            lblUsuario.Text = "Usuario";
            // 
            // lblcontrasena
            // 
            lblcontrasena.AutoSize = true;
            lblcontrasena.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblcontrasena.Location = new Point(153, 256);
            lblcontrasena.Name = "lblcontrasena";
            lblcontrasena.Size = new Size(88, 20);
            lblcontrasena.TabIndex = 3;
            lblcontrasena.Text = "Contraseña";
            lblcontrasena.Click += lblcontrasena_Click;
            // 
            // txtcontrasena
            // 
            txtcontrasena.Location = new Point(153, 281);
            txtcontrasena.Name = "txtcontrasena";
            txtcontrasena.Size = new Size(184, 27);
            txtcontrasena.TabIndex = 4;
            // 
            // btnIngresar
            // 
            btnIngresar.BackColor = Color.LightSeaGreen;
            btnIngresar.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnIngresar.ForeColor = SystemColors.ButtonFace;
            btnIngresar.Location = new Point(125, 345);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Size = new Size(248, 52);
            btnIngresar.TabIndex = 5;
            btnIngresar.Text = "Ingresar";
            btnIngresar.UseVisualStyleBackColor = false;
            btnIngresar.Click += btnIngresar_Click;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Azure;
            ClientSize = new Size(541, 450);
            Controls.Add(btnIngresar);
            Controls.Add(txtcontrasena);
            Controls.Add(lblcontrasena);
            Controls.Add(lblUsuario);
            Controls.Add(txtUsuario);
            Controls.Add(pictureBox1);
            Name = "Login";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ImageList Logo;
        private PictureBox pictureBox1;
        private TextBox txtUsuario;
        private Label lblUsuario;
        private Label lblcontrasena;
        private TextBox txtcontrasena;
        private Button btnIngresar;
    }
}
