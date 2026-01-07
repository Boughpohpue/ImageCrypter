using ImageCrypter.Core.Interfaces;
using ImageCrypter.Core.Models;
using ImageCrypter.Core.Models.Extensions;
using System.Drawing;

namespace ImageCrypter.Core.Services
{
    public class ColorHelperService : IColorHelperService
    {
        private readonly IRandomService _randomService;

        public ColorHelperService(IRandomService randomService)
        {
            _randomService = randomService;
        }

        public Color EncodeNumberToColor(Color c, int number, int approx = 9)
        {
            var channelConfig = GetChannelConfig(c, number);

            if (channelConfig != ColorChannelConfig.None)
            {
                return Color.FromArgb(channelConfig.GetAlphaValue(), c.R, c.G, c.B);
            }

            return GetEncodedNumberColorApprox(c, number, approx);
        }

        public int DecodeNumberFromColor(Color c)
        {
            var channelConfig = c.GetChannelConfig();
            switch (channelConfig)
            {
                case ColorChannelConfig.R:
                    return c.R;

                case ColorChannelConfig.G:
                    return c.G;

                case ColorChannelConfig.B:
                    return c.B;

                case ColorChannelConfig.RG:
                    return c.R + c.G;

                case ColorChannelConfig.RB:
                    return c.R + c.B;

                case ColorChannelConfig.GB:
                    return c.G + c.B;

                case ColorChannelConfig.RGB:
                    return c.R + c.G + c.B;

                case ColorChannelConfig.RSubG:
                    return c.R - c.G;

                case ColorChannelConfig.RSubB:
                    return c.R - c.B;

                case ColorChannelConfig.RSubGB:
                    return c.R - c.G - c.B;

                case ColorChannelConfig.GSubR:
                    return c.G - c.R;

                case ColorChannelConfig.GSubB:
                    return c.G - c.B;

                case ColorChannelConfig.GSubRB:
                    return c.G - c.R - c.B;

                case ColorChannelConfig.BSubR:
                    return c.B - c.R;

                case ColorChannelConfig.BSubG:
                    return c.B - c.G;

                case ColorChannelConfig.BSubRG:
                    return c.B - c.R - c.G;

                case ColorChannelConfig.RGSubB:
                    return c.R + c.G - c.B;

                case ColorChannelConfig.RBSubG:
                    return c.R + c.B - c.G;

                case ColorChannelConfig.GBSubR:
                    return c.G + c.B - c.R;

                case ColorChannelConfig.None:
                default:
                    return -1;
            }
        }

        public Color GenerateRandomColor(int number)
        {
            if (number < 0 || number > 255 * 3)
            {
                throw new ArgumentOutOfRangeException(nameof(number));
            }

            if (number == 0)
            {
                return Color.FromArgb(ColorChannelConfig.RGB.GetAlphaValue(), 0, 0, 0);
            }

            var r = 0;
            var g = 0;
            var b = 0;

            var toGo = number;
            while (toGo > 0)
            {
                var rnd = _randomService.Next(1, toGo > 255 - r ? 255 - r : toGo);
                if (r + rnd < 255)
                {
                    r += rnd;
                    toGo -= rnd;
                }

                if (toGo == 0) break;

                rnd = _randomService.Next(1, toGo > 255 - g ? 255 - g : toGo);
                if (g + rnd < 255)
                {
                    g += rnd;
                    toGo -= rnd;
                }

                if (toGo == 0) break;

                rnd = _randomService.Next(1, toGo > 255 - b ? 255 - b : toGo);
                if (b + rnd < 255)
                {
                    b += rnd;
                    toGo -= rnd;
                }
            }

            return Color.FromArgb(
                GetChannelConfig(r, g, b, number).GetAlphaValue(), 
                r, g, b);
        }

        public ColorChannelConfig GetChannelConfig(Color c, int number)
        {
            return GetChannelConfig(c.R, c.G, c.B, number);
        }

        public ColorChannelConfig GetChannelConfig(int r, int g, int b, int number)
        {
            if (r == number)
            {
                return ColorChannelConfig.R;
            }
            else if (g == number)
            {
                return ColorChannelConfig.G;
            }
            else if (b == number)
            {
                return ColorChannelConfig.B;
            }
            else if (r + g == number)
            {
                return ColorChannelConfig.RG;
            }
            else if (r + b == number)
            {
                return ColorChannelConfig.RB;
            }
            else if (g + b == number)
            {
                return ColorChannelConfig.GB;
            }
            else if (r + g + b == number)
            {
                return ColorChannelConfig.RGB;
            }
            else if (r - g == number)
            {
                return ColorChannelConfig.RSubG;
            }
            else if (r - b == number)
            {
                return ColorChannelConfig.RSubB;
            }
            else if (r - g - b == number)
            {
                return ColorChannelConfig.RSubGB;
            }
            else if (g - r == number)
            {
                return ColorChannelConfig.GSubR;
            }
            else if (g - b == number)
            {
                return ColorChannelConfig.GSubB;
            }
            else if (g - r - b == number)
            {
                return ColorChannelConfig.GSubRB;
            }
            else if (b - r == number)
            {
                return ColorChannelConfig.BSubR;
            }
            else if (b - g == number)
            {
                return ColorChannelConfig.BSubG;
            }
            else if (b - r - g == number)
            {
                return ColorChannelConfig.BSubRG;
            }
            else if (r + g - b == number)
            {
                return ColorChannelConfig.RGSubB;
            }
            else if (r + b - g == number)
            {
                return ColorChannelConfig.RBSubG;
            }
            else if (g + b - r == number)
            {
                return ColorChannelConfig.GBSubR;
            }

            return ColorChannelConfig.None;
        }

        private Color GetEncodedNumberColorApprox(Color c, int number, int approx)
        {
            var alpha = ColorChannelConfig.None;

            var r = (int)c.R;
            var g = (int)c.G;
            var b = (int)c.B;
            var rg = r + g;
            var rb = r + b;
            var gb = g + b;
            var rsg = r - g;
            var rsb = r - b;
            var rsgb = r - gb;
            var gsr = g - r;
            var gsb = g - b;
            var gsrb = g - rb;
            var bsr = b - r;
            var bsg = b - g;
            var bsrg = b - rg;
            var rgsb = rg - b;
            var rbsg = rb - g;
            var gbsr = gb - r;
            var rgb = r + g + b;

            // R
            if (number > 0 && number >= r - approx && number <= r + approx && number <= 255)
            {
                r = number;
                alpha = ColorChannelConfig.R;
            }

            // G
            else if (number > 0 && number >= g - approx && number <= g + approx && number <= 255)
            {
                g = number;
                alpha = ColorChannelConfig.G;
            }

            // B
            else if (number > 0 && number >= b - approx && number <= b + approx && number <= 255)
            {
                b = number;
                alpha = ColorChannelConfig.B;
            }

            // RG
            else if (number > 255 && number >= rg - approx && number <= rg + approx && number <= 255 * 2)
            {
                var step = rg > number ? -1 : 1;
                while (r + g != number)
                {
                    if (r + step >= 0 && r + step <= 255)
                        r += step;

                    if (r + g == number) break;

                    if (g + step >= 0 && g + step <= 255)
                        g += step;
                }
                alpha = ColorChannelConfig.RG;
            }

            // RB
            else if (number > 255 && number >= rb - approx && number <= rb + approx && number <= 255 * 2)
            {
                var step = rb > number ? -1 : 1;
                while (r + b != number)
                {
                    if (r + step >= 0 && r + step <= 255)
                        r += step;

                    if (r + b == number) break;

                    if (b + step >= 0 && b + step <= 255)
                        b += step;
                }
                alpha = ColorChannelConfig.RB;
            }

            // GB
            else if (number > 255 && number >= gb - approx && number <= gb + approx && number <= 255 * 2)
            {
                var step = gb > number ? -1 : 1;
                while (g + b != number)
                {
                    if (g + step >= 0 && g + step <= 255)
                        g += step;

                    if (g + b == number) break;

                    if (b + step >= 0 && b + step <= 255)
                        b += step;
                }
                alpha = ColorChannelConfig.GB;
            }

            // RSG
            else if (number > 0 && number >= rsg - approx && number <= rsg + approx && number <= 255 * 2)
            {
                var prefixStep = rsg > number ? -1 : 1;
                var sufixStep = prefixStep * -1;
                while (r - g != number)
                {
                    if (r + prefixStep >= 0 && r + prefixStep <= 255)
                        r += prefixStep;

                    if (r - g == number) break;

                    if (g + sufixStep >= 0 && g + sufixStep <= 255)
                        g += sufixStep;
                }
                alpha = ColorChannelConfig.RSubG;
            }

            // RSB
            else if (number > 0 && number >= rsb - approx && number <= rsb + approx && number <= 255 * 2)
            {
                var prefixStep = rsb > number ? -1 : 1;
                var sufixStep = prefixStep * -1;
                while (r - b != number)
                {
                    if (r + prefixStep >= 0 && r + prefixStep <= 255)
                        r += prefixStep;

                    if (r - b == number) break;

                    if (b + sufixStep >= 0 && b + sufixStep <= 255)
                        b += sufixStep;
                }
                alpha = ColorChannelConfig.RSubB;
            }

            // GSR
            else if (number > 0 && number >= gsr - approx && number <= gsr + approx && number <= 255 * 2)
            {
                var prefixStep = gsr > number ? -1 : 1;
                var sufixStep = prefixStep * -1;
                while (g - r != number)
                {
                    if (g + prefixStep >= 0 && g + prefixStep <= 255)
                        g += prefixStep;

                    if (g - r == number) break;

                    if (r + sufixStep >= 0 && r + sufixStep <= 255)
                        r += sufixStep;
                }
                alpha = ColorChannelConfig.GSubR;
            }

            // GSB
            else if (number > 0 && number >= gsb - approx && number <= gsb + approx && number <= 255 * 2)
            {
                var prefixStep = gsb > number ? -1 : 1;
                var sufixStep = prefixStep * -1;
                while (g - b != number)
                {
                    if (g + prefixStep >= 0 && g + prefixStep <= 255)
                        g += prefixStep;

                    if (g - b == number) break;

                    if (b + sufixStep >= 0 && b + sufixStep <= 255)
                        b += sufixStep;
                }
                alpha = ColorChannelConfig.GSubB;
            }

            // BSR
            else if (number > 0 && number >= bsr - approx && number <= bsr + approx && number <= 255 * 2)
            {
                var prefixStep = bsr > number ? -1 : 1;
                var sufixStep = prefixStep * -1;
                while (b - r != number)
                {
                    if (b + prefixStep >= 0 && b + prefixStep <= 255)
                        b += prefixStep;

                    if (b - r == number) break;

                    if (r + sufixStep >= 0 && r + sufixStep <= 255)
                        r += sufixStep;
                }
                alpha = ColorChannelConfig.BSubR;
            }

            // BSG
            else if (number > 0 && number >= bsg - approx && number <= bsg + approx && number <= 255 * 2)
            {
                var prefixStep = bsg > number ? -1 : 1;
                var sufixStep = prefixStep * -1;
                while (b - g != number)
                {
                    if (b + prefixStep >= 0 && b + prefixStep <= 255)
                        b += prefixStep;

                    if (b - g == number) break;

                    if (g + sufixStep >= 0 && g + sufixStep <= 255)
                        g += sufixStep;
                }
                alpha = ColorChannelConfig.BSubG;
            }

            // RSGB
            else if (number > 0 && number >= rsgb - approx && number <= rsgb + approx && number <= 255 * 2)
            {
                var prefixStep = rsgb > number ? -1 : 1;
                var sufixStep = prefixStep * -1;
                while (r - g - b != number)
                {
                    if (r + prefixStep >= 0 && r + prefixStep <= 255)
                        r += prefixStep;

                    if (r - g - b == number) break;

                    if (g + sufixStep >= 0 && g + sufixStep <= 255)
                        g += sufixStep;

                    if (r - g - b == number) break;

                    if (b + sufixStep >= 0 && b + sufixStep <= 255)
                        b += sufixStep;
                }
                alpha = ColorChannelConfig.RSubGB;
            }

            // RGSB
            else if (number > 0 && number >= rgsb - approx && number <= rgsb + approx && number <= 255 * 2)
            {
                var prefixStep = rgsb > number ? -1 : 1;
                var sufixStep = prefixStep * -1;
                while (r + g - b != number)
                {
                    if (r + prefixStep >= 0 && r + prefixStep <= 255)
                        r += prefixStep;

                    if (r + g - b == number) break;

                    if (g + prefixStep >= 0 && g + prefixStep <= 255)
                        g += prefixStep;

                    if (r + g - b == number) break;

                    if (b + sufixStep >= 0 && b + sufixStep <= 255)
                        b += sufixStep;
                }
                alpha = ColorChannelConfig.RGSubB;
            }

            // RBSG
            else if (number > 0 && number >= rbsg - approx && number <= rbsg + approx && number <= 255 * 2)
            {
                var prefixStep = rbsg > number ? -1 : 1;
                var sufixStep = prefixStep * -1;
                while (r + b - g != number)
                {
                    if (r + prefixStep >= 0 && r + prefixStep <= 255)
                        r += prefixStep;

                    if (r + b - g == number) break;

                    if (g + sufixStep >= 0 && g + sufixStep <= 255)
                        g += sufixStep;

                    if (r + b - g == number) break;

                    if (b + prefixStep >= 0 && b + prefixStep <= 255)
                        b += prefixStep;
                }
                alpha = ColorChannelConfig.RGSubB;
            }

            // GSRB
            else if (number > 0 && number >= gsrb - approx && number <= gsrb + approx && number <= 255 * 2)
            {
                var prefixStep = gsrb > number ? -1 : 1;
                var sufixStep = prefixStep * -1;
                while (g - r - b != number)
                {
                    if (g + prefixStep >= 0 && g + prefixStep <= 255)
                        g += prefixStep;

                    if (g - r - b == number) break;

                    if (r + sufixStep >= 0 && r + sufixStep <= 255)
                        r += sufixStep;

                    if (g - r - b == number) break;

                    if (b + sufixStep >= 0 && b + sufixStep <= 255)
                        b += sufixStep;
                }
                alpha = ColorChannelConfig.GSubRB;
            }

            // GBSR
            else if (number > 0 && number >= gbsr - approx && number <= gbsr + approx && number <= 255 * 2)
            {
                var prefixStep = gbsr > number ? -1 : 1;
                var sufixStep = prefixStep * -1;
                while (g + b - r != number)
                {
                    if (g + prefixStep >= 0 && g + prefixStep <= 255)
                        g += prefixStep;

                    if (g + b - r == number) break;

                    if (b + prefixStep >= 0 && b + prefixStep <= 255)
                        b += prefixStep;

                    if (g + b - r == number) break;

                    if (r + sufixStep >= 0 && r + sufixStep <= 255)
                        r += sufixStep;
                }
                alpha = ColorChannelConfig.RGSubB;
            }

            // BSRG
            else if (number > 0 && number >= bsrg - approx && number <= bsrg + approx && number <= 255 * 2)
            {
                var prefixStep = bsrg > number ? -1 : 1;
                var sufixStep = prefixStep * -1;
                while (b - r - g != number)
                {
                    if (b + prefixStep >= 0 && b + prefixStep <= 255)
                        b += prefixStep;

                    if (b - r - g == number) break;

                    if (r + sufixStep >= 0 && r + sufixStep <= 255)
                        r += sufixStep;

                    if (b - r - g == number) break;

                    if (g + sufixStep >= 0 && g + sufixStep <= 255)
                        g += sufixStep;
                }
                alpha = ColorChannelConfig.GSubRB;
            }

            // RGB
            else if (number > 255 && number >= rgb - approx && number <= rgb + approx && number <= 255 * 3)
            {
                var step = rgb > number ? -1 : 1;
                while (r + g + b != number)
                {
                    if (r + step >= 0 && r + step <= 255)
                        r += step;

                    if (r + g + b == number) break;

                    if (g + step >= 0 && g + step <= 255)
                        g += step;

                    if (r + g + b == number) break;

                    if (b + step >= 0 && b + step <= 255)
                        b += step;
                }
                alpha = ColorChannelConfig.RGB;
            }

            return Color.FromArgb(alpha.GetAlphaValue(), r, g, b);
        }
    }
}
