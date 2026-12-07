using System;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Media.Animation;

namespace Paway.WPF
{
    /// <summary>
    /// RangeBase.Value 的过渡动画
    /// <para>两种写法都不可用（均已实测）：HoldEnd 会永久压制 Value，之后赋值/拖动全部失效；
    /// Stop 结束时回落到“本地值”而不是目标值，直接写本地值又会顶掉绑定。</para>
    /// <para>因此统一为：HoldEnd 动画 + 完成时撤掉时钟再 SetCurrentValue 落定；
    /// 撤时钟后动画的 Completed 仍可能迟到触发（拖动接管后会把值改回旧目标），用代次令牌丢弃过期回调。</para>
    /// </summary>
    internal static class RangeValueAnimator
    {
        private sealed class Token
        {
            public int Value;
            /// <summary>动画是否正在驱动 Value</summary>
            public bool Animating;
        }
        private static readonly ConditionalWeakTable<RangeBase, Token> Tokens = new ConditionalWeakTable<RangeBase, Token>();

        /// <summary>
        /// 是否正在由本动画驱动 Value
        /// <para>供控件区分“动画自己的逐帧变化”和“用户拖动/外部赋值”：前者不能回写目标值，后者必须回写</para>
        /// </summary>
        internal static bool IsAnimating(RangeBase owner)
        {
            Token token;
            return owner != null && Tokens.TryGetValue(owner, out token) && token.Animating;
        }

        /// <summary>
        /// 从当前显示值过渡到目标值，动画结束即释放 Value 属性并落定目标值
        /// </summary>
        internal static void Animate(RangeBase owner, double fromValue, double target, double animTime)
        {
            var token = Tokens.GetOrCreateValue(owner);
            var version = ++token.Value;
            token.Animating = true;
            var animValue = new DoubleAnimation(fromValue, target, new Duration(TimeSpan.FromMilliseconds(animTime)))
            {
                FillBehavior = FillBehavior.HoldEnd,
                EasingFunction = new CubicEase() { EasingMode = EasingMode.EaseOut },
            };
            animValue.Completed += (s, e) =>
            {
                //已被新动画或拖动接管：这次完成属于过期动画，再改 Value 会把用户操作改回去
                if (token.Value != version) return;
                //撤时钟会让 Value 先回落到基准值（通常是 0）再被 SetCurrentValue 抬回目标值，
                //中间那一次 0 的 ValueChanged 必须仍按"动画中"处理，否则会把 0 同步回目标值。
                //因此 Animating 标志放在整段落定之后才清掉
                owner.BeginAnimation(RangeBase.ValueProperty, null);
                owner.SetCurrentValue(RangeBase.ValueProperty, target);   //写入时由 RangeBase 按 Min/Max 强制
                token.Animating = false;
            };
            owner.BeginAnimation(RangeBase.ValueProperty, animValue);
        }

        /// <summary>
        /// 取消正在进行的动画并保留当前显示值
        /// <para>撤时钟会回落到基准值（通常是 0），必须先记住显示值再补回，否则拖动会从 0 起跳</para>
        /// </summary>
        internal static void Cancel(RangeBase owner)
        {
            var token = Tokens.GetOrCreateValue(owner);
            //让已在飞行中的动画完成时认不出自己
            token.Value++;
            if (!owner.HasAnimatedProperties)
            {
                token.Animating = false;
                return;
            }
            var value = owner.Value;
            //与 Completed 同理：撤时钟会有一次回落到 0 的事件，期间保持 Animating，避免被同步回目标值
            owner.BeginAnimation(RangeBase.ValueProperty, null);
            owner.SetCurrentValue(RangeBase.ValueProperty, value);
            token.Animating = false;
        }
    }
}
