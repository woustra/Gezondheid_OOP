namespace gezondheid_OOP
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
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            tabPage2 = new TabPage();
            Sport_label = new Label();
            Fruit_label = new Label();
            Naam_label = new Label();
            Naam = new TextBox();
            groupBox1 = new GroupBox();
            MinderDan_1 = new RadioButton();
            radioButton2 = new RadioButton();
            radioButton3 = new RadioButton();
            radioButton5 = new RadioButton();
            radioButton4 = new RadioButton();
            Sporten = new ComboBox();
            button2 = new Button();
            tabControl1.SuspendLayout();
            tabPage2.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(23, 26);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(751, 412);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(743, 379);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Home";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(button2);
            tabPage2.Controls.Add(Sporten);
            tabPage2.Controls.Add(groupBox1);
            tabPage2.Controls.Add(Naam);
            tabPage2.Controls.Add(Sport_label);
            tabPage2.Controls.Add(Fruit_label);
            tabPage2.Controls.Add(Naam_label);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(743, 379);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Deelname";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // Sport_label
            // 
            Sport_label.AutoSize = true;
            Sport_label.Location = new Point(105, 199);
            Sport_label.Name = "Sport_label";
            Sport_label.Size = new Size(45, 20);
            Sport_label.TabIndex = 2;
            Sport_label.Text = "Sport";
            // 
            // Fruit_label
            // 
            Fruit_label.AutoSize = true;
            Fruit_label.Location = new Point(105, 142);
            Fruit_label.Name = "Fruit_label";
            Fruit_label.Size = new Size(38, 20);
            Fruit_label.TabIndex = 1;
            Fruit_label.Text = "Fruit";
            // 
            // Naam_label
            // 
            Naam_label.AutoSize = true;
            Naam_label.Location = new Point(105, 86);
            Naam_label.Name = "Naam_label";
            Naam_label.Size = new Size(49, 20);
            Naam_label.TabIndex = 0;
            Naam_label.Text = "Naam";
            // 
            // Naam
            // 
            Naam.Location = new Point(230, 79);
            Naam.Name = "Naam";
            Naam.Size = new Size(256, 27);
            Naam.TabIndex = 5;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(MinderDan_1);
            groupBox1.Controls.Add(radioButton2);
            groupBox1.Controls.Add(radioButton3);
            groupBox1.Controls.Add(radioButton5);
            groupBox1.Controls.Add(radioButton4);
            groupBox1.Location = new Point(230, 118);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(256, 44);
            groupBox1.TabIndex = 13;
            groupBox1.TabStop = false;
            // 
            // MinderDan_1
            // 
            MinderDan_1.AutoSize = true;
            MinderDan_1.Location = new Point(6, 14);
            MinderDan_1.Name = "MinderDan_1";
            MinderDan_1.Size = new Size(48, 24);
            MinderDan_1.TabIndex = 5;
            MinderDan_1.TabStop = true;
            MinderDan_1.Text = "<1";
            MinderDan_1.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(60, 14);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(38, 24);
            radioButton2.TabIndex = 6;
            radioButton2.TabStop = true;
            radioButton2.Text = "1";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioButton3
            // 
            radioButton3.AutoSize = true;
            radioButton3.Location = new Point(148, 14);
            radioButton3.Name = "radioButton3";
            radioButton3.Size = new Size(38, 24);
            radioButton3.TabIndex = 7;
            radioButton3.TabStop = true;
            radioButton3.Text = "3";
            radioButton3.UseVisualStyleBackColor = true;
            // 
            // radioButton5
            // 
            radioButton5.AutoSize = true;
            radioButton5.Location = new Point(192, 14);
            radioButton5.Name = "radioButton5";
            radioButton5.Size = new Size(48, 24);
            radioButton5.TabIndex = 9;
            radioButton5.TabStop = true;
            radioButton5.Text = ">3";
            radioButton5.UseVisualStyleBackColor = true;
            // 
            // radioButton4
            // 
            radioButton4.AutoSize = true;
            radioButton4.Location = new Point(104, 14);
            radioButton4.Name = "radioButton4";
            radioButton4.Size = new Size(38, 24);
            radioButton4.TabIndex = 8;
            radioButton4.TabStop = true;
            radioButton4.Text = "2";
            radioButton4.UseVisualStyleBackColor = true;
            // 
            // Sporten
            // 
            Sporten.FormattingEnabled = true;
            Sporten.Items.AddRange(new object[] { "1 keer", "2 keer ", "3 keer ", "4 keer", "5 keer ", "6 keer ", "7 keer" });
            Sporten.Location = new Point(230, 191);
            Sporten.Name = "Sporten";
            Sporten.Size = new Size(256, 28);
            Sporten.TabIndex = 14;
            // 
            // button2
            // 
            button2.Location = new Point(305, 272);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 15;
            button2.Text = "submit";
            button2.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Form1";
            tabControl1.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private Label Sport_label;
        private Label Fruit_label;
        private Label Naam_label;
        private Button button2;
        private ComboBox Sporten;
        private GroupBox groupBox1;
        private RadioButton MinderDan_1;
        private RadioButton radioButton2;
        private RadioButton radioButton3;
        private RadioButton radioButton5;
        private RadioButton radioButton4;
        private TextBox Naam;
    }
}
