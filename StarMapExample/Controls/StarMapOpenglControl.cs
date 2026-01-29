using Avalonia;
using Avalonia.Input;
using Avalonia.OpenGL;
using Avalonia.OpenGL.Controls;
using Avalonia.Rendering;
using Avalonia.Threading;
using StarMapExample.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks.Dataflow;
using System.Timers;

namespace StarMapExample.Controls
{
    public class StarMapOpenglControl : OpenGlControlBase, ICustomHitTest
    {
        private bool _sceneInitialized = false;
        private bool _isMouseDown = false;
        private Point _currentMousePos;
        private DateTime _firstDate;
        private bool _hasFirstDate = false;
        private readonly AutoResetEvent _actionLock = new(true);
        private readonly List<Action> _pendingActions = new();
        private DispatcherTimer _timer; // timer for utc/time update

        private int _pixelWidth;
        private int _pixelHeight;
        private double _dpiScale = 1.0;

        protected override void OnOpenGlInit(GlInterface gl)
        {
            base.OnOpenGlInit(gl);
            _dpiScale = VisualRoot?.RenderScaling ?? 1.0;
            StartUpdateTimer();
        }

        protected override void OnOpenGlDeinit(GlInterface gl)
        {
            _timer?.Stop();
            base.OnOpenGlDeinit(gl);
        }

        protected override void OnOpenGlRender(GlInterface gl, int fb)
        {
            RequestNextFrameRendering();

            var size = Bounds.Size;
            int targetWidth = Math.Max(1, (int)size.Width);
            int targetHeight = Math.Max(1, (int)size.Height);
            if (targetWidth != _pixelWidth || targetHeight != _pixelHeight)
            {
                _pixelWidth = targetWidth;
                _pixelHeight = targetHeight;
            }

            if (!_sceneInitialized && _pixelWidth > 0 && _pixelHeight > 0)
            {
                InitScene();
                _sceneInitialized = true;
            }
            if (!_sceneInitialized) return;

            if (_isMouseDown)
            {
                Ste.OnMouse(0, 1, _currentMousePos.X, _currentMousePos.Y, 1);
            }

            _actionLock.WaitOne();
            try
            {
                foreach (var act in _pendingActions) act();
                _pendingActions.Clear();
            }
            finally { _actionLock.Set(); }

            Ste.Render(_pixelWidth, _pixelHeight, _dpiScale);
        }

        private void StartUpdateTimer()
        {
            _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(50) };
            _timer.Tick += (_, _) =>
            {
                QueueAction(() =>
                {
                    if (!_hasFirstDate)
                    {
                        _hasFirstDate = true;
                        _firstDate = DateTime.UtcNow;
                    }
                    DateTime dateTime = _firstDate + (DateTime.UtcNow - _firstDate);
                    double mjd = dateTime.ToModifyJulianDate();
                    Ste.SetMoudulePropertyDouble("observer", "utc", mjd);
                });
            };
            _timer.Start();
        }

        private void InitScene()
        {
            string skyDataPath = SkyDataInitializer.SkyDataPath;
            if (!skyDataPath.EndsWith(Path.DirectorySeparatorChar) && !skyDataPath.EndsWith("/"))
            {
                skyDataPath += Path.DirectorySeparatorChar;
            }

            Ste.InitScene(_pixelWidth, _pixelHeight, skyDataPath, _dpiScale);
        }

        private void QueueAction(Action action)
        {
            _actionLock.WaitOne();
            try { _pendingActions.Add(action); }
            finally { _actionLock.Set(); }
        }

        protected override void OnPointerPressed(PointerPressedEventArgs e)
        {
            base.OnPointerPressed(e);
            var p = e.GetPosition(this);
            _currentMousePos = p;
            _isMouseDown = true;
            QueueAction(() => Ste.OnMouse(0, 0, p.X, p.Y, 1));
            e.Handled = true;
        }

        protected override void OnPointerMoved(PointerEventArgs e)
        {
            base.OnPointerMoved(e);
            if (_isMouseDown)
                _currentMousePos = e.GetPosition(this);
        }

        protected override void OnPointerReleased(PointerReleasedEventArgs e)
        {
            base.OnPointerReleased(e);
            var p = e.GetPosition(this);
            _currentMousePos = p;
            QueueAction(() => Ste.OnMouse(0, 0, p.X, p.Y, 1));
            _isMouseDown = false;
            e.Handled = true;
        }

        protected override void OnPointerExited(PointerEventArgs e)
        {
            base.OnPointerExited(e);
            _isMouseDown = false;
        }

        protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
        {
            base.OnPointerWheelChanged(e);
            var p = e.GetPosition(this);
            double delta = e.Delta.Y;
            QueueAction(() => Ste.OnZoom(Math.Pow(1.05, delta * 2), p.X, p.Y));
            e.Handled = true;
        }

        public bool HitTest(Point point)
        {
            return point.X >= 0 && point.Y >= 0 && point.X <= Bounds.Width && point.Y <= Bounds.Height;
        }
    }
}
