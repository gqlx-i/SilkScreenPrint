using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.Control
{
    using System.Windows;
    using System.Windows.Controls;
    using System.Windows.Controls.Primitives;
    using System.Windows.Data;
    using System.Windows.Media;

    public class PopupButton : Button
    {
        public PopupButton()
        {
            //DefaultStyleKeyProperty.OverrideMetadata(typeof(AngleButton), new FrameworkPropertyMetadata(typeof(AngleButton)));
            Background = new SolidColorBrush(Colors.White);
            Grid grid = new Grid();
            Popup popup = new Popup
            {
                Placement = PlacementMode.Top,
                PlacementTarget = this,
                AllowsTransparency = true,
                StaysOpen = false,
                PopupAnimation = PopupAnimation.Fade,
                IsOpen = false
            };
            popup.SetBinding(Popup.IsOpenProperty, new Binding("IsPopupOpen") { Source = this });
            // 这里用 Child 而不是 Content
            ContentPresenter presenter = new ContentPresenter();
            presenter.SetBinding(ContentPresenter.ContentProperty, new Binding("PopupContent") { Source = this });
            popup.Child = presenter;
            TextBlock textBlock = new TextBlock
            {
                Text = ButtonText,
                Padding = new Thickness(5),
                Foreground = Brushes.Black,
            };
            textBlock.SetBinding(TextBlock.TextProperty, new Binding("ButtonText") { Source = this });
            grid.Children.Add(textBlock);
            grid.Children.Add(popup);
            Content = grid;
        }

        // 绑定显示的文字
        public string ButtonText
        {
            get { return (string)GetValue(ButtonTextProperty); }
            set { SetValue(ButtonTextProperty, value); }
        }
        public static readonly DependencyProperty ButtonTextProperty =
            DependencyProperty.Register("ButtonText", typeof(string), typeof(PopupButton), new PropertyMetadata("角度"));

        // Popup内容
        public object PopupContent
        {
            get { return GetValue(PopupContentProperty); }
            set { SetValue(PopupContentProperty, value); }
        }
        public static readonly DependencyProperty PopupContentProperty =
            DependencyProperty.Register("PopupContent", typeof(object), typeof(PopupButton), new PropertyMetadata(null));

        // Popup开关
        public bool IsPopupOpen
        {
            get { return (bool)GetValue(IsPopupOpenProperty); }
            set { SetValue(IsPopupOpenProperty, value); }
        }
        public static readonly DependencyProperty IsPopupOpenProperty =
            DependencyProperty.Register("IsPopupOpen", typeof(bool), typeof(PopupButton), new PropertyMetadata(false));

        protected override void OnClick()
        {
            base.OnClick();
            IsPopupOpen = true;
        }
    }
}
