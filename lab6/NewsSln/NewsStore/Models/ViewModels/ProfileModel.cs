using System.ComponentModel.DataAnnotations;

namespace NewsStore.Models.ViewModels
{
    public class ProfileModel
    {
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email є обов'язковим")]
        [EmailAddress(ErrorMessage = "Некоректний формат Email")]
        public string Email { get; set; } = string.Empty;

        public List<string> Roles { get; set; } = new List<string>();
    }
}
