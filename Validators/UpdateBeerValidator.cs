using FluentValidation;
using Regular_Api.Dto;
using Regular_Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Regular_Api.Validators
{
    public class UpdateBeerValidator: AbstractValidator<BeerUpdateDto>
    {
        private readonly StoreContext _DbContext;
        public UpdateBeerValidator(StoreContext dbContext)
        {
            _DbContext = dbContext;

           RuleFor(b => b.Name)
                // 1. IMPORTANTE: Si una regla falla, deja de revisar las demás (ahorra DB)
                .Cascade(CascadeMode.Stop) 
                .NotEmpty().WithMessage("El Nombre no puede estar vacío.")
                // Esto valida que no sean solo espacios, pero NO "limpia" el string
                .Must(name => !string.IsNullOrWhiteSpace(name)).WithMessage("El nombre no puede ser solo espacios.")
                .Length(3, 20).WithMessage("El nombre debe tener entre 3 y 20 caracteres.")
                .Matches(@"^[a-zA-Z0-9\s]*$").WithMessage("El nombre no debe contener caracteres especiales.")
                // 2. Pasamos el 'cancellation' token correctamente
                .MustAsync(async (name, cancellation) => 
                {
                    bool existe = await _DbContext.Beers.AnyAsync(b => b.Name == name, cancellation);
                    return !existe;
                })
                .WithMessage("El nombre ingresado ya existe.");

            //reglas para el ID
            RuleFor(b => b.Brand)
                .GreaterThan(0).WithMessage("La marca seleccionada no es valida")
                .MustAsync(async(id, cancellation) => await _DbContext.Brands.AnyAsync(b => b.BrandID == id, cancellation))
                .WithMessage("La marca Selecionada no existe en nuestra base de datos.");
            
            RuleFor(b => b.Alcohol)
                .InclusiveBetween(0, 100).WithMessage("El Grado de Alcohol debe estar entre 0 y 100.")
                .PrecisionScale(4,2,false).WithMessage("el Alcohol puede tener 2 decimales solamente");
            
        }
    }
}