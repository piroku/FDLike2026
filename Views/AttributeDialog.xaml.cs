using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace FDLike2026.Views;

public partial class AttributeDialog : Window
{
    public FileAttributes SetFlags { get; private set; }
    public FileAttributes ClearFlags { get; private set; }

    private readonly (CheckBox Check, TextBlock State)[] _rows;

    public AttributeDialog(Window owner, string prompt, FileAttributes? current)
    {
        InitializeComponent();
        Owner = owner;
        PromptText.Text = prompt;
        _rows = new[] { (ChkR, StateR), (ChkH, StateH), (ChkS, StateS), (ChkA, StateA) };
        // 複数対象のときは current = null → 「変更しない」(null) で開始
        ChkR.IsChecked = current?.HasFlag(FileAttributes.ReadOnly);
        ChkH.IsChecked = current?.HasFlag(FileAttributes.Hidden);
        ChkS.IsChecked = current?.HasFlag(FileAttributes.System);
        ChkA.IsChecked = current?.HasFlag(FileAttributes.Archive);
        foreach (var (check, state) in _rows)
        {
            var c = check; var t = state;
            c.Checked += (_, _) => ShowState(c, t);
            c.Unchecked += (_, _) => ShowState(c, t);
            c.Indeterminate += (_, _) => ShowState(c, t);
            // クリックもキーと同じ順（設定 → 解除 → 変更しない）で切り替える。
            // 標準の 3 状態チェックは「変更しない」の次が「解除」になり、1 回クリックしただけでは何も設定されない
            c.PreviewMouseLeftButtonDown += (_, e) => { Cycle(c); c.Focus(); e.Handled = true; };
            ShowState(c, t);
        }
        Loaded += (_, _) => ChkR.Focus();
    }

    private static void Cycle(CheckBox c) => c.IsChecked = c.IsChecked switch { true => false, false => null, null => true };

    private static void ShowState(CheckBox c, TextBlock t)
    {
        t.Text = c.IsChecked switch { true => "設定", false => "解除", null => "変更しない" };
        t.SetResourceReference(TextBlock.ForegroundProperty, c.IsChecked is null ? "DimBrush" : "NumberBrush");
    }

    private void Accept()
    {
        SetFlags = 0; ClearFlags = 0;
        Collect(ChkR, FileAttributes.ReadOnly);
        Collect(ChkH, FileAttributes.Hidden);
        Collect(ChkS, FileAttributes.System);
        Collect(ChkA, FileAttributes.Archive);
        DialogResult = true;
    }

    private void Ok_Click(object sender, RoutedEventArgs e) => Accept();

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.Escape: DialogResult = false; e.Handled = true; break;
            case Key.Enter:
                if (ReferenceEquals(Keyboard.FocusedElement, CancelButton)) break;   // キャンセルの上の Enter は取消
                Accept(); e.Handled = true; break;
            case Key.Space:
                if (Keyboard.FocusedElement is CheckBox focused) { Cycle(focused); e.Handled = true; }
                break;
            case Key.R: Cycle(ChkR); ChkR.Focus(); e.Handled = true; break;
            case Key.H: Cycle(ChkH); ChkH.Focus(); e.Handled = true; break;
            case Key.S: Cycle(ChkS); ChkS.Focus(); e.Handled = true; break;
            case Key.A: Cycle(ChkA); ChkA.Focus(); e.Handled = true; break;
        }
    }

    private void Collect(CheckBox c, FileAttributes flag)
    {
        if (c.IsChecked == true) SetFlags |= flag;
        else if (c.IsChecked == false) ClearFlags |= flag;
    }
}
