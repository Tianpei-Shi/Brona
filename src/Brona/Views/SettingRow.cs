using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;

namespace Brona.Views;

/// <summary>设置页里的一行：左边图标，中间标题和说明，右边放开关、下拉框等控件（写在 Content 里）。</summary>
public class SettingRow : ContentControl
{
    public static readonly DependencyProperty GlyphProperty = DependencyProperty.Register(nameof(Glyph), typeof(string), typeof(SettingRow));
    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(nameof(Title), typeof(string), typeof(SettingRow));
    public static readonly DependencyProperty HintProperty = DependencyProperty.Register(nameof(Hint), typeof(string), typeof(SettingRow));
    public static readonly DependencyProperty IsActiveProperty = DependencyProperty.Register(nameof(IsActive), typeof(bool), typeof(SettingRow), new PropertyMetadata(true));
    public static readonly DependencyProperty IsLastProperty = DependencyProperty.Register(nameof(IsLast), typeof(bool), typeof(SettingRow));

    public string Glyph { get => (string)GetValue(GlyphProperty); set => SetValue(GlyphProperty, value); }
    public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string Hint { get => (string)GetValue(HintProperty); set => SetValue(HintProperty, value); }
    /// <summary>图标是否点亮；右边是开关时自动跟随开关</summary>
    public bool IsActive { get => (bool)GetValue(IsActiveProperty); set => SetValue(IsActiveProperty, value); }
    /// <summary>一组里的最后一行不画分隔线</summary>
    public bool IsLast { get => (bool)GetValue(IsLastProperty); set => SetValue(IsLastProperty, value); }

    protected override void OnContentChanged(object oldContent, object newContent)
    {
        base.OnContentChanged(oldContent, newContent);
        // 开关和下拉框本身没有文字，让读屏软件读出这一行的标题；按钮有自己的文字，不用
        if (newContent is not Control c || c is Button) return;
        c.SetBinding(AutomationProperties.NameProperty, new Binding(nameof(Title)) { Source = this });
        if (c is ToggleButton) SetBinding(IsActiveProperty, new Binding(nameof(ToggleButton.IsChecked)) { Source = c });
    }
}
