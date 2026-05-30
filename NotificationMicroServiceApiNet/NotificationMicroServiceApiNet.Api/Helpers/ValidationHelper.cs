namespace NotificationMicroServiceApiNet.Helpers
{
    public class ValidationHelper
    {
        public List<string> ValidateModel<T>(T model)
        {
            var results = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
            var context = new System.ComponentModel.DataAnnotations.ValidationContext(model!);
            System.ComponentModel.DataAnnotations.Validator.TryValidateObject(model!, context, results, true);
            return results.Select(r => r.ErrorMessage!).ToList();
        }
    }
}
