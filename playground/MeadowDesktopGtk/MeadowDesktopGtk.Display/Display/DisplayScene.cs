using System.Drawing;
using System.IO;
using System.Reflection;
using Meadow.Foundation.Graphics;
using Meadow.Logging;
using MeadowDesktopGtk.Display.Configuration;
using MeadowDesktopGtk.Display.Extensions;
using Microsoft.Extensions.Options;

namespace MeadowDesktopGtk.Display.Display
{
    public class DisplayScene : IDisplayScene
    {
        private const bool Filled = true;
        private const bool Hollow = !Filled;
        private const bool CenterBetweenPixels = true;
        private const bool CenterDirectlyOnPixel = !CenterBetweenPixels;

        private readonly MicroGraphics _graphics;
        private readonly IOptions<SceneConfiguration> _sceneConfig;
        private readonly Logger _logger;

        private int Width => this._graphics.Width;
        private int Height => this._graphics.Height;

        public DisplayScene(
            MicroGraphics graphics,
            IOptions<SceneConfiguration> sceneConfig,
            Logger logger
        )
        {
            _graphics = graphics;
            _sceneConfig = sceneConfig;
            _logger = logger;
        }

        public void Render()
        {
            _logger.Debug("Rendering scene");
            this.FillBackground(Color.Black);
            this.DrawImage(this._sceneConfig.Value.BackgroundImagePath);
            this.DrawCircle(Color.Blue);

            this._graphics.Show();
        }

        private void DrawImage(string bitmapFilePath)
        {
            var assemblyDirPath = Path.GetDirectoryName(this.GetType().Assembly.Location);
            bitmapFilePath = Path.Join(assemblyDirPath, bitmapFilePath);
            
            _logger.Debug($"Drawing image {bitmapFilePath}");
            var image = Image.LoadFromFile(bitmapFilePath);
            this._graphics.DrawImage(0, 0, image);
        }

        private void FillBackground(Color color)
        {
            _logger.Debug($"Filling background with color {color.Name}");
            this._graphics.PenColor = color.ToMeadowColor();
            this._graphics.DrawRectangle(
                0,
                0,
                this._graphics.Width,
                this._graphics.Height,
                Filled
            );
        }

        private void DrawCircle(Color color, byte lineThicknessInPixel = 5)
        {
            _logger.Debug($"Drawing {color.Name} circle");
            this._graphics.PenColor = color.ToMeadowColor();
            this._graphics.Stroke = lineThicknessInPixel;
            this._graphics.DrawCircle(
                this.Width / 2,
                this.Height / 2,
                this.Height / 3,
                Hollow,
                CenterDirectlyOnPixel);
        }
    }
}