using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Windows.Forms;

[assembly: AssemblyTitle("Grim Dawn • DPYes + GDIB")]
[assembly: AssemblyVersion("1.1.0.0")]

internal static class Package
{
    private const string DpHash = "78AA88C90F6C0E7499D0879D166C817DF68A75FAE9D0FA3FB9C8421AC44050BC";
    private const string BoxHash = "99F1B97AB7D6CD71868926FA0B47A6395E66B055B92C0463EACFC929D67DB845";

    private static byte[] ReadLoader(string path, string mod, int length, string expected)
    {
        string message = mod + " — 请选择对应原包中的 winmm.dll。\n" +
            "Select winmm.dll from the matching " + mod + " archive.";
        string source = path.Trim().Trim('"');
        if (!File.Exists(source))
            throw new FileNotFoundException(message);

        // Check and copy the same bytes. Never execute either input.
        using (FileStream stream = File.OpenRead(source))
        using (BinaryReader reader = new BinaryReader(stream))
        using (SHA256 sha = SHA256.Create())
        {
            if (stream.Length != length)
                throw new InvalidDataException(message);
            byte[] data = reader.ReadBytes(length);
            string hash = BitConverter.ToString(sha.ComputeHash(data)).Replace("-", "");
            if (hash != expected)
                throw new InvalidDataException(message);
            return data;
        }
    }

    public static string Generate(string dpPath, string boxPath, string output)
    {
        byte[] dp = ReadLoader(dpPath, "DPYes 18p 中文版 / CN", 26624, DpHash);
        byte[] box = ReadLoader(boxPath, "GDIB 1.3.1.2-bugfix.4", 810980, BoxHash);
        string parent = output.Trim().Trim('"');
        if (!Directory.Exists(parent))
            throw new DirectoryNotFoundException("请选择已有的输出目录。\nChoose an existing output folder.");

        string target = Path.Combine(parent, "GrimDawn-DPYes-GDIB");
        if (Directory.Exists(target) || File.Exists(target))
            throw new IOException("生成目录已存在，请选择其他位置。\nChoose another folder. Output already exists.\n" + target);

        // Publish the complete tree with one rename on the same volume.
        string stage = Path.Combine(parent, ".gd-" + Guid.NewGuid().ToString("N"));
        string x64 = Path.Combine(stage, "x64");
        Directory.CreateDirectory(stage);
        try
        {
            Directory.CreateDirectory(x64);
            File.WriteAllBytes(Path.Combine(x64, "DPYes_WinMM.dll"), dp);
            File.WriteAllBytes(Path.Combine(x64, "GDIB_WinMM.dll"), box);
            using (Stream resource = Assembly.GetExecutingAssembly().GetManifestResourceStream("GrimDawn.forwarder"))
            {
                if (resource == null || resource.Length == 0)
                    throw new InvalidDataException("缺少兼容文件。 / Missing forwarder.");
                using (FileStream file = File.Create(Path.Combine(x64, "winmm.dll")))
                    resource.CopyTo(file);
            }
            Directory.Move(stage, target);
        }
        catch
        {
            if (Directory.Exists(stage))
                Directory.Delete(stage, true);
            throw;
        }
        return Path.Combine(target, "x64");
    }
}

internal sealed class Generator : Form
{
    private readonly TextBox dp;
    private readonly TextBox box;
    private readonly TextBox output;

    private TextBox AddPath(string title, int y, bool folder)
    {
        Label label = new Label { Text = title, AutoSize = true, Left = 26, Top = y };
        TextBox field = new TextBox { Left = 28, Top = y + 28, Width = 530 };
        Button browse = new Button {
            Text = "浏览 / Browse", Left = 570, Top = y + 24, Width = 130, Height = 35
        };
        browse.Click += delegate {
            if (folder)
            {
                using (var dialog = new FolderBrowserDialog())
                {
                    dialog.Description = title;
                    if (Directory.Exists(field.Text))
                        dialog.SelectedPath = field.Text;
                    if (dialog.ShowDialog(this) == DialogResult.OK)
                        field.Text = dialog.SelectedPath;
                }
            }
            else
            {
                using (var dialog = new OpenFileDialog())
                {
                    dialog.Title = title;
                    dialog.Filter = "DLL (*.dll)|*.dll";
                    dialog.RestoreDirectory = true;
                    if (dialog.ShowDialog(this) == DialogResult.OK)
                        field.Text = dialog.FileName;
                }
            }
        };
        Controls.AddRange(new Control[] { label, field, browse });
        return field;
    }

    public Generator()
    {
        Text = "Grim Dawn   ·   DPYes + GDIB   |   v1.1.0";
        Font = new Font("Microsoft YaHei UI", 10F);
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(730, 446);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.White;
        ForeColor = Color.FromArgb(30, 48, 66);
        Controls.Add(new Label {
            Text = "双 MOD 补丁生成器   /   Dual Loader Generator",
            Font = new Font(Font.FontFamily, 15F, FontStyle.Bold),
            AutoSize = true, Left = 24, Top = 18
        });
        Controls.Add(new Label {
            Text = "分别选择两个原包中的 winmm.dll，或粘贴路径。文件仅在本机处理。\n" +
                "Browse or paste the two original winmm.dll paths. All processing is local.",
            Left = 26, Top = 62, AutoSize = true
        });
        dp = AddPath(@"DPYes 18p 中文版 / CN    ·    x64\winmm.dll", 126, false);
        box = AddPath("GDIB 1.3.1.2-bugfix.4    ·    winmm.dll", 202, false);
        output = AddPath("输出目录 / Output folder", 278, true);
        output.Text = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
        Button create = new Button {
            Text = "生成补丁 / Generate", Left = 468, Top = 375, Width = 232, Height = 46,
            FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(19, 99, 102),
            ForeColor = Color.White
        };
        create.Click += Generate;
        Controls.Add(create);
        AcceptButton = create;
    }

    private void Generate(object sender, EventArgs e)
    {
        try
        {
            string result = Package.Generate(dp.Text, box.Text, output.Text);
            MessageBox.Show(this, result + "\n\n已生成三个 DLL。先安装两个 MOD 主体。退出游戏，" +
                "备份原 winmm.dll，再将三个文件一起复制到 Grim Dawn\\x64。\n\n" +
                "Three DLLs ready. Install both mod cores. Exit the game, back up winmm.dll, " +
                "then copy all three files to Grim Dawn\\x64.",
                "生成成功 / Ready", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception error)
        {
            MessageBox.Show(this, error.Message, "生成失败 / Generation failed",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    [STAThread]
    public static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new Generator());
    }
}
