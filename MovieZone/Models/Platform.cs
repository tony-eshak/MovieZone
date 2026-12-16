namespace MovieZone.Models

{
    public class Platform : BaseEntity
    {
        [MaxLength(length:50)]
        public string Icon { get; set; } = string.Empty; 


    }
}
