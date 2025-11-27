namespace TablaErroresV2
{
    partial class FrmProyectoTabla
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            label1 = new Label();
            label2 = new Label();
            txtCodigo = new TextBox();
            btnSubir = new Button();
            btnAnalizar = new Button();
            dvgTablaErrores = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dvgTablaErrores).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold);
            label1.Location = new Point(52, 50);
            label1.Name = "label1";
            label1.Size = new Size(89, 28);
            label1.TabIndex = 0;
            label1.Text = "Codigo:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold);
            label2.Location = new Point(495, 61);
            label2.Name = "label2";
            label2.Size = new Size(180, 28);
            label2.TabIndex = 1;
            label2.Text = "Tabla de Errores:";
            // 
            // txtCodigo
            // 
            txtCodigo.BackColor = Color.Wheat;
            txtCodigo.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtCodigo.ForeColor = Color.Black;
            txtCodigo.Location = new Point(52, 104);
            txtCodigo.Multiline = true;
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(379, 323);
            txtCodigo.TabIndex = 2;
            // 
            // btnSubir
            // 
            btnSubir.FlatStyle = FlatStyle.Flat;
            btnSubir.Image = Properties.Resources.icons8_add_file_48;
            btnSubir.Location = new Point(52, 433);
            btnSubir.Name = "btnSubir";
            btnSubir.Size = new Size(94, 72);
            btnSubir.TabIndex = 3;
            btnSubir.UseVisualStyleBackColor = true;
            btnSubir.Click += btnSubir_Click;
            // 
            // btnAnalizar
            // 
            btnAnalizar.FlatStyle = FlatStyle.Flat;
            btnAnalizar.Image = Properties.Resources.icons8_analyze_48;
            btnAnalizar.Location = new Point(338, 448);
            btnAnalizar.Name = "btnAnalizar";
            btnAnalizar.Size = new Size(93, 57);
            btnAnalizar.TabIndex = 4;
            btnAnalizar.UseVisualStyleBackColor = true;
            btnAnalizar.Click += btnAnalizar_Click;
            // 
            // dvgTablaErrores
            // 
            dvgTablaErrores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dvgTablaErrores.BackgroundColor = Color.Wheat;
            dvgTablaErrores.BorderStyle = BorderStyle.Fixed3D;
            dvgTablaErrores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(255, 224, 192);
            dataGridViewCellStyle1.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.GradientActiveCaption;
            dataGridViewCellStyle1.SelectionForeColor = Color.Black;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dvgTablaErrores.DefaultCellStyle = dataGridViewCellStyle1;
            dvgTablaErrores.Location = new Point(495, 104);
            dvgTablaErrores.Name = "dvgTablaErrores";
            dvgTablaErrores.RowHeadersVisible = false;
            dvgTablaErrores.RowHeadersWidth = 62;
            dvgTablaErrores.Size = new Size(705, 401);
            dvgTablaErrores.TabIndex = 5;
            // 
            // FrmProyectoTabla
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Wheat;
            ClientSize = new Size(1216, 528);
            Controls.Add(dvgTablaErrores);
            Controls.Add(btnAnalizar);
            Controls.Add(btnSubir);
            Controls.Add(txtCodigo);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.SizableToolWindow;
            Name = "FrmProyectoTabla";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tabla de Errores";
            ((System.ComponentModel.ISupportInitialize)dvgTablaErrores).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtCodigo;
        private Button btnSubir;
        private Button btnAnalizar;
        private DataGridView dvgTablaErrores;
    }
}
