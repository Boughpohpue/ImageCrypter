namespace ImageCrypter.Core.Models.Extensions
{
    public static class ExceptionExtensions
    {
        public static string GetBasicInfoString(this Exception ex, string caption)
        {
            var retval = caption;

            if (ex != null)
            {
                retval += Environment.NewLine;
                retval += Environment.NewLine;
                retval += GetBasicInfoString(ex);
            }

            return retval;
        }

        private static string GetBasicInfoString(this Exception ex, int level = 0)
        {
            var retval = string.Empty;

            if (ex != null)
            {
                retval += string.Join("", Enumerable.Repeat(" ", level));
                retval += $"{ex.GetType().Name}: {ex.Message}{Environment.NewLine}";

                if (ex.InnerException != null)
                {
                    retval += Environment.NewLine;
                    retval += GetBasicInfoString(ex.InnerException, level + 1);
                }
            }

            return retval;
        }
    }
}
