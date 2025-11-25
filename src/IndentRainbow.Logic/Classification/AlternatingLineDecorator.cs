using System;
using IndentRainbow.Logic.Colors;
using IndentRainbow.Logic.Drawing;

namespace IndentRainbow.Logic.Classification
{
	public class AlternatingLineDecorator : LineDecoratorBase
	{
		public AlternatingLineDecorator(IBackgroundTextIndexDrawer drawer, IRainbowBrushGetter colorGetter, IIndentValidator validator) : base(drawer, colorGetter, validator)
		{
		}

		public override void DecorateLine(string text, int drawingStartIndex)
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
					var tabSize = validator.GetIndentBlockLength();
					var colorColumns = validator.GetIndentLevelCount(text, lastIndentLength);
					var rainbowIndex = 0;

					for (var charIndex = 0; charIndex < lastIndentLength && charIndex < text.Length;)
					{
						if (charIndex + tabSize >= text.Length || charIndex + tabSize > lastIndentLength)
						{
							// Handle single tab or remaining characters
							var remainingLength = System.Math.Min(text.Length - charIndex, lastIndentLength - charIndex);
							if (remainingLength > 0 && text[charIndex] == '\t')
							{
								drawer.DrawBackground(drawingStartIndex + charIndex, 1, colorGetter.GetColorByIndex(rainbowIndex, colorColumns));
								charIndex++;
								rainbowIndex++;
							}
							else if (remainingLength > 0)
							{
								drawer.DrawBackground(drawingStartIndex + charIndex, remainingLength, colorGetter.GetColorByIndex(rainbowIndex, colorColumns));
								charIndex += remainingLength;
								rainbowIndex++;
							}
							else
							{
								break;
							}
						}
						else
						{
							var cutout = text.Substring(charIndex, tabSize);
							var tabCutOut = text.Substring(charIndex, 1);
							if (validator.IsValidIndent(cutout))
							{
								drawer.DrawBackground(drawingStartIndex + charIndex, tabSize, colorGetter.GetColorByIndex(rainbowIndex, colorColumns));
								charIndex += tabSize;
								rainbowIndex++;
							}
							else if (validator.IsValidIndent(tabCutOut))
							{
								drawer.DrawBackground(drawingStartIndex + charIndex, 1, colorGetter.GetColorByIndex(rainbowIndex, colorColumns));
								charIndex++;
								rainbowIndex++;
							}
							else
							{
								break;
							}
						}
					}
				}
				return;
			}

			var tabSize = validator.GetIndentBlockLength();

			var rainbowIndex = 0;
			var validTabLength = GetIndentLengthIfValid(text);

			if (validTabLength < 0 && detectErrors)
			{
				drawer.DrawBackground(drawingStartIndex, -validTabLength, colorGetter.ErrorBrush);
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

			var colorColumns = validator.GetIndentLevelCount(text, validTabLength);
			for (var charIndex = 0; charIndex < validTabLength;)
			{
				if (charIndex + tabSize >= text.Length)
				{
					if (text[charIndex] != '\t')
					{
						return;
					}
					drawer.DrawBackground(drawingStartIndex + charIndex, 1, colorGetter.GetColorByIndex(rainbowIndex, colorColumns));
					charIndex++;
					rainbowIndex++;
					continue;
				}
				var cutout = text.Substring(charIndex, tabSize);
				var tabCutOut = text.Substring(charIndex, 1);
				if (validator.IsValidIndent(cutout))
				{
					drawer.DrawBackground(drawingStartIndex + charIndex, tabSize, colorGetter.GetColorByIndex(rainbowIndex, colorColumns));
					charIndex += tabSize;
					rainbowIndex++;
				}
				else if (validator.IsValidIndent(tabCutOut))
				{
					drawer.DrawBackground(drawingStartIndex + charIndex, 1, colorGetter.GetColorByIndex(rainbowIndex, colorColumns));
					charIndex++;
					rainbowIndex++;
				}
				else
				{
					break;
				}
			}
		}
	}
}
