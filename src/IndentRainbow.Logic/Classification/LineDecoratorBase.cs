using IndentRainbow.Logic.Colors;
using IndentRainbow.Logic.Drawing;

namespace IndentRainbow.Logic.Classification
{
	public abstract class LineDecoratorBase : ILineDecorator
    {

        internal readonly IBackgroundTextIndexDrawer drawer;
        internal readonly IRainbowBrushGetter colorGetter;
        internal readonly IIndentValidator validator;
        // To make testing easier, we use a setter for this.
#pragma warning disable CA1051 // Do not declare visible instance fields
        public bool detectErrors = true;
#pragma warning restore CA1051 // Do not declare visible instance fields

		/// <summary>
		/// Stores the last valid indentation length from a non-empty/whitespace line
		/// </summary>
		private int lastValidIndentLength = 0;

        public LineDecoratorBase(IBackgroundTextIndexDrawer drawer, IRainbowBrushGetter colorGetter, IIndentValidator validator)
        {
            this.drawer = drawer;
            this.colorGetter = colorGetter;
            this.validator = validator;
        }

        public abstract void DecorateLine(string text, int drawStartIndex);

		/// <summary>
		/// Resets the stored indentation state
		/// </summary>
		public void ResetState()
		{
			lastValidIndentLength = 0;
		}

		/// <summary>
		/// Checks if a line is empty or contains only whitespace
		/// </summary>
		/// <param name="text">The text to check</param>
		/// <returns>True if the line is empty or only whitespace, false otherwise</returns>
		protected bool IsEmptyOrWhitespace(string text)
		{
			if (string.IsNullOrEmpty(text))
			{
				return true;
			}
			for (int i = 0; i < text.Length; i++)
			{
				if (text[i] != ' ' && text[i] != '\t')
				{
					return false;
				}
			}
			return true;
		}

		/// <summary>
		/// Stores the valid indentation length for non-empty lines
		/// </summary>
		/// <param name="indentLength">The indentation length to store</param>
		protected void UpdateLastValidIndentLength(int indentLength)
		{
			lastValidIndentLength = indentLength;
		}

		/// <summary>
		/// Gets the last valid indentation length from a non-empty line
		/// </summary>
		/// <returns>The last valid indentation length</returns>
		protected int GetLastValidIndentLength()
		{
			return lastValidIndentLength;
		}

		/// <summary>
		/// Calculates the length of the indentation block.
		/// Returns the value positive if indentation is valid, otherwise returns the value as negative number
		/// For example the text "    text" (4 spaces) would return 4 for indent length 4,
		/// but the text "     text" (5 spaces) returns -5 for indent length 4.
		/// </summary>
		/// <remarks>
		/// For performance reasons, instead of returning a Tuple containing a boolean and an integer,
		/// the method returns just one integer.
		/// </remarks>
		/// <param name="text">Text containing the line to be analyzed</param>
		/// <param name="start">Start of the line</param>
		/// <param name="end">End of the line</param>
		/// <returns>The length of the valid indent block if the indentation is valid,
		/// otherwise the valid indent length times -1</returns>
		protected int GetIndentLengthIfValid(string text)
        {
            var tabSize = validator.GetIndentBlockLength();
            var validTabLength = 0;
            var charIndex = 0;
            for (; charIndex < text.Length - tabSize + 1; charIndex += tabSize)
            {
                var cutOut = text.Substring(charIndex, tabSize);
                var tabCutOut = text.Substring(charIndex, 1);
                if (validator.IsValidIndent(cutOut))
                {
                    validTabLength += tabSize;
                }
                else if (validator.IsValidIndent(tabCutOut))
                {
                    charIndex -= (tabSize - 1);
                    validTabLength += 1;
                }
                else
                {
                    if (validator.IsIncompleteIndent(cutOut))
                    {
                        var index = 0;
                        while (index < cutOut.Length && (cutOut[index] == ' ' || cutOut[index] == '\t'))
                        {
                            index++;
                            validTabLength++;
                        }
                        validTabLength *= -1;
                    }
                    break;
                }
            }
            if (text.Length - charIndex < tabSize)
            {
                //Checking if the last rest of the text is a valid indent
                var cutOut = text.Substring(charIndex, text.Length - charIndex);
                var index = 0;
                while (index < cutOut.Length && (cutOut[index] == ' ' || cutOut[index] == '\t'))
                {
                    index++;
                    validTabLength++;
                }
                if (validator.IsIncompleteIndent(cutOut))
                {
                    validTabLength *= -1;
                }
            }

            return validTabLength;
        }
    }
}
