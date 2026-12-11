using System.Text;
using System.Text.Json;

namespace Translator;

internal sealed class TranslationForm : Form
{
    private static readonly string[] LanguageNames = ["Türkçe", "İngilizce", "Almanca", "Fransızca", "İspanyolca"];
    private static readonly string[] LanguageCodes = ["tr", "en", "de", "fr", "es"];

    private readonly TranslationService _service;
    private readonly ComboBox _source = CreateLanguageBox(0);
    private readonly ComboBox _target = CreateLanguageBox(1);
    private readonly TextBox _input = CreateTextBox();
    private readonly TextBox _output = CreateTextBox(readOnly: true);
    private readonly Button _translate = new() { Text = "Çevir", AutoSize = true };
    private readonly Button _cancel = new() { Text = "İptal", AutoSize = true, Enabled = false };
    private readonly Label _status = new() { AutoSize = true, Padding = new Padding(4, 8, 0, 0) };
    private readonly Label _count = new() { AutoSize = true, Padding = new Padding(4, 8, 0, 0) };
    private CancellationTokenSource? _pending;

    public TranslationForm(TranslationService service)
    {
        _service = service;
        Text = "Çok Dilli Çeviri";
        Font = new Font("Segoe UI", 11);
        ClientSize = new Size(850, 530);
        MinimumSize = new Size(600, 420);
        BackColor = Color.FromArgb(238, 245, 243);
        ForeColor = Color.FromArgb(20, 48, 43);
        StartPosition = FormStartPosition.CenterScreen;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, Padding = new Padding(24),
            ColumnCount = 2, RowCount = 5
        };
        for (int column = 0; column < 2; column++)
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var title = new Label
        {
            Text = "Çok Dilli Çeviri", AutoSize = true, Font = new Font(Font.FontFamily, 24, FontStyle.Bold),
            Margin = new Padding(3, 0, 0, 18)
        };
        layout.Controls.Add(title, 0, 0);
        layout.SetColumnSpan(title, 2);
        layout.Controls.Add(LanguageSelector("Kaynak dil", _source), 0, 1);
        layout.Controls.Add(LanguageSelector("Hedef dil", _target), 1, 1);
        _input.AccessibleName = "Çevrilecek metin";
        _output.AccessibleName = "Çeviri sonucu";
        layout.Controls.Add(_input, 0, 2);
        layout.Controls.Add(_output, 1, 2);
        var actions = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
        _translate.BackColor = Color.FromArgb(26, 97, 79);
        _translate.ForeColor = Color.White;
        _translate.FlatStyle = FlatStyle.Flat;
        actions.Controls.AddRange([_translate, _cancel, _count]);
        layout.Controls.Add(actions, 0, 3);
        layout.SetColumnSpan(actions, 2);
        layout.Controls.Add(_status, 0, 4);
        layout.SetColumnSpan(_status, 2);
        _status.MaximumSize = new Size(500, 0);
        Controls.Add(layout);

        _input.TextChanged += (_, _) => UpdateCount();
        _translate.Click += async (_, _) => await TranslateAsync();
        _cancel.Click += (_, _) => _pending?.Cancel();
        FormClosing += (_, _) => _pending?.Cancel();
        UpdateCount();
        _status.Text = "Çeviri için metni girin ve dilleri seçin.";
    }

    private static ComboBox CreateLanguageBox(int index)
    {
        var box = new ComboBox { Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList };
        box.Items.AddRange(LanguageNames);
        box.SelectedIndex = index;
        return box;
    }

    private static Control LanguageSelector(string caption, ComboBox box)
    {
        box.AccessibleName = caption;
        var panel = new TableLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panel.Controls.Add(new Label { Text = caption, AutoSize = true }, 0, 0);
        panel.Controls.Add(box, 0, 1);
        return panel;
    }

    private static TextBox CreateTextBox(bool readOnly = false) => new()
    {
        Multiline = true, ReadOnly = readOnly, Dock = DockStyle.Fill,
        ScrollBars = ScrollBars.Vertical, BackColor = Color.White,
        Margin = new Padding(3, 6, 9, 12)
    };

    private void UpdateCount()
    {
        int bytes = Encoding.UTF8.GetByteCount(_input.Text.Trim());
        _count.Text = $"{bytes} / {TranslationService.MaxInputBytes} bayt";
    }

    private async Task TranslateAsync()
    {
        using var request = new CancellationTokenSource();
        _pending = request;
        _translate.Enabled = _source.Enabled = _target.Enabled = false;
        _input.ReadOnly = true;
        _cancel.Enabled = true;
        _output.Clear();
        ShowStatus("Çevriliyor…");
        try
        {
            string result = await _service.TranslateAsync(LanguageCodes[_source.SelectedIndex],
                LanguageCodes[_target.SelectedIndex], _input.Text.Trim(), request.Token);
            if (IsDisposed)
                return;
            _output.Text = result;
            ShowStatus("Çeviri tamamlandı.");
        }
        catch (ArgumentException error) { ShowStatus(error.Message, isError: true); }
        catch (InvalidDataException error) { ShowStatus(error.Message, isError: true); }
        catch (JsonException) { ShowStatus("Çeviri servisinden geçersiz bir yanıt geldi.", isError: true); }
        catch (HttpRequestException) { ShowStatus("Servise ulaşılamadı. İnternet bağlantınızı kontrol edip tekrar deneyin.", isError: true); }
        catch (OperationCanceledException) when (request.IsCancellationRequested) { ShowStatus("Çeviri iptal edildi."); }
        catch (OperationCanceledException) { ShowStatus("Servis zamanında yanıt vermedi. Tekrar deneyin.", isError: true); }
        finally
        {
            _pending = null;
            if (!IsDisposed)
            {
                _translate.Enabled = _source.Enabled = _target.Enabled = true;
                _input.ReadOnly = false;
                _cancel.Enabled = false;
            }
        }
    }

    private void ShowStatus(string message, bool isError = false)
    {
        if (IsDisposed)
            return;
        _status.ForeColor = isError ? Color.DarkRed : ForeColor;
        _status.Text = message;
    }
}
