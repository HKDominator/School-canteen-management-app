
namespace Cantina
{
    partial class ModificaMeniu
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.back = new System.Windows.Forms.Button();
            this.next = new System.Windows.Forms.Button();
            this.totalcalorii = new System.Windows.Forms.Label();
            this.desertlabel = new System.Windows.Forms.Label();
            this.felul2label = new System.Windows.Forms.Label();
            this.felul1label = new System.Windows.Forms.Label();
            this.datalabel = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.dataDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.felulIDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.caloriiFelulIDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.felulIIDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.caloriiFelulIIDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.desertDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.caloriiFelulIIIDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.meniuBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.cantinaScoliiDataSet = new Cantina.CantinaScoliiDataSet();
            this.meniuBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.meniuTableAdapter = new Cantina.CantinaScoliiDataSetTableAdapters.MeniuTableAdapter();
            this.felul1combo = new System.Windows.Forms.ComboBox();
            this.felul1BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.meniuFelul1BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.felul_1TableAdapter = new Cantina.CantinaScoliiDataSetTableAdapters.Felul_1TableAdapter();
            this.felul2combo = new System.Windows.Forms.ComboBox();
            this.felul2BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.meniuFelul2BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.felul_2TableAdapter = new Cantina.CantinaScoliiDataSetTableAdapters.Felul_2TableAdapter();
            this.desertcombo = new System.Windows.Forms.ComboBox();
            this.desertBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.meniuDesertBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.desertTableAdapter = new Cantina.CantinaScoliiDataSetTableAdapters.DesertTableAdapter();
            this.iconButton1 = new FontAwesome.Sharp.IconButton();
            this.meniuFelul1BindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.meniuBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cantinaScoliiDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.meniuBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.felul1BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.meniuFelul1BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.felul2BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.meniuFelul2BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.desertBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.meniuDesertBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.meniuFelul1BindingSource1)).BeginInit();
            this.SuspendLayout();
            // 
            // back
            // 
            this.back.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(208)))), ((int)(((byte)(186)))));
            this.back.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.back.ForeColor = System.Drawing.Color.SaddleBrown;
            this.back.Location = new System.Drawing.Point(616, 168);
            this.back.Name = "back";
            this.back.Size = new System.Drawing.Size(181, 51);
            this.back.TabIndex = 16;
            this.back.Text = "Ziua anterioară";
            this.back.UseVisualStyleBackColor = false;
            this.back.Click += new System.EventHandler(this.back_Click);
            // 
            // next
            // 
            this.next.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(208)))), ((int)(((byte)(186)))));
            this.next.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.next.ForeColor = System.Drawing.Color.SaddleBrown;
            this.next.Location = new System.Drawing.Point(887, 168);
            this.next.Name = "next";
            this.next.Size = new System.Drawing.Size(183, 51);
            this.next.TabIndex = 15;
            this.next.Text = "Următoarea zi";
            this.next.UseVisualStyleBackColor = false;
            this.next.Click += new System.EventHandler(this.next_Click);
            // 
            // totalcalorii
            // 
            this.totalcalorii.AutoSize = true;
            this.totalcalorii.Font = new System.Drawing.Font("Bookman Old Style", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totalcalorii.ForeColor = System.Drawing.Color.SaddleBrown;
            this.totalcalorii.Location = new System.Drawing.Point(118, 347);
            this.totalcalorii.Name = "totalcalorii";
            this.totalcalorii.Size = new System.Drawing.Size(145, 28);
            this.totalcalorii.TabIndex = 14;
            this.totalcalorii.Text = "În data de ";
            // 
            // desertlabel
            // 
            this.desertlabel.AutoSize = true;
            this.desertlabel.Font = new System.Drawing.Font("Bookman Old Style", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.desertlabel.ForeColor = System.Drawing.Color.SaddleBrown;
            this.desertlabel.Location = new System.Drawing.Point(78, 279);
            this.desertlabel.Name = "desertlabel";
            this.desertlabel.Size = new System.Drawing.Size(256, 28);
            this.desertlabel.TabIndex = 13;
            this.desertlabel.Text = "Pentru desert este: ";
            // 
            // felul2label
            // 
            this.felul2label.AutoSize = true;
            this.felul2label.Font = new System.Drawing.Font("Bookman Old Style", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.felul2label.ForeColor = System.Drawing.Color.SaddleBrown;
            this.felul2label.Location = new System.Drawing.Point(80, 230);
            this.felul2label.Name = "felul2label";
            this.felul2label.Size = new System.Drawing.Size(254, 28);
            this.felul2label.TabIndex = 12;
            this.felul2label.Text = "Pentru felul II este:";
            // 
            // felul1label
            // 
            this.felul1label.AutoSize = true;
            this.felul1label.Font = new System.Drawing.Font("Bookman Old Style", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.felul1label.ForeColor = System.Drawing.Color.SaddleBrown;
            this.felul1label.Location = new System.Drawing.Point(81, 181);
            this.felul1label.Name = "felul1label";
            this.felul1label.Size = new System.Drawing.Size(252, 28);
            this.felul1label.TabIndex = 11;
            this.felul1label.Text = "Pentru felul I este: ";
            this.felul1label.Click += new System.EventHandler(this.felul1label_Click);
            // 
            // datalabel
            // 
            this.datalabel.AutoSize = true;
            this.datalabel.Font = new System.Drawing.Font("Bookman Old Style", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.datalabel.ForeColor = System.Drawing.Color.SaddleBrown;
            this.datalabel.Location = new System.Drawing.Point(57, 103);
            this.datalabel.Name = "datalabel";
            this.datalabel.Size = new System.Drawing.Size(145, 28);
            this.datalabel.TabIndex = 10;
            this.datalabel.Text = "În data de:";
            this.datalabel.Click += new System.EventHandler(this.datalabel_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Bookman Old Style", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label1.Location = new System.Drawing.Point(178, 35);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(656, 47);
            this.label1.TabIndex = 9;
            this.label1.Text = "Acesta este meniul săptămânii";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToOrderColumns = true;
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(220)))), ((int)(((byte)(207)))));
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dataGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(220)))), ((int)(((byte)(207)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Bookman Old Style", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.SaddleBrown;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.SandyBrown;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataDataGridViewTextBoxColumn,
            this.felulIDataGridViewTextBoxColumn,
            this.caloriiFelulIDataGridViewTextBoxColumn,
            this.felulIIDataGridViewTextBoxColumn,
            this.caloriiFelulIIDataGridViewTextBoxColumn,
            this.desertDataGridViewTextBoxColumn,
            this.caloriiFelulIIIDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.meniuBindingSource1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(220)))), ((int)(((byte)(207)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Bookman Old Style", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.SaddleBrown;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.SandyBrown;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(220)))), ((int)(((byte)(207)))));
            this.dataGridView1.Location = new System.Drawing.Point(123, 413);
            this.dataGridView1.Name = "dataGridView1";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(220)))), ((int)(((byte)(207)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Bookman Old Style", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.SaddleBrown;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.SandyBrown;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.Size = new System.Drawing.Size(913, 246);
            this.dataGridView1.TabIndex = 17;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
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
            // meniuBindingSource1
            // 
            this.meniuBindingSource1.DataMember = "Meniu";
            this.meniuBindingSource1.DataSource = this.cantinaScoliiDataSet;
            // 
            // cantinaScoliiDataSet
            // 
            this.cantinaScoliiDataSet.DataSetName = "CantinaScoliiDataSet";
            this.cantinaScoliiDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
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
            // felul1combo
            // 
            this.felul1combo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(208)))), ((int)(((byte)(186)))));
            this.felul1combo.DataSource = this.felul1BindingSource;
            this.felul1combo.DisplayMember = "Denumire";
            this.felul1combo.Font = new System.Drawing.Font("Arial Narrow", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.felul1combo.FormattingEnabled = true;
            this.felul1combo.Location = new System.Drawing.Point(357, 178);
            this.felul1combo.Name = "felul1combo";
            this.felul1combo.Size = new System.Drawing.Size(202, 31);
            this.felul1combo.TabIndex = 18;
            this.felul1combo.ValueMember = "Denumire";
            this.felul1combo.SelectedIndexChanged += new System.EventHandler(this.felul1combo_SelectedIndexChanged);
            // 
            // felul1BindingSource
            // 
            this.felul1BindingSource.DataMember = "Felul_1";
            this.felul1BindingSource.DataSource = this.cantinaScoliiDataSet;
            // 
            // meniuFelul1BindingSource
            // 
            this.meniuFelul1BindingSource.DataMember = "Meniu_Felul_1";
            this.meniuFelul1BindingSource.DataSource = this.meniuBindingSource;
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
            this.felul2combo.Font = new System.Drawing.Font("Arial Narrow", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.felul2combo.FormattingEnabled = true;
            this.felul2combo.Location = new System.Drawing.Point(357, 230);
            this.felul2combo.Name = "felul2combo";
            this.felul2combo.Size = new System.Drawing.Size(202, 31);
            this.felul2combo.TabIndex = 19;
            this.felul2combo.ValueMember = "Denumire";
            this.felul2combo.SelectedIndexChanged += new System.EventHandler(this.comboBox2_SelectedIndexChanged);
            // 
            // felul2BindingSource
            // 
            this.felul2BindingSource.DataMember = "Felul 2";
            this.felul2BindingSource.DataSource = this.cantinaScoliiDataSet;
            // 
            // meniuFelul2BindingSource
            // 
            this.meniuFelul2BindingSource.DataMember = "Meniu_Felul 2";
            this.meniuFelul2BindingSource.DataSource = this.meniuBindingSource;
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
            this.desertcombo.Font = new System.Drawing.Font("Arial Narrow", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.desertcombo.FormattingEnabled = true;
            this.desertcombo.Location = new System.Drawing.Point(357, 279);
            this.desertcombo.Name = "desertcombo";
            this.desertcombo.Size = new System.Drawing.Size(202, 31);
            this.desertcombo.TabIndex = 20;
            this.desertcombo.ValueMember = "Denumire";
            this.desertcombo.SelectedIndexChanged += new System.EventHandler(this.desertcombo_SelectedIndexChanged);
            // 
            // desertBindingSource
            // 
            this.desertBindingSource.DataMember = "Desert";
            this.desertBindingSource.DataSource = this.cantinaScoliiDataSet;
            // 
            // meniuDesertBindingSource
            // 
            this.meniuDesertBindingSource.DataMember = "Meniu_Desert";
            this.meniuDesertBindingSource.DataSource = this.meniuBindingSource;
            // 
            // desertTableAdapter
            // 
            this.desertTableAdapter.ClearBeforeFill = true;
            // 
            // iconButton1
            // 
            this.iconButton1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(208)))), ((int)(((byte)(186)))));
            this.iconButton1.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iconButton1.ForeColor = System.Drawing.Color.SaddleBrown;
            this.iconButton1.IconChar = FontAwesome.Sharp.IconChar.Upload;
            this.iconButton1.IconColor = System.Drawing.Color.SaddleBrown;
            this.iconButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButton1.Location = new System.Drawing.Point(761, 237);
            this.iconButton1.Name = "iconButton1";
            this.iconButton1.Size = new System.Drawing.Size(172, 73);
            this.iconButton1.TabIndex = 21;
            this.iconButton1.Text = "Actualizează";
            this.iconButton1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.iconButton1.UseVisualStyleBackColor = false;
            this.iconButton1.Click += new System.EventHandler(this.iconButton1_Click);
            // 
            // meniuFelul1BindingSource1
            // 
            this.meniuFelul1BindingSource1.DataMember = "Meniu_Felul_1";
            this.meniuFelul1BindingSource1.DataSource = this.meniuBindingSource;
            // 
            // ModificaMeniu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(220)))), ((int)(((byte)(207)))));
            this.ClientSize = new System.Drawing.Size(1230, 689);
            this.Controls.Add(this.iconButton1);
            this.Controls.Add(this.desertcombo);
            this.Controls.Add(this.felul2combo);
            this.Controls.Add(this.felul1combo);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.back);
            this.Controls.Add(this.next);
            this.Controls.Add(this.totalcalorii);
            this.Controls.Add(this.desertlabel);
            this.Controls.Add(this.felul2label);
            this.Controls.Add(this.felul1label);
            this.Controls.Add(this.datalabel);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ModificaMeniu";
            this.Text = "ModificaMeniu";
            this.Load += new System.EventHandler(this.ModificaMeniu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.meniuBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cantinaScoliiDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.meniuBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.felul1BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.meniuFelul1BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.felul2BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.meniuFelul2BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.desertBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.meniuDesertBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.meniuFelul1BindingSource1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button back;
        private System.Windows.Forms.Button next;
        private System.Windows.Forms.Label totalcalorii;
        private System.Windows.Forms.Label desertlabel;
        private System.Windows.Forms.Label felul2label;
        private System.Windows.Forms.Label felul1label;
        private System.Windows.Forms.Label datalabel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private CantinaScoliiDataSet cantinaScoliiDataSet;
        private System.Windows.Forms.BindingSource meniuBindingSource;
        private CantinaScoliiDataSetTableAdapters.MeniuTableAdapter meniuTableAdapter;
        private System.Windows.Forms.ComboBox felul1combo;
        private CantinaScoliiDataSetTableAdapters.Felul_1TableAdapter felul_1TableAdapter;
        private System.Windows.Forms.ComboBox felul2combo;
        private System.Windows.Forms.BindingSource meniuFelul2BindingSource;
        private CantinaScoliiDataSetTableAdapters.Felul_2TableAdapter felul_2TableAdapter;
        private System.Windows.Forms.ComboBox desertcombo;
        private System.Windows.Forms.BindingSource meniuDesertBindingSource;
        private CantinaScoliiDataSetTableAdapters.DesertTableAdapter desertTableAdapter;
        private FontAwesome.Sharp.IconButton iconButton1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn felulIDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn caloriiFelulIDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn felulIIDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn caloriiFelulIIDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn desertDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn caloriiFelulIIIDataGridViewTextBoxColumn;
        private System.Windows.Forms.BindingSource meniuBindingSource1;
        private System.Windows.Forms.BindingSource meniuFelul1BindingSource;
        private System.Windows.Forms.BindingSource meniuFelul1BindingSource1;
        private System.Windows.Forms.BindingSource felul1BindingSource;
        private System.Windows.Forms.BindingSource felul2BindingSource;
        private System.Windows.Forms.BindingSource desertBindingSource;
    }
}