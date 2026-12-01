using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Markup;
using System.Windows.Media;
using Paway.Helper;

namespace Paway.WPF
{
    /// <summary>
    /// 枚举列表转换器
    /// </summary>
    public class EnumListExtension : MarkupExtension
    {
        /// <summary>
        /// 枚举类型
        /// </summary>
        public Type Type { get; set; }
        /// <summary>
        /// 从指定位置开始显示
        /// </summary>
        public int Start { get; set; }
        /// <summary>
        /// 显示数量
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// </summary>
        public EnumListExtension() { }
        /// <summary>
        /// </summary>
        public EnumListExtension(Type type)
        {
            this.Type = type;
        }
        /// <summary>
        /// 转换器
        /// </summary>
        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            var result = new List<string>();
            //未指定 Type 时原实现直接 NRE（无法定位 XAML 行）；Start 越界（负数或大于字段数）会越界取下标
            if (Type == null) return result;
            var list = Type.GetFields(PConfig.FlagsEnum).ToList();
            var start = Start;
            if (start < 0) start = 0;
            if (start > list.Count) start = list.Count;
            if (Count == 0 || Count > list.Count - start) Count = list.Count - start;
            if (Count < 0) Count += list.Count - start;
            for (int i = start; i < start + Count; i++)
            {
                result.Add(list[i].Description());
            }
            return result;
        }
    }
}
