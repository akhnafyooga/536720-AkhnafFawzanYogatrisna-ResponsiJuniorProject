namespace _536720_AkhnafFawzanYogatrisna_ResponsiJuniorProject
{
    namespace YOUR_NAMESPACE
    {
        partial class Form1
        {
            private System.ComponentModel.IContainer components = null;

            protected override void Dispose(bool disposing)
            {
                if (disposing && (components != null)) components.Dispose();
                base.Dispose(disposing);
            }

            private void InitializeComponent()
            {
                this.lblLogo = new System.Windows.Forms.Label();
                this.lblTitle = new System.Windows.Forms.Label();
                this.lblSubtitle = new System.Windows.Forms.Label();
                this.lblDevData = new System.Windows.Forms.Label();
                this.lblNama = new System.Windows.Forms.Label();
                this.lblProject = new System.Windows.Forms.Label();
                this.lblStatus = new System.Windows.Forms.Label();
                this.textBox1 = new System.Windows.Forms.TextBox();
                this.comboBox1 = new System.Windows.Forms.ComboBox();
                this.comboBox2 = new System.Windows.Forms.ComboBox();
                this.lblPerfData = new System.Windows.Forms.Label();
                this.lblFeatures = new System.Windows.Forms.Label();
                this.lblBugs = new System.Windows.Forms.Label();
                this.textBox2 = new System.Windows.Forms.TextBox();
                this.textBox3 = new System.Windows.Forms.TextBox();
                this.btn_Insert = new System.Windows.Forms.Button();
                this.btn_Update = new System.Windows.Forms.Button();
                this.btn_Delete = new System.Windows.Forms.Button();
                this.lblList = new System.Windows.Forms.Label();
                this.dataGridView1 = new System.Windows.Forms.DataGridView();
                ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
                this.SuspendLayout();

                this.lblLogo.AutoSize = true;
                this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
                this.lblLogo.Location = new System.Drawing.Point(43, 28);
                this.lblLogo.Name = "lblLogo";
                this.lblLogo.Text = "LOGO";

                this.lblTitle.AutoSize = true;
                this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
                this.lblTitle.Location = new System.Drawing.Point(210, 26);
                this.lblTitle.Name = "lblTitle";
                this.lblTitle.Text = "App Title";

                this.lblSubtitle.AutoSize = true;
                this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 7.5F);
                this.lblSubtitle.Location = new System.Drawing.Point(168, 55);
                this.lblSubtitle.Name = "lblSubtitle";
                this.lblSubtitle.Text = "Developer Team Performance Tracker";

                this.lblDevData.AutoSize = true;
                this.lblDevData.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
                this.lblDevData.Location = new System.Drawing.Point(41, 77);
                this.lblDevData.Name = "lblDevData";
                this.lblDevData.Text = "DEVELOPER DATA";

                this.lblNama.AutoSize = true;
                this.lblNama.Font = new System.Drawing.Font("Segoe UI", 7.5F);
                this.lblNama.Location = new System.Drawing.Point(41, 101);
                this.lblNama.Name = "lblNama";
                this.lblNama.Text = "Developer Name";

                this.lblProject.AutoSize = true;
                this.lblProject.Font = new System.Drawing.Font("Segoe UI", 7.5F);
                this.lblProject.Location = new System.Drawing.Point(41, 125);
                this.lblProject.Name = "lblProject";
                this.lblProject.Text = "Select Project";

                this.lblStatus.AutoSize = true;
                this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 7.5F);
                this.lblStatus.Location = new System.Drawing.Point(41, 149);
                this.lblStatus.Name = "lblStatus";
                this.lblStatus.Text = "Contract Status";

                this.textBox1.Location = new System.Drawing.Point(134, 96);
                this.textBox1.Name = "textBox1";
                this.textBox1.Size = new System.Drawing.Size(146, 23);
                this.textBox1.TabIndex = 0;

                this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
                this.comboBox1.Location = new System.Drawing.Point(134, 121);
                this.comboBox1.Name = "comboBox1";
                this.comboBox1.Size = new System.Drawing.Size(146, 23);
                this.comboBox1.TabIndex = 1;

                this.comboBox2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
                this.comboBox2.Location = new System.Drawing.Point(134, 146);
                this.comboBox2.Name = "comboBox2";
                this.comboBox2.Size = new System.Drawing.Size(146, 23);
                this.comboBox2.TabIndex = 2;

                this.lblPerfData.AutoSize = true;
                this.lblPerfData.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
                this.lblPerfData.Location = new System.Drawing.Point(41, 179);
                this.lblPerfData.Name = "lblPerfData";
                this.lblPerfData.Text = "PERFORMANCE DATA";

                this.lblFeatures.AutoSize = true;
                this.lblFeatures.Font = new System.Drawing.Font("Segoe UI", 7.5F);
                this.lblFeatures.Location = new System.Drawing.Point(41, 204);
                this.lblFeatures.Name = "lblFeatures";
                this.lblFeatures.Text = "Features Done";

                this.lblBugs.AutoSize = true;
                this.lblBugs.Font = new System.Drawing.Font("Segoe UI", 7.5F);
                this.lblBugs.Location = new System.Drawing.Point(41, 227);
                this.lblBugs.Name = "lblBugs";
                this.lblBugs.Text = "Bug Count";

                this.textBox2.Location = new System.Drawing.Point(134, 200);
                this.textBox2.Name = "textBox2";
                this.textBox2.Size = new System.Drawing.Size(146, 23);
                this.textBox2.TabIndex = 3;

                this.textBox3.Location = new System.Drawing.Point(134, 225);
                this.textBox3.Name = "textBox3";
                this.textBox3.Size = new System.Drawing.Size(146, 23);
                this.textBox3.TabIndex = 4;

                this.btn_Insert.Font = new System.Drawing.Font("Segoe UI", 7.5F);
                this.btn_Insert.Location = new System.Drawing.Point(99, 264);
                this.btn_Insert.Name = "btn_Insert";
                this.btn_Insert.Size = new System.Drawing.Size(58, 23);
                this.btn_Insert.TabIndex = 5;
                this.btn_Insert.Text = "INSERT";
                this.btn_Insert.UseVisualStyleBackColor = true;
                this.btn_Insert.Click += new System.EventHandler(this.btn_Insert_Click);

                this.btn_Update.Font = new System.Drawing.Font("Segoe UI", 7.5F);
                this.btn_Update.Location = new System.Drawing.Point(179, 264);
                this.btn_Update.Name = "btn_Update";
                this.btn_Update.Size = new System.Drawing.Size(58, 23);
                this.btn_Update.TabIndex = 6;
                this.btn_Update.Text = "UPDATE";
                this.btn_Update.UseVisualStyleBackColor = true;
                this.btn_Update.Click += new System.EventHandler(this.btn_Update_Click);

                this.btn_Delete.Font = new System.Drawing.Font("Segoe UI", 7.5F);
                this.btn_Delete.Location = new System.Drawing.Point(260, 264);
                this.btn_Delete.Name = "btn_Delete";
                this.btn_Delete.Size = new System.Drawing.Size(58, 23);
                this.btn_Delete.TabIndex = 7;
                this.btn_Delete.Text = "DELETE";
                this.btn_Delete.UseVisualStyleBackColor = true;
                this.btn_Delete.Click += new System.EventHandler(this.btn_Delete_Click);

                this.lblList.AutoSize = true;
                this.lblList.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
                this.lblList.Location = new System.Drawing.Point(41, 303);
                this.lblList.Name = "lblList";
                this.lblList.Text = "TEAM PERFORMANCE LIST";

                this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
                this.dataGridView1.Location = new System.Drawing.Point(39, 323);
                this.dataGridView1.Name = "dataGridView1";
                this.dataGridView1.ReadOnly = true;
                this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
                this.dataGridView1.Size = new System.Drawing.Size(333, 118);
                this.dataGridView1.TabIndex = 8;
                this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);

                this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
                this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
                this.ClientSize = new System.Drawing.Size(411, 455);
                this.Controls.Add(this.lblLogo);
                this.Controls.Add(this.lblTitle);
                this.Controls.Add(this.lblSubtitle);
                this.Controls.Add(this.lblDevData);
                this.Controls.Add(this.lblNama);
                this.Controls.Add(this.lblProject);
                this.Controls.Add(this.lblStatus);
                this.Controls.Add(this.textBox1);
                this.Controls.Add(this.comboBox1);
                this.Controls.Add(this.comboBox2);
                this.Controls.Add(this.lblPerfData);
                this.Controls.Add(this.lblFeatures);
                this.Controls.Add(this.lblBugs);
                this.Controls.Add(this.textBox2);
                this.Controls.Add(this.textBox3);
                this.Controls.Add(this.btn_Insert);
                this.Controls.Add(this.btn_Update);
                this.Controls.Add(this.btn_Delete);
                this.Controls.Add(this.lblList);
                this.Controls.Add(this.dataGridView1);
                this.Name = "Form1";
                this.Text = "Form1";
                this.Load += new System.EventHandler(this.Form1_Load);
                ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
                this.ResumeLayout(false);
                this.PerformLayout();
            }

            private System.Windows.Forms.Label lblLogo;
            private System.Windows.Forms.Label lblTitle;
            private System.Windows.Forms.Label lblSubtitle;
            private System.Windows.Forms.Label lblDevData;
            private System.Windows.Forms.Label lblNama;
            private System.Windows.Forms.Label lblProject;
            private System.Windows.Forms.Label lblStatus;
            private System.Windows.Forms.TextBox textBox1;
            private System.Windows.Forms.ComboBox comboBox1;
            private System.Windows.Forms.ComboBox comboBox2;
            private System.Windows.Forms.Label lblPerfData;
            private System.Windows.Forms.Label lblFeatures;
            private System.Windows.Forms.Label lblBugs;
            private System.Windows.Forms.TextBox textBox2;
            private System.Windows.Forms.TextBox textBox3;
            private System.Windows.Forms.Button btn_Insert;
            private System.Windows.Forms.Button btn_Update;
            private System.Windows.Forms.Button btn_Delete;
            private System.Windows.Forms.Label lblList;
            private System.Windows.Forms.DataGridView dataGridView1;
        }
    }