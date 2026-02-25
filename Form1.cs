namespace WingetUpdater;

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

public partial class Form1 : Form
{
    private Button btnRefresh;
    private Button btnUpgrade;
    private Button btnManageHidden;
    private Button btnSettings;
    private CheckBox chkAutoConfirm;
    private CheckedListBox chkListUpdates;
    private TextBox txtOutput;
    private Label lblInfo;
    private PictureBox picIcon;
    private ContextMenuStrip contextMenuHide;

    private List<string> hiddenUpdates = new();
    private readonly string hiddenUpdatesFile = "hidden_updates.txt";
    private readonly string settingsFile = "settings.ini";
    private string currentLanguage = "TR";

    private Dictionary<string, Dictionary<string, string>> langDict = new()
    {
        { "TR", new Dictionary<string, string> {
            { "AppTitle", "Winget Seçmeli Güncelleme Aracı" },
            { "InfoLabel", "Güncellenebilir programları listeledikten sonra istediklerinizi seçip güncelleyebilirsiniz." },
            { "BtnRefresh", "Güncellemeleri Bul" },
            { "BtnUpgrade", "Seçilenleri Güncelle" },
            { "BtnManageHidden", "Gizlenenleri Yönet" },
            { "BtnSettings", "Ayarlar" },
            { "ChkAutoConfirm", "Otomatik Kabul" },
            { "CtxHideUpdate", "Bu Güncellemeyi Gizle" },
            { "ManageHiddenTitle", "Gizlenen Güncellemeler" },
            { "BtnUnhide", "Seçili Olanı Sil (Geri Getir)" },
            { "MsgSearching", "Güncellemeler aranıyor. Lütfen bekleyin..." },
            { "MsgFound", "adet güncellenebilir program bulundu." },
            { "MsgNotFound", "Güncellenecek program bulunamadı." },
            { "MsgError", "Hata:" },
            { "MsgSelectWarning", "Lütfen güncellenecek programları seçin." },
            { "MsgWarningTitle", "Uyarı" },
            { "MsgUpgrading", "Güncelleniyor:" },
            { "MsgDone", "Seçili programların güncelleme işlemi tamamlandı!" },
            { "MsgHiddenInfo", "gizlendi. Artık listelenmeyecek." },
            { "MsgUnhidden", "Öğe listeden çıkarıldı. Tekrar güncellemeleri arattığınızda görünecektir." },
            { "MsgInfoTitle", "Bilgi" }
        }},
        { "EN", new Dictionary<string, string> {
            { "AppTitle", "Winget Selective Update Tool" },
            { "InfoLabel", "List available updates, then select the programs you want to update." },
            { "BtnRefresh", "Find Updates" },
            { "BtnUpgrade", "Update Selected" },
            { "BtnManageHidden", "Manage Hidden" },
            { "BtnSettings", "Settings" },
            { "ChkAutoConfirm", "Auto Confirm" },
            { "CtxHideUpdate", "Hide this update" },
            { "ManageHiddenTitle", "Hidden Updates" },
            { "BtnUnhide", "Remove Selected (Unhide)" },
            { "MsgSearching", "Searching for updates. Please wait..." },
            { "MsgFound", "updatable programs found." },
            { "MsgNotFound", "No programs to update found." },
            { "MsgError", "Error:" },
            { "MsgSelectWarning", "Please select programs to update." },
            { "MsgWarningTitle", "Warning" },
            { "MsgUpgrading", "Upgrading:" },
            { "MsgDone", "Update process for selected programs completed!" },
            { "MsgHiddenInfo", "has been hidden. It will no longer be listed." },
            { "MsgUnhidden", "Item removed from the list. It will appear when you search for updates again." },
            { "MsgInfoTitle", "Information" }
        }},
        { "DE", new Dictionary<string, string> {
            { "AppTitle", "Winget Selektives Update-Tool" },
            { "InfoLabel", "Listen Sie verfügbare Updates auf und wählen Sie dann die zu aktualisierenden Programme aus." },
            { "BtnRefresh", "Updates suchen" },
            { "BtnUpgrade", "Ausgewählte aktualisieren" },
            { "BtnManageHidden", "Ausgeblendete verwalten" },
            { "BtnSettings", "Einstellungen" },
            { "ChkAutoConfirm", "Automatisch zustimmen" },
            { "CtxHideUpdate", "Dieses Update ausblenden" },
            { "ManageHiddenTitle", "Ausgeblendete Updates" },
            { "BtnUnhide", "Ausgewähltes entfernen (Einblenden)" },
            { "MsgSearching", "Suche nach Updates. Bitte warten..." },
            { "MsgFound", "aktualisierbare Programme gefunden." },
            { "MsgNotFound", "Keine Programme zum Aktualisieren gefunden." },
            { "MsgError", "Fehler:" },
            { "MsgSelectWarning", "Bitte wählen Sie Programme zum Aktualisieren aus." },
            { "MsgWarningTitle", "Warnung" },
            { "MsgUpgrading", "Aktualisierung:" },
            { "MsgDone", "Update-Vorgang für ausgewählte Programme abgeschlossen!" },
            { "MsgHiddenInfo", "wurde ausgeblendet. Es wird nicht mehr aufgelistet." },
            { "MsgUnhidden", "Element aus der Liste entfernt. Es wird angezeigt, wenn Sie erneut nach Updates suchen." },
            { "MsgInfoTitle", "Information" }
        }},
        { "RU", new Dictionary<string, string> {
            { "AppTitle", "Инструмент выборочного обновления Winget" },
            { "InfoLabel", "Составьте список доступных обновлений, затем выберите программы для обновления." },
            { "BtnRefresh", "Найти обновления" },
            { "BtnUpgrade", "Обновить выбранное" },
            { "BtnManageHidden", "Управление скрытыми" },
            { "BtnSettings", "Настройки" },
            { "ChkAutoConfirm", "Автоподтверждение" },
            { "CtxHideUpdate", "Скрыть это обновление" },
            { "ManageHiddenTitle", "Скрытые обновления" },
            { "BtnUnhide", "Удалить выбранное (Восстановить)" },
            { "MsgSearching", "Поиск обновлений. Пожалуйста, подождите..." },
            { "MsgFound", "программ, доступных для обновления, найдено." },
            { "MsgNotFound", "Программы для обновления не найдены." },
            { "MsgError", "Ошибка:" },
            { "MsgSelectWarning", "Пожалуйста, выберите программы для обновления." },
            { "MsgWarningTitle", "Предупреждение" },
            { "MsgUpgrading", "Обновление:" },
            { "MsgDone", "Процесс обновления выбранных программ завершен!" },
            { "MsgHiddenInfo", "было скрыто. Оно больше не будет отображаться." },
            { "MsgUnhidden", "Элемент удален из списка. Он появится при следующем поиске обновлений." },
            { "MsgInfoTitle", "Информация" }
        }}
    };

    public Form1()
    {
        InitializeComponent();
        LoadSettings();
        LoadHiddenUpdates();
        SetupUI();
        ApplyLanguage();
    }

    private string T(string key)
    {
        if (langDict.ContainsKey(currentLanguage) && langDict[currentLanguage].ContainsKey(key))
            return langDict[currentLanguage][key];
        // Varsayılan
        return langDict["TR"][key];
    }

    private void LoadSettings()
    {
        if (System.IO.File.Exists(settingsFile))
        {
            string lang = System.IO.File.ReadAllText(settingsFile).Trim();
            if (langDict.ContainsKey(lang))
            {
                currentLanguage = lang;
            }
        }
    }

    private void SaveSettings()
    {
        System.IO.File.WriteAllText(settingsFile, currentLanguage);
    }

    private void ApplyLanguage()
    {
        this.Text = T("AppTitle");
        lblInfo.Text = T("InfoLabel");
        btnRefresh.Text = T("BtnRefresh");
        btnUpgrade.Text = T("BtnUpgrade");
        btnManageHidden.Text = T("BtnManageHidden");
        if (btnSettings != null) btnSettings.Text = T("BtnSettings");
        chkAutoConfirm.Text = T("ChkAutoConfirm");
        if (contextMenuHide.Items.Count > 0)
        {
            contextMenuHide.Items[0].Text = T("CtxHideUpdate");
        }
    }

    private void LoadHiddenUpdates()
    {
        if (System.IO.File.Exists(hiddenUpdatesFile))
        {
            hiddenUpdates = new List<string>(System.IO.File.ReadAllLines(hiddenUpdatesFile));
            hiddenUpdates.RemoveAll(string.IsNullOrWhiteSpace);
        }
    }

    private void SaveHiddenUpdates()
    {
        System.IO.File.WriteAllLines(hiddenUpdatesFile, hiddenUpdates);
    }

    private void SetupUI()
    {
        this.Text = "Winget Seçmeli Güncelleme Aracı";
        this.Size = new Size(850, 640);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.BackColor = Color.FromArgb(245, 245, 247); // Açık gri arka plan (Apple stili)

        try
        {
            this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        }
        catch { }

        picIcon = new PictureBox()
        {
            Location = new Point(20, 15),
            Size = new Size(32, 32),
            SizeMode = PictureBoxSizeMode.Zoom
        };
        if (this.Icon != null)
        {
            picIcon.Image = this.Icon.ToBitmap();
        }
        this.Controls.Add(picIcon);

        lblInfo = new Label()
        {
            Text = "Güncellenebilir programları listeledikten sonra istediklerinizi seçip güncelleyebilirsiniz.",
            Location = new Point(60, 22),
            AutoSize = true,
            Font = new Font("Segoe UI", 10, FontStyle.Regular),
            ForeColor = Color.FromArgb(60, 64, 67) // Koyu gri metin
        };
        this.Controls.Add(lblInfo);

        btnRefresh = new Button()
        {
            Text = "Güncellemeleri Bul",
            Location = new Point(20, 60),
            Size = new Size(160, 40),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(26, 115, 232), // Modern mavi yazı
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(218, 220, 224); // İnce açık gri çerçeve
        btnRefresh.FlatAppearance.BorderSize = 1;
        btnRefresh.Click += BtnRefresh_Click;
        this.Controls.Add(btnRefresh);

        btnUpgrade = new Button()
        {
            Text = "Seçilenleri Güncelle",
            Location = new Point(190, 60),
            Size = new Size(160, 40),
            BackColor = Color.FromArgb(26, 115, 232), // Modern mavi arka plan
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Enabled = false,
            Cursor = Cursors.Hand
        };
        btnUpgrade.FlatAppearance.BorderSize = 0;
        btnUpgrade.Click += BtnUpgrade_Click;
        this.Controls.Add(btnUpgrade);

        btnManageHidden = new Button()
        {
            Text = "Gizlenenleri Yönet",
            Location = new Point(360, 60),
            Size = new Size(160, 40),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(60, 64, 67),
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnManageHidden.FlatAppearance.BorderColor = Color.FromArgb(218, 220, 224);
        btnManageHidden.FlatAppearance.BorderSize = 1;
        btnManageHidden.Click += BtnManageHidden_Click;
        this.Controls.Add(btnManageHidden);

        btnSettings = new Button()
        {
            Text = "Ayarlar",
            Location = new Point(530, 60),
            Size = new Size(100, 40),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(60, 64, 67),
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnSettings.FlatAppearance.BorderColor = Color.FromArgb(218, 220, 224);
        btnSettings.FlatAppearance.BorderSize = 1;
        btnSettings.Click += BtnSettings_Click;
        this.Controls.Add(btnSettings);

        chkAutoConfirm = new CheckBox()
        {
            Text = "Otomatik Kabul",
            Location = new Point(650, 70),
            AutoSize = true,
            Checked = true,
            Font = new Font("Segoe UI", 9, FontStyle.Regular),
            ForeColor = Color.FromArgb(60, 64, 67),
            FlatStyle = FlatStyle.Flat
        };
        this.Controls.Add(chkAutoConfirm);

        contextMenuHide = new ContextMenuStrip();
        var hideItem = new ToolStripMenuItem("Bu Güncellemeyi Gizle");
        hideItem.Click += HideItem_Click;
        contextMenuHide.Items.Add(hideItem);

        chkListUpdates = new CheckedListBox()
        {
            Location = new Point(20, 120),
            Size = new Size(790, 200),
            CheckOnClick = true,
            Font = new Font("Segoe UI", 10),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(32, 33, 36),
            BorderStyle = BorderStyle.FixedSingle,
            ContextMenuStrip = contextMenuHide
        };
        chkListUpdates.MouseDown += ChkListUpdates_MouseDown;
        this.Controls.Add(chkListUpdates);

        txtOutput = new TextBox()
        {
            Location = new Point(20, 340),
            Size = new Size(790, 230),
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            ReadOnly = true,
            Font = new Font("Consolas", 10),
            BackColor = Color.Black,
            ForeColor = Color.LightGreen,
            BorderStyle = BorderStyle.FixedSingle
        };
        this.Controls.Add(txtOutput);
    }

    private void ChkListUpdates_MouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Right)
        {
            int index = chkListUpdates.IndexFromPoint(e.Location);
            if (index != ListBox.NoMatches)
            {
                chkListUpdates.SelectedIndex = index;
            }
        }
    }

    private void HideItem_Click(object? sender, EventArgs e)
    {
        if (chkListUpdates.SelectedItem is PackageItem pkg)
        {
            if (!hiddenUpdates.Contains(pkg.Id))
            {
                hiddenUpdates.Add(pkg.Id);
                SaveHiddenUpdates();
            }
            chkListUpdates.Items.Remove(pkg);
            txtOutput.AppendText($"\r\n'{pkg.Name}' {T("MsgHiddenInfo")}\r\n");
            
            if (chkListUpdates.Items.Count == 0)
            {
                btnUpgrade.Enabled = false;
            }
        }
    }

    private void BtnManageHidden_Click(object? sender, EventArgs e)
    {
        using (var formHidden = new Form())
        {
            formHidden.Text = T("ManageHiddenTitle");
            formHidden.Size = new Size(400, 300);
            formHidden.StartPosition = FormStartPosition.CenterParent;
            formHidden.FormBorderStyle = FormBorderStyle.FixedDialog;
            formHidden.MaximizeBox = false;

            var listHidden = new ListBox()
            {
                Location = new Point(10, 10),
                Size = new Size(360, 200),
                Font = new Font("Segoe UI", 9)
            };
            foreach (var id in hiddenUpdates)
            {
                listHidden.Items.Add(id);
            }
            formHidden.Controls.Add(listHidden);

            var btnUnhide = new Button()
            {
                Text = T("BtnUnhide"),
                Location = new Point(10, 220),
                Size = new Size(200, 30),
                BackColor = Color.FromArgb(244, 67, 54),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnUnhide.FlatAppearance.BorderSize = 0;
            btnUnhide.Click += (s, ev) =>
            {
                if (listHidden.SelectedItem is string selectedId)
                {
                    hiddenUpdates.Remove(selectedId);
                    listHidden.Items.Remove(selectedId);
                    SaveHiddenUpdates();
                    MessageBox.Show(T("MsgUnhidden"), T("MsgInfoTitle"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };
            formHidden.Controls.Add(btnUnhide);

            formHidden.ShowDialog(this);
        }
    }

    private void BtnSettings_Click(object? sender, EventArgs e)
    {
        using (var formSettings = new Form())
        {
            formSettings.Text = T("BtnSettings");
            formSettings.Size = new Size(320, 180);
            formSettings.StartPosition = FormStartPosition.CenterParent;
            formSettings.FormBorderStyle = FormBorderStyle.FixedDialog;
            formSettings.MaximizeBox = false;
            formSettings.BackColor = Color.FromArgb(245, 245, 247);

            var lblLang = new Label()
            {
                Text = "Language / Dil:",
                Location = new Point(20, 25),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.FromArgb(60, 64, 67)
            };
            formSettings.Controls.Add(lblLang);

            var cmbLang = new ComboBox()
            {
                Location = new Point(150, 22),
                Size = new Size(130, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };
            cmbLang.Items.AddRange(new object[] { "Türkçe", "English", "Deutsch", "Русский" });

            // Mevcut dili seç
            switch (currentLanguage)
            {
                case "TR": cmbLang.SelectedIndex = 0; break;
                case "EN": cmbLang.SelectedIndex = 1; break;
                case "DE": cmbLang.SelectedIndex = 2; break;
                case "RU": cmbLang.SelectedIndex = 3; break;
                default: cmbLang.SelectedIndex = 0; break;
            }
            formSettings.Controls.Add(cmbLang);

            var btnSave = new Button()
            {
                Text = "OK",
                Location = new Point(100, 80),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(26, 115, 232),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.OK
            };
            btnSave.FlatAppearance.BorderSize = 0;
            formSettings.Controls.Add(btnSave);
            formSettings.AcceptButton = btnSave;

            if (formSettings.ShowDialog(this) == DialogResult.OK)
            {
                switch (cmbLang.SelectedIndex)
                {
                    case 0: currentLanguage = "TR"; break;
                    case 1: currentLanguage = "EN"; break;
                    case 2: currentLanguage = "DE"; break;
                    case 3: currentLanguage = "RU"; break;
                }
                SaveSettings();
                ApplyLanguage();
            }
        }
    }

    private async void BtnRefresh_Click(object? sender, EventArgs e)
    {
        btnRefresh.Enabled = false;
        btnUpgrade.Enabled = false;
        chkListUpdates.Items.Clear();
        txtOutput.Clear();
        txtOutput.AppendText(T("MsgSearching") + "\r\n");

        string args = "upgrade";
        if (chkAutoConfirm.Checked)
        {
            args += " --accept-source-agreements";
        }

        try
        {
            List<string> lines = await RunCommandAsync("winget.exe", args);

            bool parsingStarted = false;
            int idIndex = -1;
            int versionIndex = -1;
            string prevLine = "";

            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                if (line.StartsWith("---") && prevLine.Length > 0)
                {
                    idIndex = prevLine.IndexOf("Id");
                    if (idIndex == -1) idIndex = prevLine.IndexOf("Kimlik"); // Türkçe işletim sistemi desteği

                    versionIndex = prevLine.IndexOf("Version");
                    if (versionIndex == -1) versionIndex = prevLine.IndexOf("Sürüm"); // Türkçe işletim sistemi desteği

                    parsingStarted = true;
                    continue;
                }

                if (!parsingStarted)
                {
                    prevLine = line;
                    continue;
                }

                if (parsingStarted && idIndex != -1 && line.Length > idIndex)
                {
                    string name = line.Substring(0, idIndex).Trim();
                    string id = "";
                    
                    if (versionIndex != -1 && line.Length > versionIndex)
                    {
                        id = line.Substring(idIndex, versionIndex - idIndex).Trim();
                    }
                    else
                    {
                        id = line.Substring(idIndex).Trim();
                    }

                    // Kimlik (ID) boşluk içeremez. Sütunlar birbirine girdiyse boşluktan sonrasını silerek güvenli ID alırız.
                    id = id.Split(' ', StringSplitOptions.RemoveEmptyEntries)[0].Trim();

                    // İsim veya ID çok uzun olup "…" ile kesilmişse Winget hata verebilir, ama normal ID'ler çalışır.
                    if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(id))
                    {
                        if (!hiddenUpdates.Contains(id))
                        {
                            chkListUpdates.Items.Add(new PackageItem { Name = name, Id = id, OriginalLine = line }, true);
                        }
                    }
                }
            }

            if (chkListUpdates.Items.Count > 0)
            {
                txtOutput.AppendText($"\r\n{chkListUpdates.Items.Count} {T("MsgFound")}\r\n");
                btnUpgrade.Enabled = true;
            }
            else
            {
                txtOutput.AppendText($"\r\n{T("MsgNotFound")}\r\n");
            }
        }
        catch (Exception ex)
        {
            txtOutput.AppendText($"\r\n{T("MsgError")} {ex.Message}\r\n");
        }
        finally
        {
            btnRefresh.Enabled = true;
        }
    }

    private async void BtnUpgrade_Click(object? sender, EventArgs e)
    {
        if (chkListUpdates.CheckedItems.Count == 0)
        {
            MessageBox.Show(T("MsgSelectWarning"), T("MsgWarningTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        btnRefresh.Enabled = false;
        btnUpgrade.Enabled = false;
        txtOutput.Clear();

        foreach (var itemObj in chkListUpdates.CheckedItems)
        {
            if (itemObj is PackageItem pkg)
            {
                txtOutput.AppendText($"\r\n>>> {T("MsgUpgrading")} {pkg.Name} ({pkg.Id})\r\n");
                
                string args = $"upgrade --exact --id \"{pkg.Id}\" --include-unknown";
                if (chkAutoConfirm.Checked)
                {
                    args += " --accept-package-agreements --accept-source-agreements";
                }

                await RunCommandLiveAsync("winget.exe", args);
            }
        }

        txtOutput.AppendText($"\r\n{T("MsgDone")}\r\n");
        btnRefresh.Enabled = true;
        btnUpgrade.Enabled = true;
    }

    private Task<List<string>> RunCommandAsync(string fileName, string args)
    {
        var tcs = new TaskCompletionSource<List<string>>();
        List<string> output = new();

        var process = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = args,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.UTF8
            },
            EnableRaisingEvents = true
        };

        process.OutputDataReceived += (s, e) => { if (e.Data != null) output.Add(e.Data); };
        process.Exited += (s, e) =>
        {
            tcs.SetResult(output);
            process.Dispose();
        };

        process.Start();
        process.BeginOutputReadLine();

        return tcs.Task;
    }

    private Task RunCommandLiveAsync(string fileName, string args)
    {
        var tcs = new TaskCompletionSource<bool>();

        var process = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = args,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.UTF8
            },
            EnableRaisingEvents = true
        };

        process.OutputDataReceived += (s, e) =>
        {
            if (!string.IsNullOrEmpty(e.Data))
            {
                this.Invoke((MethodInvoker)delegate
                {
                    txtOutput.AppendText(e.Data + "\r\n");
                });
            }
        };

        process.ErrorDataReceived += (s, e) =>
        {
            if (!string.IsNullOrEmpty(e.Data))
            {
                this.Invoke((MethodInvoker)delegate
                {
                    txtOutput.AppendText(T("MsgError") + " " + e.Data + "\r\n");
                });
            }
        };

        process.Exited += (s, e) =>
        {
            tcs.SetResult(true);
            process.Dispose();
        };

        process.Start();
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        return tcs.Task;
    }
}

public class PackageItem
{
    public string Name { get; set; } = string.Empty;
    public string Id { get; set; } = string.Empty;
    public string OriginalLine { get; set; } = string.Empty;

    public override string ToString()
    {
        // Kutucukta görünecek metin
        return $"{Name} ({Id})";
    }
}
