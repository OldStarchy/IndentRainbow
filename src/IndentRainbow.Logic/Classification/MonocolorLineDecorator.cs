using System;
using IndentRainbow.Logic.Colors;
using IndentRainbow.Logic.Drawing;

namespace IndentRainbow.Logic.Classification
{
    public class MonocolorLineDecorator : LineDecoratorBase
    {
        public MonocolorLineDecorator(IBackgroundTextIndexDrawer drawer, IRainbowBrushGetter colorGetter, IIndentValidator validator) : base(drawer, colorGetter, validator)
        {
        }

        public override void DecorateLine(string text, int drawStartIndex)
        {
            if (string.IsNullOrEmpty(text))
            {
                return;
            }

			// Check if the line is empty or whitespace-only
			if (IsEmptyOrWhitespace(text))
			{
				// Use the last valid indentation length to colorize this line
				var lastIndentLength = GetLastValidIndentLength();
				if (lastIndentLength > 0)
				{
					var indentationCount = validator.GetIndentLevelCount(text, lastIndentLength);
					var actualLength = System.Math.Min(text.Length, lastIndentLength);
					drawer.DrawBackground(drawStartIndex, actualLength, colorGetter.GetColorByIndex(indentationCount - 1, -1));
				}
				return;
			}

            var validTabLength = GetIndentLengthIfValid(text);

            if (validTabLength == 0)
            {
                return;
            }
            if (validTabLength < 0 && detectErrors)
            {
                drawer.DrawBackground(drawStartIndex, -validTabLength, colorGetter.ErrorBrush);
                return;
            }
            if (!detectErrors && validTabLength < 0)
            {
                validTabLength = -validTabLength;
            }

			// Store this valid indentation for future empty/whitespace lines
			if (validTabLength > 0)
			{
				UpdateLastValidIndentLength(validTabLength);
			}

			var indentationCount = validator.GetIndentLevelCount(text, validTabLength);
            drawer.DrawBackground(drawStartIndex, validTabLength, colorGetter.GetColorByIndex(indentationCount - 1, -1));
        }
    }
}
