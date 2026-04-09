using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using Regular_Api.Dto;
using Regular_Api.Models;

namespace Regular_Api.Validators
{
    public class InsertValidator : AbstractValidator<BeerInsertDto>
    {
        public InsertValidator()
        {
           
            // reglas para el nombre
            RuleFor(b => b.Name)
                .NotEmpty().WithMessage("El Nombre no puede estar Vacio.")
                // limpiamos la variable para que no pasen los espacion en blanco
                .Must(name => !string.IsNullOrWhiteSpace(name))
                .Length(3,20).WithMessage("El nombre debe tener entre 3 y 20 caracteres.")
                .Matches(@"^[a-zA-Z0-9\s]*$").WithMessage("El nombre no debe contener caracteres especiales");
                

            //reglas para el ID
            RuleFor(b => b.Brand)
                .Cascade<BeerInsertDto, int>(CascadeMode.Stop)
                .NotEmpty().WithMessage("El Nombre no puede estar Vacio.")
                .GreaterThan(0).WithMessage("La marca seleccionada no es valida")
                .WithMessage("La marca Selecionada no existe en nuestra base de datos.");

            //reglas variable alcohol

            RuleFor(b => b.Alcohol)
                .NotEmpty().WithMessage("El Nombre no puede estar Vacio.")
                .InclusiveBetween(0, 100).WithMessage("El Grado de Alcohol debe estar entre 0 y 100.")
                .PrecisionScale(4,2,false).WithMessage("el Alcohol puede tener 2 decimales solamente");
            


        }
    }
}