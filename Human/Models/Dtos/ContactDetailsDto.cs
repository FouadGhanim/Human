namespace Human.Models.Dtos
{
    public class ContactDetailsDto : ContactListItemDto
    {
        public string Message { get; set; }
        public bool IsDeleted { get; set; }
    }
}
