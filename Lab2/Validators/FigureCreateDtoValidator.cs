using FluentValidation;
using Lab2.DTOs;

namespace Lab2.Validators
{
    public class FigureCreateDtoValidator : AbstractValidator<FigureCreateDto>
    {
        public FigureCreateDtoValidator()
        {
            RuleFor(x => x.Shape)
                .NotEmpty().WithMessage("Форма фігури є обов'язковим параметром.");

            RuleFor(x => x.XCoordinate)
                .NotNull().WithMessage("Координата x центру фігури є обов'язковим параметром.");

            RuleFor(x => x.YCoordinate)
                .NotNull().WithMessage("Координата y центру фігури є обов'язковим параметром.");

            RuleFor(x => x.Color)
                .NotEmpty().WithMessage("Колір фігури є обов'язковим параметром.");

            RuleFor(x => x.Height)
                .NotEmpty().WithMessage("Висота фігури є обов'язковим параметром.")
                .GreaterThan(0).WithMessage("Висота фігури повинна бути додатною.");

            RuleFor(x => x.Width)
                .NotEmpty().WithMessage("Ширина фігури є обов'язковим параметром.")
                .GreaterThan(0).WithMessage("Ширина фігури повинна бути додатною.");
        }
    }
}
