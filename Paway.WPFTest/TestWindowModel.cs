using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using OxyPlot;
using OxyPlot.Annotations;
using OxyPlot.Axes;
using OxyPlot.Series;
using Paway.Helper;
using Paway.Model;
using Paway.WPF;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace Paway.Test
{
    public class TestWindowModel : ViewModelBasePlus
    {
        #region 属性
        public string Title => Config.Title;
        private DependencyObject Root;
        private Frame Frame;

        private double _dValue = 10;
        public double DValue
        {
            get { return _dValue; }
            set { _dValue = value; OnPropertyChanged(); }
        }

        private int _iValue = 10;
        public int IValue
        {
            get { return _iValue; }
            set { _iValue = value; OnPropertyChanged(); }
        }

        private bool _bValue;
        public bool BValue
        {
            get { return _bValue; }
            set { if (_bValue != value) { _bValue = value; OnPropertyChanged(); } }
        }

        private string _sValue;
        public string SValue
        {
            get { return _sValue; }
            set { _sValue = value; OnPropertyChanged(); }
        }

        public string Language
        {
            get { return Config.LanguageStr; }
            set { Config.LanguageStr = value; Config.InitLanguage(); OnPropertyChanged(); }
        }
        private TipWindow tipWindow;

        #endregion

        #region 命令
        protected override void Action(ListViewCustom listView1, SelectionChangedEventArgs e)
        {
            base.Action(listView1, e);
            if (listView1.SelectedItem is IListViewItem info)
            {
                Action(info.Text);
                switch (info.Text)
                {
                    case "悬浮窗":
                    case "选择颜色":
                        listView1.SelectedIndex = -1;
                        break;
                }
            }
        }
        public override bool Action(string item)
        {
            switch (item)
            {
                case "颜色":
                    Frame.Content = ViewModelLocator.GetViewInstance<TestColorPage>();
                    break;
                case "Image":
                    Frame.Content = ViewModelLocator.GetViewInstance<TestImage>();
                    break;
                case "DataGrid":
                    Frame.Content = ViewModelLocator.GetViewInstance<TestDataGrid>();
                    break;
                case "TabControl":
                    Frame.Content = ViewModelLocator.GetViewInstance<TestTabControl>();
                    break;
                case "Expander":
                    Frame.Content = ViewModelLocator.GetViewInstance<TestExpander>();
                    break;
                case "TreeView":
                    Frame.Content = ViewModelLocator.GetViewInstance<TestTreeView>();
                    break;
                case "ListView":
                    Frame.Content = ViewModelLocator.GetViewInstance<TestListView>();
                    break;
                case "PlotView":
                    Frame.Content = ViewModelLocator.GetViewInstance<TestPlotView>();
                    break;
                case "ComboBox":
                    Frame.Content = ViewModelLocator.GetViewInstance<TestComboBox>();
                    break;
                case "TextBox":
                    Frame.Content = ViewModelLocator.GetViewInstance<TestTextBox>();
                    break;
                case "Button":
                    Frame.Content = ViewModelLocator.GetViewInstance<TestButton>();
                    break;
                case "Radio":
                    Frame.Content = ViewModelLocator.GetViewInstance<TestRadio>();
                    break;
                case "CheckBox":
                    Frame.Content = ViewModelLocator.GetViewInstance<TestCheckBox>();
                    break;
                case "ProgressBar":
                    Frame.Content = ViewModelLocator.GetViewInstance<TestProgressBar>();
                    break;
                case "Slider":
                    Frame.Content = ViewModelLocator.GetViewInstance<TestSlider>();
                    break;
                case "Calendar":
                    Frame.Content = ViewModelLocator.GetViewInstance<TestCalendar>();
                    break;
                case "ListBox":
                    Frame.Content = ViewModelLocator.GetViewInstance<TestListBox>();
                    break;
                case "消息":
                    Frame.Content = ViewModelLocator.GetViewInstance<TestMessage>();
                    break;
                case "键盘":
                    Frame.Content = ViewModelLocator.GetViewInstance<TestKeyboard>();
                    break;

                case "主题":
                    Method.ShowWindow(Config.Window, new ThemeWindow());
                    break;
                default://多语言
                    if (Config.LanguageList.Any(c => c == item))
                    {
                        this.Language = item;
                    }
                    break;
                case "关于":
                    var version = $"V{Method.Version()}";
                    Method.Hit(Config.Window, version);
                    WeakReferenceMessenger.Default.Send(new StatuMessage(version, true));
                    break;

                case "登录页":
                    Frame.Content = ViewModelLocator.GetViewInstance<LoginPage>();
                    break;
                case "3D模型":
                    Frame.Content = ViewModelLocator.GetViewInstance<Test3DPage>();
                    break;
                case "动画":
                    Frame.Content = ViewModelLocator.GetViewInstance<TestAnimation>();
                    break;
                case "Path":
                    Frame.Content = ViewModelLocator.GetViewInstance<TestPathPage>();
                    break;

                case "悬浮窗":
                    if (tipWindow == null)
                    {
                        var window = new TipWindow();
                        //用户点右上角关闭后原字段仍指向已关闭窗体，下次点击只会 Close 一个已关闭窗口，要点两次才能重新显示
                        window.Closed += (s, e) => { if (object.ReferenceEquals(tipWindow, window)) tipWindow = null; };
                        tipWindow = window;
                        window.Show();
                    }
                    else
                    {
                        tipWindow.Close();
                    }
                    break;
                case "选择颜色":
                    Method.ShowWindow(Config.Window, new SelectColorWindow());
                    break;
            }
            return base.Action(item);
        }
        public void Close()
        {
            tipWindow?.Close();
        }

        #endregion

        public TestWindowModel()
        {
            WeakReferenceMessenger.Default.Register<TestLoadMessage>(this, (obj, msg) =>
            {
                this.Root = msg.Obj;
                if (Root.Find(out Frame frame, "frame"))
                {
                    this.Frame = frame;
                    this.Frame.Content = ViewModelLocator.GetViewInstance<TestColorPage>();
                }
            });
        }
    }
}