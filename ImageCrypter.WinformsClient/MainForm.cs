using ImageCrypter.Core.Interfaces;
using ImageCrypter.Core.Models.Extensions;

namespace ImageCrypter.WinformsClient
{
    public partial class MainForm : Form
    {
        private readonly IImageEncodingService _imageEncodingService;
        private const char _passwordChar = '\u25CF';

        public MainForm(IImageEncodingService imageEncodingService)
        {
            InitializeComponent();
            _imageEncodingService = imageEncodingService;
        }

        private void InputForm_Load(object sender, EventArgs e)
        {
            passwordTextBox.PasswordChar = _passwordChar;

            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png";
            saveFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png";
            saveFileDialog1.Title = "Save encoded image as...";

            openFileDialog1.InitialDirectory = @"c:\Users\kulikluk\Downloads\";
            saveFileDialog1.InitialDirectory = @"c:\Users\kulikluk\Downloads\";

            SetupButtons();
            PopulateImageSizeComboBox();
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            contentTextBox.Clear();
        }

        private void encodeButton_Click(object sender, EventArgs e)
        {
            openFileDialog1.Title = "Select source image...";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                saveFileDialog1.FileName = $"img_{DateTime.Now.Ticks}.png";
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var encodedImage = _imageEncodingService.EncodeTextToImage(
                            contentTextBox.Text, 
                            passwordTextBox.Text, 
                            File.ReadAllBytes(openFileDialog1.FileName));

                        File.WriteAllBytes(saveFileDialog1.FileName, encodedImage);
                        MessageBox.Show("Encoded image has been saved.", "Encoding", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.GetBasicInfoString("Error while encoding the image!"), 
                            "Encoding", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void encodeRandomButton_Click(object sender, EventArgs e)
        {
            saveFileDialog1.FileName = $"img_{DateTime.Now.Ticks}.png";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var size = GetImageSizeFromComboBox();
                    var randomImage = _imageEncodingService.EncodeTextToImage(contentTextBox.Text, passwordTextBox.Text, size.Width, size.Height);

                    File.WriteAllBytes(saveFileDialog1.FileName, randomImage);
                    MessageBox.Show("Encoded random image has been saved.", "Encoding", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.GetBasicInfoString("Error while encoding the image!"), 
                        "Encoding", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void decodeButton_Click(object sender, EventArgs e)
        {
            openFileDialog1.Title = "Select image to decode...";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var enc = File.ReadAllBytes(openFileDialog1.FileName);
                    var dec = passwordTextBox.Text.Length == 0
                        ? _imageEncodingService.DecodeTextFromImage(enc)
                        : _imageEncodingService.DecodeTextFromImage(enc, passwordTextBox.Text);

                    contentTextBox.Text = dec;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.GetBasicInfoString("Error while decoding the image!"), 
                        "Decoding", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void contentTextBox_TextChanged(object sender, EventArgs e)
        {
            SetupButtons();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            passwordTextBox.PasswordChar = showPasswordCheckBox.Checked
                ? '\0'
                : _passwordChar;
        }

        private void SetupButtons()
        {
            encodeButton.Enabled = contentTextBox.Text.Length > 0;
            encodeRandomButton.Enabled = contentTextBox.Text.Length > 0;
            clearButton.Enabled = contentTextBox.Text.Length > 0;
        }

        private void PopulateImageSizeComboBox()
        {
            imageSizeComboBox.Items.Clear();
            imageSizeComboBox.Items.Add("Auto");
            imageSizeComboBox.Items.Add("640x480");
            imageSizeComboBox.Items.Add("800x600");
            imageSizeComboBox.Items.Add("1024x768");
            imageSizeComboBox.Items.Add("1280x720");

            imageSizeComboBox.SelectedIndex = 0;
        }

        private Size GetImageSizeFromComboBox()
        {
            var width = 0;
            var height = 0;

            if (imageSizeComboBox.SelectedItem != null)
            {
                var sizeParts = $"{imageSizeComboBox.SelectedItem}"
                    .Split("x", StringSplitOptions.RemoveEmptyEntries);

                if (sizeParts.Length == 2)
                {
                    int.TryParse(sizeParts[0], out width);
                    int.TryParse(sizeParts[1], out height);
                }
            }

            return new Size(width, height);
        }
    }
}
