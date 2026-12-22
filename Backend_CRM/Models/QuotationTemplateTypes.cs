namespace CRM.models
{
    public static class QuotationTemplateTypes
    {
        public const string Standard = "Standard";
        public const string TechnicalProposal = "TechnicalProposal";
        public const string Corporate = "Corporate";

        public static readonly string[] All = { Standard, TechnicalProposal, Corporate };

        public static string Normalize(string? value)
        {
            var v = (value ?? string.Empty).Trim();
            if (string.Equals(v, TechnicalProposal, StringComparison.OrdinalIgnoreCase))
            {
                return TechnicalProposal;
            }
            if (string.Equals(v, Corporate, StringComparison.OrdinalIgnoreCase))
            {
                return Corporate;
            }

            return Standard;
        }
    }
}
