
namespace Cantina
{
    partial class Meniu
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.dataDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.felulIDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.caloriiFelulIDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.felulIIDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.caloriiFelulIIDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.desertDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.caloriiFelulIIIDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.meniuBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.cantinaScoliiDataSet = new Cantina.CantinaScoliiDataSet();
            this.meniuTableAdapter = new Cantina.CantinaScoliiDataSetTableAdapters.MeniuTableAdapter();
            this.datalabel = new System.Windows.Forms.Label();
            this.felul1label = new System.Windows.Forms.Label();
            this.felul2label = new System.Windows.Forms.Label();
            this.desertlabel = new System.Windows.Forms.Label();
            this.totalcalorii = new System.Windows.Forms.Label();
            this.next = new System.Windows.Forms.Button();
            this.back = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.meniuBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cantinaScoliiDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Bookman Old Style", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label1.Location = new System.Drawing.Point(188, 9);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(656, 47);
            this.label1.TabIndex = 0;
            this.label1.Text = "Acesta este meniul săptămânii";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToOrderColumns = true;
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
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
            this.dataGridView1.Location = new System.Drawing.Point(12, 7);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.Size = new System.Drawing.Size(45, 40);
            this.dataGridView1.TabIndex = 1;
            this.dataGridView1.Visible = false;
            // 
            // dataDataGridViewTextBoxColumn
            // 
            this.dataDataGridViewTextBoxColumn.DataPropertyName = "Data";
            this.dataDataGridViewTextBoxColumn.HeaderText = "Data";
            this.dataDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.dataDataGridViewTextBoxColumn.Name = "dataDataGridViewTextBoxColumn";
            // 
            // felulIDataGridViewTextBoxColumn
            // 
            this.felulIDataGridViewTextBoxColumn.DataPropertyName = "Felul I";
            this.felulIDataGridViewTextBoxColumn.HeaderText = "Felul I";
            this.felulIDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.felulIDataGridViewTextBoxColumn.Name = "felulIDataGridViewTextBoxColumn";
            // 
            // caloriiFelulIDataGridViewTextBoxColumn
            // 
            this.caloriiFelulIDataGridViewTextBoxColumn.DataPropertyName = "Calorii Felul I";
            this.caloriiFelulIDataGridViewTextBoxColumn.HeaderText = "Calorii Felul I";
            this.caloriiFelulIDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.caloriiFelulIDataGridViewTextBoxColumn.Name = "caloriiFelulIDataGridViewTextBoxColumn";
            // 
            // felulIIDataGridViewTextBoxColumn
            // 
            this.felulIIDataGridViewTextBoxColumn.DataPropertyName = "Felul II";
            this.felulIIDataGridViewTextBoxColumn.HeaderText = "Felul II";
            this.felulIIDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.felulIIDataGridViewTextBoxColumn.Name = "felulIIDataGridViewTextBoxColumn";
            // 
            // caloriiFelulIIDataGridViewTextBoxColumn
            // 
            this.caloriiFelulIIDataGridViewTextBoxColumn.DataPropertyName = "Calorii Felul II";
            this.caloriiFelulIIDataGridViewTextBoxColumn.HeaderText = "Calorii Felul II";
            this.caloriiFelulIIDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.caloriiFelulIIDataGridViewTextBoxColumn.Name = "caloriiFelulIIDataGridViewTextBoxColumn";
            // 
            // desertDataGridViewTextBoxColumn
            // 
            this.desertDataGridViewTextBoxColumn.DataPropertyName = "Desert";
            this.desertDataGridViewTextBoxColumn.HeaderText = "Desert";
            this.desertDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.desertDataGridViewTextBoxColumn.Name = "desertDataGridViewTextBoxColumn";
            // 
            // caloriiFelulIIIDataGridViewTextBoxColumn
            // 
            this.caloriiFelulIIIDataGridViewTextBoxColumn.DataPropertyName = "Calorii Felul III";
            this.caloriiFelulIIIDataGridViewTextBoxColumn.HeaderText = "Calorii Felul III";
            this.caloriiFelulIIIDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.caloriiFelulIIIDataGridViewTextBoxColumn.Name = "caloriiFelulIIIDataGridViewTextBoxColumn";
            // 
            // meniuBindingSource
            // 
            this.meniuBindingSource.DataMember = "Meniu";
            this.meniuBindingSource.DataSource = this.cantinaScoliiDataSet;
            // 
            // cantinaScoliiDataSet
            // 
            this.cantinaScoliiDataSet.DataSetName = "CantinaScoliiDataSet";
            this.cantinaScoliiDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // meniuTableAdapter
            // 
            this.meniuTableAdapter.ClearBeforeFill = true;
            // 
            // datalabel
            // 
            this.datalabel.AutoSize = true;
            this.datalabel.Font = new System.Drawing.Font("Bookman Old Style", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.datalabel.ForeColor = System.Drawing.Color.SaddleBrown;
            this.datalabel.Location = new System.Drawing.Point(91, 95);
            this.datalabel.Name = "datalabel";
            this.datalabel.Size = new System.Drawing.Size(145, 28);
            this.datalabel.TabIndex = 2;
            this.datalabel.Text = "În data de ";
            this.datalabel.Click += new System.EventHandler(this.datalabel_Click);
            // 
            // felul1label
            // 
            this.felul1label.AutoSize = true;
            this.felul1label.Font = new System.Drawing.Font("Bookman Old Style", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.felul1label.ForeColor = System.Drawing.Color.SaddleBrown;
            this.felul1label.Location = new System.Drawing.Point(144, 158);
            this.felul1label.Name = "felul1label";
            this.felul1label.Size = new System.Drawing.Size(145, 28);
            this.felul1label.TabIndex = 3;
            this.felul1label.Text = "În data de ";
            this.felul1label.Click += new System.EventHandler(this.felul1label_Click);
            // 
            // felul2label
            // 
            this.felul2label.AutoSize = true;
            this.felul2label.Font = new System.Drawing.Font("Bookman Old Style", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.felul2label.ForeColor = System.Drawing.Color.SaddleBrown;
            this.felul2label.Location = new System.Drawing.Point(144, 215);
            this.felul2label.Name = "felul2label";
            this.felul2label.Size = new System.Drawing.Size(145, 28);
            this.felul2label.TabIndex = 4;
            this.felul2label.Text = "În data de ";
            // 
            // desertlabel
            // 
            this.desertlabel.AutoSize = true;
            this.desertlabel.Font = new System.Drawing.Font("Bookman Old Style", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.desertlabel.ForeColor = System.Drawing.Color.SaddleBrown;
            this.desertlabel.Location = new System.Drawing.Point(144, 277);
            this.desertlabel.Name = "desertlabel";
            this.desertlabel.Size = new System.Drawing.Size(145, 28);
            this.desertlabel.TabIndex = 5;
            this.desertlabel.Text = "În data de ";
            // 
            // totalcalorii
            // 
            this.totalcalorii.AutoSize = true;
            this.totalcalorii.Font = new System.Drawing.Font("Bookman Old Style", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totalcalorii.ForeColor = System.Drawing.Color.SaddleBrown;
            this.totalcalorii.Location = new System.Drawing.Point(211, 382);
            this.totalcalorii.Name = "totalcalorii";
            this.totalcalorii.Size = new System.Drawing.Size(145, 28);
            this.totalcalorii.TabIndex = 6;
            this.totalcalorii.Text = "În data de ";
            // 
            // next
            // 
            this.next.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(208)))), ((int)(((byte)(186)))));
            this.next.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.next.ForeColor = System.Drawing.Color.SaddleBrown;
            this.next.Location = new System.Drawing.Point(602, 452);
            this.next.Name = "next";
            this.next.Size = new System.Drawing.Size(195, 51);
            this.next.TabIndex = 7;
            this.next.Text = "Următoarea zi";
            this.next.UseVisualStyleBackColor = false;
            this.next.Click += new System.EventHandler(this.next_Click);
            // 
            // back
            // 
            this.back.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(208)))), ((int)(((byte)(186)))));
            this.back.Font = new System.Drawing.Font("Bookman Old Style", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.back.ForeColor = System.Drawing.Color.SaddleBrown;
            this.back.Location = new System.Drawing.Point(326, 452);
            this.back.Name = "back";
            this.back.Size = new System.Drawing.Size(180, 51);
            this.back.TabIndex = 8;
            this.back.Text = "Ziua anterioară";
            this.back.UseVisualStyleBackColor = false;
            this.back.Click += new System.EventHandler(this.back_Click);
            // 
            // Meniu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(220)))), ((int)(((byte)(207)))));
            this.ClientSize = new System.Drawing.Size(1074, 561);
            this.Controls.Add(this.back);
            this.Controls.Add(this.next);
            this.Controls.Add(this.totalcalorii);
            this.Controls.Add(this.desertlabel);
            this.Controls.Add(this.felul2label);
            this.Controls.Add(this.felul1label);
            this.Controls.Add(this.datalabel);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Meniu";
            this.Text = "Form3";
            this.Load += new System.EventHandler(this.Meniu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.meniuBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cantinaScoliiDataSet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private CantinaScoliiDataSet cantinaScoliiDataSet;
        private System.Windows.Forms.BindingSource meniuBindingSource;
        private CantinaScoliiDataSetTableAdapters.MeniuTableAdapter meniuTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn felulIDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn caloriiFelulIDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn felulIIDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn caloriiFelulIIDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn desertDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn caloriiFelulIIIDataGridViewTextBoxColumn;
        private System.Windows.Forms.Label datalabel;
        private System.Windows.Forms.Label felul1label;
        private System.Windows.Forms.Label felul2label;
        private System.Windows.Forms.Label desertlabel;
        private System.Windows.Forms.Label totalcalorii;
        private System.Windows.Forms.Button next;
        private System.Windows.Forms.Button back;
    }
}