using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace YoutubeSubscription.Views;

public class ConfirmationPanel : HeaderedContentControl
{
    public static readonly StyledProperty<string> ConfirmTextProperty =
        AvaloniaProperty.Register<ConfirmationPanel, string>(nameof(ConfirmText), string.Empty);
    public static readonly StyledProperty<ICommand?> ConfirmCommandProperty =
        AvaloniaProperty.Register<ConfirmationPanel, ICommand?>(nameof(ConfirmCommand));
    public static readonly StyledProperty<ICommand?> CancelCommandProperty =
        AvaloniaProperty.Register<ConfirmationPanel, ICommand?>(nameof(CancelCommand));

    public static readonly StyledProperty<Control?> ReturnFocusToProperty =
        AvaloniaProperty.Register<ConfirmationPanel, Control?>(nameof(ReturnFocusTo));

    public Control? ReturnFocusTo
    {
        get => GetValue(ReturnFocusToProperty);
        set => SetValue(ReturnFocusToProperty, value);
    }

    public string ConfirmText
    {
        get => GetValue(ConfirmTextProperty);
        set => SetValue(ConfirmTextProperty, value);
    }

    public ICommand? ConfirmCommand
    {
        get => GetValue(ConfirmCommandProperty);
        set => SetValue(ConfirmCommandProperty, value);
    }

    public ICommand? CancelCommand
    {
        get => GetValue(CancelCommandProperty);
        set => SetValue(CancelCommandProperty, value);
    }

    private Button? _back;

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _back = e.NameScope.Find<Button>("Back");
        if (IsEffectivelyVisible)
            _back?.Focus();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property != IsVisibleProperty || !this.IsAttachedToVisualTree())
            return;

        Dispatcher.UIThread.Post(() =>
        {
            if (IsEffectivelyVisible)
                _back?.Focus();
            else if (ReturnFocusTo is { IsEffectivelyVisible: true, IsEffectivelyEnabled: true } trigger)
                trigger.Focus();
        }, DispatcherPriority.Input);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Key == Key.Escape && CancelCommand?.CanExecute(null) == true)
        {
            e.Handled = true;
            CancelCommand.Execute(null);
        }
        base.OnKeyDown(e);
    }
}
