namespace SistemaMecanica_MNR
{
    partial class CadCliente
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtCodigo = new TextBox();
            txtNome = new TextBox();
            label2 = new Label();
            label4 = new Label();
            txtEndereco = new TextBox();
            label6 = new Label();
            txtEmail = new TextBox();
            label7 = new Label();
            txtTelefone = new TextBox();
            label8 = new Label();
            label5 = new Label();
            dtpData = new DateTimePicker();
            rbtMasculino = new RadioButton();
            rbtFeminino = new RadioButton();
            rbtOutros = new RadioButton();
            txtNumero = new TextBox();
            label9 = new Label();
            txtRua = new TextBox();
            label10 = new Label();
            txtCEP = new TextBox();
            label11 = new Label();
            label12 = new Label();
            txtCidade = new TextBox();
            label13 = new Label();
            txtBairro = new TextBox();
            label14 = new Label();
            txtPais = new TextBox();
            label15 = new Label();
            cbEstado = new ComboBox();
            btnCancelar = new Button();
            btnCadastrar = new Button();
            btnLimpar = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(92, 150);
            label1.Name = "label1";
            label1.Size = new Size(46, 15);
            label1.TabIndex = 0;
            label1.Text = "Código";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(177, 142);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(100, 23);
            txtCodigo.TabIndex = 1;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(177, 171);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(238, 23);
            txtNome.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(93, 179);
            label2.Name = "label2";
            label2.Size = new Size(40, 15);
            label2.TabIndex = 3;
            label2.Text = "Nome";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(92, 208);
            label4.Name = "label4";
            label4.Size = new Size(45, 15);
            label4.TabIndex = 7;
            label4.Text = "Gênero";
            // 
            // txtEndereco
            // 
            txtEndereco.Location = new Point(589, 139);
            txtEndereco.Name = "txtEndereco";
            txtEndereco.Size = new Size(100, 23);
            txtEndereco.TabIndex = 14;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(502, 147);
            label6.Name = "label6";
            label6.Size = new Size(56, 15);
            label6.TabIndex = 13;
            label6.Text = "Endereço";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(179, 266);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(100, 23);
            txtEmail.TabIndex = 12;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(95, 277);
            label7.Name = "label7";
            label7.Size = new Size(41, 15);
            label7.TabIndex = 11;
            label7.Text = "E-mail";
            // 
            // txtTelefone
            // 
            txtTelefone.Location = new Point(179, 237);
            txtTelefone.Name = "txtTelefone";
            txtTelefone.Size = new Size(100, 23);
            txtTelefone.TabIndex = 10;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(97, 240);
            label8.Name = "label8";
            label8.Size = new Size(52, 15);
            label8.TabIndex = 9;
            label8.Text = "Telefone";
            label8.Click += label8_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(97, 306);
            label5.Name = "label5";
            label5.Size = new Size(114, 15);
            label5.TabIndex = 15;
            label5.Text = "Data de Nascimento";
            // 
            // dtpData
            // 
            dtpData.Location = new Point(217, 300);
            dtpData.Name = "dtpData";
            dtpData.Size = new Size(200, 23);
            dtpData.TabIndex = 17;
            // 
            // rbtMasculino
            // 
            rbtMasculino.AutoSize = true;
            rbtMasculino.Location = new Point(174, 208);
            rbtMasculino.Name = "rbtMasculino";
            rbtMasculino.Size = new Size(80, 19);
            rbtMasculino.TabIndex = 18;
            rbtMasculino.Text = "Masculino";
            rbtMasculino.UseVisualStyleBackColor = true;
            // 
            // rbtFeminino
            // 
            rbtFeminino.AutoSize = true;
            rbtFeminino.Location = new Point(267, 208);
            rbtFeminino.Name = "rbtFeminino";
            rbtFeminino.Size = new Size(75, 19);
            rbtFeminino.TabIndex = 19;
            rbtFeminino.Text = "Feminino";
            rbtFeminino.UseVisualStyleBackColor = true;
            // 
            // rbtOutros
            // 
            rbtOutros.AutoSize = true;
            rbtOutros.Location = new Point(354, 208);
            rbtOutros.Name = "rbtOutros";
            rbtOutros.Size = new Size(129, 19);
            rbtOutros.TabIndex = 20;
            rbtOutros.Text = "FrontEnd Developer";
            rbtOutros.UseVisualStyleBackColor = true;
            // 
            // txtNumero
            // 
            txtNumero.Location = new Point(589, 228);
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(100, 23);
            txtNumero.TabIndex = 26;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(502, 236);
            label9.Name = "label9";
            label9.Size = new Size(21, 15);
            label9.TabIndex = 25;
            label9.Text = "Nº";
            // 
            // txtRua
            // 
            txtRua.Location = new Point(589, 197);
            txtRua.Name = "txtRua";
            txtRua.Size = new Size(100, 23);
            txtRua.TabIndex = 24;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(502, 205);
            label10.Name = "label10";
            label10.Size = new Size(75, 15);
            label10.TabIndex = 23;
            label10.Text = "Rua/Avenida";
            // 
            // txtCEP
            // 
            txtCEP.Location = new Point(589, 168);
            txtCEP.Name = "txtCEP";
            txtCEP.Size = new Size(100, 23);
            txtCEP.TabIndex = 22;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(502, 176);
            label11.Name = "label11";
            label11.Size = new Size(28, 15);
            label11.TabIndex = 21;
            label11.Text = "CEP";
            label11.Click += label11_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(502, 326);
            label12.Name = "label12";
            label12.Size = new Size(42, 15);
            label12.TabIndex = 31;
            label12.Text = "Estado";
            // 
            // txtCidade
            // 
            txtCidade.Location = new Point(589, 286);
            txtCidade.Name = "txtCidade";
            txtCidade.Size = new Size(100, 23);
            txtCidade.TabIndex = 30;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(500, 294);
            label13.Name = "label13";
            label13.Size = new Size(44, 15);
            label13.TabIndex = 29;
            label13.Text = "Cidade";
            // 
            // txtBairro
            // 
            txtBairro.Location = new Point(589, 257);
            txtBairro.Name = "txtBairro";
            txtBairro.Size = new Size(100, 23);
            txtBairro.TabIndex = 28;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(502, 265);
            label14.Name = "label14";
            label14.Size = new Size(38, 15);
            label14.TabIndex = 27;
            label14.Text = "Bairro";
            // 
            // txtPais
            // 
            txtPais.Location = new Point(589, 347);
            txtPais.Name = "txtPais";
            txtPais.Size = new Size(100, 23);
            txtPais.TabIndex = 34;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(506, 355);
            label15.Name = "label15";
            label15.Size = new Size(28, 15);
            label15.TabIndex = 33;
            label15.Text = "Pais";
            // 
            // cbEstado
            // 
            cbEstado.FormattingEnabled = true;
            cbEstado.Items.AddRange(new object[] { "AC", "AL", "AP", "AM", "BA", "CE", "ES", "GO", "MA", "MT", "MS", "MG", "PA", "PB", "PR", "PE", "PI", "RJ", "RN", "RS", "RO", "RR", "SC", "SP", "SE", "TO", "DF" });
            cbEstado.Location = new Point(589, 318);
            cbEstado.Name = "cbEstado";
            cbEstado.Size = new Size(121, 23);
            cbEstado.TabIndex = 35;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(94, 437);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(182, 49);
            btnCancelar.TabIndex = 36;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // btnCadastrar
            // 
            btnCadastrar.Location = new Point(298, 437);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(182, 49);
            btnCadastrar.TabIndex = 37;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = true;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.Location = new Point(496, 437);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(182, 49);
            btnLimpar.TabIndex = 38;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.images__2_;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(786, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(147, 508);
            pictureBox1.TabIndex = 39;
            pictureBox1.TabStop = false;
            // 
            // CadCliente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(945, 532);
            Controls.Add(pictureBox1);
            Controls.Add(btnLimpar);
            Controls.Add(btnCadastrar);
            Controls.Add(btnCancelar);
            Controls.Add(cbEstado);
            Controls.Add(txtPais);
            Controls.Add(label15);
            Controls.Add(label12);
            Controls.Add(txtCidade);
            Controls.Add(label13);
            Controls.Add(txtBairro);
            Controls.Add(label14);
            Controls.Add(txtNumero);
            Controls.Add(label9);
            Controls.Add(txtRua);
            Controls.Add(label10);
            Controls.Add(txtCEP);
            Controls.Add(label11);
            Controls.Add(rbtOutros);
            Controls.Add(rbtFeminino);
            Controls.Add(rbtMasculino);
            Controls.Add(dtpData);
            Controls.Add(label5);
            Controls.Add(txtEndereco);
            Controls.Add(label6);
            Controls.Add(txtEmail);
            Controls.Add(label7);
            Controls.Add(txtTelefone);
            Controls.Add(label8);
            Controls.Add(label4);
            Controls.Add(txtNome);
            Controls.Add(label2);
            Controls.Add(txtCodigo);
            Controls.Add(label1);
            Name = "CadCliente";
            Text = "CadCliente";
            Load += CadCliente_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtCodigo;
        private TextBox txtNome;
        private Label label2;
        private Label label4;
        private TextBox txtEndereco;
        private Label label6;
        private TextBox txtEmail;
        private Label label7;
        private TextBox txtTelefone;
        private Label label8;
        private Label label5;
        private DateTimePicker dtpData;
        private RadioButton rbtMasculino;
        private RadioButton rbtFeminino;
        private RadioButton rbtOutros;
        private TextBox txtNumero;
        private Label label9;
        private TextBox txtRua;
        private Label label10;
        private TextBox txtCEP;
        private Label label11;
        private Label label12;
        private TextBox txtCidade;
        private Label label13;
        private TextBox txtBairro;
        private Label label14;
        private TextBox txtPais;
        private Label label15;
        private ComboBox cbEstado;
        private Button btnCancelar;
        private Button btnCadastrar;
        private Button btnLimpar;
        private PictureBox pictureBox1;
    }
}