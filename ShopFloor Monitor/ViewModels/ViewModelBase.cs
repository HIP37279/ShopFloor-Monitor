
using System.ComponentModel;
using System.Runtime.CompilerServices;
namespace ShopFloor_Monitor.ViewModels
{

    /// <summary>
    /// ViewModel 层基类。实现 <see cref="INotifyPropertyChanged"/>，
    /// 为派生类提供属性变更通知与字段赋值辅助，避免各 ViewModel 重复编写样板代码。
    /// </summary>
    public abstract class ViewModelBase : INotifyPropertyChanged
    {
        /// <summary>
        /// 属性值变化时触发，供 WPF 绑定系统刷新界面。
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;
        /// <summary>
        /// 向绑定系统派发属性变更通知。
        /// </summary>
        /// <param name="propertyName">发生变更的属性名，默认由调用方的成员名自动推断。</param>
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        /// <summary>
        /// 设置后备字段的值，仅在值发生变化时发出属性变更通知。
        /// </summary>
        /// <typeparam name="T">字段与值的类型。</typeparam>
        /// <param name="field">被赋值的后备字段引用。</param>
        /// <param name="value">要写入的新值。</param>
        /// <param name="propertyName">属性名，默认由调用方的成员名自动推断。</param>
        /// <returns>值发生变化并已发出通知时返回 true；值未变化时返回 false。</returns>
        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            // 用类型默认相等比较器判断是否真的发生变化，避免无意义的通知触发界面重复刷新
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}
