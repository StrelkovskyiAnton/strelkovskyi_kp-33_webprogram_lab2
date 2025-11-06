using FluentValidation;
using Lab2.DTOs;

namespace Lab2.Validators
{
    public class ArrowCreateDtoValidator : AbstractValidator<ArrowCreateDto>
    {
        public ArrowCreateDtoValidator()
        {
            RuleFor(x => x.Thickness)
                .NotEmpty().WithMessage("Товщина стрілки є обов'язковим параметром.")
                .GreaterThan(0).WithMessage("Товщина стрілки повинна бути додатною.");

            RuleFor(x => x.Type)
                .NotEmpty().WithMessage("Тип стрілки є обов'язковим параметром.");

            RuleFor(x => x.FirstEndXCoordinate)
                .NotNull().WithMessage("Координата x першого кінця стрілки є обов'язковим параметром.");

            RuleFor(x => x.FirstEndYCoordinate)
                .NotNull().WithMessage("Координата y першого кінця стрілки є обов'язковим параметром.");

            RuleFor(x => x.SecondEndXCoordinate)
                .NotNull().WithMessage("Координата x другого кінця стрілки є обов'язковим параметром.");

            RuleFor(x => x.SecondEndYCoordinate)
                .NotNull().WithMessage("Координата y другого кінця стрілки є обов'язковим параметром.");
        }
    }
}
