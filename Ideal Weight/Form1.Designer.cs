namespace Ideal_Weight
{
    partial class IdealWeight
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
            numericUpDownAge = new NumericUpDown();
            label2 = new Label();
            comboBoxGender = new ComboBox();
            numericUpDownHeight = new NumericUpDown();
            label3 = new Label();
            numericUpDownWeight = new NumericUpDown();
            label4 = new Label();
            comboBoxPAL = new ComboBox();
            label5 = new Label();
            label6 = new Label();
            textBoxBMI = new TextBox();
            textBoxResult = new TextBox();
            buttonStart = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDownAge).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownHeight).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownWeight).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(27, 36);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(60, 31);
            label1.TabIndex = 0;
            label1.Text = "Age:";
            label1.Click += label1_Click;
            // 
            // numericUpDownAge
            // 
            numericUpDownAge.Location = new Point(27, 84);
            numericUpDownAge.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            numericUpDownAge.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownAge.Name = "numericUpDownAge";
            numericUpDownAge.Size = new Size(507, 38);
            numericUpDownAge.TabIndex = 1;
            numericUpDownAge.Value = new decimal(new int[] { 20, 0, 0, 0 });
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(27, 153);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(94, 31);
            label2.TabIndex = 2;
            label2.Text = "Gender:";
            // 
            // comboBoxGender
            // 
            comboBoxGender.FormattingEnabled = true;
            comboBoxGender.Items.AddRange(new object[] { "Male", "Female" });
            comboBoxGender.Location = new Point(27, 200);
            comboBoxGender.Name = "comboBoxGender";
            comboBoxGender.Size = new Size(507, 39);
            comboBoxGender.TabIndex = 3;
            // 
            // numericUpDownHeight
            // 
            numericUpDownHeight.Location = new Point(27, 314);
            numericUpDownHeight.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            numericUpDownHeight.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownHeight.Name = "numericUpDownHeight";
            numericUpDownHeight.Size = new Size(507, 38);
            numericUpDownHeight.TabIndex = 5;
            numericUpDownHeight.Value = new decimal(new int[] { 170, 0, 0, 0 });
            numericUpDownHeight.ValueChanged += numericUpDownHeight_ValueChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(27, 266);
            label3.Margin = new Padding(5, 0, 5, 0);
            label3.Name = "label3";
            label3.Size = new Size(139, 31);
            label3.TabIndex = 4;
            label3.Text = "Height (cm):";
            // 
            // numericUpDownWeight
            // 
            numericUpDownWeight.Location = new Point(27, 429);
            numericUpDownWeight.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            numericUpDownWeight.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownWeight.Name = "numericUpDownWeight";
            numericUpDownWeight.Size = new Size(507, 38);
            numericUpDownWeight.TabIndex = 7;
            numericUpDownWeight.Value = new decimal(new int[] { 80, 0, 0, 0 });
            numericUpDownWeight.ValueChanged += numericUpDownWeight_ValueChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(27, 381);
            label4.Margin = new Padding(5, 0, 5, 0);
            label4.Name = "label4";
            label4.Size = new Size(137, 31);
            label4.TabIndex = 6;
            label4.Text = "Weight (kg):";
            // 
            // comboBoxPAL
            // 
            comboBoxPAL.FormattingEnabled = true;
            comboBoxPAL.Items.AddRange(new object[] { "1", "2", "3", "4" });
            comboBoxPAL.Location = new Point(27, 643);
            comboBoxPAL.Name = "comboBoxPAL";
            comboBoxPAL.Size = new Size(507, 39);
            comboBoxPAL.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(27, 591);
            label5.Margin = new Padding(5, 0, 5, 0);
            label5.Name = "label5";
            label5.Size = new Size(294, 31);
            label5.TabIndex = 8;
            label5.Text = "Physical Activity Level (1-4):";
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(27, 486);
            label6.Margin = new Padding(5, 0, 5, 0);
            label6.Name = "label6";
            label6.Size = new Size(59, 31);
            label6.TabIndex = 11;
            label6.Text = "BMI:";
            // 
            // textBoxBMI
            // 
            textBoxBMI.Location = new Point(27, 529);
            textBoxBMI.Name = "textBoxBMI";
            textBoxBMI.ReadOnly = true;
            textBoxBMI.Size = new Size(507, 38);
            textBoxBMI.TabIndex = 12;
            // 
            // textBoxResult
            // 
            textBoxResult.Font = new Font("Segoe UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxResult.Location = new Point(38, 817);
            textBoxResult.Name = "textBoxResult";
            textBoxResult.ReadOnly = true;
            textBoxResult.Size = new Size(507, 57);
            textBoxResult.TabIndex = 13;
            textBoxResult.TextChanged += textBoxResult_TextChanged;
            // 
            // buttonStart
            // 
            buttonStart.Location = new Point(27, 721);
            buttonStart.Name = "buttonStart";
            buttonStart.Size = new Size(518, 71);
            buttonStart.TabIndex = 14;
            buttonStart.Text = "Start";
            buttonStart.UseVisualStyleBackColor = true;
            buttonStart.Click += buttonStart_Click_1;
            // 
            // IdealWeight
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(738, 905);
            Controls.Add(buttonStart);
            Controls.Add(textBoxResult);
            Controls.Add(textBoxBMI);
            Controls.Add(label6);
            Controls.Add(comboBoxPAL);
            Controls.Add(label5);
            Controls.Add(numericUpDownWeight);
            Controls.Add(label4);
            Controls.Add(numericUpDownHeight);
            Controls.Add(label3);
            Controls.Add(comboBoxGender);
            Controls.Add(label2);
            Controls.Add(numericUpDownAge);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(5);
            Name = "IdealWeight";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ideal Weight";
            Load += IdealWeight_Load;
            ((System.ComponentModel.ISupportInitialize)numericUpDownAge).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownHeight).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownWeight).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private NumericUpDown numericUpDownAge;
        private Label label2;
        private ComboBox comboBoxGender;
        private NumericUpDown numericUpDownHeight;
        private Label label3;
        private NumericUpDown numericUpDownWeight;
        private Label label4;
        private ComboBox comboBoxPAL;
        private Label label5;
        private Label label6;
        private TextBox textBoxBMI;
        private TextBox textBoxResult;
        private Button buttonStart;
    }
}
