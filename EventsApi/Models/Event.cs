using System.ComponentModel.DataAnnotations;

namespace OrderService.Models
{
    public class Event //: IValidatableObject
    {
        public Guid Id { get; set; } //уникальный идентификатор
        public required string Title { get; set; } //название
        public string? Description { get; set; } //описание, необзязательно
        public DateTime StartAt { get; set; } //дата и время начала
        public DateTime EndAt { get; set; } //дата и время окончания

        //public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        //{
        //    if (EndAt <= StartAt)
        //    {
        //        yield return new ValidationResult("EndAt должен быть позже StartAt.", [nameof(EndAt)]);
        //    }
        //}
    }
}
