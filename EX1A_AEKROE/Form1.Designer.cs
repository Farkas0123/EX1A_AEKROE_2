namespace EX1A_AEKROE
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
            dataGridView1 = new DataGridView();
            buttonLoad = new Button();
            labelName = new Label();
            textBoxName = new TextBox();
            textBoxDist = new TextBox();
            labelDistance = new Label();
            textBoxMagn = new TextBox();
            labelMagnitude = new Label();
            textBoxType = new TextBox();
            labelType = new Label();
            textBoxConst = new TextBox();
            labelConst = new Label();
            button1 = new Button();
            dataGridViewUpper = new DataGridView();
            dataGridViewBottom = new DataGridView();
            buttonStats = new Button();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewUpper).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewBottom).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 97);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(274, 454);
            dataGridView1.TabIndex = 0;
            // 
            // buttonLoad
            // 
            buttonLoad.BackColor = Color.Yellow;
            buttonLoad.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            buttonLoad.ForeColor = Color.Red;
            buttonLoad.Location = new Point(12, 36);
            buttonLoad.Name = "buttonLoad";
            buttonLoad.Size = new Size(168, 43);
            buttonLoad.TabIndex = 1;
            buttonLoad.Text = "LOAD";
            buttonLoad.UseVisualStyleBackColor = false;
            buttonLoad.Click += buttonLoad_Click;
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Location = new Point(307, 106);
            labelName.Name = "labelName";
            labelName.Size = new Size(62, 15);
            labelName.TabIndex = 2;
            labelName.Text = "Star Name";
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(307, 124);
            textBoxName.Name = "textBoxName";
            textBoxName.PlaceholderText = "String...";
            textBoxName.Size = new Size(165, 23);
            textBoxName.TabIndex = 3;
            // 
            // textBoxDist
            // 
            textBoxDist.Location = new Point(307, 170);
            textBoxDist.Name = "textBoxDist";
            textBoxDist.PlaceholderText = "Integer...";
            textBoxDist.Size = new Size(165, 23);
            textBoxDist.TabIndex = 5;
            // 
            // labelDistance
            // 
            labelDistance.AutoSize = true;
            labelDistance.Location = new Point(307, 152);
            labelDistance.Name = "labelDistance";
            labelDistance.Size = new Size(72, 15);
            labelDistance.TabIndex = 4;
            labelDistance.Text = "Distance (ly)";
            // 
            // textBoxMagn
            // 
            textBoxMagn.Location = new Point(307, 214);
            textBoxMagn.Name = "textBoxMagn";
            textBoxMagn.PlaceholderText = "Decimal...";
            textBoxMagn.Size = new Size(165, 23);
            textBoxMagn.TabIndex = 7;
            // 
            // labelMagnitude
            // 
            labelMagnitude.AutoSize = true;
            labelMagnitude.Location = new Point(307, 196);
            labelMagnitude.Name = "labelMagnitude";
            labelMagnitude.Size = new Size(65, 15);
            labelMagnitude.TabIndex = 6;
            labelMagnitude.Text = "Magnitude";
            // 
            // textBoxType
            // 
            textBoxType.Location = new Point(307, 258);
            textBoxType.Name = "textBoxType";
            textBoxType.PlaceholderText = "String...";
            textBoxType.Size = new Size(165, 23);
            textBoxType.TabIndex = 9;
            // 
            // labelType
            // 
            labelType.AutoSize = true;
            labelType.Location = new Point(307, 240);
            labelType.Name = "labelType";
            labelType.Size = new Size(77, 15);
            labelType.TabIndex = 8;
            labelType.Text = "Spectral Type";
            // 
            // textBoxConst
            // 
            textBoxConst.Location = new Point(307, 302);
            textBoxConst.Name = "textBoxConst";
            textBoxConst.PlaceholderText = "String...";
            textBoxConst.Size = new Size(165, 23);
            textBoxConst.TabIndex = 11;
            // 
            // labelConst
            // 
            labelConst.AutoSize = true;
            labelConst.Location = new Point(307, 284);
            labelConst.Name = "labelConst";
            labelConst.Size = new Size(77, 15);
            labelConst.TabIndex = 10;
            labelConst.Text = "Constellation";
            // 
            // button1
            // 
            button1.BackColor = Color.Yellow;
            button1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            button1.ForeColor = Color.Red;
            button1.Location = new Point(307, 331);
            button1.Name = "button1";
            button1.Size = new Size(165, 43);
            button1.TabIndex = 12;
            button1.Text = "ADD NEW";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // dataGridViewUpper
            // 
            dataGridViewUpper.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewUpper.Location = new Point(540, 97);
            dataGridViewUpper.Name = "dataGridViewUpper";
            dataGridViewUpper.Size = new Size(491, 202);
            dataGridViewUpper.TabIndex = 13;
            // 
            // dataGridViewBottom
            // 
            dataGridViewBottom.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewBottom.Location = new Point(541, 377);
            dataGridViewBottom.Name = "dataGridViewBottom";
            dataGridViewBottom.Size = new Size(490, 174);
            dataGridViewBottom.TabIndex = 14;
            // 
            // buttonStats
            // 
            buttonStats.BackColor = Color.Yellow;
            buttonStats.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            buttonStats.ForeColor = Color.Red;
            buttonStats.Location = new Point(539, 34);
            buttonStats.Name = "buttonStats";
            buttonStats.Size = new Size(175, 45);
            buttonStats.TabIndex = 15;
            buttonStats.Text = "STATS";
            buttonStats.UseVisualStyleBackColor = false;
            buttonStats.Click += buttonStats_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Yellow;
            button2.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            button2.ForeColor = Color.Red;
            button2.Location = new Point(541, 331);
            button2.Name = "button2";
            button2.Size = new Size(379, 43);
            button2.TabIndex = 16;
            button2.Text = "GET INFO ABOUT CONSTELLATION";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1071, 563);
            Controls.Add(button2);
            Controls.Add(buttonStats);
            Controls.Add(dataGridViewBottom);
            Controls.Add(dataGridViewUpper);
            Controls.Add(button1);
            Controls.Add(textBoxConst);
            Controls.Add(labelConst);
            Controls.Add(textBoxType);
            Controls.Add(labelType);
            Controls.Add(textBoxMagn);
            Controls.Add(labelMagnitude);
            Controls.Add(textBoxDist);
            Controls.Add(labelDistance);
            Controls.Add(textBoxName);
            Controls.Add(labelName);
            Controls.Add(buttonLoad);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewUpper).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewBottom).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button buttonLoad;
        private Label labelName;
        private TextBox textBoxName;
        private TextBox textBoxDist;
        private Label labelDistance;
        private TextBox textBoxMagn;
        private Label labelMagnitude;
        private TextBox textBoxType;
        private Label labelType;
        private TextBox textBoxConst;
        private Label labelConst;
        private Button button1;
        private DataGridView dataGridViewUpper;
        private DataGridView dataGridViewBottom;
        private Button buttonStats;
        private Button button2;
    }
}
