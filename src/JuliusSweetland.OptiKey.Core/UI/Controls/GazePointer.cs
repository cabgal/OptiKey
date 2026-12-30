// Copyright (c) 2022 OPTIKEY LTD (UK company number 11854839) - All Rights Reserved
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace JuliusSweetland.OptiKey.UI.Controls
{
    public class GazePointer : Canvas
    {
        private readonly Ellipse pointerDot;

        public GazePointer()
        {
            IsHitTestVisible = false;

            // Create a small dot
            pointerDot = new Ellipse
            {
                Width = 8,
                Height = 8,
                Fill = new SolidColorBrush(Color.FromArgb(180, 255, 100, 100)), // Semi-transparent red
                Stroke = new SolidColorBrush(Color.FromArgb(100, 255, 255, 255)), // Semi-transparent white border
                StrokeThickness = 1
            };

            Children.Add(pointerDot);
        }

        #region CurrentPosition Dependency Property

        public static readonly DependencyProperty CurrentPositionProperty =
            DependencyProperty.Register("CurrentPosition", typeof(Point), typeof(GazePointer),
                new FrameworkPropertyMetadata(default(Point), FrameworkPropertyMetadataOptions.AffectsRender, OnCurrentPositionChanged));

        public Point CurrentPosition
        {
            get { return (Point)GetValue(CurrentPositionProperty); }
            set { SetValue(CurrentPositionProperty, value); }
        }

        private static void OnCurrentPositionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (GazePointer)d;
            var newPosition = (Point)e.NewValue;
            control.UpdatePointerPosition(newPosition);
        }

        #endregion

        private void UpdatePointerPosition(Point screenPosition)
        {
            // Convert screen coordinates to canvas coordinates
            var canvasPoint = PointFromScreen(screenPosition);

            // Position the dot centered on the gaze point
            SetLeft(pointerDot, canvasPoint.X - pointerDot.Width / 2);
            SetTop(pointerDot, canvasPoint.Y - pointerDot.Height / 2);

            // Show the dot if we have valid coordinates
            pointerDot.Visibility = (canvasPoint.X >= 0 && canvasPoint.Y >= 0) 
                ? Visibility.Visible 
                : Visibility.Collapsed;
        }
    }
}
