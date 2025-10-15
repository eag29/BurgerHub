namespace Eag.BurgerHub.WebUI.Models
{
    public class ResultValidationErrorDto
    {
        public string propertyName { get; set; }
        public string errorMessage { get; set; }
        public string attempedValue { get; set; }
        public string customState { get; set; }
        public int Severity { get; set; }
        public string errorCode { get; set; }
        public FormattedMessagePlaceHolderValues formattedMessagePlaceHolderValues { get; set; }
    }
}
