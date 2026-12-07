using CommunityToolkit.Mvvm.Input;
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
    public class TestKeyboardModel : ViewModelBasePlus
    {
        private string _name;
        public string Name
        {
            get { return _name; }
            set { _name = value; OnPropertyChanged(); }
        }
        private string _numberText;
        public string NumberText
        {
            get { return _numberText; }
            set { _numberText = value; OnPropertyChanged(); }
        }
        //可空：默认 null 才能显示“数字键盘/自动”占位提示；
        //Auto 判断的是绑定属性类型（非 string → 数字键盘），Nullable<int> 仍走数字键盘
        private int? _number;
        public int? Number
        {
            get { return _number; }
            set { _number = value; OnPropertyChanged(); }
        }
        private string _password;
        public string Password
        {
            get { return _password; }
            set { _password = value; OnPropertyChanged(); }
        }
        private string _sValue;
        public string SValue
        {
            get { return _sValue; }
            set { _sValue = value; OnPropertyChanged(); }
        }
        public TestKeyboardModel() { }
    }
}
