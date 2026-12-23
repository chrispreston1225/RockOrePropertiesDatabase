using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace RockOrePropertiesDatabase
{
    internal static class LocalSecretStore
    {
        private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("RockOrePropertiesDatabase/OpenAI/1");
        private static readonly string SecretDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "RockOrePropertiesDatabase");
        private static readonly string SecretPath = Path.Combine(SecretDirectory, "openai.key");

        public static string TryGetOpenAiKey()
        {
            if (!File.Exists(SecretPath))
            {
                string environmentKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
                if (!string.IsNullOrWhiteSpace(environmentKey))
                {
                    Save(environmentKey);
                    return environmentKey.Trim();
                }

                return null;
            }

            try
            {
                byte[] encrypted = File.ReadAllBytes(SecretPath);
                byte[] decrypted = ProtectedData.Unprotect(encrypted, Entropy, DataProtectionScope.CurrentUser);
                return Encoding.UTF8.GetString(decrypted).Trim();
            }
            catch (CryptographicException)
            {
                return null;
            }
            catch (IOException)
            {
                return null;
            }
        }

        public static string PromptAndSaveOpenAiKey()
        {
            using (var dialog = new OpenAiKeyDialog())
            {
                if (dialog.ShowDialog() != DialogResult.OK)
                    return null;

                string apiKey = dialog.ApiKey.Trim();
                if (string.IsNullOrWhiteSpace(apiKey))
                    return null;

                Save(apiKey);
                return apiKey;
            }
        }

        private static void Save(string apiKey)
        {
            Directory.CreateDirectory(SecretDirectory);
            byte[] encrypted = ProtectedData.Protect(
                Encoding.UTF8.GetBytes(apiKey), Entropy, DataProtectionScope.CurrentUser);

            string temporaryPath = SecretPath + ".tmp";
            File.WriteAllBytes(temporaryPath, encrypted);
            File.Move(temporaryPath, SecretPath, true);
        }

        private sealed class OpenAiKeyDialog : Form
        {
            public string ApiKey => textBox.Text;

            private readonly TextBox textBox = new TextBox
            {
                Dock = DockStyle.Fill,
                PasswordChar = '*',
                MaxLength = 512
            };

            public OpenAiKeyDialog()
            {
                Text = "OpenAI API Key";
                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MinimizeBox = false;
                MaximizeBox = false;
                Width = 520;
                Height = 150;

                var panel = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 1,
                    RowCount = 3,
                    Padding = new Padding(12)
                };

                panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
                panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));

                panel.Controls.Add(new Label
                {
                    Dock = DockStyle.Fill,
                    Text = "Enter your OpenAI API key. It will be encrypted and saved only for this Windows user."
                }, 0, 0);
                panel.Controls.Add(textBox, 0, 1);

                var buttons = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    FlowDirection = FlowDirection.RightToLeft
                };

                var saveButton = new Button
                {
                    Text = "Save",
                    DialogResult = DialogResult.OK,
                    Width = 90
                };
                var cancelButton = new Button
                {
                    Text = "Cancel",
                    DialogResult = DialogResult.Cancel,
                    Width = 90
                };

                buttons.Controls.Add(saveButton);
                buttons.Controls.Add(cancelButton);
                panel.Controls.Add(buttons, 0, 2);

                Controls.Add(panel);
                AcceptButton = saveButton;
                CancelButton = cancelButton;
                ButtonSelectionHighlighter.Apply(this);
            }
        }
    }
}
