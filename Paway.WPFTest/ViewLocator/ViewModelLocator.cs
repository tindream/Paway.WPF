using System.Collections.Generic;

namespace Paway.Test
{
    public class ViewModelLocator : Model.ViewModelLocator
    {
        private static ViewModelLocator _default;
        private static TestWindowModel _main;
        static ViewModelLocator()
        {
            _default = new ViewModelLocator();
            _main = new TestWindowModel();
        }
        public static ViewModelLocator Default => _default;
        public TestWindowModel TestWindow => _main;

        public TipWindowModel TipWindow => GetModelInstance<TipWindowModel>();

        public TestDataGridModel TestDataGrid => GetModelInstance<TestDataGridModel>();
        public TestImageModel TestImage => GetModelInstance<TestImageModel>();
        public TestTabControlModel TestTabControl => GetModelInstance<TestTabControlModel>();
        public TestExpanderModel TestExpander => GetModelInstance<TestExpanderModel>();
        public TestTreeViewModel TestTreeView => GetModelInstance<TestTreeViewModel>();
        public TestPlotViewModel TestPlotView => GetModelInstance<TestPlotViewModel>();
        public TestComboBoxModel TestComboBox => GetModelInstance<TestComboBoxModel>();
        public TestTextBoxModel TestTextBox => GetModelInstance<TestTextBoxModel>();
        public TestButtonModel TestButton => GetModelInstance<TestButtonModel>();
        public TestRadioModel TestRadio => GetModelInstance<TestRadioModel>();
        public TestCheckBoxModel TestCheckBox => GetModelInstance<TestCheckBoxModel>();
        public TestProgressBarModel TestProgressBar => GetModelInstance<TestProgressBarModel>();
        public TestSliderModel TestSlider => GetModelInstance<TestSliderModel>();
        public TestCalendarModel TestCalendar => GetModelInstance<TestCalendarModel>();
        public TestListBoxModel TestListBox => GetModelInstance<TestListBoxModel>();
        public TestMessageModel TestMessage => GetModelInstance<TestMessageModel>();
        public TestKeyboardModel TestKeyboard => GetModelInstance<TestKeyboardModel>();
        
        public EmptyModel Empty => GetModelInstance<EmptyModel>(); 

        public override Model.LoginPageModel Login => GetModelInstance<LoginPageModel>();
    }
}