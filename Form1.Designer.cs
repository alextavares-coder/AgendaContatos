namespace AgendaContatos
{
    partial class Form1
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
            label1 = new Label();
            txtNome = new TextBox();
            label2 = new Label();
            txtTelefone = new TextBox();
            btnAdicionar = new Button();
            btnRemover = new Button();
            lstContatos = new ListBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(67, 59);
            label1.Name = "label1";
            label1.Size = new Size(161, 25);
            label1.TabIndex = 0;
            label1.Text = "Nome do Contato:";
            // 
            // txtNome
            // 
            txtNome.Location = new Point(234, 53);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(433, 31);
            txtNome.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(67, 117);
            label2.Name = "label2";
            label2.Size = new Size(81, 25);
            label2.TabIndex = 2;
            label2.Text = "Telefone:";
            // 
            // txtTelefone
            // 
            txtTelefone.Location = new Point(154, 111);
            txtTelefone.Name = "txtTelefone";
            txtTelefone.Size = new Size(302, 31);
            txtTelefone.TabIndex = 3;
            // 
            // btnAdicionar
            // 
            btnAdicionar.Location = new Point(259, 201);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(224, 34);
            btnAdicionar.TabIndex = 4;
            btnAdicionar.Text = "Adicionar/Atualizar";
            btnAdicionar.UseVisualStyleBackColor = true;
            btnAdicionar.Click += btnAdicionar_Click;
            // 
            // btnRemover
            // 
            btnRemover.Location = new Point(259, 479);
            btnRemover.Name = "btnRemover";
            btnRemover.Size = new Size(224, 34);
            btnRemover.TabIndex = 5;
            btnRemover.Text = "Remover Selecionado";
            btnRemover.UseVisualStyleBackColor = true;
            btnRemover.Click += btnRemover_Click;
            // 
            // lstContatos
            // 
            lstContatos.FormattingEnabled = true;
            lstContatos.Location = new Point(67, 283);
            lstContatos.Name = "lstContatos";
            lstContatos.Size = new Size(600, 129);
            lstContatos.TabIndex = 6;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(742, 573);
            Controls.Add(lstContatos);
            Controls.Add(btnRemover);
            Controls.Add(btnAdicionar);
            Controls.Add(txtTelefone);
            Controls.Add(label2);
            Controls.Add(txtNome);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Agenda de Contatos";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtNome;
        private Label label2;
        private TextBox txtTelefone;
        private Button btnAdicionar;
        private Button btnRemover;
        private ListBox lstContatos;
    }
}
