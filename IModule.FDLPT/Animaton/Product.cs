using IModule.FDLPT.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace IModule.FDLPT.Animaton
{
    public abstract class Product : UserControl
    {
        static Product()
        {
            //DefaultStyleKeyProperty.OverrideMetadata(typeof(Product),
            //    new FrameworkPropertyMetadata(typeof(Product)));
        }
        /// <summary>
        /// 位置
        /// </summary>
        public string Pos
        {
            get { return (string)GetValue(PosProperty); }
            set { SetValue(PosProperty, value); }
        }

        /// <summary>
        /// 位置依赖属性
        /// </summary>
        // Using a DependencyProperty as the backing store for Pos.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty PosProperty =
            DependencyProperty.Register("Pos", typeof(string), typeof(Product), new PropertyMetadata("", OnPosChangedCallBack));

        private static void OnPosChangedCallBack(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            Product product = d as Product;
            if (product != null)
            {
                // 调用实例方法，允许子类重写
                product.OnPosChanged(e);
            }
        }
        protected abstract void OnPosChanged(DependencyPropertyChangedEventArgs e);

        /// <summary>
        /// 左侧产品信息
        /// </summary>
        public ProductItem InfoL
        {
            get { return (ProductItem)GetValue(InfoLProperty); }
            set { SetValue(InfoLProperty, value); }
        }

        /// <summary>
        /// 左侧产品信息依赖属性
        /// </summary>
        // Using a DependencyProperty as the backing store for InfoL.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty InfoLProperty =
            DependencyProperty.Register("InfoL", typeof(ProductItem), typeof(Product), new PropertyMetadata(new ProductItem(), OnInfoLChangedCallBack));

        private static void OnInfoLChangedCallBack(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            Product product = d as Product;
            if (product != null)
            {
                // 调用实例方法，允许子类重写
                product.OnInfoLChanged(e);
            }
        }

        protected abstract void OnInfoLChanged(DependencyPropertyChangedEventArgs e);

        /// <summary>
        /// 右侧产品信息
        /// </summary>
        public ProductItem InfoR
        {
            get { return (ProductItem)GetValue(InfoRProperty); }
            set { SetValue(InfoRProperty, value); }
        }

        /// <summary>
        /// 右侧产品信息依赖属性
        /// </summary>
        // Using a DependencyProperty as the backing store for InfoR.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty InfoRProperty =
            DependencyProperty.Register("InfoR", typeof(ProductItem), typeof(Product), new PropertyMetadata(new ProductItem(), OnInfoRChangedCallBack));

        private static void OnInfoRChangedCallBack(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            Product product = d as Product;
            if (product != null)
            {
                // 调用实例方法，允许子类重写
                product.OnInfoRChanged(e);
            }
        }
        protected abstract void OnInfoRChanged(DependencyPropertyChangedEventArgs e);
    }
}
