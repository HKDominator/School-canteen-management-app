
namespace Cantina
{
    partial class Creeazammeniu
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
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.monthCalendar1 = new System.Windows.Forms.MonthCalendar();
            this.iconButton1 = new FontAwesome.Sharp.IconButton();
            this.iconButton3 = new FontAwesome.Sharp.IconButton();
            this.felul1combo = new System.Windows.Forms.ComboBox();
            this.felul1BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.cantinaScoliiDataSet = new Cantina.CantinaScoliiDataSet();
            this.felul_1TableAdapter = new Cantina.CantinaScoliiDataSetTableAdapters.Felul_1TableAdapter();
            this.felul2combo = new System.Windows.Forms.ComboBox();
            this.felul2BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.felul_2TableAdapter = new Cantina.CantinaScoliiDataSetTableAdapters.Felul_2TableAdapter();
            this.desertcombo = new System.Windows.Forms.ComboBox();
            this.desertBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.desertTableAdapter = new Cantina.CantinaScoliiDataSetTableAdapters.DesertTableAdapter();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.dataDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.felulIDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.caloriiFelulIDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.felulIIDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.caloriiFelulIIDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.desertDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.caloriiFelulIIIDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.meniuBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.meniuTableAdapter = new Cantina.CantinaScoliiDataSetTableAdapters.MeniuTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.felul1BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cantinaScoliiDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.felul2BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.desertBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.meniuBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Bookman Old Style", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(224, 32);
            this.label1.TabIndex = 0;
            this.label1.Text = "Creează meniu";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Bookman Old Style", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label2.Location = new System.Drawing.Point(619, 137);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(168, 32);
            this.label2.TabIndex = 1;
            this.label2.Text = "Alege ziua:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // monthCalendar1
            // 
            this.monthCalendar1.Location = new System.Drawing.Point(585, 208);
            this.monthCalendar1.Margin = new System.Windows.Forms.Padding(12, 11, 12, 11);
            this.monthCalendar1.Name = "monthCalendar1";
            this.monthCalendar1.TabIndex = 3;
            // 
            // iconButton1
            // 
            this.iconButton1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(208)))), ((int)(((byte)(186)))));
            this.iconButton1.Font = new System.Drawing.Font("Bookman Old Style", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iconButton1.ForeColor = System.Drawing.Color.SaddleBrown;
            this.iconButton1.IconChar = FontAwesome.Sharp.IconChar.None;
            this.iconButton1.IconColor = System.Drawing.Color.Black;
            this.iconButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButton1.Location = new System.Drawing.Point(815, 478);
            this.iconButton1.Margin = new System.Windows.Forms.Padding(4);
            this.iconButton1.Name = "iconButton1";
            this.iconButton1.Size = new System.Drawing.Size(303, 74);
            this.iconButton1.TabIndex = 4;
            this.iconButton1.Text = "Adaugă";
            this.iconButton1.UseVisualStyleBackColor = false;
            this.iconButton1.Click += new System.EventHandler(this.iconButton1_Click);
            // 
            // iconButton3
            // 
            this.iconButton3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(208)))), ((int)(((byte)(186)))));
            this.iconButton3.Font = new System.Drawing.Font("Bookman Old Style", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iconButton3.ForeColor = System.Drawing.Color.SaddleBrown;
            this.iconButton3.IconChar = FontAwesome.Sharp.IconChar.None;
            this.iconButton3.IconColor = System.Drawing.Color.Black;
            this.iconButton3.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButton3.Location = new System.Drawing.Point(407, 478);
            this.iconButton3.Margin = new System.Windows.Forms.Padding(4);
            this.iconButton3.Name = "iconButton3";
            this.iconButton3.Size = new System.Drawing.Size(303, 74);
            this.iconButton3.TabIndex = 8;
            this.iconButton3.Text = "Anteriorul";
            this.iconButton3.UseVisualStyleBackColor = false;
            this.iconButton3.Click += new System.EventHandler(this.iconButton3_Click);
            // 
            // felul1combo
            // 
            this.felul1combo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(208)))), ((int)(((byte)(186)))));
            this.felul1combo.DataSource = this.felul1BindingSource;
            this.felul1combo.DisplayMember = "Denumire";
            this.felul1combo.Font = new System.Drawing.Font("Arial Narrow", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.felul1combo.ForeColor = System.Drawing.Color.SaddleBrown;
            this.felul1combo.FormattingEnabled = true;
            this.felul1combo.Location = new System.Drawing.Point(585, 283);
            this.felul1combo.Margin = new System.Windows.Forms.Padding(4);
            this.felul1combo.Name = "felul1combo";
            this.felul1combo.Size = new System.Drawing.Size(325, 34);
            this.felul1combo.TabIndex = 9;
            this.felul1combo.ValueMember = "Denumire";
            // 
            // felul1BindingSource
            // 
            this.felul1BindingSource.DataMember = "Felul_1";
            this.felul1BindingSource.DataSource = this.cantinaScoliiDataSet;
            // 
            // cantinaScoliiDataSet
            // 
            this.cantinaScoliiDataSet.DataSetName = "CantinaScoliiDataSet";
            this.cantinaScoliiDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // felul_1TableAdapter
            // 
            this.felul_1TableAdapter.ClearBeforeFill = true;
            // 
            // felul2combo
            // 
            this.felul2combo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(208)))), ((int)(((byte)(186)))));
            this.felul2combo.DataSource = this.felul2BindingSource;
            this.felul2combo.DisplayMember = "Denumire";
            this.felul2combo.Font = new System.Drawing.Font("Arial Narrow", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.felul2combo.ForeColor = System.Drawing.Color.SaddleBrown;
            this.felul2combo.FormattingEnabled = true;
            this.felul2combo.Location = new System.Drawing.Point(585, 283);
            this.felul2combo.Margin = new System.Windows.Forms.Padding(4);
            this.felul2combo.Name = "felul2combo";
            this.felul2combo.Size = new System.Drawing.Size(325, 34);
            this.felul2combo.TabIndex = 10;
            this.felul2combo.ValueMember = "Denumire";
            // 
            // felul2BindingSource
            // 
            this.felul2BindingSource.DataMember = "Felul 2";
            this.felul2BindingSource.DataSource = this.cantinaScoliiDataSet;
            // 
            // felul_2TableAdapter
            // 
            this.felul_2TableAdapter.ClearBeforeFill = true;
            // 
            // desertcombo
            // 
            this.desertcombo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(208)))), ((int)(((byte)(186)))));
            this.desertcombo.DataSource = this.desertBindingSource;
            this.desertcombo.DisplayMember = "Denumire";
            this.desertcombo.Font = new System.Drawing.Font("Arial Narrow", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.desertcombo.ForeColor = System.Drawing.Color.SaddleBrown;
            this.desertcombo.FormattingEnabled = true;
            this.desertcombo.Location = new System.Drawing.Point(585, 283);
            this.desertcombo.Margin = new System.Windows.Forms.Padding(4);
            this.desertcombo.Name = "desertcombo";
            this.desertcombo.Size = new System.Drawing.Size(327, 34);
            this.desertcombo.TabIndex = 11;
            this.desertcombo.ValueMember = "Denumire";
            this.desertcombo.SelectedIndexChanged += new System.EventHandler(this.desertcombo_SelectedIndexChanged);
            // 
            // desertBindingSource
            // 
            this.desertBindingSource.DataMember = "Desert";
            this.desertBindingSource.DataSource = this.cantinaScoliiDataSet;
            // 
            // desertTableAdapter
            // 
            this.desertTableAdapter.ClearBeforeFill = true;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataDataGridViewTextBoxColumn,
            this.felulIDataGridViewTextBoxColumn,
            this.caloriiFelulIDataGridViewTextBoxColumn,
            this.felulIIDataGridViewTextBoxColumn,
            this.caloriiFelulIIDataGridViewTextBoxColumn,
            this.desertDataGridViewTextBoxColumn,
            this.caloriiFelulIIIDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.meniuBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(1264, 604);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(11, 10);
            this.dataGridView1.TabIndex = 12;
            this.dataGridView1.Visible = false;
            // 
            // dataDataGridViewTextBoxColumn
            // 
            this.dataDataGridViewTextBoxColumn.DataPropertyName = "Data";
            this.dataDataGridViewTextBoxColumn.HeaderText = "Data";
            this.dataDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.dataDataGridViewTextBoxColumn.Name = "dataDataGridViewTextBoxColumn";
            this.dataDataGridViewTextBoxColumn.Width = 125;
            // 
            // felulIDataGridViewTextBoxColumn
            // 
            this.felulIDataGridViewTextBoxColumn.DataPropertyName = "Felul I";
            this.felulIDataGridViewTextBoxColumn.HeaderText = "Felul I";
            this.felulIDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.felulIDataGridViewTextBoxColumn.Name = "felulIDataGridViewTextBoxColumn";
            this.felulIDataGridViewTextBoxColumn.Width = 125;
            // 
            // caloriiFelulIDataGridViewTextBoxColumn
            // 
            this.caloriiFelulIDataGridViewTextBoxColumn.DataPropertyName = "Calorii Felul I";
            this.caloriiFelulIDataGridViewTextBoxColumn.HeaderText = "Calorii Felul I";
            this.caloriiFelulIDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.caloriiFelulIDataGridViewTextBoxColumn.Name = "caloriiFelulIDataGridViewTextBoxColumn";
            this.caloriiFelulIDataGridViewTextBoxColumn.Width = 125;
            // 
            // felulIIDataGridViewTextBoxColumn
            // 
            this.felulIIDataGridViewTextBoxColumn.DataPropertyName = "Felul II";
            this.felulIIDataGridViewTextBoxColumn.HeaderText = "Felul II";
            this.felulIIDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.felulIIDataGridViewTextBoxColumn.Name = "felulIIDataGridViewTextBoxColumn";
            this.felulIIDataGridViewTextBoxColumn.Width = 125;
            // 
            // caloriiFelulIIDataGridViewTextBoxColumn
            // 
            this.caloriiFelulIIDataGridViewTextBoxColumn.DataPropertyName = "Calorii Felul II";
            this.caloriiFelulIIDataGridViewTextBoxColumn.HeaderText = "Calorii Felul II";
            this.caloriiFelulIIDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.caloriiFelulIIDataGridViewTextBoxColumn.Name = "caloriiFelulIIDataGridViewTextBoxColumn";
            this.caloriiFelulIIDataGridViewTextBoxColumn.Width = 125;
            // 
            // desertDataGridViewTextBoxColumn
            // 
            this.desertDataGridViewTextBoxColumn.DataPropertyName = "Desert";
            this.desertDataGridViewTextBoxColumn.HeaderText = "Desert";
            this.desertDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.desertDataGridViewTextBoxColumn.Name = "desertDataGridViewTextBoxColumn";
            this.desertDataGridViewTextBoxColumn.Width = 125;
            // 
            // caloriiFelulIIIDataGridViewTextBoxColumn
            // 
            this.caloriiFelulIIIDataGridViewTextBoxColumn.DataPropertyName = "Calorii Felul III";
            this.caloriiFelulIIIDataGridViewTextBoxColumn.HeaderText = "Calorii Felul III";
            this.caloriiFelulIIIDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.caloriiFelulIIIDataGridViewTextBoxColumn.Name = "caloriiFelulIIIDataGridViewTextBoxColumn";
            this.caloriiFelulIIIDataGridViewTextBoxColumn.Width = 125;
            // 
            // meniuBindingSource
            // 
            this.meniuBindingSource.DataMember = "Meniu";
            this.meniuBindingSource.DataSource = this.cantinaScoliiDataSet;
            // 
            // meniuTableAdapter
            // 
            this.meniuTableAdapter.ClearBeforeFill = true;
            // 
            // Creeazammeniu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(220)))), ((int)(((byte)(207)))));
            this.ClientSize = new System.Drawing.Size(1473, 720);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.desertcombo);
            this.Controls.Add(this.felul2combo);
            this.Controls.Add(this.felul1combo);
            this.Controls.Add(this.iconButton3);
            this.Controls.Add(this.iconButton1);
            this.Controls.Add(this.monthCalendar1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Creeazammeniu";
            this.Text = "Creeazammeniu";
            this.Load += new System.EventHandler(this.Creeazammeniu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.felul1BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cantinaScoliiDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.felul2BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.desertBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.meniuBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.MonthCalendar monthCalendar1;
        private FontAwesome.Sharp.IconButton iconButton1;
        private FontAwesome.Sharp.IconButton iconButton3;
        private System.Windows.Forms.ComboBox felul1combo;
        private CantinaScoliiDataSet cantinaScoliiDataSet;
        private System.Windows.Forms.BindingSource felul1BindingSource;
        private CantinaScoliiDataSetTableAdapters.Felul_1TableAdapter felul_1TableAdapter;
        private System.Windows.Forms.ComboBox felul2combo;
        private System.Windows.Forms.BindingSource felul2BindingSource;
        private CantinaScoliiDataSetTableAdapters.Felul_2TableAdapter felul_2TableAdapter;
        private System.Windows.Forms.ComboBox desertcombo;
        private System.Windows.Forms.BindingSource desertBindingSource;
        private CantinaScoliiDataSetTableAdapters.DesertTableAdapter desertTableAdapter;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.BindingSource meniuBindingSource;
        private CantinaScoliiDataSetTableAdapters.MeniuTableAdapter meniuTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn felulIDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn caloriiFelulIDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn felulIIDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn caloriiFelulIIDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn desertDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn caloriiFelulIIIDataGridViewTextBoxColumn;
    }
}