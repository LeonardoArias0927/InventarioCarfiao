using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Models.Identity
{
    public class ResetPassword
    {
        public string ResetToken { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [StringLength(250, ErrorMessage = "El número de caracteres de {0} debe ser al menos {2}.", MinimumLength = 8)]
        //[RegularExpression("^((?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9])|(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[^a-zA-Z0-9])|(?=.*?[A-Z])(?=.*?[0-9])(?=.*?[^a-zA-Z0-9])|(?=.*?[a-z])(?=.*?[0-9])(?=.*?[^a-zA-Z0-9])).{8,}$", 
        //    ErrorMessage = "La contraseña deben tener al menos 3 de 4 de los siguientes: mayúsculas (A-Z), minúsculas (a-z), números (0-9) y caracteres especiales (por ejemplo, !@#$%^&*)")]
        [Display(Name = "Contraseña")]
        public string NewPassword { get; set; }
    }
}
