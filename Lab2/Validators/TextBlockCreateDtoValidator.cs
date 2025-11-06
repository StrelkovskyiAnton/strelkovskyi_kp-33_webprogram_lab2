using FluentValidation;
using Lab2.DTOs;

namespace Lab2.Validators
{
    public class TextBlockCreateDtoValidator : AbstractValidator<TextBlockCreateDto>
    {
        public TextBlockCreateDtoValidator() 
        {
            RuleFor(x => x.Text)
                .NotEmpty().WithMessage("Текст є обов'язковим параметром.");

            RuleFor(x => x.XCoordinate)
                .NotNull().WithMessage("Координата x тексту є обов'язковим параметром.");

            RuleFor(x => x.YCoordinate)
                .NotNull().WithMessage("Координата y тексту є обов'язковим параметром.");

            RuleFor(x => x.FontSize)
                .NotEmpty().WithMessage("Розмір шрифту є обов'язковим параметром.")
                .GreaterThan(0).WithMessage("Розмір шрифту повинен бути додатним.");
        }
    }
}
