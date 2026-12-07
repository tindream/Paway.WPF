using HelixToolkit.Wpf;
using Paway.Helper;
using Paway.WPF;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Paway.Test
{
    /// <summary>
    /// Test3DPage.xaml 的交互逻辑
    /// <para>HelixToolkit.Wpf需要框架4.62</para>
    /// </summary>
    public partial class Test3DPage : Page
    {
        private string source = "示例几何体";

        public Test3DPage()
        {
            InitializeComponent();
            this.Loaded += (s, e) =>
            {
                if (this.model.Content == null) LoadDemoModel();
                Read();
            };
        }
        /// <summary>
        /// 默认给一个示例几何体：空场景只有网格，状态显示“模型：无”，
        /// 要先点“选择模型”选文件才看得到东西，演示页不该这样
        /// </summary>
        private void LoadDemoModel()
        {
            var blue = new MaterialGroup();
            blue.Children.Add(new DiffuseMaterial(new SolidColorBrush(Color.FromRgb(0x4A, 0x90, 0xD9))));
            blue.Children.Add(new SpecularMaterial(Brushes.White, 60));
            var orange = new MaterialGroup();
            orange.Children.Add(new DiffuseMaterial(new SolidColorBrush(Color.FromRgb(0xE8, 0x9B, 0x3C))));
            orange.Children.Add(new SpecularMaterial(Brushes.White, 60));

            var group = new Model3DGroup();
            group.Children.Add(new GeometryModel3D(CubeMesh(2), blue) { BackMaterial = blue });
            group.Children.Add(new GeometryModel3D(TetraMesh(new Point3D(1.7, 1.7, 0.7), 1.2), orange) { BackMaterial = orange });
            this.model.Content = group;
            this.source = "示例几何体（立方体+四面体）";
            this.viewport3D.ZoomExtents();
        }
        /// <summary>
        /// 立方体网格（边长 size，中心在原点），不依赖 MeshBuilder，两面都给材质
        /// </summary>
        private static MeshGeometry3D CubeMesh(double size)
        {
            var h = size / 2;
            var mesh = new MeshGeometry3D();
            foreach (var x in new[] { -h, h })
                foreach (var y in new[] { -h, h })
                    foreach (var z in new[] { -h, h })
                        mesh.Positions.Add(new Point3D(x, y, z));
            //索引按 (x,y,z) 的二进制顺序：0(-,-,-) 1(-,-,+) 2(-,+,-) 3(-,+,+) 4(+,-,-) 5(+,-,+) 6(+,+,-) 7(+,+,+)
            foreach (var index in new[] { 0, 2, 3, 0, 3, 1, 4, 5, 7, 4, 7, 6, 0, 1, 5, 0, 5, 4, 2, 6, 7, 2, 7, 3, 0, 4, 6, 0, 6, 2, 1, 3, 7, 1, 7, 5 })
                mesh.TriangleIndices.Add(index);
            return mesh;
        }
        /// <summary>
        /// 正四面体网格
        /// </summary>
        private static MeshGeometry3D TetraMesh(Point3D center, double size)
        {
            var r = size * 0.5;
            var mesh = new MeshGeometry3D();
            mesh.Positions.Add(new Point3D(center.X, center.Y + r, center.Z));
            mesh.Positions.Add(new Point3D(center.X - r, center.Y - r * 0.5, center.Z + r * 0.8));
            mesh.Positions.Add(new Point3D(center.X + r, center.Y - r * 0.5, center.Z + r * 0.8));
            mesh.Positions.Add(new Point3D(center.X, center.Y - r * 0.5, center.Z - r));
            foreach (var index in new[] { 0, 1, 2, 0, 2, 3, 0, 3, 1, 1, 3, 2 })
                mesh.TriangleIndices.Add(index);
            return mesh;
        }
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            ////导入mtl，obj 和纹理图片
            //var objFile = @"F:\IronMan.obj";
            //if (File.Exists(objFile))
            //{
            //    Model3DGroup model1 = new ObjReader().Read(objFile);
            //    model.Content = model1;
            //}

            ////导入3ds格式模型
            //Model3DGroup model2 = new ModelImporter().Load(@"C:\Users\Administrator\Desktop\test\file.3ds");
            //model.Content = model2;

            //Messenger.Default.Send(new MainLoadMessage() { });
        }
        private void ModelUIElement3D_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            ModelUIElement3D mui3d = sender as ModelUIElement3D;
            var model = mui3d.Model as GeometryModel3D;
            (model.Material as DiffuseMaterial).Brush = Brushes.Orange;
        }
        private void ButtonEXT_Click(object sender, RoutedEventArgs e)
        {
            if (PMethod.OpenFile(out string file, "选择模型文件", "模型文件|*.3ds;*.obj;*.stl;*.lwo;*.off;*.ply"))
            {
                Model3DGroup model2 = new ModelImporter().Load(file);
                model.Content = model2;
                viewport3D.ZoomExtents();
                this.source = System.IO.Path.GetFileName(file);
                Read();
            }
        }

        private void ZoomExtents_Click(object sender, RoutedEventArgs e)
        {
            viewport3D.ZoomExtents();
            this.stateText.Text = "已缩放至模型";
        }
        private void ResetCamera_Click(object sender, RoutedEventArgs e)
        {
            viewport3D.ResetCamera();
            this.stateText.Text = "已恢复默认视角";
        }
        private void FrameRate_Click(object sender, RoutedEventArgs e)
        {
            viewport3D.ShowFrameRate = !viewport3D.ShowFrameRate;
            this.frameBtn.Content = "帧率：" + (viewport3D.ShowFrameRate ? "开" : "关");
        }
        private void TriangleCount_Click(object sender, RoutedEventArgs e)
        {
            viewport3D.ShowTriangleCountInfo = !viewport3D.ShowTriangleCountInfo;
            this.triangleBtn.Content = "面数：" + (viewport3D.ShowTriangleCountInfo ? "开" : "关");
        }
        private void Orthographic_Click(object sender, RoutedEventArgs e)
        {
            viewport3D.Orthographic = !viewport3D.Orthographic;
            this.orthoBtn.Content = "正交投影：" + (viewport3D.Orthographic ? "开" : "关");
        }
        private void Read_Click(object sender, RoutedEventArgs e)
        {
            Read();
        }
        private void Read()
        {
            var bounds = this.model.Content?.Bounds ?? Rect3D.Empty;
            var size = this.model.Content == null
                ? "-"
                : bounds.SizeX.ToString("0.##") + "×" + bounds.SizeY.ToString("0.##") + "×" + bounds.SizeZ.ToString("0.##");
            var count = 0;
            var triangles = 0;
            if (this.model.Content != null) CountTriangles(this.model.Content, ref count, ref triangles);
            this.stateText.Text = "模型：" + (this.model.Content == null ? "无" : this.source + "（" + count + " 网格 / " + triangles + " 面）") +
                                  "　包围盒：" + size +
                                  "　相机：" + (this.viewport3D.Camera == null ? "无" : this.viewport3D.Camera.GetType().Name) +
                                  "　正交：" + (this.viewport3D.Orthographic ? "是" : "否");
        }
        /// <summary>
        /// 一个模型文件里通常是 Model3DGroup 套 Model3DGroup，
        /// 只取 Children.Count 会把“1 个组”当成“1 个网格”，面数也是错的
        /// </summary>
        private void CountTriangles(Model3D model, ref int count, ref int triangles)
        {
            if (model is Model3DGroup group)
            {
                foreach (var child in group.Children) CountTriangles(child, ref count, ref triangles);
            }
            else if (model is GeometryModel3D geometry)
            {
                count++;
                if (geometry.Geometry is MeshGeometry3D mesh) triangles += mesh.TriangleIndices.Count / 3;
            }
        }
    }
}
