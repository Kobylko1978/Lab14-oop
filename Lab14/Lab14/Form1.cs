using System;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Windows.Forms;

namespace Lab14
{
    public partial class Form1 : Form
    {
        string currentPath = "";
        string selectedItemPath = "";
        bool isSelectedFile = false;

        ComboBox cmbDrives;
        TextBox txtPath, txtFilterDir, txtFilterFile, txtNewName;
        ListBox lstDirs, lstFiles;
        RichTextBox txtInfo, txtPreview;
        PictureBox picPreview;
        Button btnCreateDir, btnCreateFile, btnDelete, btnCopy, btnMove, btnSaveText, btnZip, btnUnzip, btnApplyAttr;
        CheckBox chkReadOnly, chkHidden;

        public Form1()
        {
            try { InitializeComponent(); } catch { }

            this.Text = "Файловий менеджер ";
            this.Size = new Size(1000, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            InitUI();
            LoadDrives();
        }

        private void InitUI()
        {
            Label lblDrive = new Label() { Text = "Диск:", Left = 10, Top = 15, Width = 40 };
            cmbDrives = new ComboBox() { Left = 50, Top = 12, Width = 100, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbDrives.SelectedIndexChanged += CmbDrives_SelectedIndexChanged;

            Label lblPath = new Label() { Text = "Шлях:", Left = 160, Top = 15, Width = 40 };
            txtPath = new TextBox() { Left = 200, Top = 12, Width = 650, ReadOnly = true, BackColor = Color.White };

            Button btnUp = new Button() { Text = "Назад", Left = 860, Top = 10, Width = 100, BackColor = Color.LightGray };
            btnUp.Click += BtnUp_Click;

            Label lblDirs = new Label() { Text = "Каталоги:", Left = 10, Top = 45, Width = 200 };
            txtFilterDir = new TextBox() { Left = 10, Top = 65, Width = 300, Text = "*" };
            txtFilterDir.TextChanged += (s, e) => LoadDirectory(currentPath);
            lstDirs = new ListBox() { Left = 10, Top = 90, Width = 300, Height = 480 };
            lstDirs.DoubleClick += LstDirs_DoubleClick;
            lstDirs.SelectedIndexChanged += LstDirs_SelectedIndexChanged;

            Label lblFiles = new Label() { Text = "Файли:", Left = 320, Top = 45, Width = 200 };
            txtFilterFile = new TextBox() { Left = 320, Top = 65, Width = 300, Text = "*.*" };
            txtFilterFile.TextChanged += (s, e) => LoadDirectory(currentPath);
            lstFiles = new ListBox() { Left = 320, Top = 90, Width = 300, Height = 480 };
            lstFiles.SelectedIndexChanged += LstFiles_SelectedIndexChanged;

            Label lblInfo = new Label() { Text = "Властивості обраного елемента:", Left = 630, Top = 45, Width = 250 };
            txtInfo = new RichTextBox() { Left = 630, Top = 65, Width = 330, Height = 170, ReadOnly = true, BackColor = Color.WhiteSmoke };

            Label lblPreview = new Label() { Text = "Перегляд вмісту (Текст/Фото):", Left = 630, Top = 245, Width = 200 };
            btnSaveText = new Button() { Text = "Зберегти текст", Left = 830, Top = 240, Width = 130, Visible = false, BackColor = Color.LightYellow };
            btnSaveText.Click += BtnSaveText_Click;

            txtPreview = new RichTextBox() { Left = 630, Top = 265, Width = 330, Height = 305, Visible = false };
            picPreview = new PictureBox() { Left = 630, Top = 265, Width = 330, Height = 305, SizeMode = PictureBoxSizeMode.Zoom, Visible = false };

            Label lblOps = new Label() { Text = "Ім'я:", Left = 10, Top = 585, Width = 35 };
            txtNewName = new TextBox() { Left = 50, Top = 582, Width = 160 };

            btnCreateDir = new Button() { Text = "+ Папка", Left = 220, Top = 580, Width = 70, BackColor = Color.LightGreen };
            btnCreateDir.Click += (s, e) => CreateItem(false);

            btnCreateFile = new Button() { Text = "+ Файл", Left = 295, Top = 580, Width = 70, BackColor = Color.LightBlue };
            btnCreateFile.Click += (s, e) => CreateItem(true);

            btnDelete = new Button() { Text = "Видалити", Left = 375, Top = 580, Width = 85, ForeColor = Color.White, BackColor = Color.IndianRed };
            btnDelete.Click += BtnDelete_Click;

            btnCopy = new Button() { Text = "Копіювати", Left = 465, Top = 580, Width = 75 };
            btnCopy.Click += (s, e) => MoveOrCopyItem(true);

            btnMove = new Button() { Text = "Перемістити", Left = 545, Top = 580, Width = 85 };
            btnMove.Click += (s, e) => MoveOrCopyItem(false);

            chkReadOnly = new CheckBox() { Text = "Тільки читання", Left = 10, Top = 620, Width = 110 };
            chkHidden = new CheckBox() { Text = "Прихований", Left = 130, Top = 620, Width = 90 };
            btnApplyAttr = new Button() { Text = "Застосувати атрибути", Left = 230, Top = 615, Width = 150 };
            btnApplyAttr.Click += BtnApplyAttr_Click;

            btnZip = new Button() { Text = "Створити ZIP", Left = 630, Top = 580, Width = 160, BackColor = Color.Moccasin };
            btnZip.Click += BtnZip_Click;

            btnUnzip = new Button() { Text = "Розпакувати ZIP", Left = 800, Top = 580, Width = 160, BackColor = Color.PaleGreen };
            btnUnzip.Click += BtnUnzip_Click;

            this.Controls.AddRange(new Control[] { lblDrive, cmbDrives, lblPath, txtPath, btnUp, lblDirs, txtFilterDir, lstDirs, lblFiles, txtFilterFile, lstFiles, lblInfo, txtInfo, lblPreview, btnSaveText, txtPreview, picPreview, lblOps, txtNewName, btnCreateDir, btnCreateFile, btnDelete, btnCopy, btnMove, chkReadOnly, chkHidden, btnApplyAttr, btnZip, btnUnzip });
        }

        private void LoadDrives()
        {
            try
            {
                cmbDrives.Items.Clear();
                foreach (DriveInfo drive in DriveInfo.GetDrives())
                {
                    if (drive.IsReady) cmbDrives.Items.Add(drive.Name);
                }
                if (cmbDrives.Items.Count > 0) cmbDrives.SelectedIndex = 0;
            }
            catch { }
        }

        private void CmbDrives_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDrives.SelectedItem != null) LoadDirectory(cmbDrives.SelectedItem.ToString());
        }

        private void LoadDirectory(string path)
        {
            if (string.IsNullOrEmpty(path)) return;
            try
            {
                DirectoryInfo dirInfo = new DirectoryInfo(path);
                if (!dirInfo.Exists) return;

                lstDirs.Items.Clear();
                lstFiles.Items.Clear();

                string dirFilter = string.IsNullOrWhiteSpace(txtFilterDir.Text) ? "*" : txtFilterDir.Text;
                foreach (var d in dirInfo.GetDirectories(dirFilter))
                {
                    if (!d.Attributes.HasFlag(FileAttributes.System)) lstDirs.Items.Add(d.Name);
                }

                string fileFilter = string.IsNullOrWhiteSpace(txtFilterFile.Text) ? "*.*" : txtFilterFile.Text;
                foreach (var f in dirInfo.GetFiles(fileFilter))
                {
                    if (!f.Attributes.HasFlag(FileAttributes.System)) lstFiles.Items.Add(f.Name);
                }

                currentPath = path;
                txtPath.Text = path;
                ClearSelection();
            }
            catch { }
        }

        private void ClearSelection()
        {
            selectedItemPath = "";
            txtInfo.Clear();
            picPreview.Visible = false;
            txtPreview.Visible = false;
            btnSaveText.Visible = false;
            chkReadOnly.Checked = false;
            chkHidden.Checked = false;
        }

        private void BtnUp_Click(object sender, EventArgs e)
        {
            try
            {
                DirectoryInfo parent = Directory.GetParent(currentPath);
                if (parent != null) LoadDirectory(parent.FullName);
            }
            catch { }
        }

        private void LstDirs_DoubleClick(object sender, EventArgs e)
        {
            if (lstDirs.SelectedItem != null)
                LoadDirectory(Path.Combine(currentPath, lstDirs.SelectedItem.ToString()));
        }

        private void LstDirs_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstDirs.SelectedItem == null) return;
            lstFiles.ClearSelected();
            isSelectedFile = false;
            selectedItemPath = Path.Combine(currentPath, lstDirs.SelectedItem.ToString());

            try
            {
                DirectoryInfo d = new DirectoryInfo(selectedItemPath);
                txtInfo.Text = $" КАТАЛОГ: {d.Name}\n Створено: {d.CreationTime}\n Атрибути: {d.Attributes}";
                chkReadOnly.Checked = d.Attributes.HasFlag(FileAttributes.ReadOnly);
                chkHidden.Checked = d.Attributes.HasFlag(FileAttributes.Hidden);
            }
            catch { }

            picPreview.Visible = false;
            txtPreview.Visible = false;
            btnSaveText.Visible = false;
        }

        private void LstFiles_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstFiles.SelectedItem == null) return;
            lstDirs.ClearSelected();
            isSelectedFile = true;
            selectedItemPath = Path.Combine(currentPath, lstFiles.SelectedItem.ToString());

            try
            {
                FileInfo f = new FileInfo(selectedItemPath);
                txtInfo.Text = $" ФАЙЛ: {f.Name}\n Розмір: {f.Length / 1024} KB\n Створено: {f.CreationTime}\n Атрибути: {f.Attributes}";
                chkReadOnly.Checked = f.Attributes.HasFlag(FileAttributes.ReadOnly);
                chkHidden.Checked = f.Attributes.HasFlag(FileAttributes.Hidden);
                PreviewFile(selectedItemPath, f.Extension.ToLower());
            }
            catch { }
        }

        private void BtnApplyAttr_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedItemPath)) return;
            try
            {
                FileAttributes attr = File.GetAttributes(selectedItemPath);
                if (chkReadOnly.Checked) attr |= FileAttributes.ReadOnly; else attr &= ~FileAttributes.ReadOnly;
                if (chkHidden.Checked) attr |= FileAttributes.Hidden; else attr &= ~FileAttributes.Hidden;
                File.SetAttributes(selectedItemPath, attr);
                LoadDirectory(currentPath);
            }
            catch (Exception ex) { MessageBox.Show("Помилка: " + ex.Message, "Помилка"); }
        }

        private void CreateItem(bool isFile)
        {
            if (string.IsNullOrWhiteSpace(txtNewName.Text))
            {
                MessageBox.Show("Будь ласка, введіть ім'я у поле зліва знизу!", "Увага");
                return;
            }
            string newPath = Path.Combine(currentPath, txtNewName.Text);
            try
            {
                if (isFile) File.Create(newPath).Close();
                else Directory.CreateDirectory(newPath);
                LoadDirectory(currentPath);
                txtNewName.Clear();
            }
            catch (Exception ex) { MessageBox.Show("Помилка: " + ex.Message); }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedItemPath)) return;
            if (MessageBox.Show("Ви впевнені, що хочете видалити це назавжди?", "Підтвердження", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    if (isSelectedFile) File.Delete(selectedItemPath);
                    else Directory.Delete(selectedItemPath, true);
                    LoadDirectory(currentPath);
                }
                catch (Exception ex) { MessageBox.Show("Помилка: " + ex.Message); }
            }
        }

        private void MoveOrCopyItem(bool isCopy)
        {
            if (string.IsNullOrEmpty(selectedItemPath)) return;
            using (FolderBrowserDialog fbd = new FolderBrowserDialog() { Description = "Оберіть папку призначення" })
            {
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    string dest = Path.Combine(fbd.SelectedPath, Path.GetFileName(selectedItemPath));
                    try
                    {
                        if (isSelectedFile)
                        {
                            if (isCopy) File.Copy(selectedItemPath, dest, true);
                            else File.Move(selectedItemPath, dest);
                        }
                        else
                        {
                            if (isCopy) CopyDir(selectedItemPath, dest);
                            else Directory.Move(selectedItemPath, dest);
                        }
                        LoadDirectory(currentPath);
                        MessageBox.Show("Операція успішна!", "Успіх");
                    }
                    catch (Exception ex) { MessageBox.Show("Помилка: " + ex.Message); }
                }
            }
        }

        private void CopyDir(string src, string dest)
        {
            Directory.CreateDirectory(dest);
            foreach (var file in Directory.GetFiles(src))
                File.Copy(file, Path.Combine(dest, Path.GetFileName(file)), true);
            foreach (var dir in Directory.GetDirectories(src))
                CopyDir(dir, Path.Combine(dest, Path.GetFileName(dir)));
        }

        private void PreviewFile(string path, string extension)
        {
            picPreview.Visible = false;
            txtPreview.Visible = false;
            btnSaveText.Visible = false;

            try
            {
                if (extension == ".jpg" || extension == ".png" || extension == ".bmp" || extension == ".jpeg")
                {
                    picPreview.Image = Image.FromFile(path);
                    picPreview.Visible = true;
                }
                else if (extension == ".txt" || extension == ".log" || extension == ".cs" || extension == ".json")
                {
                    txtPreview.Text = File.ReadAllText(path);
                    txtPreview.Visible = true;
                    btnSaveText.Visible = true;
                }
            }
            catch { }
        }

        private void BtnSaveText_Click(object sender, EventArgs e)
        {
            if (isSelectedFile && !string.IsNullOrEmpty(selectedItemPath))
            {
                try
                {
                    File.WriteAllText(selectedItemPath, txtPreview.Text);
                    MessageBox.Show("Текст успішно збережено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { MessageBox.Show("Помилка збереження: " + ex.Message); }
            }
        }

        private void BtnZip_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedItemPath) || isSelectedFile)
            {
                MessageBox.Show("Оберіть КАТАЛОГ (папку) у списку зліва для архівації.", "Увага"); return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "ZIP Archive|*.zip", FileName = Path.GetFileName(selectedItemPath) + ".zip" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        ZipFile.CreateFromDirectory(selectedItemPath, sfd.FileName);
                        LoadDirectory(currentPath);
                        MessageBox.Show("Архів успішно створено!", "Успіх");
                    }
                    catch (Exception ex) { MessageBox.Show("Помилка: " + ex.Message); }
                }
            }
        }

        private void BtnUnzip_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedItemPath) || !isSelectedFile || !selectedItemPath.EndsWith(".zip"))
            {
                MessageBox.Show("Оберіть файл формату .ZIP у списку справа для розпакування.", "Увага"); return;
            }

            using (FolderBrowserDialog fbd = new FolderBrowserDialog() { Description = "Оберіть папку, куди розпакувати архів" })
            {
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        ZipFile.ExtractToDirectory(selectedItemPath, fbd.SelectedPath);
                        MessageBox.Show("Архів успішно розпаковано!", "Успіх");
                        LoadDirectory(currentPath);
                    }
                    catch (Exception ex) { MessageBox.Show("Помилка: " + ex.Message); }
                }
            }
        }
    }
}