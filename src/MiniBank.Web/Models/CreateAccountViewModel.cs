using System.ComponentModel.DataAnnotations;
using MiniBank.Domain.Enums;

namespace MiniBank.Web.Models;

public class CreateAccountViewModel
{
    [Required(ErrorMessage ="Para birimi seçmelisiniz.")]
    public Currency? Currency { get; set; }
}