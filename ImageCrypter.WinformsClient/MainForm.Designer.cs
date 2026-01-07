namespace ImageCrypter.WinformsClient
{
    partial class MainForm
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
            contentTextBox = new RichTextBox();
            exitButton = new Button();
            encodeButton = new Button();
            encodeRandomButton = new Button();
            decodeButton = new Button();
            clearButton = new Button();
            openFileDialog1 = new OpenFileDialog();
            saveFileDialog1 = new SaveFileDialog();
            passwordTextBox = new TextBox();
            label1 = new Label();
            showPasswordCheckBox = new CheckBox();
            imageSizeComboBox = new ComboBox();
            label2 = new Label();
            SuspendLayout();
            // 
            // contentTextBox
            // 
            contentTextBox.Location = new Point(14, 16);
            contentTextBox.Margin = new Padding(3, 4, 3, 4);
            contentTextBox.Name = "contentTextBox";
            contentTextBox.Size = new Size(966, 632);
            contentTextBox.TabIndex = 0;
            contentTextBox.Text = "";
            contentTextBox.TextChanged += contentTextBox_TextChanged;
            // 
            // exitButton
            // 
            exitButton.Location = new Point(987, 619);
            exitButton.Margin = new Padding(3, 4, 3, 4);
            exitButton.Name = "exitButton";
            exitButton.Size = new Size(251, 31);
            exitButton.TabIndex = 1;
            exitButton.Text = "Exit";
            exitButton.UseVisualStyleBackColor = true;
            exitButton.Click += exitButton_Click;
            // 
            // encodeButton
            // 
            encodeButton.Location = new Point(986, 84);
            encodeButton.Margin = new Padding(3, 4, 3, 4);
            encodeButton.Name = "encodeButton";
            encodeButton.Size = new Size(269, 31);
            encodeButton.TabIndex = 2;
            encodeButton.Text = "Encode text to existing image";
            encodeButton.UseVisualStyleBackColor = true;
            encodeButton.Click += encodeButton_Click;
            // 
            // encodeRandomButton
            // 
            encodeRandomButton.Location = new Point(986, 161);
            encodeRandomButton.Margin = new Padding(3, 4, 3, 4);
            encodeRandomButton.Name = "encodeRandomButton";
            encodeRandomButton.Size = new Size(269, 31);
            encodeRandomButton.TabIndex = 3;
            encodeRandomButton.Text = "Encode text to random image";
            encodeRandomButton.UseVisualStyleBackColor = true;
            encodeRandomButton.Click += encodeRandomButton_Click;
            // 
            // decodeButton
            // 
            decodeButton.Location = new Point(987, 200);
            decodeButton.Margin = new Padding(3, 4, 3, 4);
            decodeButton.Name = "decodeButton";
            decodeButton.Size = new Size(268, 31);
            decodeButton.TabIndex = 4;
            decodeButton.Text = "Decode text from image";
            decodeButton.UseVisualStyleBackColor = true;
            decodeButton.Click += decodeButton_Click;
            // 
            // clearButton
            // 
            clearButton.Location = new Point(986, 239);
            clearButton.Margin = new Padding(3, 4, 3, 4);
            clearButton.Name = "clearButton";
            clearButton.Size = new Size(269, 31);
            clearButton.TabIndex = 5;
            clearButton.Text = "Clear text";
            clearButton.UseVisualStyleBackColor = true;
            clearButton.Click += clearButton_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // passwordTextBox
            // 
            passwordTextBox.Location = new Point(1063, 20);
            passwordTextBox.Margin = new Padding(3, 4, 3, 4);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.Size = new Size(189, 27);
            passwordTextBox.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(987, 27);
            label1.Name = "label1";
            label1.Size = new Size(73, 20);
            label1.TabIndex = 8;
            label1.Text = "Password:";
            // 
            // showPasswordCheckBox
            // 
            showPasswordCheckBox.AutoSize = true;
            showPasswordCheckBox.Location = new Point(1064, 51);
            showPasswordCheckBox.Margin = new Padding(3, 4, 3, 4);
            showPasswordCheckBox.Name = "showPasswordCheckBox";
            showPasswordCheckBox.Size = new Size(134, 24);
            showPasswordCheckBox.TabIndex = 10;
            showPasswordCheckBox.Text = "Show password";
            showPasswordCheckBox.UseVisualStyleBackColor = true;
            showPasswordCheckBox.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // imageSizeComboBox
            // 
            imageSizeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            imageSizeComboBox.FormattingEnabled = true;
            imageSizeComboBox.Location = new Point(1137, 123);
            imageSizeComboBox.Margin = new Padding(3, 4, 3, 4);
            imageSizeComboBox.Name = "imageSizeComboBox";
            imageSizeComboBox.Size = new Size(115, 28);
            imageSizeComboBox.TabIndex = 11;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(986, 129);
            label2.Name = "label2";
            label2.Size = new Size(143, 20);
            label2.TabIndex = 12;
            label2.Text = "Random image size:";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1267, 665);
            Controls.Add(label2);
            Controls.Add(imageSizeComboBox);
            Controls.Add(showPasswordCheckBox);
            Controls.Add(label1);
            Controls.Add(passwordTextBox);
            Controls.Add(clearButton);
            Controls.Add(decodeButton);
            Controls.Add(encodeRandomButton);
            Controls.Add(encodeButton);
            Controls.Add(exitButton);
            Controls.Add(contentTextBox);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Margin = new Padding(3, 4, 3, 4);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ImageCrypter";
            Load += InputForm_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private RichTextBox contentTextBox;
        private Button exitButton;
        private Button encodeButton;
        private Button encodeRandomButton;
        private Button decodeButton;
        private Button clearButton;
        private OpenFileDialog openFileDialog1;
        private SaveFileDialog saveFileDialog1;
        private TextBox passwordTextBox;
        private Label label1;
        private CheckBox showPasswordCheckBox;
        private ComboBox imageSizeComboBox;
        private Label label2;
    }
}