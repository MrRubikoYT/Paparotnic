using System;
using System.Drawing;
using System.Windows.Forms;

namespace Paparotnic
{
    public partial class Form1 : Form
    {
        #region Fields

        private const float MinX = -6;
        private const float MaxX = 6;
        private const float MinY = 0.1f;
        private const float MaxY = 10;
        private const int PointNumber = 200000;
        private float[] _probability = new float[4] { 0.01f, 0.06f, 0.08f, 0.85f };

        private float[,] _funcCoef = new float[4, 6]
        {
            {0, 0, 0, 0.16f, 0, 0},
            {-0.15f, 0.28f, 0.26f, 0.24f, 0, 0.44f},
            {0.2f, -0.26f, 0.23f, 0.22f, 0, 1.6f},
            {0.85f, 0.04f, -0.04f, 0.85f, 0, 1.6f}
        };

        private int _width;
        private int _height;
        private Bitmap _fern;
        private Graphics _graph;

        #endregion

        #region Initialization

        public Form1()
        {
            InitializeComponent(); 

            _width = (int)(FernPictureBox.Width / (MaxX - MinX));
            _height = (int)(FernPictureBox.Height / (MaxY - MinY));
            _fern = new Bitmap(FernPictureBox.Width, FernPictureBox.Height);
            _graph = Graphics.FromImage(_fern);
            _graph.Clear(Color.Black);

            DrawFern();
        }

        #endregion

        #region Draw Method

        private void DrawFern()
        {
            Random rnd = new Random();
            float xtemp = 0, ytemp = 0;

            for (int i = 0; i < PointNumber; i++)
            {
                double num = rnd.NextDouble();
                int func_num = 0;

                // Определение функции для вычисления следующей точки
                for (int j = 0; j < _probability.Length; j++)
                {
                    num -= _probability[j];
                    if (num <= 0)
                    {
                        func_num = j;
                        break;
                    }
                }

                // Вычисляем координаты
                float x = _funcCoef[func_num, 0] * xtemp + _funcCoef[func_num, 1] * ytemp + _funcCoef[func_num, 4];
                float y = _funcCoef[func_num, 2] * xtemp + _funcCoef[func_num, 3] * ytemp + _funcCoef[func_num, 5];

                xtemp = x;
                ytemp = y;

                // Преобразуем координаты в пиксели
                int pixelX = (int)(xtemp * _width + FernPictureBox.Width / 2);
                int pixelY = (int)(ytemp * _height);

                // Проверяем границы перед установкой пикселя
                if (pixelX >= 0 && pixelX < _fern.Width && pixelY >= 0 && pixelY < _fern.Height)
                {
                    _fern.SetPixel(pixelX, pixelY, Color.LawnGreen);
                }
            }

            FernPictureBox.BackgroundImage = _fern;
        }
        #endregion
    }
}
