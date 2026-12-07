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
    public class TestProgressBarModel : ViewModelBasePlus
    {
        private double _value = 10;
        public double Value
        {
            get { return _value; }
            set
            {
                if (_value == value) return;
                _value = value;
                OnPropertyChanged();
                //数字框绑的是 SValue：只通知 Value 时，动画/推进改值数字框不会跟着变
                OnPropertyChanged(nameof(SValue));
            }
        }
        public string SValue
        {
            get { return _value.ToString(); }
            set
            {
                Value = value.ToDouble();
                OnPropertyChanged();
            }
        }
        public TestProgressBarModel() { }
    }
}