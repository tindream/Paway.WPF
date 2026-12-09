// Thanks: http://briandunnington.github.io/progressring-wp8.html

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Paway.WPF
{
    /// <summary>
    /// Window圆点进度条
    /// </summary>
    [TemplateVisualState(GroupName = GroupActive, Name = StateActive)]
    [TemplateVisualState(GroupName = GroupActive, Name = StateInactive)]
    public partial class ProgressAnimation : Control
    {
        #region GroupActive
        /// <summary>
        /// Active state
        /// </summary>
        private const string StateActive = "Active";
        /// <summary>
        /// Inactive state
        /// </summary>
        private const string StateInactive = "Inactive";
        /// <summary>
        /// Active state group
        /// </summary>
        private const string GroupActive = "ActiveStates";

        #endregion GroupActive

        private bool hasAppliedTemplate = false;

        #region 依赖属性
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty IsActiveProperty =
            DependencyProperty.Register(nameof(IsActive), typeof(bool), typeof(ProgressAnimation), new PropertyMetadata(true, new PropertyChangedCallback(IsActiveChanged)));
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty TemplateSettingsProperty =
            DependencyProperty.Register(nameof(TemplateSettings), typeof(ProgressTemplate), typeof(ProgressAnimation), new PropertyMetadata(null));
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty ItemBrushProperty =
            DependencyProperty.RegisterAttached(nameof(ItemBrush), typeof(BrushEXT), typeof(ProgressAnimation),
                new PropertyMetadata(new BrushEXT()));

        #endregion

        #region 扩展
        /// <summary>
        /// Using a DependencyProperty as the backing store for IsActive.  This enables animation, styling, binding, etc...
        /// </summary>
        [Browsable(false)]
        public bool IsActive
        {
            get { return (bool)GetValue(IsActiveProperty); }
            private set { SetValue(IsActiveProperty, value); }
        }
        /// <summary>
        /// Using a DependencyProperty as the backing store for TemplateSettings.  This enables animation, styling, binding, etc...
        /// </summary>
        [Browsable(false)]
        public ProgressTemplate TemplateSettings
        {
            get { return (ProgressTemplate)GetValue(TemplateSettingsProperty); }
            set { SetValue(TemplateSettingsProperty, value); }
        }
        /// <summary>
        /// 项颜色
        /// <para>默认值：默认</para>
        /// </summary>
        [Category("扩展")]
        [Description("项颜色")]
        public BrushEXT ItemBrush
        {
            get { return (BrushEXT)GetValue(ItemBrushProperty); }
            set { SetValue(ItemBrushProperty, value); }
        }

        #endregion

        /// <summary>
        /// </summary>
        public ProgressAnimation()
        {
            DefaultStyleKey = typeof(ProgressAnimation);
            TemplateSettings = new ProgressTemplate(60);
        }
        /// <summary>
        /// </summary>
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            hasAppliedTemplate = true;
            UpdateState(IsActive);
        }
        private static void IsActiveChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args)
        {
            if (obj is ProgressAnimation progress)
            {
                var isActive = (bool)args.NewValue;
                progress.UpdateState(isActive);
            }
        }
        private void UpdateState(bool isActive)
        {
            if (hasAppliedTemplate)
            {
                string state = isActive ? StateActive : StateInactive;
                VisualStateManager.GoToState(this, state, true);
            }
        }
    }
}
