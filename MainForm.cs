using System;
using System.Drawing;
using System.Media;
using System.Windows.Forms;

namespace Metin2SureHatirlatici;

public class MainForm : Form
{
    private readonly TextBox nameBox = new();
    private readonly ComboBox channelBox = new();
    private readonly ComboBox typeBox = new();
    private readonly NumericUpDown hours = new();
    private readonly NumericUpDown minutes = new();
    private readonly NumericUpDown seconds = new();
    private readonly Button addButton = new();
    private readonly Button deleteButton = new();
    private readonly ListView list = new();
    private readonly System.Windows.Forms.Timer timer = new();

    public MainForm()
    {
        Text = "Metin2 Süre Hatırlatıcı";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(850, 560);
        MinimumSize = new Size(760, 500);

        BuildUi();

        timer.Interval = 1000;
        timer.Tick += (_, _) => UpdateTimers();
        timer.Start();
    }

    private void BuildUi()
    {
        var title = new Label
        {
            Text = "METİN2 SÜRE HATIRLATICI",
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(25, 20)
        };
        Controls.Add(title);

        var group = new GroupBox
        {
            Text = "Yeni Hatırlatıcı",
            Location = new Point(20, 65),
            Size = new Size(790, 135)
        };
        Controls.Add(group);

        AddLabel(group, "Ad", 20, 28);
        nameBox.Location = new Point(20, 52);
        nameBox.Size = new Size(180, 28);
        nameBox.PlaceholderText = "Örn. Hırs Uçurumu";
        group.Controls.Add(nameBox);

        AddLabel(group, "Kanal", 220, 28);
        channelBox.Location = new Point(220, 52);
        channelBox.Size = new Size(100, 28);
        channelBox.DropDownStyle = ComboBoxStyle.DropDownList;
        channelBox.Items.AddRange(new object[] { "CH1", "CH2", "CH3", "CH4", "CH5", "CH6" });
        channelBox.SelectedIndex = 0;
        group.Controls.Add(channelBox);

        AddLabel(group, "Tür", 335, 28);
        typeBox.Location = new Point(335, 52);
        typeBox.Size = new Size(120, 28);
        typeBox.DropDownStyle = ComboBoxStyle.DropDownList;
        typeBox.Items.AddRange(new object[] { "Boss", "Metin", "Event", "Sandık", "Diğer" });
        typeBox.SelectedIndex = 0;
        group.Controls.Add(typeBox);

        AddLabel(group, "Süre", 470, 28);
        SetupNumeric(hours, 470, 52, 50, 23);
        SetupNumeric(minutes, 530, 52, 50, 59);
        SetupNumeric(seconds, 590, 52, 50, 59);
        group.Controls.Add(hours);
        group.Controls.Add(minutes);
        group.Controls.Add(seconds);

        addButton.Text = "SÜREYİ BAŞLAT";
        addButton.Location = new Point(660, 49);
        addButton.Size = new Size(110, 34);
        addButton.Click += AddTimer;
        group.Controls.Add(addButton);

        var hint = new Label
        {
            Text = "Saat / Dakika / Saniye",
            AutoSize = true,
            ForeColor = Color.DimGray,
            Location = new Point(470, 88)
        };
        group.Controls.Add(hint);

        list.Location = new Point(20, 215);
        list.Size = new Size(790, 245);
        list.View = View.Details;
        list.FullRowSelect = true;
        list.GridLines = true;
        list.MultiSelect = false;
        list.Columns.Add("Ad", 220);
        list.Columns.Add("Kanal", 70);
        list.Columns.Add("Tür", 90);
        list.Columns.Add("Kalan Süre", 140);
        list.Columns.Add("Bitiş", 180);
        Controls.Add(list);

        deleteButton.Text = "SEÇİLİ HATIRLATICIYI SİL";
        deleteButton.Location = new Point(20, 475);
        deleteButton.Size = new Size(220, 35);
        deleteButton.Click += DeleteSelected;
        Controls.Add(deleteButton);
    }

    private static void AddLabel(Control parent, string text, int x, int y)
    {
        parent.Controls.Add(new Label
        {
            Text = text,
            AutoSize = true,
            Location = new Point(x, y)
        });
    }

    private static void SetupNumeric(NumericUpDown n, int x, int y, int width, int max)
    {
        n.Location = new Point(x, y);
        n.Size = new Size(width, 28);
        n.Maximum = max;
        n.Minimum = 0;
    }

    private void AddTimer(object? sender, EventArgs e)
    {
        var total = new TimeSpan((int)hours.Value, (int)minutes.Value, (int)seconds.Value);
        if (total <= TimeSpan.Zero)
        {
            MessageBox.Show("Lütfen 0'dan büyük bir süre girin.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string itemName = string.IsNullOrWhiteSpace(nameBox.Text) ? "Hatırlatıcı" : nameBox.Text.Trim();
        var item = new ListViewItem(itemName);
        item.SubItems.Add(channelBox.Text);
        item.SubItems.Add(typeBox.Text);
        item.SubItems.Add(total.ToString(@"hh\:mm\:ss"));
        item.SubItems.Add(DateTime.Now.Add(total).ToString("dd.MM.yyyy HH:mm:ss"));
        item.Tag = DateTime.Now.Add(total);
        list.Items.Add(item);

        hours.Value = 0;
        minutes.Value = 0;
        seconds.Value = 0;
        nameBox.Clear();
    }

    private void DeleteSelected(object? sender, EventArgs e)
    {
        if (list.SelectedItems.Count > 0)
            list.Items.Remove(list.SelectedItems[0]);
    }

    private void UpdateTimers()
    {
        foreach (ListViewItem item in list.Items)
        {
            if (item.Tag is not DateTime end)
                continue;

            TimeSpan remaining = end - DateTime.Now;
            if (remaining <= TimeSpan.Zero)
            {
                item.SubItems[3].Text = "SÜRE DOLDU";
                item.ForeColor = Color.Red;
                SystemSounds.Exclamation.Play();
                item.Tag = null;
            }
            else
            {
                item.SubItems[3].Text = remaining.TotalHours >= 1
                    ? remaining.ToString(@"hh\:mm\:ss")
                    : remaining.ToString(@"mm\:ss");
            }
        }
    }
}
